using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace DolgozatProject.TestKonyvtar
{
    [TestFixture]
    internal class DolgozatTest
    {

        public Dolgozat D = new Dolgozat();
        

        [Test]
        public void PontFelveszHibasErtek()
        {
            
            Assert.That(() => D.PontFelvesz(-4), Throws.TypeOf<ArgumentException>());
        }
        [Test]
        public void PontFelveszHelyesErtek()
        {
            Assert.That(() => D.PontFelvesz(10), Throws.Nothing);

        }
        [Test]
        public void PontFelveszHatarErtek()
        {
        
            Assert.That(() => D.PontFelvesz(100), Throws.Nothing);
        }




        [Test]
        public void MindenkiIrtDogat()
        {
            D.Pontok = new List<int>();
            D.PontFelvesz(10);
            Assert.That(D.MindenkiMegirta(), Is.True);
        }
        [Test]
        public void VkiNemIrtDogat()
        {
            D.PontFelvesz(-1);
            Assert.That(D.MindenkiMegirta(), Is.False);
        }
        [Test]
        public void NincsDIak()
        {
            D.Pontok = new List<int>();
            Assert.That(() => D.MindenkiMegirta(), Throws.TypeOf<ArgumentException>());
        }




        //bukók----------------------
        [Test]
        public void VanBuko()
        {
            D.PontFelvesz(40);
            Assert.That(D.Bukas,Is.Not.EqualTo(0));
        }
        [Test]
        public void NincsBuko()
        {
            D.Pontok = new List<int>();
            Assert.That(D.Bukas,Is.EqualTo(0));
        }
        //Elegseges----------------------
        [Test]
        public void VanElegseges()
        {
            D.PontFelvesz(56);
            Assert.That(D.Elegseges, Is.Not.EqualTo(0));
        }
        [Test]
        public void NincsElegsegeso()
        {
            D.Pontok = new List<int>();
            Assert.That(D.Elegseges, Is.EqualTo(0));
        }
        [Test]
        public void VanElegsegesSzelsoErtek()
        {
            D.PontFelvesz(60);
            Assert.That(D.Elegseges, Is.Not.EqualTo(0));
        }
        //kozepes------------------------------
        [Test]
        public void VanKozepes()
        {
            D.PontFelvesz(67);
            Assert.That(D.Kozepes, Is.Not.EqualTo(0));
        }
        [Test]
        public void NincsKozepes()
        {
            D.Pontok = new List<int>();
            Assert.That(D.Kozepes, Is.EqualTo(0));
        }
        [Test]
        public void VanKozepesSzelsoErtek()
        {
            D.PontFelvesz(61);
            Assert.That(D.Kozepes, Is.Not.EqualTo(0));
        }
        //Jo------------------------------
        [Test]
        public void VanJo()
        {
            D.PontFelvesz(78);
            Assert.That(D.Jo, Is.Not.EqualTo(0));
        }
        [Test]
        public void NincsJo()
        {
            D.Pontok = new List<int>();
            Assert.That(D.Jo, Is.EqualTo(0));
        } 
        [Test]
        public void VanJoSzelsoErtek()
        {
            D.PontFelvesz(71);
            Assert.That(D.Jo, Is.Not.EqualTo(0));
        }
        //Jeles------------------------------
        [Test]
        public void VanJeles()
        {
            D.PontFelvesz(89);
            Assert.That(D.Jeles, Is.Not.EqualTo(0));
        }
        [Test]
        public void NincsJeles()
        {
            D.Pontok = new List<int>();
            Assert.That(D.Jeles, Is.EqualTo(0));
        }
        [Test]
        public void VanJelesSzelsoErtek()
        {
            D.PontFelvesz(81);
            Assert.That(D.Jeles, Is.Not.EqualTo(0));
        }


        //Gyanus---------------------
        [Test]
        public void VanGyanus()
        {
            D.PontFelvesz(81);
            D.PontFelvesz(99);
            D.PontFelvesz(100);
            Assert.That(D.Gyanus(2), Is.True);
        }
        [Test]
        public void NincsGyanus()
        {
            D.PontFelvesz(81);
            D.PontFelvesz(99);
            D.PontFelvesz(100);
            Assert.That(D.Gyanus(100), Is.False);
        }
        [Test]
        public void GyanusRosszBemenet()
        {
            Assert.That(() => D.Gyanus(-12103), Throws.TypeOf<ArgumentException>());
        }


        //Ervenytelen-.------------------------
        [Test]
        public void DolgozatErvenytelen()
        {
            D.PontFelvesz(-1);
            D.PontFelvesz(-1);
            D.PontFelvesz(-1);
            D.PontFelvesz(-1);
            D.PontFelvesz(-1);
            D.PontFelvesz(-1);
            D.PontFelvesz(-1);
            D.PontFelvesz(-1);
            D.PontFelvesz(-1);
            Assert.That(D.Ervenytelen(),Is.True);
        }
        [Test]
        public void DolgozatErvenyes()
        {
            D.Pontok = new List<int>();
            Assert.That(D.Ervenytelen(), Is.True);
        }
        [Test]
        public void DolgozatHataresetDeErvenytelen()
        {
            D.Pontok = new List<int>();
            D.PontFelvesz(1);
            D.PontFelvesz(1);
            D.PontFelvesz(1);
            D.PontFelvesz(-1);
            D.PontFelvesz(-1);
            D.PontFelvesz(-1);
            Assert.That(D.Ervenytelen(), Is.True);
        }


    }
}
