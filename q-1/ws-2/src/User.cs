namespace Atelier2
{
    public class User
    {
        private string login;
        private int password;
        private DateTime joinDate;
        private int postcount;
        private int spacesPosted;
        private int digitsPosted;

        public User(string login, string password, DateTime joinDate)
        {
            this.login = login;
            SetPassword(password);
            this.joinDate = joinDate;
            this.postcount = 0;
            this.spacesPosted = 0;
            this.digitsPosted = 0;
        }

        public User(string login, string password)
            : this(login, password, DateTime.Today)
        { }

        public User(string login, string password, int joinDate)
            : this(login, password, DateTime.Today)
        {
            SetJoinDate(joinDate);
        }

        // --- Etape 2 : Login -> getter/setter classiques ---
        public void SetLogin(string login)
        {
            if (ForumUtils.ValidLogin(login))
            {
                this.login = login;
            }
        }

        public string GetLogin()
        {
            return login;
        }

        // --- Etape 5 : PostCount -> lecture seule (pas de setter) ---
        public int GetPostCount()
        {
            return postcount;
        }

        // --- Etapes 5 & 6 : Password -> ecriture seule (pas de getter), stocke code hache ---
        public void SetPassword(string password)
        {
            this.password = ForumUtils.Encode(password);
        }

        public bool ValidatePassword(string password)
        {
            return ForumUtils.Encode(password) == this.password;
        }

        // --- Etape 4 : JoinDate -> lecture/ecriture au format AAAAMMJJ ---
        public int GetJoinDate()
        {
            return joinDate.Year * 10_000 + joinDate.Month * 100 + joinDate.Day;
        }

        public void SetJoinDate(int joinDate)
        {
            this.joinDate = new DateTime(
                joinDate / 10_000,          // Annee
                (joinDate / 100) % 100,     // Mois
                joinDate % 100              // Jour
            );
        }

        // Getters exposes uniquement pour pouvoir verifier les stats dans les tests
        public int GetSpacesPosted()
        {
            return spacesPosted;
        }

        public int GetDigitsPosted()
        {
            return digitsPosted;
        }

        public void AddPost(string message)
        {
            postcount++;
            ForumUtils.CountAndUpdate(message, ref spacesPosted, ref digitsPosted);
        }

        public override string ToString()
        {
            string output = $"{login} (password: {password}), {joinDate.ToString("dd-MMM-yy HH:mm:ss")} - {postcount} ";

            output += postcount > 1 ? "posts" : "post";

            return output;
        }
    }
}
