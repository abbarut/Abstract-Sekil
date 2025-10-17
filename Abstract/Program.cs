using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Sekil dikdortgen = new Dikdortgen { Genislik = 3, Uzunluk = 5 };
            Console.WriteLine("Dikdortgen alani: " + dikdortgen.AlanHesapla());

            Sekil daire = new Daire { YariCap = 4 };
            Console.WriteLine("Dairenin alani: " + daire.AlanHesapla());

            Console.Read();
        }
    }
}
