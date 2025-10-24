# 下载安装脚本（若已下载可跳过）
Invoke-WebRequest -Uri "https://builds.dotnet.microsoft.com/dotnet/scripts/v1/dotnet-install.ps1" -OutFile "dotnet-install.ps1"

# 强制安装到系统目录（覆盖用户目录的版本，确保 VS 识别）
.\dotnet-install.ps1 -Version 8.0.415 -InstallDir "C:\Program Files\dotnet"