using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract
{
    internal class Daire : Sekil
    {
        public double YariCap { get; set; }
        public override double AlanHesapla()
        {
            return Math.PI * YariCap * YariCap;
        }
    }
}
