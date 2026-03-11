#!/bin/bash
set -e

if [ "$EUID" -ne 0 ]; then
  echo "Please run as root (sudo ./install-linux.sh)"
  exit 1
fi

echo "=== MonitorAgent Linux Installer ==="

INSTALL_DIR="/opt/monitor-agent"
SERVICE_NAME="monitor-agent"
BINARY="MonitorAgent"

# Create installation directory
mkdir -p "$INSTALL_DIR"
mkdir -p "$INSTALL_DIR/logs"

# Copy files
if [ -f "./$BINARY" ]; then
  cp "./$BINARY" "$INSTALL_DIR/"
  chmod +x "$INSTALL_DIR/$BINARY"
elif [ -f "./publish/$BINARY" ]; then
  cp -r ./publish/* "$INSTALL_DIR/"
  chmod +x "$INSTALL_DIR/$BINARY"
else
  echo "ERROR: Binary not found. Run 'dotnet publish -c Release -r linux-x64 --self-contained' first."
  exit 1
fi

if [ -f "./appsettings.json" ]; then
  cp ./appsettings.json "$INSTALL_DIR/"
fi

# Prompt for API URL
read -p "Enter MonitorWeb API URL (e.g., http://192.168.1.100:5000): " API_URL
if [ -n "$API_URL" ]; then
  sed -i "s|http://YOUR_API_SERVER:5000|$API_URL|g" "$INSTALL_DIR/appsettings.json"
fi

# Create systemd service
cat > "/etc/systemd/system/${SERVICE_NAME}.service" << EOF
[Unit]
Description=MonitorAgent - Server Monitoring Agent
After=network.target
Wants=network-online.target

[Service]
Type=notify
WorkingDirectory=$INSTALL_DIR
ExecStart=$INSTALL_DIR/$BINARY
Restart=always
RestartSec=10
StandardOutput=journal
StandardError=journal
SyslogIdentifier=monitor-agent
User=root
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=DOTNET_RUNNING_IN_CONTAINER=false

[Install]
WantedBy=multi-user.target
EOF

systemctl daemon-reload
systemctl enable "$SERVICE_NAME"
systemctl start "$SERVICE_NAME"

echo ""
echo "=== Installation Complete ==="
echo "Service: $SERVICE_NAME"
echo "Install dir: $INSTALL_DIR"
echo ""
echo "Commands:"
echo "  Status:  systemctl status $SERVICE_NAME"
echo "  Logs:    journalctl -u $SERVICE_NAME -f"
echo "  Stop:    systemctl stop $SERVICE_NAME"
echo "  Restart: systemctl restart $SERVICE_NAME"
echo ""
systemctl status "$SERVICE_NAME" --no-pager
