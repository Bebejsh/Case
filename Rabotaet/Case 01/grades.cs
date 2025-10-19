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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Case_01
{
   
    public partial class grades : Form
    {
        int iddisciplines;
        int idstudents;
        int lecturetype;
        string fio;
        string name;
        DBConnection DB = new DBConnection();
        public grades()
        {
            DB.OpenConnection();
            InitializeComponent();
            loaddistiplins();
            LoadUser(User.Id);
            loadgrupp();
            loadlectureType();
            UpdateDateTime();
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "dd/MM/yyyy";
            dateTimePicker1.MaxDate = DateTime.Now.Date;
            DateTime minDate = new DateTime(DateTime.Today.Year - 1, 9, 1);
            dateTimePicker1.MinDate = minDate;
            dateTimePicker1.ShowUpDown = false;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            timer1.Start();

        }
        private void loadlectureType()
        {
            string q = "SELECT * FROM lecturetype;";
            MySqlCommand cmd = new MySqlCommand(q, DB.Get());
            MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                comboBox5.Items.Add(reader.GetString(1));
            }
            reader.Close();

        }
        private void loadgrupp()
        {
            string q = "SELECT * FROM pr2214_case.groups;";
            MySqlCommand cmd = new MySqlCommand(q, DB.Get());
            MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                comboBox2.Items.Add(reader.GetString(1));
            }
            reader.Close();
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
        private void loaddistiplins()
        {
            string q = $"select * from disciplines where teacherid = {User.Id}";
            MySqlCommand cmd = new MySqlCommand(q, DB.Get());
            MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                comboBox1.Items.Add(reader.GetString(1));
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
                comboBox3.Items.Add(mySqlDataReader.GetString(1) + " "+mySqlDataReader.GetString(2)+" "+mySqlDataReader.GetString(3));
            }
            mySqlDataReader.Close();
        }

        private void comboBox2_MouseUp(object sender, MouseEventArgs e)
        {
           
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadStudetns();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string q = $"Select * from disciplines where disciplineName ='{comboBox1.Text}'";
            MySqlCommand cmd = new MySqlCommand( q, DB.Get());
            MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read()) { iddisciplines = Convert.ToInt32(reader[0]); } reader.Close();

            fio = comboBox3.Text.Split(' ')[0];
            name = comboBox3.Text.Split(' ')[1];

            q = $"Select * from users where usersSurname ='{fio}' and usersName = '{name}'";
            cmd = new MySqlCommand(q, DB.Get());
            reader = cmd.ExecuteReader();
            while (reader.Read()) { idstudents = Convert.ToInt32(reader[0]); }
            reader.Close();

            q = $"Select * from lecturetype where lectureTypeName ='{comboBox5.Text}'";
            cmd = new MySqlCommand(q, DB.Get());
            reader = cmd.ExecuteReader();
            while (reader.Read()) { lecturetype = Convert.ToInt32(reader[0]); }
            reader.Close();

            q = $"Select * from grades_view where usersSurname ='{comboBox3.Text.Split(' ')[0]}' and usersName = '{comboBox3.Text.Split(' ')[1]}' and disciplineName = '{comboBox1.Text}' and lectureTypeName = '{comboBox5.Text}'";
            cmd = new MySqlCommand(q, DB.Get());
            reader = cmd.ExecuteReader();
            int gradeId = 0;
            if (reader.Read())
            {
                gradeId = Convert.ToInt32(reader["idgrades"]); 
            }

            reader.Close();

            if (gradeId != 0)
            {
                q = $"update grades set grade = '{comboBox4.Text}' where idgrades = {gradeId}";
                cmd = new MySqlCommand(q, DB.Get());
                cmd.ExecuteNonQuery();
            }
            else
            {
                q = $"insert into grades (disciplineid, studentid, grade, gradeDate, lectureTypeid) values ({iddisciplines}, {idstudents}, {comboBox4.Text}, '{dateTimePicker1.Value.ToString("yyyy-MM-dd")}', {lecturetype})";
                cmd = new MySqlCommand(q, DB.Get());
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Успешно!");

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

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Вернуться назад на страницу?",
            "Подтверждение",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Osnova osnova = new Osnova();
                osnova.Show();
                this.Hide();
                DB.CloseConnection();
            }
        }

        private void grades_Load(object sender, EventArgs e)
        {

        }

        private void grades_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
