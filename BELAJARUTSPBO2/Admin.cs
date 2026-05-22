using System;
using System.Windows.Forms;

namespace BELAJAR_UTS_PBO_PERPUSTAKAANAPP
{
    class Admin : User
    {
        public override void Login()
        {
            MessageBox.Show("Admin berhasil login");
        }
    }
}