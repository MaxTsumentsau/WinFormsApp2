# WinFormsApp2
## Система управления договорами (WinForms + EF Core)

Приложение на Windows Forms (.NET 8), реализующее управление договорами: просмотр, фильтрацию, поиск, добавление контрагентов/договоров, закрытие договоров и выгрузку отчётов (PDF/DOCX).

### Технологии
- **.NET 8 (Windows)**
- **Windows Forms** с конструктором форм
- **Entity Framework Core** (SQL Server)
- **LocalDB** по умолчанию (автосоздание БД)
- **iTextSharp** (PDF) и **OpenXML SDK** (DOCX)

## Требования
- Windows 10+
- .NET SDK 8.0+
- Visual Studio 2022+ (рекомендуется) с пакетами для разработки под .NET
- SQL Server LocalDB (ставится вместе с Visual Studio; альтернативно — любой SQL Server)

## База данных

### Где задаётся подключение
Строка подключения находится в `WinFormsApp2/Program.cs`:

```csharp
services.AddDbContext<ContractDbContext>(options =>
    options.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=ContractManagementDB;Trusted_Connection=true;MultipleActiveResultSets=true"));
```

### Порты БД
- По умолчанию используется **LocalDB** — это локальный инстанс SQL Server, который не слушает TCP-порты и не требует настройки порта.
- Если будете подключаться к обычному SQL Server (не LocalDB), стандартный порт — **1433** (может отличаться, уточняйте у админа; в Docker/облаке порт часто пробрасывается отдельно).

### Создание и инициализация БД
- При старте приложения БД автоматически создаётся и наполняется начальными данными:

```csharp
using (var scope = serviceProvider.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ContractDbContext>();
    context.Database.EnsureCreated();
}
```

- Сиды (начальные данные) задаются в `WinFormsApp2/Data/ContractDbContext.cs` через `modelBuilder.HasData(...)` для сущностей:
  - `Currency` — несколько валют
  - `Counterparty` — список контрагентов
  - `Contract` — 20 тестовых договоров со случайными датами/ценами (фиксированный seed)

### Модель данных и связи
- Сущности: `Contract`, `Counterparty`, `Currency` (см. `WinFormsApp2/Models/*`)
- Связи:
  - `Contract` N:1 `Counterparty` (внешний ключ `Id_Counterparty`, `OnDelete: Restrict`)
  - `Contract` N:1 `Currency` (внешний ключ `Currency_Id`, `OnDelete: Restrict`)

Упрощённо:
- Контрагент имеет множество договоров
- Валюта используется в множестве договоров

## Что реализовано
- Просмотр списка договоров в `DataGridView`
- Поиск по номеру/наименованию
- Фильтры: Контрагент, Статус (Открытые/Закрытые/Все), Страна, Дата с/по
- Добавление контрагента
- Добавление договора
- Закрытие договора
- Экспорт отчёта о незакрытых договорах в **PDF** и **DOCX** (альбомная ориентация)

## Сборка и запуск

### Из Visual Studio
1. Откройте `WinFormsApp2.sln`
2. Соберите решение (Debug/Release)
3. Запустите проект `WinFormsApp2`

## Настройка под внешний SQL Server (не LocalDB)
1. Поменяйте строку подключения в `Program.cs`, например:
   ```csharp
   "Server=YOUR_SERVER,1433;Database=ContractManagementDB;User Id=...;Password=...;TrustServerCertificate=True;"
   ```
2. Убедитесь, что порт **1433** открыт и SQL Server разрешает TCP/IP.
3. При первом запуске БД создастся автоматически (через `EnsureCreated()`), сиды применятся.

## Миграции (опционально)
Сейчас используется `EnsureCreated()`. Если хотите перейти на миграции EF:
1. Установите инструменты: `dotnet tool install --global dotnet-ef`
2. Добавьте миграцию: `dotnet ef migrations add Initial --project WinFormsApp2`
3. Примените: `dotnet ef database update --project WinFormsApp2`
4. В `Program.cs` замените `EnsureCreated()` на `context.Database.Migrate();`

## Структура проекта (основные узлы)
- `WinFormsApp2/Program.cs` — точка входа, DI, запуск, создание БД
- `WinFormsApp2/Data/ContractDbContext.cs` — контекст EF Core, схема и сиды
- `WinFormsApp2/Models/*` — сущности БД
- `WinFormsApp2/Repositories/*` — репозитории и Unit of Work
- `WinFormsApp2/Services/ReportService.cs` — генерация отчётов PDF/DOCX
- `WinFormsApp2/MainForm*.cs` — главная форма и её конструктор/дизайнер
- `WinFormsApp2/Forms/*` — формы добавления контрагента/договора

## Частые вопросы
- "Почему нет файла БД в репозитории?"
  - БД создаётся на лету на вашей машине (LocalDB). В репозиторий коммитится только код.
- "Не создаётся БД / нет LocalDB" — установите SQL Server Express/Developer с компонентом LocalDB или измените строку подключения на ваш сервер SQL.
- "В отчётах нужна альбомная ориентация" — уже реализовано: PDF через `A4.Rotate()`, DOCX — через `SectionProperties + PageSize(Landscape)`.


# WinFormsApp2
