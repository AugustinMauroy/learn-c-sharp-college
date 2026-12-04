namespace atelier3
{
    public class Émission
    {
        protected string titre;
        protected double durée;

        public Émission(string titre, double durée)
        {
            this.titre = titre;
            this.durée = durée;
        }

        public virtual string Présentation()
        {
            return titre + " (" + durée + (durée > 1 ? " minutes" : "minute") + ")";
        }
    }
}