using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using MonitorWeb.Infrastructure.Data;

#nullable disable

namespace MonitorWeb.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
partial class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder
            .HasAnnotation("ProductVersion", "8.0.0")
            .HasAnnotation("Relational:MaxIdentifierLength", 63);

        Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure.NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

        modelBuilder.Entity("MonitorWeb.Domain.Entities.Alert", b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
            b.Property<DateTime>("CreatedAt").HasColumnType("timestamp with time zone");
            b.Property<string>("Message").IsRequired().HasColumnType("text");
            b.Property<DateTime?>("ResolvedAt").HasColumnType("timestamp with time zone");
            b.Property<Guid>("ServerId").HasColumnType("uuid");
            b.Property<int>("Status").HasColumnType("integer");
            b.Property<int>("Type").HasColumnType("integer");
            b.Property<double>("Value").HasColumnType("double precision");
            b.HasKey("Id");
            b.HasIndex("ServerId", "Status").HasDatabaseName("IX_Alerts_ServerId_Status");
            b.ToTable("Alerts");
        });

        modelBuilder.Entity("MonitorWeb.Domain.Entities.Metric", b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
            b.Property<DateTime>("CollectedAt").HasColumnType("timestamp with time zone");
            b.Property<double>("CpuUsage").HasColumnType("double precision");
            b.Property<double>("DiskTotal").HasColumnType("double precision");
            b.Property<double>("DiskUsage").HasColumnType("double precision");
            b.Property<double>("NetworkIn").HasColumnType("double precision");
            b.Property<double>("NetworkOut").HasColumnType("double precision");
            b.Property<double>("RamTotal").HasColumnType("double precision");
            b.Property<double>("RamUsage").HasColumnType("double precision");
            b.Property<Guid>("ServerId").HasColumnType("uuid");
            b.Property<long>("Uptime").HasColumnType("bigint");
            b.HasKey("Id");
            b.HasIndex("ServerId", "CollectedAt").HasDatabaseName("IX_Metrics_ServerId_CollectedAt");
            b.ToTable("Metrics");
        });

        modelBuilder.Entity("MonitorWeb.Domain.Entities.Server", b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
            b.Property<string>("ApiKey").IsRequired().HasMaxLength(64).HasColumnType("character varying(64)");
            b.Property<DateTime>("CreatedAt").HasColumnType("timestamp with time zone");
            b.Property<string>("Hostname").IsRequired().HasMaxLength(255).HasColumnType("character varying(255)");
            b.Property<string>("IpAddress").IsRequired().HasMaxLength(45).HasColumnType("character varying(45)");
            b.Property<DateTime>("LastSeen").HasColumnType("timestamp with time zone");
            b.Property<string>("Nickname").IsRequired().HasMaxLength(255).HasColumnType("character varying(255)");
            b.Property<string>("OperatingSystem").IsRequired().HasColumnType("text");
            b.Property<int>("Status").HasColumnType("integer");
            b.HasKey("Id");
            b.HasIndex("ApiKey").IsUnique().HasDatabaseName("IX_Servers_ApiKey");
            b.HasIndex("Hostname").IsUnique().HasDatabaseName("IX_Servers_Hostname");
            b.ToTable("Servers");
        });

        modelBuilder.Entity("MonitorWeb.Domain.Entities.User", b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
            b.Property<DateTime>("CreatedAt").HasColumnType("timestamp with time zone");
            b.Property<string>("Email").IsRequired().HasColumnType("text");
            b.Property<string>("PasswordHash").IsRequired().HasColumnType("text");
            b.Property<string>("Role").IsRequired().HasColumnType("text");
            b.Property<string>("Username").IsRequired().HasMaxLength(100).HasColumnType("character varying(100)");
            b.HasKey("Id");
            b.HasIndex("Username").IsUnique().HasDatabaseName("IX_Users_Username");
            b.ToTable("Users");
        });

        modelBuilder.Entity("MonitorWeb.Domain.Entities.Alert", b =>
        {
            b.HasOne("MonitorWeb.Domain.Entities.Server", "Server")
             .WithMany("Alerts").HasForeignKey("ServerId").OnDelete(DeleteBehavior.Cascade).IsRequired();
            b.Navigation("Server");
        });

        modelBuilder.Entity("MonitorWeb.Domain.Entities.Metric", b =>
        {
            b.HasOne("MonitorWeb.Domain.Entities.Server", "Server")
             .WithMany("Metrics").HasForeignKey("ServerId").OnDelete(DeleteBehavior.Cascade).IsRequired();
            b.Navigation("Server");
        });

        modelBuilder.Entity("MonitorWeb.Domain.Entities.Server", b =>
        {
            b.Navigation("Alerts");
            b.Navigation("Metrics");
        });
#pragma warning restore 612, 618
    }
}
