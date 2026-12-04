namespace atelier3
{
    public class DessinAnimé : ÉpisodeSérie
    {
        protected int âgeCible;
        
        public DessinAnimé (string titre, double durée, string titreSerie, int numEpisode, int âgeCible)
            : base(titre, durée, titreSerie, numEpisode)
        {
            this.âgeCible = âgeCible;
        }

        public override string Présentation()
        {
            return âgeCible > 18 ? "Adultes" : "Enfants" + " de " + âgeCible + " ans : " + base.Présentation();
        }
    }
}