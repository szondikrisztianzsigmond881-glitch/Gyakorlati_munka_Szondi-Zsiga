using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gyakorlati_munka_Szondi_Zsiga
{
    class Program
    {
        static void Main(string[] args)
        {
           var egyauto = new Auto("Toyota", "Corolla", 2015, 6.5, 152000);
            egyauto.adatkiiras();




            Console.ReadKey();

        }
    }
}
