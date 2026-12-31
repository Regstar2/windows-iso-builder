<div align="center">

<img src="docs/assets/icon.png" width="128" alt="Windows ISO Builder">

# Windows ISO Builder

Соберите ISO Windows 10 или 11 из файлов UUP. Выберите сборку, язык и редакции в приложении или используйте PowerShell.

**Русский** · [English](README_EN.md)

[🌐 Страница проекта](https://regstar2.github.io/projects/windows-iso-builder/ru/) · [English website](https://regstar2.github.io/projects/windows-iso-builder/)

[![Version](https://img.shields.io/badge/PREVIEW-1.1.0--rc.2-247E78?style=for-the-badge)](https://github.com/Regstar2/windows-iso-builder/releases/tag/v1.1.0-rc.2)
[![Windows](https://img.shields.io/badge/WINDOWS-10%20%7C%2011-0078D4?style=for-the-badge&logo=windows11&logoColor=white)](REQUIREMENTS.md)
[![Architecture](https://img.shields.io/badge/ARCH-X64-7C3AED?style=for-the-badge)](REQUIREMENTS.md)
[![License](https://img.shields.io/badge/LICENSE-MIT-f97316?style=for-the-badge)](LICENSE)

[Быстрый старт](#быстрый-старт) · [Документация](#документация) · [Релизы](https://github.com/Regstar2/windows-iso-builder/releases) · [Security](SECURITY.md)

</div>

![Сборка Windows 11 в тёмной теме. Выбор редакций, формата образа и папки для ISO](docs/assets/screenshots/build-dark-current.jpg)

## Скачать

| Версия | Один файл | С PowerShell и документацией |
| --- | --- | --- |
| [Стабильная 1.0.0](https://github.com/Regstar2/windows-iso-builder/releases/tag/v1.0.0) | [EXE](https://github.com/Regstar2/windows-iso-builder/releases/download/v1.0.0/windows-iso-builder-v1.0.0.exe) | [ZIP](https://github.com/Regstar2/windows-iso-builder/releases/download/v1.0.0/windows-iso-builder-v1.0.0.zip) |
| [Релиз-кандидат 1.1.0-rc.2](https://github.com/Regstar2/windows-iso-builder/releases/tag/v1.1.0-rc.2) | [EXE](https://github.com/Regstar2/windows-iso-builder/releases/download/v1.1.0-rc.2/windows-iso-builder-v1.1.0-rc.2.exe) | [ZIP](https://github.com/Regstar2/windows-iso-builder/releases/download/v1.1.0-rc.2/windows-iso-builder-v1.1.0-rc.2.zip) |

Для обычной работы выберите стабильную версию. На скриншотах показан **релиз-кандидат 1.1.0-rc.2** с обновлёнными темами и навигацией.

Оба варианта работают на Windows 10 и 11 x64. Устанавливать .NET отдельно не нужно. Для загрузки файлов потребуется доступ к UUP dump и серверам Microsoft.

## Быстрый старт

1. Запустите EXE. Если выбрали ZIP, распакуйте весь архив и откройте `WindowsISOBuilder.exe`.
2. На вкладке **Сборка** выберите версию Windows и архитектуру. Нажмите **Получить рекомендуемую** или выберите конкретную сборку в каталоге.
3. Укажите язык, одну или несколько редакций, формат WIM или ESD и папку для ISO.
4. Нажмите **Проверить готовность**. Если места на диске недостаточно или загрузка недоступна, устраните причину и повторите проверку.
5. Нажмите **Создать ISO** и подтвердите запрос Windows на повышение прав. После завершения можно открыть образ или скопировать его SHA-256.

## Каталог Windows

Список сборок загружается из UUP dump. Сузьте поиск по архитектуре и при необходимости включите предварительные сборки.

![Каталог Windows с фильтрами поиска](docs/assets/screenshots/catalog-dark-current.jpg)

## Параметры образа

В один ISO можно включить несколько редакций Windows. Интеграция обновлений и очистка образа по умолчанию выключены. Эти операции увеличивают время сборки.

## Помощь в приложении

![Раздел помощи в светлой теме с инструкциями по сборке и устранению ошибок](docs/assets/screenshots/help-light-current.jpg)

## Сеть и proxy

Одна глобальная policy применяется ко всем поддерживаемым исходящим путям приложения.

- **System** — использовать системное proxy-поведение Windows/.NET.
- **Direct** — явно обходить proxy; inherited `HTTP_PROXY` / `HTTPS_PROXY` / `ALL_PROXY` очищаются для generated downloader.
- **Custom HTTP** — использовать указанный HTTP proxy.
- **Custom SOCKS5** — использовать SOCKS5 transport через локальный loopback bridge приложения.

Для generated UUP downloader/aria2 System и Custom передаются только как ephemeral loopback HTTP endpoint `127.0.0.1:<port>`; upstream proxy host/user/password не попадают в command line. В Custom mode ошибка proxy считается ошибкой proxy и не приводит к скрытой повторной попытке Direct.

Policy хранится отдельно от credential. Proxy password не записывается в `network.json`: он защищается Windows DPAPI CurrentUser. Диагностика дополнительно редактирует password/proxy credential assignments и URL.

## Обновления

`Настройки -> Обновления` поддерживает каналы Stable и Prerelease и ручную проверку официальных GitHub Releases. Stable не предлагает prerelease. Update checker использует ту же глобальную Network Policy.

Приложение **не скачивает и не устанавливает обновление автоматически**. Если новая версия найдена, оно показывает версию/краткие release notes и по согласию открывает проверенную HTTPS-страницу релиза на `github.com`.

## Обратная связь

В `О приложении` доступны «Сообщить об ошибке» и «Предложить улучшение». Они открывают GitHub Issue Forms в браузере без PAT/OAuth в клиенте. Диагностический пакет создаётся отдельно в Settings и никогда не прикладывается автоматически.

Не публикуйте product keys, пароли, tokens, cookies, proxy credentials, private URLs или необработанные персональные данные.

## Console / automation

```powershell
.\Start-Builder.cmd
```

Machine-readable entry point:

```powershell
powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass `
  -File .\Invoke-WibBackend.ps1 `
  -RequestFile .\request.json `
  -ResponseFile .\response.json `
  -EventFile .\events.ndjson
```

Network Policy также доступна через PowerShell API: `Get-WibNetworkPolicy`, `Set-WibNetworkPolicy`, `Clear-WibProxyCredential`, `Test-WibNetworkConnection`.

## Разработка и release validation

Для разработки GUI требуется .NET 10 SDK.

```powershell
dotnet restore .\WindowsISOBuilder.sln
dotnet build .\WindowsISOBuilder.sln -c Release
dotnet test .\WindowsISOBuilder.sln -c Release --no-build
powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass `
  -File .\tools\Invoke-ReleaseValidation.ps1 -Full
```

Pull requests в `master` запускают ту же Full validation на owner-controlled Windows self-hosted runner. PASS относится только к exact tested SHA.

## Архитектура и безопасность

PowerShell backend остаётся единственным владельцем UUP/build/elevation/cancellation workflow. GUI работает через Backend Contract v1. Network Policy не добавляется в BuildPlan v1 и не меняет Backend Contract SchemaVersion.

Requests/paths считаются недоверенными, backend dispatch allowlisted, GUI запускает PowerShell через безопасные process arguments, diagnostics/logging используют redaction. Custom proxy configuration/credential failures работают fail-closed.

## Документация

- [Архитектура](docs/ARCHITECTURE.md)
- [GUI architecture](docs/GUI_ARCHITECTURE.md)
- [Backend Contract](docs/BACKEND_CONTRACT.md)
- [Validation matrix](docs/VALIDATION_MATRIX.md)
- [Requirements](REQUIREMENTS.md)
- [Security](SECURITY.md)
- [Changelog](CHANGELOG.md)
- [Roadmap](docs/product/roadmap.md)

## Ограничения

- Автоматического self-update нет: приложение только открывает официальный GitHub Release.
- Installer/MSIX, USB writer/Rufus integration, History/Profiles, Windows customization, debloat, unattended setup, driver injection, TPM bypass, activation, accounts/cloud sync, telemetry и plugins не входят в v1.0.0.
- Manual proxy acceptance, real ISO E2E, icon/taskbar/high-DPI visual checks имеют отдельные статусы в [validation matrix](docs/VALIDATION_MATRIX.md) и не выводятся из automated PASS.

## Лицензия

Собственный код Windows ISO Builder распространяется по [MIT License](LICENSE). Windows, UUP dump и сторонние инструменты имеют собственные лицензии и условия использования.
