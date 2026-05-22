using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BELAJARUTSPBO2
{
    class Buku
    {
        private int stok;

        public int Stok
        {
            get { return stok; }
            set
            {
                if (value >= 0)
                    stok = value;
            }
        }

        public string Judul { get; set; }
    }
}
