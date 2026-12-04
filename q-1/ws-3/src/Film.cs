namespace atelier3
{
    public class Film : Émission
    {
        protected string genre;

        public Film (string titre, double durée, string genre)
            : base(titre, durée)
        {
            this.genre = genre;
        }

        public override string Présentation()
        {
            return base.Présentation() + ", " + genre;
        }
    }
}