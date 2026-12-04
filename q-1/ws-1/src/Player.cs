namespace Atelier1
{
    public class Player
    {
        public const int NB_MAX_MAPS = 5;
        private string firstName;
        private string lastName;
        private DateTime birthday;
        private int skillRating;          // 0 si non compétiteur, sinon entre 1 et 5000
        private Map[] maps = new Map[NB_MAX_MAPS];

        // Constructeur général
        public Player(string firstName, string lastName, DateTime birthday, bool isRanked)
        {
            this.firstName = firstName;
            this.lastName = lastName;
            this.birthday = birthday;
            this.skillRating = isRanked ? 1 : 0;
        }

        // Constructeur pour les compétiteurs
        public Player(string firstName, string lastName, DateTime birthday)
            : this(firstName, lastName, birthday, true)
        {
        }

        public string GetName()
        {
            return this.lastName + " " + this.firstName;
        }

        public string GetBirthday()
        {
            return $"{this.birthday.Day:00}/{this.birthday.Month:00}/{this.birthday.Year}";
        }

        public void SetRanked()
        {
            if (!IsRanked())
            {
                this.skillRating = 1;
            }
        }

        private bool IsRanked()
        {
            return this.skillRating != 0;
        }

        public void ModifySkillRating(int points)
        {
            if (!IsRanked())
            {
                return;
            }

            this.skillRating += points;

            if (this.skillRating > 5000)
            {
                this.skillRating = 5000;
            }
            if (this.skillRating < 1)
            {
                this.skillRating = 1;
            }
        }

        public void AddMap(Map map)
        {
            // Recherche, en un seul parcours, de la position d'insertion :
            // - la carte déjà présente (elle sera remontée en tête),
            // - ou la première case vide,
            // - ou la dernière case (la plus ancienne carte est alors écartée).
            int index = NB_MAX_MAPS - 1;
            for (int i = 0; i < NB_MAX_MAPS; i++)
            {
                if (maps[i] == null || maps[i].GetName() == map.GetName())
                {
                    index = i;
                    break;
                }
            }

            // Décalage vers la droite, puis insertion en tête
            for (int i = index; i > 0; i--)
            {
                maps[i] = maps[i - 1];
            }
            maps[0] = map;
        }

        public string ListingMaps()
        {
            string result = "";
            int number = 1;

            foreach (Map map in maps)
            {
                string label = (map == null) ? "" : map.GetName();
                result += number + " – " + label;

                if (number < NB_MAX_MAPS)
                {
                    result += "\n";
                }
                number++;
            }
            return result;
        }

        // Liste des noms séparés par des virgules (utilisée pour les tests)
        public string GetMapNames()
        {
            string result = "";

            foreach (Map map in maps)
            {
                if (map == null)
                {
                    continue;
                }
                if (result != "")
                {
                    result += ", ";
                }
                result += map.GetName();
            }
            return (result == "") ? "aucune" : result;
        }

        public override string ToString()
        {
            string output = "Nom et prénom : " + GetName() + "\n";
            output += "Date de naissance : " + GetBirthday() + "\n";
            output += (IsRanked() ? "Compétiteur" : "Non compétiteur") + "\n";
            output += "Cartes utilisées :\n" + ListingMaps();
            return output;
        }
    }
}
