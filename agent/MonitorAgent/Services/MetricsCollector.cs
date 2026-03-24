using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MonitorAgent.Models;

namespace MonitorAgent.Services;

[StructLayout(LayoutKind.Sequential)]
internal struct MEMORYSTATUSEX
{
    public uint dwLength;
    public uint dwMemoryLoad;
    public ulong ullTotalPhys;
    public ulong ullAvailPhys;
    public ulong ullTotalPageFile;
    public ulong ullAvailPageFile;
    public ulong ullTotalVirtual;
    public ulong ullAvailVirtual;
    public ulong ullAvailExtendedVirtual;
}

public class MetricsCollector
{
    private readonly ILogger<MetricsCollector> _logger;
    private double _prevNetIn = 0;
    private double _prevNetOut = 0;
    private DateTime _prevNetTime = DateTime.UtcNow;

    // For Linux CPU calculation
    private long _prevCpuIdle = 0;
    private long _prevCpuTotal = 0;

    [DllImport("kernel32.dll")]
    private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);

    public MetricsCollector(ILogger<MetricsCollector> logger)
    {
        _logger = logger;
    }

    public async Task<SystemMetrics> CollectAsync()
    {
        try
        {
            var cpu = await GetCpuUsageAsync();
            var (ramUsed, ramTotal) = GetMemoryInfo();
            var (diskUsed, diskTotal) = GetDiskInfo();
            var (netIn, netOut) = GetNetworkInfo();
            var uptime = GetUptimeSeconds();

            return new SystemMetrics(cpu, ramUsed, ramTotal, diskUsed, diskTotal, netIn, netOut, uptime);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error collecting metrics");
            return new SystemMetrics(0, 0, 0, 0, 0, 0, 0, 0);
        }
    }

    private async Task<double> GetCpuUsageAsync()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            return await GetLinuxCpuUsageAsync();
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            return await GetWindowsCpuUsageAsync();
        return await GetCrossPlatformCpuUsageAsync();
    }

    private static async Task<double> GetWindowsCpuUsageAsync()
    {
        try
        {
            var psi = new ProcessStartInfo("wmic", "cpu get loadpercentage /value")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using var proc = Process.Start(psi);
            if (proc == null) return await GetCrossPlatformCpuUsageAsync();
            var output = await proc.StandardOutput.ReadToEndAsync();
            await proc.WaitForExitAsync();
            var line = output.Split('\n').FirstOrDefault(l => l.StartsWith("LoadPercentage="));
            if (line != null && double.TryParse(line.Split('=')[1].Trim(), out var pct))
                return pct;
        }
        catch { }
        return await GetCrossPlatformCpuUsageAsync();
    }

    private async Task<double> GetLinuxCpuUsageAsync()
    {
        try
        {
            var line1 = await ReadFirstLineAsync("/proc/stat");
            var parts1 = line1.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts1.Length < 5 || parts1[0] != "cpu") return 0;

            long user1 = long.Parse(parts1[1]);
            long nice1 = long.Parse(parts1[2]);
            long system1 = long.Parse(parts1[3]);
            long idle1 = long.Parse(parts1[4]);
            long iowait1 = parts1.Length > 5 ? long.Parse(parts1[5]) : 0;
            long total1 = user1 + nice1 + system1 + idle1 + iowait1;
            long idleAll1 = idle1 + iowait1;

            if (_prevCpuTotal == 0)
            {
                _prevCpuTotal = total1;
                _prevCpuIdle = idleAll1;
                await Task.Delay(500);

                var line2 = await ReadFirstLineAsync("/proc/stat");
                var parts2 = line2.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                long user2 = long.Parse(parts2[1]);
                long nice2 = long.Parse(parts2[2]);
                long system2 = long.Parse(parts2[3]);
                long idle2 = long.Parse(parts2[4]);
                long iowait2 = parts2.Length > 5 ? long.Parse(parts2[5]) : 0;
                long total2 = user2 + nice2 + system2 + idle2 + iowait2;
                long idleAll2 = idle2 + iowait2;

                long deltaTotal = total2 - total1;
                long deltaIdle = idleAll2 - idleAll1;
                _prevCpuTotal = total2;
                _prevCpuIdle = idleAll2;
                return deltaTotal > 0 ? (1.0 - (double)deltaIdle / deltaTotal) * 100.0 : 0;
            }

            long dTotal = total1 - _prevCpuTotal;
            long dIdle = idleAll1 - _prevCpuIdle;
            _prevCpuTotal = total1;
            _prevCpuIdle = idleAll1;
            return dTotal > 0 ? Math.Max(0, (1.0 - (double)dIdle / dTotal) * 100.0) : 0;
        }
        catch
        {
            return await GetCrossPlatformCpuUsageAsync();
        }
    }

    private static async Task<double> GetCrossPlatformCpuUsageAsync()
    {
        var start = Process.GetCurrentProcess().TotalProcessorTime;
        var startTime = DateTime.UtcNow;
        await Task.Delay(500);
        var end = Process.GetCurrentProcess().TotalProcessorTime;
        var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
        var cpuUsed = (end - start).TotalMilliseconds;
        var cores = Environment.ProcessorCount;
        return Math.Min(100, (cpuUsed / (elapsed * cores)) * 100);
    }

    private static (double used, double total) GetMemoryInfo()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            try
            {
                var lines = File.ReadAllLines("/proc/meminfo");
                long memTotal = 0, memAvailable = 0;
                foreach (var line in lines)
                {
                    if (line.StartsWith("MemTotal:"))
                        memTotal = ParseMemInfoValue(line);
                    else if (line.StartsWith("MemAvailable:"))
                        memAvailable = ParseMemInfoValue(line);
                }
                double totalBytes = memTotal * 1024.0;
                double usedBytes = (memTotal - memAvailable) * 1024.0;
                return (usedBytes, totalBytes);
            }
            catch { }
        }

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            try
            {
                var mem = new MEMORYSTATUSEX { dwLength = (uint)Marshal.SizeOf<MEMORYSTATUSEX>() };
                if (GlobalMemoryStatusEx(ref mem))
                {
                    double total = mem.ullTotalPhys;
                    double used = mem.ullTotalPhys - mem.ullAvailPhys;
                    return (used, total);
                }
            }
            catch { }
        }

        var gcInfo = GC.GetGCMemoryInfo();
        double totalRam = gcInfo.TotalAvailableMemoryBytes;
        double usedRam = Environment.WorkingSet;
        if (totalRam <= 0) totalRam = 8L * 1024 * 1024 * 1024;
        return (usedRam, totalRam);
    }

    private static long ParseMemInfoValue(string line)
    {
        var parts = line.Split(':', StringSplitOptions.TrimEntries);
        if (parts.Length < 2) return 0;
        var valuePart = parts[1].Replace("kB", "").Trim();
        return long.TryParse(valuePart, out var val) ? val : 0;
    }

    private static (double used, double total) GetDiskInfo()
    {
        try
        {
            var drives = DriveInfo.GetDrives()
                .Where(d => d.IsReady && d.DriveType == DriveType.Fixed)
                .ToList();

            if (!drives.Any())
                drives = DriveInfo.GetDrives().Where(d => d.IsReady).ToList();

            double totalSpace = drives.Sum(d => (double)d.TotalSize);
            double freeSpace = drives.Sum(d => (double)d.AvailableFreeSpace);
            double usedSpace = totalSpace - freeSpace;
            return (usedSpace, totalSpace);
        }
        catch
        {
            return (0, 0);
        }
    }

    private (double netIn, double netOut) GetNetworkInfo()
    {
        try
        {
            double totalIn = 0, totalOut = 0;

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                var lines = File.ReadAllLines("/proc/net/dev");
                foreach (var line in lines.Skip(2))
                {
                    var parts = line.Split(':', StringSplitOptions.TrimEntries);
                    if (parts.Length < 2) continue;
                    var iface = parts[0].Trim();
                    if (iface == "lo") continue;
                    var stats = parts[1].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (stats.Length >= 9)
                    {
                        totalIn += double.Parse(stats[0]);
                        totalOut += double.Parse(stats[8]);
                    }
                }
            }
            else
            {
                var interfaces = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(n => n.OperationalStatus == OperationalStatus.Up && n.NetworkInterfaceType != NetworkInterfaceType.Loopback);
                foreach (var iface in interfaces)
                {
                    var stats = iface.GetIPv4Statistics();
                    totalIn += stats.BytesReceived;
                    totalOut += stats.BytesSent;
                }
            }

            var now = DateTime.UtcNow;
            var elapsed = (now - _prevNetTime).TotalSeconds;
            double inRate = elapsed > 0 ? Math.Max(0, (totalIn - _prevNetIn) / elapsed) : 0;
            double outRate = elapsed > 0 ? Math.Max(0, (totalOut - _prevNetOut) / elapsed) : 0;

            if (_prevNetTime != DateTime.MinValue && elapsed > 0)
            {
                _prevNetIn = totalIn;
                _prevNetOut = totalOut;
                _prevNetTime = now;
                return (inRate, outRate);
            }

            _prevNetIn = totalIn;
            _prevNetOut = totalOut;
            _prevNetTime = now;
            return (0, 0);
        }
        catch
        {
            return (0, 0);
        }
    }

    private static long GetUptimeSeconds()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            try
            {
                var content = File.ReadAllText("/proc/uptime");
                var parts = content.Split(' ');
                if (double.TryParse(parts[0], System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out double uptime))
                    return (long)uptime;
            }
            catch { }
        }
        return (long)TimeSpan.FromMilliseconds(Environment.TickCount64).TotalSeconds;
    }

    private static async Task<string> ReadFirstLineAsync(string path)
    {
        using var reader = new StreamReader(path);
        return await reader.ReadLineAsync() ?? string.Empty;
    }

    public static string GetHostname() => System.Net.Dns.GetHostName();

    public static string GetIpAddress()
    {
        try
        {
            var interfaces = NetworkInterface.GetAllNetworkInterfaces()
                .Where(n => n.OperationalStatus == OperationalStatus.Up
                    && n.NetworkInterfaceType != NetworkInterfaceType.Loopback);

            foreach (var iface in interfaces)
            {
                var addresses = iface.GetIPProperties().UnicastAddresses
                    .Where(a => a.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork);
                foreach (var addr in addresses)
                    return addr.Address.ToString();
            }
        }
        catch { }
        return "127.0.0.1";
    }

    public static string GetOperatingSystem()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            try
            {
                if (File.Exists("/etc/os-release"))
                {
                    var lines = File.ReadAllLines("/etc/os-release");
                    var prettyName = lines.FirstOrDefault(l => l.StartsWith("PRETTY_NAME="));
                    if (prettyName != null)
                        return prettyName.Replace("PRETTY_NAME=", "").Trim('"');
                }
            }
            catch { }
            return "Linux";
        }
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            return $"Windows {Environment.OSVersion.Version}";
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            return $"macOS {Environment.OSVersion.Version}";
        return RuntimeInformation.OSDescription;
    }
}
