using System.Text;

namespace Atelier1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Deux joueurs : un compétiteur et un non compétiteur
            Player competiteur = new Player("Lara", "Croft", new DateTime(1985, 2, 14));
            Player joueur = new Player("Indiana", "Jones", new DateTime(1899, 7, 1), false);

            Console.WriteLine(competiteur.GetName());
            Console.WriteLine(joueur);
            Console.WriteLine();

            // Exercice 3 : description d'une carte
            Map forteresse = new Map("Forteresse", 24, 17);
            forteresse.Description();
            Console.WriteLine();

            TestMaps();

            Console.WriteLine("\nAppuyez sur une touche pour quitter...");
            Console.ReadKey();
        }

        public static void AssertMaps(string expected, Player p)
        {
            string actual = p.GetMapNames();

            Console.WriteLine("Expected answer : " + expected);
            Console.WriteLine("Actual answer   : " + actual);
            Console.WriteLine(expected == actual ? "OK\n" : "ECHEC\n");
        }

        public static void TestMaps()
        {
            // Mise en place
            Player p = new Player("Indiana", "Jones", new DateTime(1899, 7, 1));

            // Test
            AssertMaps("aucune", p);

            // Mise en place
            p.AddMap(new Map("Canyon", 10, 10));

            // Test
            AssertMaps("Canyon", p);

            // Mise en place
            p.AddMap(new Map("Forteresse", 24, 17));
            p.AddMap(new Map("Forêt", 12));

            // Test
            AssertMaps("Forêt, Forteresse, Canyon", p);

            // Mise en place (carte déjà présente : elle remonte en tête)
            p.AddMap(new Map("Forteresse", 24, 17));

            // Test
            AssertMaps("Forteresse, Forêt, Canyon", p);

            // Mise en place
            p.AddMap(new Map("Désert", 20));
            p.AddMap(new Map("Oasis", 15, 30));

            // Test
            AssertMaps("Oasis, Désert, Forteresse, Forêt, Canyon", p);

            // Mise en place
            p.AddMap(new Map("Forêt", 12));

            // Test
            AssertMaps("Forêt, Oasis, Désert, Forteresse, Canyon", p);

            // Mise en place (liste pleine : Canyon est écarté)
            p.AddMap(new Map("Cavernes", 8, 8));

            // Test
            AssertMaps("Cavernes, Forêt, Oasis, Désert, Forteresse", p);
        }
    }
}