using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;


namespace Case_01
{
    public class DBConnection
    {

        MySqlConnection connection = new MySqlConnection("server=localhost; port=3306; username=root;password=root;database=pr2214_case");
        public MySqlCommand command;


        public void OpenConnection()
        {
            try
            {
                connection.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show ("Ошибка открытия соединения с базой данных: " + ex.Message);  
            }
        }

        public void CloseConnection()
        {
            try
            {
                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка закрытия соединения с базой данных: " + ex.Message);
            }
        }
        public MySqlConnection Get()
        {
            return connection;
        }

       

    }
    






}
