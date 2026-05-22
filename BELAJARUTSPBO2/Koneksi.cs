using MySql.Data.MySqlClient;

namespace BELAJARUTSPBO2
{
    class Koneksi
    {
        public static MySqlConnection GetConn()
        {
            string connString =
            "server=localhost;database=db_perpustakaan;uid=root;pwd=;";

            MySqlConnection conn =
            new MySqlConnection(connString);

            return conn;
        }
    }
}