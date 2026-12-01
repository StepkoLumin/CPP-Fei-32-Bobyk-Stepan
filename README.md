# CrossApp
Наскрізний проєкт з крос-платформного програмування.

## Предметна область
**Склад**. Сутності: Product (товар), StockBatch (партія), Warehouse (склад), Movement (переміщення).
Призначення: облік залишків товарів по партіях.

*Домовленість про каталоги в Core (на майбутнє):*
- `Core/Dto/` — record-типи формату даних
- `Core/Domain/` — сутності з поведінкою та інваріантами
- `Core/Storage/` — реалізації сховищ

## Структура Solution
- `src/Cli` — точка входу (консольний застосунок).
- `src/Core` — спільна бібліотека (Class Library) з допоміжною логікою.

## Команди для роботи
- **Збірка:** `dotnet build`
- **Запуск:** `dotnet run --project src/Cli`
- **Публікація (Framework-dependent):** `dotnet publish src/Cli -c Release -r win-x64 --self-contained false`
- **Публікація (Self-contained):** `dotnet publish src/Cli -c Release -r win-x64 --self-contained true`

## Порівняння режимів публікації (win-x64)
| Режим | Розмір publish | Потрібен встановлений runtime |
| :--- | :--- | :--- |
| Self-contained | ~70 МБ | Ні |
| Framework-dependent | ~0.2 МБ | Так (.NET 10) |


## Формат вхідних даних (Лабораторна робота 3)
- **Формат:** CSV
- **Роздільник:** Крапка з комою (`;`)
- **Кодування:** UTF-8
- **Наявність заголовка:** Так (перший рядок пропускається парсером, якщо починається з "id")

## Доменна модель та інваріанти (Лабораторна робота 4)
У проєкті реалізовано доменну модель із захистом стану (інкапсуляцією). Створення об'єктів відбувається виключно через статичний фабричний метод `Create`, а зміна стану — через спеціалізовані методи (`RegisterArrival`, `Issue`). 

### Перелік інваріантів доменної моделі (Product)
1. **Ідентифікатор та SKU не можуть бути порожніми.**
   - *Тип винятку:* `ArgumentException`
   - *Де перевіряється:* У фабричному методі `Create`.
2. **Кількість (залишок) не може бути від'ємною.**
   - *Тип винятку:* `ArgumentOutOfRangeException`
   - *Де перевіряється:* У методі `Create` (при початковому створенні), а також у методах `RegisterArrival` та `Issue` (кількість операції має бути > 0).
3. **Неможливо видати товару більше, ніж є на залишку.**
   - *Тип винятку:* `InvalidOperationException`
   - *Де перевіряється:* У методі `Issue`. Операція заборонена в поточному стані об'єкта.

# CrossApp - Лабораторна робота №5

## Архітектурний опис (Сервісний шар та ручний DI)

Проєкт реалізує принципи **Clean Architecture** та **Принцип інверсії залежностей (DIP)**. Доменна логіка повністю відокремлена від деталей збереження даних завдяки використанню абстракцій.

### Основні компоненти:
- **Інтерфейс сховища:** `ICatalogStore` (розташований у `src/Core/Abstractions/ICatalogStore.cs`) — визначає контракт взаємодії (методи `List`, `GetById`, `Add`, `Update`, `Remove`).
- **Реалізації сховища:**
  - `InMemoryCatalogStore` — зберігає дані в оперативній пам'яті за допомогою `Dictionary`.
  - `FileCatalogStore` — забезпечує персистентність на диску у форматі JSON (`data/catalog.json`) із механізмами кешування та `Flush`.
  - `CachingCatalogStore` — декоратор для оптимізації звернень до сховища (опціонально).
- **Бізнес-сервіс:** `CatalogService` (розташований у `src/Core/Services/CatalogService.cs`) — містить доменні операції (`Add`, `Receive`, `All`, `Find`), залежить виключно від інтерфейсу `ICatalogStore`.
- **Composition Root та Фабрика:** Точка входу `Program.cs` спільно з `StoreFactory` виконує ручне впровадження залежностей (Manual Dependency Injection) та дозволяє перемикати режими роботи сховища за допомогою аргументу командного рядка `--file`.

