namespace atelier3
{
    public static class UtilTV
    {
        public static void AfficheProgramme(params Émission[] Émissions)
        {
            foreach (Émission em in Émissions)
            {
                Console.WriteLine(em.Présentation());
            }
        }

        public static void PrésenteDA (params DessinAnimé[] das)
        {
            foreach (DessinAnimé da in das)
            Console.WriteLine(da.Présentation());
        }
    }
}