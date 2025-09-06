FRPTray - Portable Windows Executable
=====================================

This is a self-contained, portable version of FRPTray that requires no installation.

WHAT IS FRPTRAY?
FRPTray is a lightweight Windows system tray application for managing an FRP (Fast Reverse Proxy) client. It monitors your FRP tunnel connection and automatically restarts it if needed.

FEATURES:
- Health monitoring every 5 seconds to ensure tunnel reliability
- Automatic reconnection with backoff on failures
- System tray integration with status indicators
- Portable - no installation required
- Self-contained - all dependencies included

REQUIREMENTS:
- Windows 10/11 (x64)
- No additional software installation needed

USAGE:
1. Simply run FRPTray.exe
2. The application will appear in your system tray
3. Right-click the tray icon to access settings and controls
4. Configure your FRP server settings through the settings dialog

The application will automatically:
- Monitor your FRP connection every 5 seconds
- Restart the connection if it fails
- Show connection status via tray icon colors (green=connected, gray=disconnected)

FILE SIZE:
The executable is large (~161MB) because it includes the entire .NET runtime and all dependencies for maximum portability and compatibility.

For more information, visit the project repository or check the included LICENSE.txt file.