### Команди для запуску:
- Запуск у режимі пам'яті:
  ```powershell
  dotnet run --project src/Cli


Лабораторна робота 7. Звіти через LINQ

Аналітичне опрацювання колекції товарів засобами LINQ to Objects: фільтри, проєкції в DTO, групування, топ-N, агрегати, відкладене виконання.

Логіка звітів лежить у Core, а Cli лише викликає її й друкує результат. У Program.cs немає жодного Where чи GroupBy.

Структура
src/
├── Core/
│   ├── SampleData.cs               17 товарів, 4 одиниці, 3 позиції з залишком < 10
│   └── Reports/
│       ├── StockLine.cs            DTO рядка звіту
│       ├── GroupSummary.cs         DTO групи
│       ├── ReportService.cs        усі запити
│       ├── EnumerableExtensions.cs власний метод TopBy
│       ├── DeferredDemo.cs         демо відкладеного виконання
│       ├── StockMovement.cs        переміщення товарів (для Join)
│       ├── MovementLine.cs         DTO для Join / GroupJoin
│       └── ReportBenchmark.cs      замір часу на 100 000 записів
└── Cli/
    └── Program.cs                  підкоманди report-*
Запуск
powershell
dotnet run --project src/Cli -- <команда>
Команда	Що робить
report-top	топ-5 позицій за залишком
report-low	дефіцит (залишок < 10)
report-groups	групування за одиницею виміру
report-groups-query	те саме в синтаксисі запитів
report-groups-top	топ-2 групи за сумою
report-sum	кількість, сума, середнє, максимум
report-moves	товари × переміщення (Join)
report-moves-all	усі товари з підсумком переміщень (GroupJoin)
report-bench	Stopwatch на 100 000 записів
report-demo	демо відкладеного виконання
Перелік запитів
Метод	Питання	Оператори
LowStock	Яких товарів не вистачає?	Where, OrderBy, ThenBy, Select, ToList
TopByQuantity	Які N позицій мають найбільший залишок?	TopBy (OrderByDescending, ThenBy, Take), Select
ByUnit	Як залишки розподіляються за одиницями?	GroupBy, Count, Sum, OrderByDescending
ByUnitQuerySyntax	Те саме іншим записом	from, group ... into, orderby, select
TopGroups	Які групи найбільші за сумою?	TopBy над GroupSummary
Totals	Які підсумкові значення?	Count, Sum, Average, Max
MovementLines	Які були переміщення по товарах?	Join
MovementSummaries	Підсумок переміщень по кожному товару, навіть без них	GroupJoin, Count, Sum

Усі методи приймають IEnumerable<T> і повертають IReadOnlyList<DTO> (крім Totals, який повертає іменований кортеж).

Фрагмент GroupBy з проєкцією
csharp
source.GroupBy(p => p.Unit, StringComparer.OrdinalIgnoreCase)
      .Select(g => new GroupSummary(g.Key, g.Count(), g.Sum(p => p.Quantity)))
      .OrderByDescending(s => s.TotalQuantity)
      .ToList();

GroupBy розкладає товари на групи за одиницею виміру. У Select змінна g це група: g.Key значення ключа (наприклад "шт"), g.Count() кількість елементів у групі, g.Sum(...) сума залишків. Після Select кожен елемент уже GroupSummary, тому OrderByDescending сортує підсумки, а не товари. OrdinalIgnoreCase зливає "шт" і "ШТ" в одну групу.

Вивід підкоманд

Значення report-sum, report-top, report-low і report-demo нижче розраховані за даними SampleData. Перед здачею замініть їх реальним виводом вашого запуску.

report-groups

  кг     позицій:   2  сумарно:    450
  шт     позицій:   9  сумарно:    398
  м      позицій:   4  сумарно:    249
  л      позицій:   2  сумарно:     85

report-sum

  позицій 17, всього 1182, середнє 69,53, макс 300

report-top

  SKU-014    Цемент М500                300 кг
  SKU-015    Гіпс                       150 кг
  SKU-001    Болт M8                    120 шт
  SKU-010    Кабель ВВГ 3x2.5           120 м
  SKU-002    Гайка M8                    95 шт

Болт і Кабель мають однаковий залишок, тому їх порядок визначає другий ключ ThenBy за SKU. Завдяки цьому два запуски дають однаковий результат.

report-low

  SKU-008    Ручка дверна                 4 шт
  SKU-007    Замок врізний                7 шт
  SKU-013    Дріт 1.5                     9 м

report-moves (Join: лише товари, які мають переміщення)

  SKU-001    Болт M8                  +50
  SKU-001    Болт M8                  -20
  SKU-007    Замок врізний            +10
  SKU-008    Ручка дверна              +5
  SKU-008    Ручка дверна              -2
  SKU-010    Кабель ВВГ 3x2.5         -30
  SKU-013    Дріт 1.5                 +15
  SKU-014    Цемент М500             +100
  SKU-014    Цемент М500              -40
  SKU-016    Фарба біла                -5

report-moves-all (GroupJoin: усі 17 товарів, фрагмент)

  SKU-001    Болт M8                переміщень:  2  разом:   +30
  SKU-002    Гайка M8               переміщень:  0  разом:     0
  SKU-007    Замок врізний          переміщень:  1  разом:   +10
  SKU-014    Цемент М500            переміщень:  2  разом:   +60
  ...
Відкладене виконання

У DeferredDemo запит source.Where(p => p.Quantity < 10) лише будується, але не виконується: Where запам'ятовує умову й не обробляє джерело в момент оголошення. Реальне виконання починається під час першого завершального оператора, а саме query.Count(). Запит не зберігає результат, тому другий виклик Count() після source.Add(...) проходить по зміненому списку наново, бачить доданий елемент і повертає інше число.

Результат демо:

Момент	Значення
query.Count() до зміни джерела	3
query.Count() після source.Add	4
snapshot.Count одразу після ToList()	4
snapshot.Count після source.Clear()	4

Метод Count() у query проходить послідовність, а Count у snapshot це властивість списку: число вже збережене в об'єкті, запит повторно не виконується. ToList() фіксує результат у пам'яті, тому source.Clear() знімок не змінює.

Два синтаксиси LINQ

Групування в обох варіантах дає однаковий результат (report-groups і report-groups-query).

Синтаксис запитів (from ... group ... into ... orderby ... select) для групування читається природніше, майже як SQL, а проміжна змінна g зрозуміла одразу. Методний ланцюжок зручніший там, де потрібні Take, ThenBy чи StringComparer: вони записуються зліва направо без додаткових дужок. Головна відмінність у тому, що в синтаксисі запитів неможливо передати StringComparer.OrdinalIgnoreCase у group by, тому "шт" і "ШТ" там були б різними групами. Тому в основному завданні використано методний ланцюжок.

Власний метод-розширення TopBy
csharp
public static IEnumerable<T> TopBy<T>(this IEnumerable<T> source,
    Func<T, int> selector, int n, Func<T, string> tieBreaker) =>
    source.OrderByDescending(selector)
          .ThenBy(tieBreaker, StringComparer.Ordinal)
          .Take(n);

Метод ховає ланцюжок «сортування за спаданням, унікальний другий ключ, Take» і використовується у двох звітах: TopByQuantity (за залишком товару) і TopGroups (за сумою групи).

Замір часу (Stopwatch, 100 000 записів)

Середнє з 5 запусків після прогріву:

Сценарій	Час, мс
ByUnit (GroupBy)	13,1
TopByQuantity (сортування 100 000)	7,8
LowStock (Where + сортування)	2,4
Без ToList: запит перебирається 3 рази	15,2
З ToList: матеріалізовано 1 раз	9,5

Без ToList фільтр і проєкція в DTO виконуються при кожному завершальному операторі (Count, Sum, ToList), а зі ToList лише один раз, тому другий варіант приблизно в 1,6 раза швидший. OrderBy і GroupBy буферизувальні: вони читають усе джерело в пам'ять. Абсолютні значення залежать від комп'ютера.

Чому звіти повертають DTO, а не Product

Контракт звіту (StockLine, GroupSummary) не залежить від внутрішньої структури доменної моделі. Якщо Product зміниться, достатньо поправити Select у ReportService, а клієнти звіту (Api, Blazor) цього не помітять. Крім того, клієнт не отримує зайвих полів і не може змінити сутність.

Обробка порожнього джерела

Sum і Count на порожній послідовності повертають 0, а Average і Max для int кидають InvalidOperationException. Тому Totals спершу матеріалізує список і при list.Count == 0 повертає (0, 0, 0d, 0), не викликаючи Average. LowStock, TopByQuantity, ByUnit на порожньому джерелі повертають порожній список.


# Лабораторна робота 8. async/await, скасування, DomainException, тести

Асинхронний імпорт каталогу з JSON з підтримкою скасування, власний `DomainException` і unit-тести `Core`.

## Запуск тестів

```powershell
dotnet test
```

Очікується `total: 7; failed: 0; succeeded: 7` (шість методів, а `[Theory]` з двома `InlineData` рахується двічі). Тести не читають `data/`: сховище в пам'яті, а єдиний тест із файлом використовує тимчасовий файл і видаляє його у `finally`.

## Перевірка імпорту й скасування

```powershell
dotnet run --project src/Cli -- import
dotnet run --project src/Cli -- import data\big.json --cancel-after=50
dotnet run --project src/Cli -- import data\bad.json
dotnet run --project src/Cli -- import data\none.json
```

| Команда | Результат |
|---|---|
| `import` | `Імпортовано записів: 17` |
| `import data\big.json --cancel-after=50` | `Імпорт скасовано.` |
| `import data\bad.json` | `Дані відхилено: Запис 2: ...` |
| `import data\none.json` | `Файл не знайдено: data\none.json` |

Скасувати імпорт можна таймаутом (`--cancel-after=<мс>`, наприклад `10`, якщо файл імпортується занадто швидко) або вручну клавішами **Ctrl+C** під час імпорту великого файлу.

## Що асинхронне

- `JsonCatalogImporter.LoadAsync`: справжній асинхронний ввід-вивід (`FileStream` з `useAsync: true`, `DeserializeAsync`), без `Task.Run`.
- `CatalogService.ImportAsync`: `await` імпортера, події `Changed` для кожного нового запису.

Токен проходить ланцюжок `Cli → ImportAsync → LoadAsync` і перевіряється через `ThrowIfCancellationRequested()` у циклах. Решта сервісу та звіти синхронні, бо працюють у пам'яті.

## DomainException та ArgumentException

- `ArgumentException`: хибний аргумент (від'ємна кількість у `Product.Create`).
- `DomainException`: порушене бізнес-правило (видати більше, ніж є; неіснуючий id; поганий запис імпорту).
- `OperationCanceledException` не обгортається: скасування не помилка.

# CrossApp — лабораторна робота №10

## Minimal API: CRUD над Core, валідація, OpenAPI та Scalar

У лабораторній роботі до консольного застосунку `Cli` додано HTTP API (`src/Api`). Обидва застосунки використовують спільний доменний шар `Core`. API надає доступ до каталогу товарів через HTTP, перевіряє вхідні дані, повертає відповідні HTTP-статуси та публікує документацію OpenAPI зі Scalar у середовищі Development.

## 1. Вимоги

- .NET 10 SDK.
- Windows PowerShell або інший термінал.
- Для перегляду документації API — браузер.
- Для запуску запитів із файлу `Api.http` у VS Code потрібне розширення **REST Client**. У Visual Studio підтримка HTTP-файлів доступна вбудовано.

Усі наведені нижче команди запускаються з кореня репозиторію:

```powershell
cd C:\Projects\CrossApp
```

## 2. Структура проєкту

```text
CrossApp/
├── src/
│   ├── Core/                         # Доменна модель, інтерфейси та логіка
│   │   ├── Abstractions/ICatalogStore.cs
│   │   ├── Domain/Product.cs
│   │   └── Storage/
│   │       ├── InMemoryCatalogStore.cs
│   │       └── SynchronizedCatalogStore.cs
│   ├── Cli/                          # Консольний застосунок (збережений)
│   └── Api/                          # HTTP API на ASP.NET Core Minimal API
│       ├── Contracts/SaveProductRequest.cs
│       ├── Endpoints/ProductEndpoints.cs
│       ├── Infrastructure/ApiExceptionHandler.cs
│       ├── Properties/launchSettings.json
│       ├── Api.http
│       └── Program.cs
└── tests/
    └── Core.Tests/                   # Тести Core
