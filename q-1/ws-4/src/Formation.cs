namespace Atelier4
{
    
    public class Formation
    {
        public const int NB_PLACES_MAX = 25;
        private string code;
        private string libelle;
        private int nbPlacesMax;
        private double prix;
        private bool sponsoriseRW;
        private int nbInscrits;

        public double Prix
        {
            get { return prix; }
            set
            {
                if (value < 100)
                    prix = 100;
                else
                    prix = value;
            }
        }

        public string Informations
        {
            get
            {
                string infos = code + " - " + libelle;

                if (sponsoriseRW) {
                    infos += " (RW)";
                }

                return infos;
            }
        }

        public Formation(string code, string libelle, int nbPlacesMax, double prix, bool sponsoriseRW = true)
        {
            this.code = code;
            this.libelle = libelle;

            if (nbPlacesMax > NB_PLACES_MAX) {
                this.nbPlacesMax = NB_PLACES_MAX;
            } else {
                this.nbPlacesMax = nbPlacesMax;
            }

            Prix = prix;
            this.sponsoriseRW = false;
            nbInscrits = 0;
        }

        public bool PeutAccepterInscrit()
        {
            return nbInscrits < nbPlacesMax;
        }

        public bool Inscrire()
        {
            if (!PeutAccepterInscrit()) {
                return false;
            }

            nbInscrits++;

            return true;
        }

        public void Desinscrire()
        {
            if (nbInscrits > 0) {
                nbInscrits--;
            }
        }

        public string GetCode()
        {
            return code;
        }

        public void SetCode(string code)
        {
            this.code = code;
        }

        public string GetLibelle()
        {
            return libelle;
        }

        public void SetLibelle(string libelle)
        {
            this.libelle = libelle;
        }

        public int GetNbPlacesMax()
        {
            return nbPlacesMax;
        }

        public void SetNbPlacesMax(int nbPlacesMax)
        {
            if (nbPlacesMax > NB_PLACES_MAX) {
                this.nbPlacesMax = NB_PLACES_MAX;
            } else {
                this.nbPlacesMax = nbPlacesMax;
            }
        }

        public bool GetSponsoriseRW()
        {
            return sponsoriseRW;
        }

        public void SetSponsoriseRW(bool sponsoriseRW)
        {
            this.sponsoriseRW = sponsoriseRW;
        }

        public int GetNbInscrits()
        {
            return nbInscrits;
        }

        public override string ToString()
        {
            return Informations + " [" + nbInscrits + " inscrit(s)]";
        }
    }
}