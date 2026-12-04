namespace Atelier4
{
    [TestClass]
    public class UtilitairesTest
    {
        [TestMethod]
        public void GrandNamur()
        {
            Assert.IsFalse(Utilitaires.GrandNamur(100));
            Assert.IsTrue(Utilitaires.GrandNamur(5000));
            Assert.IsTrue(Utilitaires.GrandNamur(5099));
            Assert.IsFalse(Utilitaires.GrandNamur(6000));
        }

        [TestMethod]
        public void RegionWallonne()
        {
            Assert.IsFalse(Utilitaires.RegionWallonne(1299));
            Assert.IsTrue(Utilitaires.RegionWallonne(1300));
            Assert.IsTrue(Utilitaires.RegionWallonne(1499));
            Assert.IsFalse(Utilitaires.RegionWallonne(1500));

            Assert.IsFalse(Utilitaires.RegionWallonne(3999));
            Assert.IsTrue(Utilitaires.RegionWallonne(4000));
            Assert.IsTrue(Utilitaires.RegionWallonne(7999));
            Assert.IsFalse(Utilitaires.RegionWallonne(8000));
        }
    }
}