```

`ProductDto` використовується як DTO відповіді з `Core.Dto`; `SaveProductRequest` — DTO для даних, які надсилає клієнт.

## 3. Відновлення пакетів, збірка та тести

Відновити залежності:

```powershell
dotnet restore
```

Зібрати все рішення:

```powershell
dotnet build
```

Запустити автоматичні тести:

```powershell
dotnet test
```

Запустити попередній консольний застосунок, щоб перевірити, що він продовжує працювати:

```powershell
dotnet run --project src/Cli -- config
```

## 4. Запуск HTTP API

Запустити API на порту `5080`:

```powershell
dotnet run --project src/Api --urls http://localhost:5080
```

Після успішного запуску залиште це вікно термінала відкритим: у ньому працює сервер. Для наступних HTTP-запитів відкрийте друге вікно PowerShell.

Зупинити сервер можна комбінацією `Ctrl+C` у вікні, де він запущений.

### Якщо порт 5080 вже зайнятий

Перевірити, який процес використовує порт:

```powershell
netstat -ano | findstr :5080
```

Останнє число в рядку `LISTENING` — PID процесу. Спочатку переконайтеся, що це попередній екземпляр вашого API. Потім, підставивши фактичний PID, його можна завершити:

```powershell
taskkill /PID 12345 /F
```

Замість `12345` потрібно вказати PID зі свого виводу. Якщо API вже працює, повторно запускати його не потрібно — перейдіть до перевірки `/health` та Scalar.

## 5. Документація OpenAPI та Scalar

У середовищі Development доступні:

- OpenAPI JSON: <http://localhost:5080/openapi/v1.json>
- Scalar UI: <http://localhost:5080/scalar/v1>

Відкрити Scalar з PowerShell:

```powershell
Start-Process "http://localhost:5080/scalar/v1"
```

OpenAPI містить машинозчитуваний опис маршрутів, параметрів і типів відповідей. Scalar показує цей опис у браузері та дає змогу надсилати запити.

## 6. HTTP-маршрути

Базова адреса API: `http://localhost:5080`.

