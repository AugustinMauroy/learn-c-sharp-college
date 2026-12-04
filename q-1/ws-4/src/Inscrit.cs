
namespace Atelier4
{
    public abstract class Inscrit
    {
        public const int NB_MAX_FORMATIONS_SUIVIES = 5;

        private string nom;
        private int codePostal;
        private Formation[] formations;
        private int nbFormations;
        private Formation formationPrincipale = null!;

        public string FormationPrincipale
        {
            get
            {
                return formationPrincipale.GetCode();
            }
            set
            {
                for (int i = 0; i < nbFormations; i++)
                {
                    if (formations[i].GetCode() == value)
                    {
                        formationPrincipale = formations[i];
                        return;
                    }
                }
            }
        }

        public abstract double PourcRéductionBase { get; }

        public Inscrit(string nom, int codePostal, Formation formation)
        {
            if (formation == null)
            {
                throw new System.Exception(
                    "Il faut une formation principale !");
            }

            this.nom = nom;
            this.codePostal = codePostal;

            formations = new Formation[NB_MAX_FORMATIONS_SUIVIES];
            nbFormations = 0;

            AjoutFormation(formation, true);
        }


        // =====================================
        // MÉTHODES
        // =====================================

        public void AjoutFormation(
            Formation formation,
            bool principale = false)
        {
            if (formation == null)
                return;

            // Vérifier si la formation est déjà choisie
            for (int i = 0; i < nbFormations; i++)
            {
                if (formations[i] == formation)
                {
                    if (principale)
                        formationPrincipale = formation;

                    return;
                }
            }

            // Vérifier le nombre maximum de formations
            if (nbFormations >= NB_MAX_FORMATIONS_SUIVIES)
                return;

            // Vérifier si la formation possède encore des places
            if (!formation.Inscrire())
                return;

            // Ajouter la formation
            formations[nbFormations] = formation;
            nbFormations++;

            if (principale)
                formationPrincipale = formation;
        }


        public void AjoutFormations(params Formation[] formations)
        {
            if (nbFormations >= NB_MAX_FORMATIONS_SUIVIES)
                return;

            foreach (Formation formation in formations)
            {
                if (nbFormations >= NB_MAX_FORMATIONS_SUIVIES)
                    return;

                AjoutFormation(formation);
            }
        }


        public double Coût(Formation formation)
        {
            if (formation == null)
                return 0;

            double reduction = PourcRéductionBase;

            // Réduction supplémentaire de 25 %
            // si le participant habite en Région wallonne
            // et que la formation est sponsorisée par la RW
            if (formation.GetSponsoriseRW()
                && Utilitaires.RegionWallonne(codePostal))
            {
                reduction += 25;

                if (reduction > 100)
                    reduction = 100;
            }

            return formation.Prix * (1 - reduction / 100);
        }


        public double CoûtTotal()
        {
            double total = 0;

            for (int i = 0; i < nbFormations; i++)
            {
                total += Coût(formations[i]);
            }

            return total;
        }


        public string FicheInformations()
        {
            string fiche = "Inscrit : " + ToString() + "\n";

            for (int i = 0; i < nbFormations; i++)
            {
                fiche += formations[i].Informations + "\n";
            }

            fiche += "Total à payer : "
                    + CoûtTotal().ToString("F2")
                    + " Euros";

            return fiche;
        }

        public string GetNom()
        {
            return nom;
        }

        public void SetNom(string nom)
        {
            this.nom = nom;
        }


        public int GetCodePostal()
        {
            return codePostal;
        }

        public void SetCodePostal(int codePostal)
        {
            this.codePostal = codePostal;
        }


        public int GetNbFormations()
        {
            return nbFormations;
        }

        public override string ToString()
        {
            return nom + " (" + codePostal + ")";
        }
    }
}
