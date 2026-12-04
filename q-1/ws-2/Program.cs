namespace Atelier2
{
    class Program
    {
        static void AssertBool(string test, bool expected, bool observed)
        {
            Console.WriteLine("Test: " + test);
            Console.WriteLine("Expected: " + expected + ", observed: " + observed);
            Console.WriteLine(expected == observed ? "Ok!" : "KO !!!");
            Console.WriteLine();
        }

        static void TestValidLogin()
        {
            AssertBool("Herbert", true, ForumUtils.ValidLogin("Herbert"));
            AssertBool("empty string", false, ForumUtils.ValidLogin(""));
            AssertBool("fart", false, ForumUtils.ValidLogin("fart"));
            AssertBool("FART", false, ForumUtils.ValidLogin("FART"));
            AssertBool("FaRt", false, ForumUtils.ValidLogin("FaRt"));
        }

        static void Main(string[] args)
        {
            User herber = new User("Herber", "1234");
            Console.WriteLine(herber.ToString());

            herber.AddPost("Test message 1");
            herber.AddPost("Test message 2");

            Console.WriteLine(herber.ToString());

            TestValidLogin();

            herber.SetLogin("fart");
            Console.WriteLine("Login apres tentative invalide : " + herber.GetLogin());
            herber.SetLogin("Herbert2");
            Console.WriteLine("Login apres tentative valide   : " + herber.GetLogin());

            Console.WriteLine("\n--- Testing JoinDate ---");
            User dated = new User("Anemone", "motdepasse", 20171023);
            Console.WriteLine("JoinDate (int)          : " + dated.GetJoinDate());
            dated.SetJoinDate(20200101);
            Console.WriteLine("JoinDate apres modif     : " + dated.GetJoinDate());
            Console.WriteLine(dated.ToString());

            Console.WriteLine("\nPostCount de dated : " + dated.GetPostCount());

            Console.WriteLine("\n--- Testing Password ---");
            User pwTest = new User("Ampoule", "secret1");
            Console.WriteLine("ValidatePassword('secret1') : " + pwTest.ValidatePassword("secret1"));
            Console.WriteLine("ValidatePassword('faux')    : " + pwTest.ValidatePassword("faux"));
            pwTest.SetPassword("nouveauMdp");
            Console.WriteLine("Apres SetPassword('nouveauMdp') :");
            Console.WriteLine("  ValidatePassword('nouveauMdp') : " + pwTest.ValidatePassword("nouveauMdp"));
            Console.WriteLine("  ValidatePassword('secret1')    : " + pwTest.ValidatePassword("secret1"));

            Console.WriteLine("\n--- Testing step 4, 5, 6 ---");
            User u = new User("Melusine", "12345");
            Console.WriteLine($"Initial: {u.GetPostCount()} posts, {u.GetSpacesPosted()} spaces, {u.GetDigitsPosted()} digits");

            Post p1 = new Post(u, "Un deux trois");
            Console.WriteLine($"{u.GetPostCount()} posts, {u.GetSpacesPosted()} spaces, {u.GetDigitsPosted()} digits  (attendu : 1 post, 2 spaces, 0 digit)");

            Post p2 = new Post(u, "456");
            Console.WriteLine($"{u.GetPostCount()} posts, {u.GetSpacesPosted()} spaces, {u.GetDigitsPosted()} digits  (attendu : 2 posts, 2 spaces, 3 digits)");

            Post p3 = new Post(u, "7 8 neuf !");
            Console.WriteLine($"{u.GetPostCount()} posts, {u.GetSpacesPosted()} spaces, {u.GetDigitsPosted()} digits  (attendu : 3 posts, 5 spaces, 5 digits)");


            Console.WriteLine("\n--- Testing likes ---");
            User u1 = new User("Alice", "a1");
            User u2 = new User("Bob", "b1");
            User u3 = new User("Chloe", "c1");
            User u4 = new User("David", "d1");

            Console.WriteLine(p1.ToString());

            p1.AddLike(u1);
            Console.WriteLine(p1.ToString());

            p1.AddLike(u1);
            Console.WriteLine(p1.ToString());

            p1.AddLike(u2, u3, u4);
            Console.WriteLine(p1.ToString());

            p1.RemoveLike(u3);
            Console.WriteLine(p1.ToString());

            p1.RemoveLike(u3);
            Console.WriteLine(p1.ToString());
        }
    }
}