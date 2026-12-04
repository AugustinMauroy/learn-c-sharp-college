
public class Mercenaire : PNJ, ICompagnon
{
    public int PrixAchat
    {
        get
        {
            return PvMax * 7;
        }
    }

    public int CoûtQuotidien
    {
        get
        {
            if (PvMax <= 5)
                return 25;

            if (PvMax <= 15)
                return 35;

            return 35 + (PvMax - 15) * 2;
        }
    }

    public Mercenaire(string nom, int pvMax)
        : base(nom, pvMax, "alliés")
    {
    }
}
