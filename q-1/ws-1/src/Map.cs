namespace Atelier1
{
    public class Map
    {
        private string name;
        private int verticalSize;        // en nombre de cases
        private int horizontalSize;      // en nombre de cases
        private bool authorizedInCompetition;

        // Constructeur standard
        public Map(string name, int verticalSize, int horizontalSize, bool authorizedInCompetition)
        {
            this.name = name;
            this.verticalSize = verticalSize;
            this.horizontalSize = horizontalSize;
            this.authorizedInCompetition = authorizedInCompetition;
        }

        // Carte autorisée en compétition par défaut
        public Map(string name, int verticalSize, int horizontalSize)
            : this(name, verticalSize, horizontalSize, true)
        {
        }

        // Carte carrée (une seule taille donnée), autorisée en compétition par défaut
        public Map(string name, int size)
            : this(name, size, size, true)
        {
        }

        public string GetName()
        {
            return this.name;
        }

        public int Surface()
        {
            return this.verticalSize * this.horizontalSize;
        }

        public override string ToString()
        {
            return this.name + " (" + this.verticalSize + " x " + this.horizontalSize + ")";
        }

        public void Description()
        {
            Console.WriteLine(this.name + " (taille " + this.verticalSize + " x " + this.horizontalSize
                              + ", surface " + this.Surface() + " cases)");

            if (this.authorizedInCompetition)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Utilisable en compétition");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Pas utilisable en compétition");
            }
            Console.ResetColor();
        }
    }
}