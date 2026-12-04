
public class Créature
{
    private string nom;
    private int pv;
    private int pvMax;

    public string Nom
    {
        get
        {
            if (string.IsNullOrEmpty(nom))
                return "<aucun nom>";
            return nom;
        }
        set
        {
            nom = value;
        }
    }

    public virtual int Pv
    {
        get
        {
            return pv;
        }
        set
        {
            if (value < 0)
                pv = 0;
            else if (value > pvMax)
                pv = pvMax;
            else
                pv = value;
        }
    }

    public int PvMax
    {
        get { return pvMax; }
    }

    public virtual double PourcentsPV
    {
        get
        {
            return (double)Pv / PvMax * 100;
        }
    }

    public Créature(string nom, int pv, int pvMax)
    {
        this.pvMax = pvMax <= 1 ? 1 : pvMax;
        Nom = nom;
        Pv = pv;
    }

    public Créature(string nom, int pvMax)
    {
        this.pvMax = pvMax <= 1 ? 1 : pvMax;
        Nom = nom;
        Pv = this.pvMax;
    }

    public virtual string État
    {
        get
        {
            string resultat = Nom + " (" + Pv + "/" + PvMax
                + " : " + PourcentsPV.ToString("F2") + "%)";

            if (Pv == 0)
                resultat += " - MORT";

            return resultat;
        }
    }
}
