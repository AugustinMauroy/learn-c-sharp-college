namespace Atelier4
{
    
    public class Travailleur : Inscrit
    {
        private string metier;
        private Institution institution;

        public virtual string Occupation
        {
            get
            {
                if (institution == null)
                    return metier;

                return metier + " chez " + institution.GetNom();
            }
        }

        public override double PourcRéductionBase
        {
            get
            {
                if (institution != null && Utilitaires.GrandNamur(institution.GetCodePostal()))
                {
                    return 20;
                }

                return 0;
            }
        }

        public Travailleur(string nom, int codePostal, Formation formation, string metier, Institution institution)
            : base(nom, codePostal, formation)
        {
            this.metier = metier;
            this.institution = institution;
        }

        public string GetMetier()
        {
            return metier;
        }

        public void SetMetier(string metier)
        {
            this.metier = metier;
        }

        public Institution GetInstitution()
        {
            return institution;
        }

        public void SetInstitution(Institution institution)
        {
            this.institution = institution;
        }

        public override string ToString()
        {
            return base.ToString() + " - " + Occupation;
        }
    }
}