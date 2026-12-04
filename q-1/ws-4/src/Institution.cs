namespace Atelier4
{
    public class Institution
    {
        private string nom;
        private int codePostal;

        public Institution(string nom, int codePostal)
        {
            this.nom = nom;
            this.codePostal = codePostal;
        }

        public string GetNom()
        {
            return nom;
        }

        public int GetCodePostal()
        {
            return codePostal;
        }
    }
}