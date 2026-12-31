<div align="center">

<img src="docs/assets/icon.png" width="128" alt="Windows ISO Builder">

# Windows ISO Builder

Build a Windows 10 or 11 ISO from UUP files. Choose a build, language and editions in the desktop app or use PowerShell.

[Русский](README.md) · **English**

[🌐 Project website](https://regstar2.github.io/projects/windows-iso-builder/) · [Русская версия сайта](https://regstar2.github.io/projects/windows-iso-builder/ru/)

[![Version](https://img.shields.io/badge/PREVIEW-1.1.0--rc.2-247E78?style=for-the-badge)](https://github.com/Regstar2/windows-iso-builder/releases/tag/v1.1.0-rc.2)
[![Windows](https://img.shields.io/badge/WINDOWS-10%20%7C%2011-0078D4?style=for-the-badge&logo=windows11&logoColor=white)](REQUIREMENTS.md)
[![Architecture](https://img.shields.io/badge/ARCH-X64-7C3AED?style=for-the-badge)](REQUIREMENTS.md)
[![License](https://img.shields.io/badge/LICENSE-MIT-f97316?style=for-the-badge)](LICENSE)

[Quick start](#quick-start) · [Documentation](#documentation) · [Releases](https://github.com/Regstar2/windows-iso-builder/releases) · [Security](SECURITY.md)

</div>

![Windows 11 build screen in dark mode with edition, image format and output folder controls](docs/assets/screenshots/build-dark-en.jpg)

## Download

| Version | Single file | With PowerShell and documentation |
| --- | --- | --- |
| [Stable 1.0.0](https://github.com/Regstar2/windows-iso-builder/releases/tag/v1.0.0) | [EXE](https://github.com/Regstar2/windows-iso-builder/releases/download/v1.0.0/windows-iso-builder-v1.0.0.exe) | [ZIP](https://github.com/Regstar2/windows-iso-builder/releases/download/v1.0.0/windows-iso-builder-v1.0.0.zip) |
| [Release candidate 1.1.0-rc.2](https://github.com/Regstar2/windows-iso-builder/releases/tag/v1.1.0-rc.2) | [EXE](https://github.com/Regstar2/windows-iso-builder/releases/download/v1.1.0-rc.2/windows-iso-builder-v1.1.0-rc.2.exe) | [ZIP](https://github.com/Regstar2/windows-iso-builder/releases/download/v1.1.0-rc.2/windows-iso-builder-v1.1.0-rc.2.zip) |

Choose the stable release for everyday use. The screenshots show **1.1.0-rc.2** with updated themes and navigation.

Both packages run on Windows 10 and 11 x64 and include the .NET runtime. Downloads require access to UUP dump and Microsoft servers.

## Quick start

1. Run the EXE, or extract the entire ZIP and open `WindowsISOBuilder.exe`.
2. On **Build**, select a Windows version and architecture. Request the recommended build or choose one from the catalog.
3. Choose a language, one or more editions, WIM or ESD and an output folder.
4. Run the readiness check. Resolve any disk space or download issues and check again.
5. Start the build and approve the Windows elevation prompt. When the build finishes, open the ISO or copy its SHA-256.

## Windows catalog

The catalog loads builds from UUP dump. Filter by architecture and include preview builds if needed.

![Windows catalog with search filters](docs/assets/screenshots/catalog-dark-en.jpg)

## Image options

You can include several Windows editions in one ISO. Update integration and image cleanup are optional and disabled by default because they add build time.

## In-app help

![Light theme showing build instructions and troubleshooting tips](docs/assets/screenshots/help-light-en.jpg)

## Network and proxy

One global policy applies to all supported outbound paths.

- **System** — use Windows/.NET system proxy behavior.
- **Direct** — explicitly bypass proxies; inherited `HTTP_PROXY`, `HTTPS_PROXY`, and `ALL_PROXY` variables are cleared for the generated downloader.
- **Custom HTTP** — use the configured HTTP proxy.
- **Custom SOCKS5** — use SOCKS5 transport through the application's local loopback bridge.

For the generated UUP downloader/aria2 path, System and Custom are exposed only as an ephemeral loopback HTTP endpoint at `127.0.0.1:<port>`; upstream proxy host/user/password are not placed on the command line. A Custom proxy failure remains a proxy failure and never causes an implicit Direct retry.

Policy and credentials are stored separately. Proxy passwords are not written to `network.json`; they are protected with Windows DPAPI CurrentUser. Diagnostics additionally redact password/proxy-credential assignments and URLs.

## Updates

`Settings -> Updates` provides Stable and Prerelease channels and a manual check of official GitHub Releases. Stable never selects a prerelease. The update checker uses the same global Network Policy.

The application **does not automatically download or install updates**. When a newer version exists, it shows the version and a bounded release-note summary and, with user consent, opens a validated HTTPS release page on `github.com`.

## Feedback

About contains Report a bug and Request a feature actions that open GitHub Issue Forms in the browser without a PAT/OAuth token in the client. The diagnostics package is created separately in Settings and is never attached automatically.

Do not publish product keys, passwords, tokens, cookies, proxy credentials, private URLs, or unsanitized personal data.

## Console / automation

Interactive CLI entry point:

```powershell
.\Start-Builder.cmd
```

PowerShell entry point:

```powershell
.\Start-Builder.ps1
```

Machine-readable backend entry point:

```powershell
powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass `
  -File .\Invoke-WibBackend.ps1 `
  -RequestFile .\request.json `
  -ResponseFile .\response.json `
  -EventFile .\events.ndjson
```

Network Policy is also exposed through the PowerShell API: `Get-WibNetworkPolicy`, `Set-WibNetworkPolicy`, `Clear-WibProxyCredential`, and `Test-WibNetworkConnection`.

## Development and release validation

GUI development requires the .NET 10 SDK.

```powershell
dotnet restore .\WindowsISOBuilder.sln
dotnet build .\WindowsISOBuilder.sln -c Release
dotnet test .\WindowsISOBuilder.sln -c Release --no-build
powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass `
  -File .\tools\Invoke-ReleaseValidation.ps1 -Full
```

Pull requests to `master` run the same Full validation on the owner-controlled Windows self-hosted runner. A PASS applies only to the exact tested SHA.

## Architecture and security

The PowerShell backend remains the only owner of UUP/build/elevation/cancellation behavior. The GUI communicates through Backend Contract v1. Network Policy is not stored in BuildPlan v1 and does not change Backend Contract SchemaVersion.

Requests and paths are untrusted; backend dispatch is allowlisted; GUI PowerShell launch uses safe process arguments; diagnostics/logging apply redaction. Invalid Custom proxy configuration or unavailable credentials fail closed.

## Documentation

- [Architecture](docs/ARCHITECTURE.md)
- [GUI architecture](docs/GUI_ARCHITECTURE_EN.md)
- [Backend Contract](docs/BACKEND_CONTRACT_EN.md)
- [Validation matrix](docs/VALIDATION_MATRIX_EN.md)
- [Requirements](REQUIREMENTS.md)
- [Security](SECURITY.md)
- [Changelog](CHANGELOG.md)
- [Roadmap](docs/product/roadmap.md)

## Limitations

- There is no automatic self-update: the app only opens the official GitHub Release.
- Installer/MSIX, USB writer/Rufus integration, History/Profiles, Windows customization, debloat, unattended setup, driver injection, TPM bypass, activation, accounts/cloud sync, telemetry, and plugins are outside v1.0.0.
- Manual proxy acceptance, real ISO E2E, icon/taskbar/high-DPI visual checks keep separate statuses in the [validation matrix](docs/VALIDATION_MATRIX_EN.md) and are not inferred from automated PASS.

## License

Windows ISO Builder code is distributed under the [MIT License](LICENSE). Windows, UUP dump, and third-party tools retain their own licenses and terms.
