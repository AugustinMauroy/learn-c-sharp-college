namespace Atelier4
{
    
    public class Chomeur : Inscrit
    {
        private string numONEM;

        public override double PourcRéductionBase
        {
            get { return 100; }
        }

        public Chomeur(string nom, int codePostal, string numONEM, Formation formation)
            : base(nom, codePostal, formation)
        {
            this.numONEM = numONEM;
        }

        public string GetNumONEM()
        {
            return numONEM;
        }

        public void SetNumONEM(string numONEM)
        {
            this.numONEM = numONEM;
        }
    }
}