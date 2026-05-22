using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BELAJARUTSPBO2
{
    internal class Anggota : Person
    {
        public int IdAnggota { get; set; }

        public override void info()
        {
            MessageBox.Show("Info Anggota");
        }
    }
}
