using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Manajemen_Persediaan_untuk_Toko_Kecil
{
    class Database
    {
        private static string connString =
        @"Data Source=LaptopDika\SQLEXPRESS;
      Initial Catalog=ManajemenPersediaan;
      Integrated Security=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connString);
        }
    }
}
