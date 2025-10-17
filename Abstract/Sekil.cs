using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract
{
    abstract class Sekil
    {
        public abstract double AlanHesapla();
       
        public void SekilBilgisi()
        {
            Console.WriteLine("Bu bir geometrik sekildir");
        }
    }
}
