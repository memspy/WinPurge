# WinPurge

Программа для очистки мусора, кэша, временных файлов, удаления предустановленных приложений,
отключения телеметрии и управления автозагрузкой в Windows 11/10.

Стек: .NET 8, Avalonia UI 11 + FluentAvalonia (интерфейс в стиле Параметров Windows), CommunityToolkit.Mvvm.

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
уже без внешних зависимостей `.dll`. Для обычной сборки без публикации достаточно `dotnet build` —
exe появится в `bin\Debug\net8.0-windows\WinPurge.exe`.

## Известные места, требующие проверки при сборке

- `SelectedValueBinding`/`DisplayMemberBinding` у `ComboBox` в `SettingsView.axaml` — API
  зеркалит WPF, но под конкретную версию FluentAvalonia не проверялось живой сборкой.
- Версии пакетов в `.csproj` (Avalonia 11.1.3, FluentAvaloniaUI 2.0.1, CommunityToolkit.Mvvm 8.3.2) —
  актуальны на момент написания, при необходимости подтянуть последние через `dotnet restore`.
