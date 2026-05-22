using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BELAJARUTSPBO2
{
    internal class Person
    {
        
            public string Nama { get; set; }
            public string Alamat { get; set; }

            public virtual void Info()
            {
                MessageBox.Show("Info Person");
            }
   
    }
}
