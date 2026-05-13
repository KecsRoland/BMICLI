using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMICLI
{
    public class Diak
    {
        public string Nev {  get; set; }
        public int Kor { get; set; }
        public int Magassag { get; set; }
        public int Suly { get; set; }

        public Diak(string nev, int kor, int magassag, int suly)
        {
            Nev = nev;
            Kor = kor;
            Magassag = magassag;
            Suly = suly;
        }

        public Diak(string sor)
        {
            string[] adatok = sor.Split(";");
            Nev = adatok[0];
            Kor = int.Parse(adatok[1]);
            Magassag = int.Parse(adatok[2]);
            Suly = int.Parse(adatok[3]);
        }

        public override string ToString()
        {
            return $"Név:{Nev} Kor:{Kor} Magasság:{Magassag}cm Súly:{Suly}kg";
        }

        public double Bmi()
        {
            double magassagMeterben = Magassag / 100.0;
            return Suly / Math.Pow(magassagMeterben,2);
        }

        public string BmiKategoria()
        {
            double bmieredmeny = Bmi();

            if (bmieredmeny < 18.5)
            {
                return "Sovány";
            }
            else if (bmieredmeny < 25.0)
            {
                return "Normál";
            }
            else if (bmieredmeny < 30.0)
            {
                return "Túlsúlyos";
            }
            else
            {
                return "Elhízott";
            }
        }
    }
}
