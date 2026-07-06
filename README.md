# WizardWandsView — подання (VIEW) з JOIN у EF Core

Проєкт демонструє створення SQL-подання `vw_WizardWands`, яке обʼєднує
таблиці `Wizards` і `Wands` та повертає імʼя чарівника, факультет і
матеріал його палички.

## Структура
- `Wizard.cs` — таблиця `Wizards` (Id, Name, House)
- `Wand.cs` — таблиця `Wands` (Id, Material, Core, WizardId → Wizards.Id)
- `WizardWand.cs` — **keyless** клас, змапований на подання `vw_WizardWands`
- `WizardContext.cs` — DbContext, `ToView("vw_WizardWands")`
- `Migrations/…AddWizardWandsView.cs` — `CREATE VIEW` через `migrationBuilder.Sql(...)`

## Саме подання
```sql
CREATE VIEW vw_WizardWands AS
SELECT w.Name AS WizardName,
       w.House AS House,
       d.Material AS WandMaterial
FROM Wizards w
JOIN Wands d ON d.WizardId = w.Id;
```

## Запуск
```bash
dotnet ef database update      # створює таблиці + подання
dotnet run                     # засіває дані та читає з подання
```

Результат:
```
Harry (Gryffindor) — паличка з матеріалу Holly
Hermione (Gryffindor) — паличка з матеріалу Vine
Draco (Slytherin) — паличка з матеріалу Hawthorn
```

---

## Відповіді на питання завдання

### Яку сутність-клас потрібно написати?
Окремий клас під результат подання — `WizardWand` з властивостями, що
точно відповідають колонкам подання: `WizardName`, `House`, `WandMaterial`.
Це НЕ таблиця, а проєкція JOIN-а. У DbContext він реєструється як
`DbSet<WizardWand>` і привʼязується до подання через `ToView("vw_WizardWands")`.

### Чи потрібен [Keyless]? Чому?
**Так, потрібен.** Причини:

1. **У подання немає первинного ключа.** Результат JOIN — це набір рядків
   без унікального PK. За замовчуванням EF Core вимагає ключ для кожної
   сутності; без нього модель просто не збудується.

2. **`[Keyless]` (або `.HasNoKey()`) переводить сутність у режим "тільки
   для читання".** EF не відстежує такі обʼєкти в change tracker і не
   намагається робити INSERT/UPDATE/DELETE — що логічно, бо у подання не
   пишуть напряму. Читати можна (`db.WizardWands`), змінювати — ні.

3. Без `[Keyless]` EF спробував би вважати одну з колонок ключем і
   керувати ідентичністю рядків — для проєкції з JOIN це неправильно
   (можливі дублікати, немає гарантії унікальності).

Коротко: **подання = keyless read-only сутність**. Атрибут `[Keyless]`
у класі еквівалентний виклику `modelBuilder.Entity<WizardWand>().HasNoKey()`
у `OnModelCreating`.