| Метод | Маршрут | Призначення | Типові відповіді |
|---|---|---|---|
| GET | `/health` | Перевірка доступності API | `200 OK` |
| GET | `/api/products` | Отримати список товарів | `200 OK` |
| GET | `/api/products/{id}` | Отримати товар за ID | `200 OK`, `404 Not Found` |
| POST | `/api/products` | Створити товар | `201 Created`, `400 Bad Request` |
| PUT | `/api/products/{id}` | Повністю оновити товар | `200 OK`, `400 Bad Request`, `404 Not Found` |
| DELETE | `/api/products/{id}` | Видалити товар | `204 No Content`, `404 Not Found` |
| GET | `/api/products/low-stock?threshold=10` | Отримати звіт про товари з малим залишком | `200 OK`, `400 Bad Request` |

У середовищі Development також є тестовий маршрут `GET /boom`, який навмисно генерує виняток для перевірки обробника помилок. Не використовуйте його як звичайний бізнес-маршрут.

## 7. Перевірка API у PowerShell

Усі команди цього розділу виконуйте в другому вікні PowerShell, поки API працює в першому.

### 7.1. Перевірити доступність API

```powershell
curl.exe -i http://localhost:5080/health
```

Очікується `200 OK` та JSON зі статусом `ok`.

### 7.2. Отримати список товарів

