namespace atelier3
{
    public class ÉpisodeSérie : Émission
    {
        protected string titreSerie;
        protected int numEpisode;

        public ÉpisodeSérie (string titre, double durée, string titreSerie, int numEpisode)
            : base(titre, durée)
        {
            this.titreSerie = titreSerie;
            this.numEpisode = numEpisode;
        }

        public override string Présentation()
        {
            return titreSerie + " : " + base.Présentation();
        }
    }
}