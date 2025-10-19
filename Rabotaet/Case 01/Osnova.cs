using MySql.Data.MySqlClient;
using Mysqlx.Crud;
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
    public partial class Osnova : Form
    {
        DBConnection DB = new DBConnection();
        public Osnova()
        {
            InitializeComponent();
            DB.OpenConnection();
            LoadUser(User.Id);
          // loadtable();
           
            loaddistiplins();
            
            UpdateDateTime();
          

            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            timer1.Start();
            FillGroupComboBox();

            LoadLectureTypes();
            comboBox1.SelectedIndex = 0;
            comboBox4.SelectedIndex = 0; 
            comboBox3.SelectedIndex = 0;
        }

        private void Osnova_Load(object sender, EventArgs e)
        {
            label1.Text = "Вы зашли под пользователем:";









        }
        private void LoadLectureTypes()
        {
            string q = "SELECT lectureTypeName FROM lecturetype";

            MySqlCommand cmd = new MySqlCommand(q, DB.Get());
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                comboBox3.Items.Add(reader.GetString(0));
            }

            reader.Close();
        }
        private void LoadUser(int id)
        {
            string q = $"Select * from users where idusers = {id}";
            MySqlCommand cmd = new MySqlCommand(q,DB.Get());
            MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read()) 
            {
                label2.Text = reader.GetString(1)+" "+reader.GetString(2)+" "+reader.GetString(3);
            }
            reader.Close();
        }
       
        private void loaddistiplins()
        {
            int userId = User.Id;
            string q = $@"
             SELECT d.disciplineName 
             FROM disciplines d 
             JOIN users u ON d.teacherid = u.idusers 
             WHERE u.idusers = {userId} AND u.roleid = 2";

            MySqlCommand cmd = new MySqlCommand(q, DB.Get());
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                comboBox1.Items.Add(reader.GetString(0));
            }

            reader.Close();
        }
     

        private void Gradeates()
        {





        }

        private void button1_Click(object sender, EventArgs e)
        {
            grades thridform = new grades();
            thridform.Show();
            this.Hide();
            DB.CloseConnection();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Zaved zaved = new Zaved();
            zaved.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
          
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Student student = new Student();
            student.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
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
            label3.Text = currentDateTime.ToLongDateString();
            label4.Text = currentDateTime.ToLongTimeString();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            secretar secretar = new secretar();
            secretar.Show();
            this.Hide();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Osnova_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDataGridView();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDataGridView();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDataGridView();
        }



        private void FillGroupComboBox()
        {
            comboBox4.Items.Clear();

            string q = "SELECT groupName FROM `groups`";

            MySqlCommand cmd = new MySqlCommand(q, DB.Get());
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                comboBox4.Items.Add(reader.GetString(0));
            }

            reader.Close();
        }
        private void UpdateDataGridView()
        {
            if (comboBox1.SelectedItem == null || comboBox4.SelectedItem == null || comboBox3.SelectedItem == null)
            {
                return;
            }

            string selectedDiscipline = comboBox1.SelectedItem.ToString();
            int selectedGroup = comboBox4.SelectedIndex + 1;
            string selectedLectureType = comboBox3.SelectedItem.ToString();

            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("Surname", "Фамилия");
            dataGridView1.Columns.Add("Name", "Имя");
            dataGridView1.Columns.Add("LastName", "Отчество");
            dataGridView1.Columns.Add("grade", "Оценка");
            dataGridView1.Columns.Add("gradeDate", "Дата оценки");
            dataGridView1.Columns.Add("lectureType", "Тип лекции");

            string q = $@"
            SELECT u.usersSurname, u.usersName, u.usersLastName, g.grade, g.gradeDate, 
              CASE g.lectureTypeid
            WHEN 1 THEN 'Лекция'
            WHEN 2 THEN 'Практика'
            WHEN 3 THEN 'Экзамен'
        
             END AS lectureType
            FROM users u
            JOIN grades g ON g.studentid = u.idusers
            JOIN disciplines d ON g.disciplineid = d.iddisciplines
            JOIN grouptostudent gs ON u.idusers = gs.studentid
            WHERE d.disciplineName = '{selectedDiscipline}' AND gs.groupid = {selectedGroup} AND 
            g.lectureTypeid = (SELECT idlecturetype FROM lecturetype WHERE lectureTypeName = '{selectedLectureType}')";

            MySqlCommand cmd = new MySqlCommand(q, DB.Get());
            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                dataGridView1.Rows.Add(reader.GetString(0), reader.GetString(1), reader.GetString(2), reader.GetInt32(3), reader.GetDateTime(4).ToShortDateString(), reader.GetString(5));
            }

            reader.Close();
        }

    }
}