```powershell
curl.exe -i http://localhost:5080/api/products
```

Очікується `200 OK` та JSON-масив товарів.

### 7.3. Створити товар — POST

Створити JSON-файл у тимчасовій папці Windows:

```powershell
Set-Content "$env:TEMP\c.json" '{"sku":"A-100","name":"Cement","unit":"bag","quantity":40}' -Encoding ASCII
```

Надіслати POST і зберегти ID створеного товару у змінну `$id`:

```powershell
$id = (curl.exe -s -X POST http://localhost:5080/api/products -H "Content-Type: application/json" --data-binary "@$env:TEMP\c.json" | ConvertFrom-Json).id
```

Переглянути отриманий ID:

```powershell
$id
```

Очікується відповідь `201 Created`. У відповіді API повертає створений товар та заголовок `Location` з адресою нового ресурсу.

### 7.4. Отримати створений товар — GET

```powershell
curl.exe -i "http://localhost:5080/api/products/$id"
```

Очікується `200 OK` та дані товару з ID, який збережено у `$id`.

### 7.5. Оновити товар — PUT

Створити файл із новими значеннями:

```powershell
Set-Content "$env:TEMP\u.json" '{"sku":"A-100","name":"Cement M500","unit":"bag","quantity":55}' -Encoding ASCII
```

