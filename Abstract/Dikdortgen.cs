using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract
{
    internal class Dikdortgen : Sekil
    {
        public double Uzunluk { get; set; }
        public double Genislik { get; set; }

        public override double AlanHesapla()
        {
            return Uzunluk * Genislik;
        }
    }
}
