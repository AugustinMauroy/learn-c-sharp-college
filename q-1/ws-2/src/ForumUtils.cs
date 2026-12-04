namespace Atelier2
{
    static class ForumUtils
    {
        public static string[] FORBIDDEN_LOGINS = new[] { "", "fart" };

        public static bool ValidLogin(string login)
        {
            int i = 0;
            int length = FORBIDDEN_LOGINS.Length;

            while (i < length && login.ToLower() != FORBIDDEN_LOGINS[i].ToLower()) i++;

            return i == length;
        }

        public static int Encode(string password)
        {
            int sum = 0;
            foreach (char c in password)
            {
                sum += c;
            }

            return sum % 997;
        }

        public static int SpaceCount(string txt)
        {
            int count = 0;
            foreach (char c in txt)
            {
                if (c == ' ')
                    count++;
            }
            return count;
        }

        public static int DigitCount(string txt)
        {
            int count = 0;
            foreach (char c in txt)
            {
                if (char.IsDigit(c))
                    count++;
            }
            return count;
        }

        public static void Count(string txt, out int spaceCount, out int digitCount)
        {
            spaceCount = 0;
            digitCount = 0;

            foreach (char c in txt)
            {
                if (c == ' ')
                    spaceCount++;
                else if (char.IsDigit(c))
                    digitCount++;
            }
        }

        public static void CountAndUpdate(string txt, ref int spaceCount, ref int digitCount)
        {
            foreach (char c in txt)
            {
                if (c == ' ')
                    spaceCount++;
                else if (char.IsDigit(c))
                    digitCount++;
            }
        }
    }
}