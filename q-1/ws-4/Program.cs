namespace Atelier4
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("---- UTILITAIRES ----");
            Console.WriteLine("Grand Namur (5000) : " + Utilitaires.GrandNamur(5000));
            Console.WriteLine("Grand Namur (4300) : " + Utilitaires.GrandNamur(4300));
            Console.WriteLine("Région wallonne (5000) : " + Utilitaires.RegionWallonne(5000));
            Console.WriteLine("Région wallonne (1000) : " + Utilitaires.RegionWallonne(1000));

            Console.WriteLine("\n---- FORMATIONS ----");

            Formation form1 = new Formation(
                "JSC007",
                "Introduction à Javascript",
                25,
                150
            );

            Formation form2 = new Formation(
                "NET042",
                "Trouver l'info sur internet",
                20,
                110,
                false
            );

            Formation form3 = new Formation(
                "UML042",
                "UML pour les nuls",
                15,
                200
            );

            Console.WriteLine(form1);
            Console.WriteLine(form2);
            Console.WriteLine(form3);

            form1.Prix = 50;

            Console.WriteLine("\nPrix après avoir tenté de mettre 50 euros : " + form1.Prix);

            Console.WriteLine("\n---- INSTITUTIONS ----");

            Institution inst1 = new Institution(
                "Henallux",
                5000
            );

            Institution inst2 = new Institution(
                "BiApi",
                4300
            );

            Console.WriteLine(inst1);
            Console.WriteLine(inst2);


            Console.WriteLine("\n---- CHOMEUR ----");

            Chomeur chomeur = new Chomeur(
                "Jean Dupont",
                5005,
                "ONEM123",
                form1
            );

            chomeur.AjoutFormation(form2);
            chomeur.AjoutFormation(form3);

            Console.WriteLine(chomeur);
            Console.WriteLine("Numéro ONEM : " + chomeur.GetNumONEM());
            Console.WriteLine("Réduction de base : " + chomeur.PourcRéductionBase + "%");
            Console.WriteLine("\nFormation principale : " + chomeur.FormationPrincipale);
            Console.WriteLine("\n" + chomeur.FicheInformations());

            Console.WriteLine("\n---- TRAVAILLEUR ----");

            Travailleur travailleur = new Travailleur(
                "Paul Martin",
                4300,
                form2,
                "Employé",
                inst2
            );

            travailleur.AjoutFormation(form3);

            Console.WriteLine(travailleur);
            Console.WriteLine("Occupation : " + travailleur.Occupation);
            Console.WriteLine("Réduction de base : " + travailleur.PourcRéductionBase + "%");
            Console.WriteLine("\n" + travailleur.FicheInformations());


            Console.WriteLine("\n---- ENSEIGNANT ----");

            Enseignant enseignant = new Enseignant(
                "Marie Durand",
                5000,
                form1,
                "Enseignante",
                inst1,
                "Orienté objet"
            );

            enseignant.AjoutFormation(form2);
            enseignant.AjoutFormation(form3);

            Console.WriteLine(enseignant);
            Console.WriteLine("Occupation : " + enseignant.Occupation);
            Console.WriteLine("Réduction de base : " + enseignant.PourcRéductionBase + "%");
            Console.WriteLine("\n" + enseignant.FicheInformations());

            Console.WriteLine("\n---- CHANGEMENT DE FORMATION PRINCIPALE ----");

            enseignant.FormationPrincipale = "NET042";

            Console.WriteLine("Nouvelle formation principale : " + enseignant.FormationPrincipale);

            Console.WriteLine("\n---- NOMBRE D'INSCRITS ----");

            Console.WriteLine(form1);
            Console.WriteLine(form2);
            Console.WriteLine(form3);
        }
    }
}