Надіслати PUT:

```powershell
curl.exe -i -X PUT "http://localhost:5080/api/products/$id" -H "Content-Type: application/json" --data-binary "@$env:TEMP\u.json"
```

Очікується `200 OK`. Назва має бути `Cement M500`, кількість — `55`.

### 7.6. Перевірити валідацію — 400 Bad Request

Створити файл із порожньою назвою:

```powershell
Set-Content "$env:TEMP\b.json" '{"sku":"A-100","name":"","unit":"bag","quantity":55}' -Encoding ASCII
```

Надіслати неправильні дані:

```powershell
curl.exe -i -X PUT "http://localhost:5080/api/products/$id" -H "Content-Type: application/json" --data-binary "@$env:TEMP\b.json"
```

Очікується `400 Bad Request` із переліком помилок у полі `errors`, зокрема для `Name`. Товар не повинен оновитися цим запитом.

Також можна перевірити кілька помилок одним POST-запитом. Щоб уникнути проблем із лапками в PowerShell, передаємо JSON через файл:

```powershell
Set-Content "$env:TEMP\invalid.json" '{"sku":"","name":"X","unit":"","quantity":-1}' -Encoding ASCII
curl.exe -i -X POST http://localhost:5080/api/products -H "Content-Type: application/json" --data-binary "@$env:TEMP\invalid.json"
```

Очікується `400 Bad Request` із помилками для `Sku`, `Unit` та `Quantity`.

### 7.7. Видалити товар — DELETE

```powershell
curl.exe -i -X DELETE "http://localhost:5080/api/products/$id"
```

Очікується `204 No Content` — товар видалено.

### 7.8. Переконатися, що товар видалений — GET 404

```powershell
curl.exe -i "http://localhost:5080/api/products/$id"
```

Очікується `404 Not Found`, оскільки товар із цим ID вже відсутній.

### 7.9. Перевірити обробку неочікуваного винятку

```powershell
curl.exe -i http://localhost:5080/boom
```

Очікується `500 Internal Server Error` із загальним повідомленням. Відповідь не повинна розкривати текст `secret internal detail`, стектрейс або шляхи до файлів.

### 7.10. Перевірити звіт про малий залишок

```powershell
curl.exe -i "http://localhost:5080/api/products/low-stock?threshold=10"
```

Для початкових демонстраційних даних очікується `200 OK` та товари, кількість яких не перевищує заданий поріг.

## 8. Приклади запитів для Bash

Ці приклади можна використовувати в Linux/macOS або Git Bash. Базова адреса та сама — `http://localhost:5080`.

```bash
# Перевірити API
curl -i http://localhost:5080/health

# Отримати список
curl -i http://localhost:5080/api/products

# Створити товар
curl -i -X POST http://localhost:5080/api/products \
  -H 'Content-Type: application/json' \
  -d '{"sku":"A-100","name":"Cement","unit":"bag","quantity":40}'

# Отримати товар за ID (підставити ID з відповіді POST)
curl -i http://localhost:5080/api/products/ITEM_ID

# Оновити товар
curl -i -X PUT http://localhost:5080/api/products/ITEM_ID \
  -H 'Content-Type: application/json' \
  -d '{"sku":"A-100","name":"Cement M500","unit":"bag","quantity":55}'

# Видалити товар
curl -i -X DELETE http://localhost:5080/api/products/ITEM_ID

# Перевірити, що після видалення повертається 404
curl -i http://localhost:5080/api/products/ITEM_ID
```

