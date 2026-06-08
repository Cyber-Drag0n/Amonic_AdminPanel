# AMONIC Airlines Automation System

WPF-приложение для авиакомпании AMONIC. Курсовая работа DigitalSkills 2017 (Сессия 5).

## Стек

- **.NET Framework 4.8**, WPF
- **Entity Framework 6.5.2** (Database First, EDMX)
- **MS SQL Server**
- Visual Studio 2019/2022

## Структура проекта

```
AmonicAirlines/
├── AmonicAirlines.sln
└── AmonicAirlines/
    ├── AmonicAirlines.csproj      ← старый формат csproj (ToolsVersion=15.0)
    ├── packages.config            ← EntityFramework 6.5.2
    ├── App.config                 ← строка подключения
    ├── App.xaml / App.xaml.cs
    ├── Properties/AssemblyInfo.cs
    ├── Helpers/SessionManager.cs  ← данные текущего пользователя
    │
    ├── Model1.edmx                ← модель EF
    ├── Model1.edmx.diagram        ← раскладка диаграммы
    ├── Model1.Designer.cs         ← стандартный заглушечный файл
    ├── Model1.tt + Model1.cs                  ← T4 шаблон сущностей
    ├── Model1.Context.tt + Model1.Context.cs  ← T4 шаблон DbContext
    │
    ├── Aircraft.cs, Airport.cs, Amenity.cs, AmenitiesTicket.cs,
    ├── CabinType.cs, Country.cs, Office.cs, Role.cs, Route.cs,
    ├── Schedule.cs, SurveyResponse.cs, Ticket.cs, User.cs, UserSession.cs
    │   ← классы сущностей, генерируются Model1.tt из Model1.edmx
    │
    └── 9 окон (XAML + code-behind):
        ├── LoginWindow            ← окно авторизации
        ├── AdminMainWindow        ← главное окно администратора
        ├── AddUserWindow          ← добавление пользователя
        ├── ChangeRoleWindow       ← изменение роли
        ├── SchedulesManagement    ← управление рейсами
        ├── EditScheduleWindow     ← редактирование рейса
        ├── BookingSearch          ← поиск рейсов
        ├── BookingConfirmation    ← подтверждение бронирования
        └── PaymentWindow          ← подтверждение оплаты
```

## Установка и запуск

### 1. База данных

1. Открыть SQL Server Management Studio.
2. Запустить скрипт `scriptDB.txt` (приложен отдельно) — он создаст БД `Session5_35` со всеми таблицами и seed-данными.

### 2. Строка подключения

В файле `App.config` поправить `data source` под свой SQL Server:

```xml
<add name="AmonicEntities"
     connectionString="metadata=res://*/Model1.csdl|res://*/Model1.ssdl|res://*/Model1.msl;
                       provider=System.Data.SqlClient;
                       provider connection string=&quot;
                         data source=DESKTOP-1N0MAKI;   ← заменить на имя своего сервера
                         initial catalog=Session5_35;
                         integrated security=True;
                         trustservercertificate=True;
                         MultipleActiveResultSets=True;
                         App=EntityFramework&quot;"
     providerName="System.Data.EntityClient" />
```

### 3. Открытие в Visual Studio

1. Открыть `AmonicAirlines.sln`.
2. **Build → Build Solution** (`Ctrl+Shift+B`).
3. **F5** — запуск.

Папка `packages/` с NuGet-пакетами (EntityFramework 6.5.2 + эталонные сборки .NET 4.8) уже включена в архив, поэтому:
- **Restore NuGet Packages делать не нужно.**
- **.NET Framework 4.8 Developer Pack ставить не нужно.**
- Нужна только Visual Studio 2019/2022 с workload «.NET desktop development».

> Если случайно удалите папку `packages/` — восстановите её через **Solution → Restore NuGet Packages** (это скачает их заново из nuget.org).

### 4. Тестовые учётные записи

