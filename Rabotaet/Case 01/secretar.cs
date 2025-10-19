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
    public partial class secretar : Form
    {
        DBConnection DB = new DBConnection();
        public secretar()
        {
            InitializeComponent();
            DB.OpenConnection();
            LoadStudetns();
            Loadpassportdepartment();
            LoadCities();
            loadgroup();
            LoadUser(User.Id); 
            UpdateDateTime();


            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            timer1.Start();

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox3.SelectedIndex == -1)
            {
                
                return;
            }

            string selectedStudentFullName = comboBox3.Text;
            string selectedStudentSurname = selectedStudentFullName.Split(' ')[0];
            string selectedStudentName = selectedStudentFullName.Split(' ')[1];

            try
            {
                string q = $"Select * from logpass where usersid = (Select idusers from users where usersSurname ='{selectedStudentSurname}' and usersName = '{selectedStudentName}' LIMIT 1)";
                MySqlCommand cmd = new MySqlCommand(q, DB.Get());
                MySqlDataReader Reader = cmd.ExecuteReader();
                while (Reader.Read())
                {
                    textBox6.Text = Reader.GetString(1);
                    textBox7.Text = Reader.GetString(2);
                }
                Reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadStudetns()
        {
            comboBox3.Items.Clear();
            List<string> studentNames = new List<string>();
            string q = $"SELECT * FROM students_view";
            MySqlCommand cmd = new MySqlCommand(q, DB.Get());
            MySqlDataReader mySqlDataReader = cmd.ExecuteReader();

            while (mySqlDataReader.Read())
            {
                string fullName = $"{mySqlDataReader.GetString(1)} {mySqlDataReader.GetString(2)} {mySqlDataReader.GetString(3)}";
                studentNames.Add(fullName);
            }

            studentNames.Sort();

            foreach (string name in studentNames)
            {
                comboBox3.Items.Add(name);
            }
            mySqlDataReader.Close();
        }
        private void Loadpassportdepartment()
        {
            string q = $"SELECT * FROM passportdepartment";
            MySqlCommand cmd = new MySqlCommand(q, DB.Get());
            MySqlDataReader mySqlDataReader = cmd.ExecuteReader();
            while (mySqlDataReader.Read())
            {
                comboBox1.Items.Add(mySqlDataReader[1]);
            }
            mySqlDataReader.Close();
        }
        private void LoadCities()
        {
            string q = $"SELECT * FROM cities";
            MySqlCommand cmd = new MySqlCommand(q, DB.Get());
            MySqlDataReader mySqlDataReader = cmd.ExecuteReader();
            while (mySqlDataReader.Read())
            {
                comboBox2.Items.Add(mySqlDataReader[1]);
            }
            mySqlDataReader.Close();
        }

        private void loadgroup()
        {
            string q = $"SELECT * FROM `groups`";
            MySqlCommand cmd = new MySqlCommand(q, DB.Get());
            MySqlDataReader mySqlDataReader = cmd.ExecuteReader();
            while (mySqlDataReader.Read())
            {
                comboBox4.Items.Add(mySqlDataReader[1]);
            }
            mySqlDataReader.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
          
            DialogResult result = MessageBox.Show("Вы уверены, что хотите обновить данные студента?", "Подтверждение обновления данных", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

           
            if (result == DialogResult.Yes)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                        string.IsNullOrWhiteSpace(textBox2.Text) ||
                        string.IsNullOrWhiteSpace(textBox3.Text) ||
                        string.IsNullOrWhiteSpace(textBox4.Text) ||
                        string.IsNullOrWhiteSpace(textBox5.Text) ||
                        string.IsNullOrWhiteSpace(textBox6.Text) ||
                        string.IsNullOrWhiteSpace(textBox7.Text) ||
                        comboBox1.SelectedIndex == -1 ||
                        comboBox2.SelectedIndex == -1 ||
                        comboBox3.SelectedIndex == -1 ||
                        comboBox4.SelectedIndex == -1)
                    {
                        MessageBox.Show("Заполните все поля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string q = $"update users set usersSurname = '{textBox1.Text}', usersName = '{textBox2.Text}', usersLastName='{textBox3.Text}', passportSeries = '{textBox4.Text}',passportNumber = '{textBox5.Text}',passportDepartmentid = {comboBox1.SelectedIndex + 1}, cityid = {comboBox2.SelectedIndex + 1} where usersSurname ='{comboBox3.Text.Split(' ')[0]}' and usersName = '{comboBox3.Text.Split(' ')[1]}'";
                    MySqlCommand cmd = new MySqlCommand(q, DB.Get());
                    cmd.ExecuteNonQuery();

                    q = $"update logpass set logpassLogin = '{textBox6.Text}', logpassPass = '{textBox7.Text}' where usersid = (Select idusers from users where usersSurname ='{comboBox3.Text.Split(' ')[0]}' and usersName = '{comboBox3.Text.Split(' ')[1]}')";
                    cmd = new MySqlCommand(q, DB.Get());
                    cmd.ExecuteNonQuery();

                    q = $"update grouptostudent set groupid = {comboBox4.SelectedIndex + 1} where studentid = (Select idusers from users where usersSurname ='{comboBox3.Text.Split(' ')[0]}' and usersName = '{comboBox3.Text.Split(' ')[1]}')";
                    cmd = new MySqlCommand(q, DB.Get());
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Успешно!", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
         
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

        private void secretar_Load(object sender, EventArgs e)
        {

            label12.Text = "Вы зашли под пользователем:";


        }
        private void LoadUser(int id)
        {
            string q = $"Select * from users where idusers = {id}";
            MySqlCommand cmd = new MySqlCommand(q, DB.Get());
            MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                label1.Text = reader.GetString(1) + " " + reader.GetString(2) + " " + reader.GetString(3);
            }
            reader.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Profile profile = new Profile();
            profile.Show();
            this.Hide();
            DB.CloseConnection();
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private const string PasswordCh = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
        private const string LoginCh = "abcdefghijklmnopqrstuvwxyz1234567890"; private Random rnd = new Random();

        private void button4_Click(object sender, EventArgs e)
        {
            string login = GenerateLogin();

            string password = GeneratePassword();

            textBox6.Text = login;

            textBox7.Text = password;
        }
        private string GenerateLogin()
        {
            string prefix = textBox1.Text.Length >= 2 ? textBox1.Text.Substring(0, 2) : "";

            int length = rnd.Next(5, 13);
            string login = "";


            login += prefix;


            for (int i = prefix.Length; i < length; i++)
            {
                int index = rnd.Next(LoginCh.Length);
                login += LoginCh[index];
            }

            return login;
        }

        private string GeneratePassword()
        {
            string prefix = textBox2.Text.Length >= 2 ? textBox2.Text.Substring(0, 2) : "";

            int length = rnd.Next(5, 14);
            string password = "";


            password += prefix;


            for (int i = prefix.Length; i < length; i++)
            {
                int index = rnd.Next(PasswordCh.Length);
                password += PasswordCh[index];
            }

            return password;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            UpdateDateTime();
        }
        private void UpdateDateTime()
        {
            DateTime currentDateTime = DateTime.Now;
            label14.Text = currentDateTime.ToLongDateString();
            label13.Text = currentDateTime.ToLongTimeString();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить выбранного студента?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    if (comboBox3.SelectedIndex == -1)
                    {
                        MessageBox.Show("Выберите студента для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string[] selectedStudentNames = comboBox3.Text.Split(' ');
                    string selectedStudentSurname = selectedStudentNames[0];
                    string selectedStudentFirstName = selectedStudentNames[1];

                    string getUserIdQuery = $"SELECT idusers FROM users WHERE usersSurname = '{selectedStudentSurname}' AND usersName = '{selectedStudentFirstName}'";
                    MySqlCommand getUserIdCmd = new MySqlCommand(getUserIdQuery, DB.Get());
                    int userId = Convert.ToInt32(getUserIdCmd.ExecuteScalar());

                    string deleteGroupToStudentQuery = $"DELETE FROM grouptostudent WHERE studentid = {userId}";
                    MySqlCommand deleteGroupToStudentCmd = new MySqlCommand(deleteGroupToStudentQuery, DB.Get());
                    deleteGroupToStudentCmd.ExecuteNonQuery();

                    string deleteLogPassQuery = $"DELETE FROM logpass WHERE usersid = {userId}";
                    MySqlCommand deleteLogPassCmd = new MySqlCommand(deleteLogPassQuery, DB.Get());
                    deleteLogPassCmd.ExecuteNonQuery();

                   
                    string deleteUserQuery = $"DELETE FROM users WHERE idusers = {userId}";
                    MySqlCommand deleteUserCmd = new MySqlCommand(deleteUserQuery, DB.Get());
                    int rowsAffected = deleteUserCmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Студент успешно удален.", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadStudetns();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось удалить студента.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void secretar_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
