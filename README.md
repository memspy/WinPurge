# WinPurge

Программа для очистки мусора, кэша, временных файлов, удаления предустановленных приложений,
отключения телеметрии и управления автозагрузкой в Windows 11/10.

Стек: .NET 8, WPF + WPF-UI (Fluent-интерфейс в стиле Параметров Windows, Mica на Windows 11), CommunityToolkit.Mvvm.
Приложение рассчитано только на Windows 10/11 (x64).

## Сборка

    dotnet new sln -n WinPurge
    dotnet sln add src/WinPurge.Core/WinPurge.Core.csproj src/WinPurge.App/WinPurge.App.csproj
    dotnet restore
    dotnet build
    dotnet run --project src/WinPurge.App

Приложение запрашивает права администратора (app.manifest) — без них часть категорий очистки
и почти все твики реестра/служб/задач планировщика будут пропускаться.

## Разделы

- **Очистка** — временные файлы, кэш обновлений, Delivery Optimization, Корзина, кэш эскизов,
  отчёты об ошибках, дампы памяти, кэш браузеров, логи CBS/DISM, кэш шрифтов, DNS,
  Windows.old (опционально, необратимо для отката версии Windows).
- **Приложения и телеметрия** — снос предустановленных AppX-пакетов, твики реестра
  (конфиденциальность, Проводник, панель задач, меню Пуск, система), отключение
  телеметрийных задач планировщика и служб DiagTrack/dmwappushservice. Твики и отключения
  служб/задач обратимы через тот же переключатель; удаление приложений — нет.
- **Автозагрузка** — элементы из Run-веток реестра (HKCU/HKLM, включая WOW6432Node) и из
  папок автозагрузки. Отключение не удаляет запись, а прячет её (реестр — в резервную ветку
  `HKCU\Software\WinPurge\DisabledStartup`, ярлыки — в подпапку `Disabled`), так что включить
  обратно можно в любой момент. Полное удаление — отдельная необратимая кнопка.
- **Параметры** — тема (системная/светлая/тёмная), подтверждение необратимых действий
  перед удалением приложений и очисткой Windows.old, запуск WinPurge при входе в Windows.

Долгие операции (сканирование, очистка, проверка состояния debloat-твиков) показывают прогресс-бар.

## Готовый .exe (без установленного .NET у пользователя)

    dotnet publish src/WinPurge.App -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish

Результат — один файл `publish\WinPurge.exe` со встроенной иконкой (`Assets/app.ico`),
с встроенным .NET и нативными библиотеками WPF (`IncludeNativeLibrariesForSelfExtract`). Для обычной сборки без публикации достаточно `dotnet build` —
exe появится в `bin\Debug\net8.0-windows\WinPurge.exe`.

## Localization

English is the default/fallback language. On first launch the app detects the Windows UI
language and switches automatically if it's one of the supported ones; otherwise it stays in
English. The language can also be changed anytime in Settings — it applies instantly, no restart.

Supported: English, Russian, Chinese, Spanish, French, German.

All user-facing text lives in `WinPurge.Core/Localization/Translations.*.cs` (one file per
language, ~180 keys each) as plain `Dictionary<string, string>` entries — no resx, no build-time
codegen. `LocalizationManager.T("some.key")` resolves a key against the current language, falling
back to English if a key is somehow missing. Every `Name`/`Description` on a cleanup category or
debloat action, and every label in the UI, goes through this lookup rather than a hardcoded
string, so nothing is frozen in whatever language was active when the object was constructed.

To add a new language: add a case to `AppLanguage`, add a `Translations.<Lang>.cs` file with all
~180 keys, register it in `Translations.cs`'s `Data` dictionary, and add it to `SettingsViewModel.LanguageOptions`
with its native name.

## Установщик (Inno Setup)

Требуется бесплатный [Inno Setup 6](https://jrsoftware.org/isdl.php) (нужен именно ISCC.exe —
командная строка компилятора, входит в стандартную установку).

Одной командой из PowerShell:

    powershell -ExecutionPolicy Bypass -File installer\Build-Installer.ps1

Скрипт сам сделает `dotnet publish` (self-contained win-x64) и соберёт `installer\Output\WinPurgeSetup.exe`.
Установщик ставит программу в Program Files, создаёт ярлыки в меню Пуск и (опционально) на рабочем столе,
просит права администратора при запуске (как и сама программа) и добавляет штатный "Удалить программу"
в панель управления Windows.

Если хочешь собрать вручную — те же два шага по отдельности:

    dotnet publish src\WinPurge.App -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish
    "C:\Program Files (x86)\Inno Setup 6\ISCC.exe" installer\WinPurge.iss

Установщик не трогает автозапуск WinPurge при входе в Windows — это переключатель в самом
приложении (раздел «Параметры»). Если включал его и потом удаляешь программу, сначала выключи
тумблер в Параметрах, иначе в реестре останется ссылка на уже стёртый .exe.

## Интерфейс

- Окно — `FluentWindow` с фоном Mica (на Windows 10 используется обычный фон), навигация — `NavigationView`,
  «Параметры» вынесены в нижнюю часть панели.
- Строки списков — один контрол `SettingRow` (заголовок, описание, ведущий и замыкающий контент),
  стили и токены — в `Styles/Soft.xaml`. Акцентный цвет `#0078D4` задаётся в `Services/ThemeController.cs`.
- Страницы получают готовые ViewModel; `ViewProvider` отдаёт `NavigationView` уже созданные страницы,
  поэтому состояние (результаты сканирования, статусы) не теряется при переключении разделов.

## Производительность

- Сканирование и очистка идут в фоновых потоках, до 4 категорий параллельно, есть кнопка «Остановить».
- Проверка состояния в «Приложениях и телеметрии» делает один вызов PowerShell (список AppX-пакетов и
  задач планировщика), службы читаются через `ServiceController`, твики — из реестра; все статусы
  применяются к интерфейсу одним пакетом.

## Известные места, требующие проверки при сборке

- Проект не собирался в среде разработки без доступа к NuGet: при первой сборке возможны мелкие ошибки.
- Версии пакетов в `.csproj` (WPF-UI 4.3.0, CommunityToolkit.Mvvm 8.3.2) — при необходимости подтянуть
  последние через `dotnet restore`.
- Имена ресурсов `SystemFillColor*`, `CardBackgroundFillColorDefaultBrush`, `AccentTextFillColorPrimaryBrush`
  взяты из набора ресурсов WPF-UI; если какой-то отсутствует в вашей версии, элемент просто остаётся без цвета.