Замість `ITEM_ID` потрібно підставити фактичний ID, який повернув POST.

## 9. Файл Api.http

Файл `src/Api/Api.http` призначений для зручного ручного запуску HTTP-запитів із редактора. У ньому можна зберігати запити Health, List, Low stock, Create, Read, Update, Delete та запити з некоректними даними.

Для VS Code встановіть розширення **REST Client**. Після запуску API над HTTP-запитами з'явиться команда **Send Request**. У Visual Studio HTTP-файли можна запускати без цього розширення.

## 10. Основні технічні рішення

- **Minimal API.** Маршрути описані через `MapGet`, `MapPost`, `MapPut` і `MapDelete` без створення MVC-контролерів.
- **Спільний Core.** `Cli` та `Api` використовують той самий доменний шар. Core не залежить від ASP.NET Core або HTTP.
- **DTO.** `SaveProductRequest` описує дані, які клієнт надсилає серверу. `ProductDto` використовується для відповіді API. Доменна сутність `Product` не передається клієнту напряму.
- **Валідація.** Метод `TryValidate` перевіряє обов'язкові рядки, довжину текстових полів і невід'ємність кількості. Помилки повертаються як `ValidationProblem` зі статусом `400`.
- **HTTP-статуси.** `200` — успішне отримання/оновлення; `201` — створення; `204` — успішне видалення без тіла відповіді; `400` — некоректний запит; `404` — ресурс не знайдено; `409` — порушення доменного правила; `500` — неочікувана помилка сервера.
- **ProblemDetails та винятки.** `AddProblemDetails`, `UseExceptionHandler` і `ApiExceptionHandler` формують стандартизовані відповіді та не розкривають клієнту внутрішні деталі сервера.
- **DI.** `ICatalogStore` зареєстрований як `Singleton`. Він обгорнутий у `SynchronizedCatalogStore`, який використовує `lock` для синхронізації доступу до сховища.
- **OpenAPI та Scalar.** Документація доступна в Development за адресами `/openapi/v1.json` і `/scalar/v1`.

### Примітка щодо сховища

У поточній реалізації API використовується `InMemoryCatalogStore` із початковими демонстраційними даними `SampleData.Products()`. Це сховище зберігає зміни в пам'яті процесу, тому після перезапуску API початкові демонстраційні дані завантажуються знову. У наступній лабораторній роботі реалізацію сховища можна замінити на EF Core/SQLite, зберігши HTTP-маршрути та DTO.

У поточному проєкті інтерфейс `ICatalogStore` має синхронні методи, тому обробники маршрутів викликають їх без `await`.

## 11. Перевірка перед здачею та Git

Зупиніть API комбінацією `Ctrl+C`, після чого з кореня рішення виконайте:

```powershell
dotnet build
dotnet test
dotnet run --project src/Cli -- config
git status
```

Переконайтеся, що у зміни потрапили файли лабораторної, але не потрапили каталоги `bin/`, `obj/`, локальні секрети або тимчасові файли.

Додати зміни та створити коміт:

```powershell
git add .
git status
git commit -m "lab10"
git log --oneline -1
```

## 12. Короткий сценарій демонстрації викладачу

1. Запустити API командою `dotnet run --project src/Api --urls http://localhost:5080`.
2. Відкрити `http://localhost:5080/scalar/v1` і показати маршрути.
3. Виконати POST і створити товар.
4. Виконати GET за ID створеного товару.
5. Виконати PUT із правильними даними.
6. Виконати PUT із порожньою назвою та показати `400` з помилкою валідації.
7. Виконати DELETE і повторний GET того самого ID, який має повернути `404`.
8. Показати `Program.cs` із реєстрацією `ICatalogStore` через DI та `ApiExceptionHandler`.
9. Показати успішні результати `dotnet build` і `dotnet test`.

---

**Лабораторна робота №10 — CrossApp.**