Из seed-данных скрипта:

| Email | Пароль | Роль |
|---|---|---|
| `j.doe@amonic.com` | `123` | Administrator |
| `k.omar@amonic.com` | `4258` | User |

Главное окно администратора открывается только для пользователей с `RoleID = 1` (Administrator).

## Если что-то не собирается

**Ошибка "EntityFramework не найден":** меню **Tools → NuGet Package Manager → Manage NuGet Packages for Solution** → вкладка **Installed** → проверить, что `EntityFramework 6.5.2` установлен. Если нет — установить с вкладки **Browse**.

**Ошибка "Cannot find Model1.Designer.cs":** правый клик на `Model1.edmx` в Solution Explorer → **Run Custom Tool**. Затем повторно для `Model1.tt` и `Model1.Context.tt`. Это перегенерирует `.cs`-файлы из шаблонов T4.

**Ошибка SQL "Cannot open database":** проверить, что выполнен скрипт `scriptDB.txt` и имя сервера в `App.config` совпадает с реальным (можно посмотреть в SSMS: правый клик на сервере → Properties).

## Функционал по окнам

**LoginWindow** — авторизация по email + пароль. После 3 неверных попыток — блокировка ввода на 10 секунд (DispatcherTimer). При успехе создаётся запись в `UserSessions` (логируется `LoginTime`).

**AdminMainWindow** — таблица пользователей. Заблокированные (`Active = false`) подсвечиваются красным, администраторы (`RoleID = 1`) — зелёным. Фильтр по офису сверху. Кнопки внизу: смена роли, блокировка/разблокировка, переход к управлению рейсами и к поиску. При закрытии окна — запись в `UserSession.LogoutTime`.

**AddUserWindow** — форма добавления пользователя. Проверка уникальности email. Роль по умолчанию `User` (RoleID = 2).

**ChangeRoleWindow** — переключение между ролями User / Administrator. Также можно сменить офис.

**SchedulesManagement** — расписание рейсов. Фильтр From / To / Date / FlightNumber, сортировка по дате или цене. Цены Business = Economy × 1.35, First = Business × 1.30 (округление вниз). Кнопка **Cancel flight** инвертирует `Confirmed` (красная подсветка отменённых). **Import changes** — импорт изменений из CSV, формат строки:

```
ACTION,DATE,TIME,FLIGHT_NUMBER,FROM_IATA,TO_IATA,AIRCRAFT_ID,PRICE,STATUS
ADD,2017-12-04,17:00,49,AUH,BAH,2,620,OK
EDIT,2017-12-05,17:30,49,AUH,BAH,2,650,OK
```

**EditScheduleWindow** — редактирование даты, времени и цены конкретного рейса.

**BookingSearch** — поиск рейсов между двумя аэропортами в выбранном классе. Чекбокс «Display three days before and after» расширяет окно поиска на ±3 дня. Ищет прямые рейсы и пересадки через 1 хаб (минимум 1 час пересадки).

**BookingConfirmation** — список пассажиров (firstname / lastname / birthdate / passport / country / phone). Количество строго равно числу пассажиров, указанному на предыдущем шаге.

**PaymentWindow** — финальное окно с суммой и выбором способа оплаты. При подтверждении создаётся уникальный `BookingReference` (6 символов из набора `ABCDEFGHJKLMNPQRSTUVWXYZ23456789`) и записи в `Tickets` (один билет на каждую пару пассажир × рейс).

## Замечания

- Пароли хранятся **в открытом виде** (соответствует seed-данным `scriptDB.txt`).
- Все запросы к связям `Users ↔ Roles`, `Users ↔ Offices`, `Routes ↔ Airports` выполнены через явный `JOIN` по FK-колонкам, потому что EF при импорте сгенерировал эти связи как many-to-many (это особенность мастера, неважно для работы программы).
- Намеренно нет XML-документации и поясняющих комментариев в коде.
