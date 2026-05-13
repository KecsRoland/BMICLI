
using System.Text;

namespace BMICLI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Adatok beolvasása
            List<Diak> diakok = new List<Diak>();

            string[] adatok = File.ReadAllLines("bmi.txt");

            for (int i = 1; i < adatok.Length; i++)
            {
                diakok.Add(new Diak(adatok[i]));
            }

            //3.feladat
            Console.WriteLine($"Diákok száma: {diakok.Count}");

            Diak legmagasabb = diakok.MaxBy(m => m.Magassag);
            Console.WriteLine($"Legmagasabb diák:{legmagasabb.Nev} magassága:{legmagasabb.Magassag}cm");

            //4.feladat
            double atlagos = diakok.Average(s => s.Suly);
            Console.WriteLine($"Átloagos súly: {atlagos:f1}kg");

            int egeszseges = 0;


            foreach (Diak diak in diakok)
            {
                if(diak.Bmi() >= 18.5 ||  diak.Bmi() <= 24.9)
                {
                    egeszseges++;
                }
            }


            Console.WriteLine($"Egészséges diákok száma:{egeszseges}");

            bool van = false;

            foreach (Diak diak in diakok)
            {
                if(diak.Nev == "Tóth Éva")
                {
                    van = true;
                }
            }

            if(van)
            {
                Console.WriteLine("Van Tóth Éva nevű diák");
            }
            else
            {
                Console.WriteLine("Nincs Tóth Éva nevű diák");  
            }

            //6.feladat adatok kiírása 

            StringBuilder sb  = new StringBuilder();
            sb.AppendLine("Név; BMI");

            foreach (var diak in diakok)
            {
                if (diak.Bmi() >= 18.5 || diak.Bmi() <= 24.9)

                    sb.AppendLine(diak.Nev + ";" + diak.Bmi());
            }

            File.WriteAllText("egeszseges_diakok.txt", sb.ToString());
        }
    }
}
