using WizardWandsView;

using var db = new WizardContext();

if (!db.Wizards.Any())
{
    var harry = new Wizard { Name = "Harry", House = "Gryffindor" };
    var hermione = new Wizard { Name = "Hermione", House = "Gryffindor" };
    var draco = new Wizard { Name = "Draco", House = "Slytherin" };
    db.Wizards.AddRange(harry, hermione, draco);
    db.SaveChanges();

    db.Wands.AddRange(
        new Wand { Material = "Holly", Core = "Phoenix feather", WizardId = harry.Id },
        new Wand { Material = "Vine", Core = "Dragon heartstring", WizardId = hermione.Id },
        new Wand { Material = "Hawthorn", Core = "Unicorn hair", WizardId = draco.Id }
    );
    db.SaveChanges();
    Console.WriteLine("Додано початкові дані.");
}

Console.WriteLine("Подання vw_WizardWands:");
foreach (var row in db.WizardWands)
    Console.WriteLine($"  {row.WizardName} ({row.House}) — паличка з матеріалу {row.WandMaterial}");
