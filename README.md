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