namespace Atelier4
{
    [TestClass]
    public class FormationTest
    {
        [TestMethod]
        public void Informations()
        {
            Formation form1 = new Formation(
                "JSC007", "Introduction à Javascript", 25, 150
            );

            Formation form2 = new Formation(
                "NET042", "Trouver l’info sur internet", 25, 110
            );

            form2.SetSponsoriseRW(true);

            Assert.AreEqual(
                "JSC007 - Introduction à Javascript",
                form1.Informations
            );

            Assert.AreEqual(
                "NET042 - Trouver l’info sur internet (RW)",
                form2.Informations
            );
        }

        [TestMethod]
        public void Constructeur()
        {
            Formation form = new Formation(
                "JSC007", "Introduction à Javascript", 10, 150
            );

            Assert.AreEqual("JSC007", form.GetCode());
            Assert.AreEqual("Introduction à Javascript", form.GetLibelle());
            Assert.AreEqual(10, form.GetNbPlacesMax());
            Assert.AreEqual(150, form.Prix);
            Assert.AreEqual(false, form.GetSponsoriseRW());
            Assert.AreEqual(0, form.GetNbInscrits());
        }

        [TestMethod]
        public void PrixMinimum()
        {
            Formation form = new Formation(
                "JSC007", "Introduction à Javascript", 10, 50
            );

            Assert.AreEqual(100, form.Prix);

            form.Prix = 80;

            Assert.AreEqual(100, form.Prix);

            form.Prix = 200;

            Assert.AreEqual(200, form.Prix);
        }

        [TestMethod]
        public void NombrePlacesMaximum()
        {
            Formation form = new Formation(
                "JSC007", "Introduction à Javascript", 30, 150
            );

            Assert.AreEqual(
                Formation.NB_PLACES_MAX,
                form.GetNbPlacesMax()
            );
        }

        [TestMethod]
        public void Inscription()
        {
            Formation form = new Formation(
                "JSC007", "Introduction à Javascript", 2, 150
            );

            Assert.IsTrue(form.Inscrire());
            Assert.AreEqual(1, form.GetNbInscrits());

            Assert.IsTrue(form.Inscrire());
            Assert.AreEqual(2, form.GetNbInscrits());

            Assert.IsFalse(form.PeutAccepterInscrit());
            Assert.IsFalse(form.Inscrire());

            Assert.AreEqual(2, form.GetNbInscrits());
        }

        [TestMethod]
        public void Desinscription()
        {
            Formation form = new Formation(
                "JSC007", "Introduction à Javascript", 2, 150
            );

            form.Inscrire();
            form.Inscrire();

            form.Desinscrire();

            Assert.AreEqual(1, form.GetNbInscrits());

            form.Desinscrire();

            Assert.AreEqual(0, form.GetNbInscrits());

            form.Desinscrire();

            Assert.AreEqual(0, form.GetNbInscrits());
        }

        [TestMethod]
        public void ToStringFormation()
        {
            Formation form = new Formation(
                "JSC007", "Introduction à Javascript", 10, 150
            );

            Assert.AreEqual(
                "JSC007 - Introduction à Javascript [0 inscrit(s)]",
                form.ToString()
            );

            form.Inscrire();

            Assert.AreEqual(
                "JSC007 - Introduction à Javascript [1 inscrit(s)]",
                form.ToString()
            );
        }
    }
}
