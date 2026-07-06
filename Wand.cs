namespace WizardWandsView;

public class Wand
{
    public int Id { get; set; }
    public string Material { get; set; } = "";
    public string Core { get; set; } = "";
    public int WizardId { get; set; }
    public Wizard? Wizard { get; set; }
}
