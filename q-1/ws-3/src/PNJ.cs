
public class PNJ : Créature
{
    public string Faction { get; set; }

    public PNJ(string nom, int pv, int pvMax, string faction)
        : base(nom, pv, pvMax)
    {
        Faction = faction;
    }

    public PNJ(string nom, int pvMax, string faction)
        : base(nom, pvMax)
    {
        Faction = faction;
    }
}
