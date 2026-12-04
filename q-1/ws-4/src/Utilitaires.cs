namespace Atelier4
{
    public static class Utilitaires
    {
        public static bool GrandNamur(int codePostal)
        {
            return codePostal >= 5000 && codePostal <= 5099;
        }

        public static bool RegionWallonne(int codePostal)
        {
            return (codePostal >= 1300 && codePostal <= 1499)
                || (codePostal >= 4000 && codePostal <= 7999);
        }
    }
}