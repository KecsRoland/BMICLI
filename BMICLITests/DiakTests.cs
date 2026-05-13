using Microsoft.VisualStudio.TestTools.UnitTesting;
using BMICLI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMICLI.Tests
{
    [TestClass()]
    public class DiakTests
    {
        [TestMethod()]
        public void BmiKategoriaTest()
        {
            Diak alany = new Diak("Kiss Péter",16,175,50);
            string elvart = "Sovány";
            string eredmeny = alany.BmiKategoria();
            Assert.AreEqual(elvart, eredmeny);
        }
        [TestMethod()]
        public void BmiKategoriaTest2()
        {
            Diak alany = new Diak("Nagy Anna", 17, 160, 55);
            string elvart = "Normál";
            string eredmeny = alany.BmiKategoria();
            Assert.AreEqual(elvart, eredmeny);
        }
        [TestMethod()]
        public void BmiKategoriaTest3()
        {
            Diak alany = new Diak("Tóth Éva", 18, 165, 72);
            string elvart = "Túlsúlyos";
            string eredmeny = alany.BmiKategoria();
            Assert.AreEqual(elvart, eredmeny);
        }
        [TestMethod()]
        public void BmiKategoriaTest4()
        {
            Diak alany = new Diak("Szabó Tamás", 16, 180, 110);
            string elvart = "Elhízott";
            string eredmeny = alany.BmiKategoria();
            Assert.AreEqual(elvart, eredmeny);
        }
    }
}