using Microsoft.EntityFrameworkCore;

namespace WizardWandsView;

[Keyless]
public class WizardWand
{
    public string WizardName { get; set; } = "";
    public string House { get; set; } = "";
    public string WandMaterial { get; set; } = "";
}
