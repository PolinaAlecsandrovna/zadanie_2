# ProdLog Minimal

Минимальная версия задания для **Visual Studio + WPF + PostgreSQL**.
Одно окно с бизнес-вкладками, модели отдельно от данных, автоматическая загрузка контекста через EF Core.

![Окно приложения](screenshot.jpg)

## Запуск

1. Запустить PostgreSQL (порт `5432`, пользователь `postgres`, пароль `Password`).
2. Открыть `ProdLogMinimal.sln` в Visual Studio.
3. Нажать **F5**.

При первом запуске приложение создаст базу `prodlog_minimal`, таблицы и демонстрационные данные.
Строка подключения находится в `AppDbContext.ConnectionString`:

```csharp
Host=localhost;Port=5432;Database=prodlog_minimal;Username=postgres;Password=Password
```

Готовая схема базы: `db/schema.sql` (42 таблицы).

## Вход

| Логин | Пароль | Роль |
|---|---|---|
| `admin` | `Admin123` | Администратор |
| `planner`, `supply`, `master`, `otk`, `store`, `viewer` | `User123` | Остальные роли |

Пароли хранятся как PBKDF2-хэш с солью, а не в открытом виде.

## Нормализация

База приведена к 3НФ: повторяющиеся значения вынесены в справочники, основные таблицы хранят только внешние ключи.

- **ФИО** сотрудника разбито на `LastName`, `FirstName`, `MiddleName` — поля `FullName` нет.
- **Статусы** — таблица `Statuses`; продукция, заказы, этапы, дефекты, сотрудники и оборудование ссылаются на `StatusId`.
- **Типы** — `MaterialTypes`, `WarehouseTypes`, `RateTypes`, `EquipmentTypes`, `OperationStages`.
- **Повторяющиеся названия** — `ProductCategories`, `Units`, `Positions`, `Departments`, `Priorities`, `PaymentTerms`, `DefectTypes`, `Qualifications`, `Operations`.
- **Адреса** — `Cities` → `Streets` → `Addresses`; поставщики, склады, сотрудники и клиенты ссылаются на `AddressId`.
- **Состав и маршруты** — `BillOfMaterials`, `TechRoutes`, `TechOperations`.
- **Связи многие-ко-многим** — `EmployeeQualifications`, `UserRoles` с составным ключом.

Всего 42 таблицы.

## Данные

`SeedData.cs` заполняет каждую таблицу минимум 7 записями (в `Statuses` — 27 статусов).
Проверка после запуска:

```sql
SELECT relname, n_live_tup
FROM pg_stat_user_tables
WHERE schemaname = 'public'
ORDER BY relname;
```

## Как устроено

- `Models/Models.cs` — сущности и справочники; слой модели не смешан с доступом к данным.
- `Data/AppDbContext.cs` — подключение к PostgreSQL, `DbSet`, связи, уникальные индексы.
- `Data/SeedData.cs` — демонстрационные данные.
- `Security/PasswordHasher.cs` — PBKDF2-хэширование паролей.
- `Views/LoginWindow.xaml` — вход в приложение.
- `Views/MainWindow.xaml` — вкладки «Справочники», «Закупки», «Производство», «Качество», «Пользователи».
- `Views/ReceiptWindow.xaml` — частичная приёмка материалов с фиксацией брака.
- `App.xaml.cs` — запуск через окно входа.

Контекст загружается автоматически (`DbSet.Load()` + `Local.ToObservableCollection()`), ручных SQL-запросов в коде нет.

## Что можно делать

- вести справочники продукции, материалов, поставщиков, сотрудников, оборудования, складов и клиентов;
- создавать заказы поставщикам, отправлять их и принимать материалы частично;
- создавать производственные заказы по технологическому маршруту и запускать их со списанием материалов по BOM;
- вести этапы производства, фиксировать брак и переводить заказы по статусам;
- управлять пользователями и ролями;
- сохранять изменения и перезагружать контекст без перезапуска приложения.
