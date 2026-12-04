
public class Marchand : PNJ
{
    private ICompagnon[] compagnons;
    private int nombreCompagnons;

    public Marchand(string nom)
        : base(nom, 10, "commerçants")
    {
        compagnons = new ICompagnon[10];
        nombreCompagnons = 0;
    }

    public void AjouteCompagnon(params ICompagnon[] nouveauxCompagnons)
    {
        foreach (ICompagnon compagnon in nouveauxCompagnons)
        {
            compagnons[nombreCompagnons] = compagnon;
            nombreCompagnons++;
        }
    }

    public void AfficheOffre()
    {
        Console.WriteLine(Nom + " propose :");

        for (int i = 0; i < nombreCompagnons; i++)
        {
            ICompagnon compagnon = compagnons[i];

            Console.Write("(" + (i + 1) + ") ");
            Console.Write(compagnon.Nom + " : ");
            Console.Write(compagnon.PrixAchat + " po");

            if (compagnon.CoûtQuotidien != 0)
            {
                Console.Write(" plus ");
                Console.Write(compagnon.CoûtQuotidien + " po par jour");
            }

            Console.WriteLine();
        }
    }
}
