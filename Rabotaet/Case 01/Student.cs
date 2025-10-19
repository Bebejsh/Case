using Case_01;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Case_01
{
    public partial class Student : Form
    {
        DBConnection DB = new DBConnection();
        public Student()
        {
            InitializeComponent();
            DB.OpenConnection();
            loaddistiplins();
            LoadUser(User.Id);
            UpdateDateTime();


            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            timer1.Start();

        }
        private void loaddistiplins()
        {
            string q = $"select * from disciplines";
            MySqlCommand cmd = new MySqlCommand(q, DB.Get());
            MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                comboBox1.Items.Add(reader.GetString(1));
            }
            reader.Close();

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string q = $"Select * from grades_view where disciplineName = '{comboBox1.Text}' and usersSurname = '{User.SecondName}' and usersName = '{User.FirstName}'";
            MySqlCommand cmd = new MySqlCommand(q, DB.Get());
            MySqlDataAdapter Adapter = new MySqlDataAdapter(cmd);
            DataTable dataTable = new DataTable();
            Adapter.Fill(dataTable);
            dataGridView1.DataSource = dataTable;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
    "Вы действительно хотите выйти?",
    "Подтверждение выхода",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    Form1 form1 = new Form1();
                    form1.Show();
                    this.Hide();
                    DB.CloseConnection();
                }

        }

        private void button2_Click(object sender, EventArgs e)
        {
          
        }

        private void Student_Load(object sender, EventArgs e)
        {

            label1.Text = "Вы зашли под пользователем:";


        }
        private void LoadUser(int id)
        {
            string q = $"Select * from users where idusers = {id}";
            MySqlCommand cmd = new MySqlCommand(q, DB.Get());
            MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                label2.Text = reader.GetString(1) + " " + reader.GetString(2) + " " + reader.GetString(3);
            }
            reader.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            UpdateDateTime();
        }
        private void UpdateDateTime()
        {
            DateTime currentDateTime = DateTime.Now;
            label6.Text = currentDateTime.ToLongDateString();
            label5.Text = currentDateTime.ToLongTimeString();
        }

        private void Student_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }

}
