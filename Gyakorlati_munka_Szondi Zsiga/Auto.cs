using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gyakorlati_munka_Szondi_Zsiga
{
    class Auto
    {
        public Auto(string marka, string tipus, int gyartasiEv, double uzemanyagfogyaszt, int megtettKilometer)
        {
            Marka = marka;
            Tipus = tipus;
            GyartasiEv = gyartasiEv;
            Uzemanyagfogyaszt = uzemanyagfogyaszt;
            MegtettKilometer = megtettKilometer;
        }

        public string Marka { get; set; }

        public string Tipus { get; set; }

        public int GyartasiEv { get; set; }

        public double Uzemanyagfogyaszt { get; set; }
        public int MegtettKilometer { get; set; }




        public int Eletkor()
        {
            return DateTime.Now.Year - GyartasiEv;
        }

        public double Uzemanyagfelhasznal()
        {
            return (MegtettKilometer/100) * Uzemanyagfogyaszt;
        }
        public double atlagfogyasztas_kmre()
        {
            return Uzemanyagfogyaszt / 100;
        }

        public void adatkiiras()
        {
            Console.WriteLine($"Az auto markaja:{Marka}");
            Console.WriteLine($"Az auto tipusa: {Tipus} ");
            Console.WriteLine($"Az auto gyártásiéve: {GyartasiEv} ");
            Console.WriteLine($"Az auto üzemanyag fogyasztása (liter/100 km): {Uzemanyagfogyaszt} 1/100km ");
            Console.WriteLine($"Az auto megtett kilométerek száma: {MegtettKilometer} " );
            Console.WriteLine($"Az összes felhasznált uzemanyag: {Uzemanyagfelhasznal():f2} liter ");            
            Console.WriteLine($"Átlag fogyasztás: {atlagfogyasztas_kmre()} liter/km");            
        }


    }

}
