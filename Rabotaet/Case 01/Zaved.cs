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
    public partial class Zaved : Form
    {
        DBConnection DB = new DBConnection();
        public Zaved()
        {
            InitializeComponent();
            DB.OpenConnection();
            loadgrupp();
            comboBox2.SelectedIndex = 0;
            comboBox1.SelectedIndex = 0;
            LoadUser(User.Id); 
            UpdateDateTime();


            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            timer1.Start();

        }
        private void loadgrupp()
        {
            string q = "SELECT * FROM `groups`;";
            MySqlCommand cmd = new MySqlCommand(q, DB.Get());
            MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                comboBox2.Items.Add(reader.GetString(1));
            }
            reader.Close();
        }
        private void LoadStudetns()
        {
            comboBox3.Items.Clear();
            string selectedGroup = comboBox2.Text;
            string q = $"SELECT * FROM students_view WHERE groupName = '{selectedGroup}'";
            MySqlCommand cmd = new MySqlCommand(q, DB.Get());
            MySqlDataReader mySqlDataReader = cmd.ExecuteReader();
            while (mySqlDataReader.Read())
            {
                comboBox3.Items.Add(mySqlDataReader.GetString(1) + " " + mySqlDataReader.GetString(2) + " " + mySqlDataReader.GetString(3));
            }
            mySqlDataReader.Close();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadStudetns();
            comboBox3.SelectedIndex = 0;

            double group = 0;
            int kolforgroup = 0;
            

            string q = $"Select * from grades_view where lectureTypeName != 'Экзамен' and groupName = '{comboBox2.Text}'";
            MySqlCommand cmd = new MySqlCommand(q, DB.Get());
            MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                group += Convert.ToDouble(reader[6]);
                kolforgroup++;
            }
            reader.Close();
            label1.Text = (group / kolforgroup).ToString();
            
            if (comboBox1.SelectedIndex == 0)
            {
                q = $"Select * from students_view where groupName = '{comboBox2.Text}'";
                cmd = new MySqlCommand(q, DB.Get());
                MySqlDataAdapter Adapter = new MySqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();
                Adapter.Fill(dataTable);
                dataGridView1.DataSource = dataTable;
            }
            else if(comboBox1.SelectedIndex == 2)
            {
                q = $"Select * from grades_view where groupName = '{comboBox2.Text}'";
                cmd = new MySqlCommand(q, DB.Get());
                MySqlDataAdapter Adapter = new MySqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();
                Adapter.Fill(dataTable);
                dataGridView1.DataSource = dataTable;
            }
            else if(comboBox1.SelectedIndex == 3)
            {
                q = $"Select * from grades_view where groupName = '{comboBox2.Text}' and lectureTypeName = 'Экзамен'";
                cmd = new MySqlCommand(q, DB.Get());
                MySqlDataAdapter Adapter = new MySqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();
                Adapter.Fill(dataTable);
                dataGridView1.DataSource = dataTable;

            }
            else
            {

            }
            
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBox1.SelectedIndex)
            {
                case 0:
                    string q = $"Select * from students_view where groupName = '{comboBox2.Text}'";
                    MySqlCommand cmd = new MySqlCommand(q, DB.Get());
                    MySqlDataAdapter Adapter = new MySqlDataAdapter(cmd);
                    DataTable dataTable = new DataTable();
                    Adapter.Fill(dataTable);
                    dataGridView1.DataSource = dataTable;
                    break;
                case 1:
                    q = $"Select * from grades_view where usersSurname = '{comboBox3.Text.Split(' ')[0]}' and usersName = '{comboBox3.Text.Split(' ')[1]}'";
                    cmd = new MySqlCommand(q, DB.Get());
                    Adapter = new MySqlDataAdapter(cmd);
                    dataTable = new DataTable();
                    Adapter.Fill(dataTable);
                    dataGridView1.DataSource = dataTable;
                    break;
                case 2:
                    q = $"Select * from grades_view where groupName = '{comboBox2.Text}'";
                    cmd = new MySqlCommand(q, DB.Get());
                    Adapter = new MySqlDataAdapter(cmd);
                    dataTable = new DataTable();
                    Adapter.Fill(dataTable);
                    dataGridView1.DataSource = dataTable;
                    break;
                case 3:
                    q = $"Select * from grades_view where groupName = '{comboBox2.Text}' and lectureTypeName = 'Экзамен'";
                    cmd = new MySqlCommand(q, DB.Get());
                    Adapter = new MySqlDataAdapter(cmd);
                    dataTable = new DataTable();
                    Adapter.Fill(dataTable);
                    dataGridView1.DataSource = dataTable;
                    break;
            }
        }

        private void Zaved_Load(object sender, EventArgs e)
        {
            
            double groups = 0;
            int kolforgroups = 0;

            for (int i = 1; i <= comboBox2.Items.Count;i++)
            {
                double group = 0;
                int kolforgroup = 0;
                string q = $"Select * from grades_view where lectureTypeName != 'Экзамен' and groupName = 'Группа {i}'";
                MySqlCommand cmd = new MySqlCommand(q, DB.Get());
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    group += Convert.ToDouble(reader[6]);
                    kolforgroup++;
                }
                reader.Close();
                groups += group / kolforgroup;
                kolforgroups++;
            }
            label2.Text = Math.Round((groups / kolforgroups),2).ToString();

            label4.Text = "Вы зашли под пользователем:";


        }
        private void LoadUser(int id)
        {
            string q = $"Select * from users where idusers = {id}";
            MySqlCommand cmd = new MySqlCommand(q, DB.Get());
            MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                label3.Text = reader.GetString(1) + " " + reader.GetString(2) + " " + reader.GetString(3);
            }
            reader.Close();
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 1)
            {
                 string q = $"Select * from grades_view where usersSurname = '{comboBox3.Text.Split(' ')[0]}' and usersName = '{comboBox3.Text.Split(' ')[1]}'";
                MySqlCommand cmd = new MySqlCommand(q, DB.Get());
                MySqlDataAdapter Adapter = new MySqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();
                Adapter.Fill(dataTable);
                dataGridView1.DataSource = dataTable;
            }
            else { }
            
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

        private void Zaved_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
