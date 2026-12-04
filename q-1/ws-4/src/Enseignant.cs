namespace Atelier4
{
    
    public class Enseignant : Travailleur
    {
        private string domaine;

        public override string Occupation
        {
            get
            {
                return GetMetier() + " chez " + GetInstitution().GetNom()
                    + " - [Domaine : " + domaine + "]";
            }
        }

        public override double PourcRéductionBase
        {
            get
            {
                if (Utilitaires.GrandNamur(
                    GetInstitution().GetCodePostal()))
                {
                    return 70;
                }

                return 50;
            }
        }

        public Enseignant(string nom, int codePostal, Formation formation,
                        string metier, Institution institution, string domaine)
            : base(nom, codePostal, formation, metier, institution)
        {
            if (institution == null)
                throw new Exception("Un enseignant doit avoir une institution !");

            this.domaine = domaine;
        }

        public string GetDomaine()
        {
            return domaine;
        }

        public void SetDomaine(string domaine)
        {
            this.domaine = domaine;
        }
    }
}