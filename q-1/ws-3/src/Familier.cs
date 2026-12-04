
public class Familier : PNJ, ICompagnon
{
    public string Description { get; set; }

    private int prix;

    public int Prix
    {
        get
        {
            return prix;
        }
        set
        {
            if (value >= 0)
                prix = value;
        }
    }

    public override int Pv
    {
        get
        {
            return 1;
        }
        set
        {
        }
    }

    public override double PourcentsPV
    {
        get
        {
            return 100;
        }
    }

    public int PrixAchat
    {
        get
        {
            return Prix;
        }
    }

    public int CoûtQuotidien
    {
        get
        {
            return 0;
        }
    }

    public Familier(string nom, string description, int prix)
        : base(nom, 1, "alliés")
    {
        Description = description;
        Prix = prix;
    }
}
