using System;
using System.Windows.Forms;

namespace BELAJARUTSPBO2
{
    // ABSTRACT CLASS
    abstract class User
    {
        public abstract void Login();
    }

    // INHERITANCE + POLYMORPHISM
    class Admin : User
    {
        public override void Login()
        {
            MessageBox.Show("Admin berhasil login");
        }
    }

    public partial class user : Form
    {
        public user()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "admin" &&
                textBox2.Text == "123")
            {
                Admin a = new Admin();
                a.Login();
            }
            else
            {
                MessageBox.Show("Username atau password salah");
            }
        }
    }
}