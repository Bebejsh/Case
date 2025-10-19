using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.Odbc;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Case_01
{
    public partial class Profile : Form
    {
        private int currentPage = 1;
        private int pageSize = 15;
        private List<List<string>> rowData = new List<List<string>>();
        DBConnection DB = new DBConnection();
        public Profile()
        {
            InitializeComponent();




           
            LoadGroupsIntoComboBox();
            InitializeTableLayout();
            LoadPassportDepartmentsIntoComboBox();
            LoadCitiesIntoComboBox();

            UpdateDateTime();


            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            timer1.Start();


        }
        private void InitializeTableLayout()
        {

            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.RowStyles.Clear();
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20)); 

            panel1.Controls.Add(tableLayoutPanel1);
        }

        private void LoadGroupsIntoComboBox()
        {
            DB.OpenConnection();

            string query = "SELECT idgroups, groupName FROM `groups`";
            MySqlCommand command = new MySqlCommand(query, DB.Get());
            MySqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                int groupId = reader.GetInt32(0);
                string groupName = reader.GetString(1);
                comboBox1.Items.Add($"{groupName}");
            }

            DB.CloseConnection();
        }
        private void Profile_Load(object sender, EventArgs e)
        {
            if (comboBox1.Items.Count > 0)
            {
                comboBox1.SelectedIndex = 0; 
            }
            if (comboBox2.Items.Count > 0)
            {
                comboBox2.SelectedIndex = 0;
            }
            if (comboBox3.Items.Count > 0)
            {
                comboBox3.SelectedIndex = 0;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }
        private const string PasswordCh = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890"; 
        private const string LoginCh = "abcdefghijklmnopqrstuvwxyz1234567890";   private Random rnd = new Random();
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

        
   
private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentPage = 1;
            PrepareTableData();

        }
        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void PrepareTableData()
        {
            rowData.Clear();

            if (DB.Get().State != ConnectionState.Open) 
            {
                DB.OpenConnection();
            }

            string query = "SELECT u.usersSurname, u.usersName, u.usersLastName, " +
               "u.passportSeries, u.passportNumber, pd.passportdepartmentName, c.cityName, lp.logpassLogin, lp.logpassPass " +
               "FROM grouptostudent gt " +
               "JOIN users u ON gt.studentid = u.idusers " +
               "JOIN passportdepartment pd ON u.passportDepartmentid = pd.idpassportdepartment " +
               "JOIN cities c ON u.cityid = c.idcities " +
               "JOIN logpass lp ON u.idusers = lp.usersid " +
               "WHERE gt.groupid = @selectedGroupId AND u.roleid = 1";

            MySqlCommand command = new MySqlCommand(query, DB.Get());
            command.Parameters.AddWithValue("@selectedGroupId", comboBox1.SelectedIndex + 1);

            using (MySqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    List<string> rowValues = new List<string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        rowValues.Add(reader[i].ToString());
                    }
                    rowData.Add(rowValues);
                }
            }

            DB.CloseConnection(); 

            UpdateTableLayout();
        }
        private void UpdateTableLayout()
        {
            tableLayoutPanel1.Controls.Clear();
            tableLayoutPanel1.RowCount = 1;

            int startIndex = (currentPage - 1) * pageSize;
            int endIndex = Math.Min(startIndex + pageSize, rowData.Count);

            for (int i = startIndex; i < endIndex; i++)
            {
                for (int j = 0; j < rowData[i].Count; j++)
                {
                    Label label = new Label();
                    label.Text = rowData[i][j];
                    tableLayoutPanel1.Controls.Add(label, j, tableLayoutPanel1.RowCount - 1);
                }
                tableLayoutPanel1.RowCount++;
            }
        }
        private void buttonPrev_Click(object sender, EventArgs e)
        {
           
        }

        private void buttonNext_Click(object sender, EventArgs e)
        {
        }
        private void vScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {
          
        }

        private void button6_Click(object sender, EventArgs e)
        {

            if (currentPage < Math.Ceiling((double)rowData.Count / pageSize))
            {
                currentPage++;
                UpdateTableLayout();
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                UpdateTableLayout();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text) || string.IsNullOrEmpty(textBox3.Text) || string.IsNullOrEmpty(textBox4.Text) || string.IsNullOrEmpty(textBox5.Text) || string.IsNullOrEmpty(textBox6.Text) || string.IsNullOrEmpty(textBox7.Text) || comboBox2.SelectedItem == null || comboBox3.SelectedItem == null)
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }
            string surname = textBox1.Text;
            string name = textBox2.Text;
            string lastname = textBox3.Text;
            string series = textBox4.Text;
            string number = textBox5.Text;
            string login = textBox6.Text;
            string password = textBox7.Text;

            try
            {
                DB.OpenConnection();

                string selectedPassportDepartment = comboBox2.SelectedItem.ToString();
                string query = "SELECT idpassportdepartment FROM passportdepartment WHERE passportdepartmentName = @PassportDepartment";
                MySqlCommand command = new MySqlCommand(query, DB.Get());
                command.Parameters.AddWithValue("@PassportDepartment", selectedPassportDepartment);
                int passportDepartmentId = Convert.ToInt32(command.ExecuteScalar());

                string selectedCity = comboBox3.SelectedItem.ToString();
                query = "SELECT idcities FROM cities WHERE cityName = @City";
                command = new MySqlCommand(query, DB.Get());
                command.Parameters.AddWithValue("@City", selectedCity);
                int cityId = Convert.ToInt32(command.ExecuteScalar());

                string selectedGroup = comboBox1.SelectedItem.ToString();
                query = "SELECT idgroups FROM `groups` WHERE groupName = @Group";
                command = new MySqlCommand(query, DB.Get());
                command.Parameters.AddWithValue("@Group", selectedGroup);
                int groupId = Convert.ToInt32(command.ExecuteScalar());

                query = "INSERT INTO users (usersSurname, usersName, usersLastName, passportSeries, passportNumber, roleid, passportDepartmentid, cityid) " +
                        "VALUES (@Surname, @Name, @Lastname, @Series, @Number, 1, @DepartmentId, @CityId)";
                command = new MySqlCommand(query, DB.Get());
                command.Parameters.AddWithValue("@Surname", surname);
                command.Parameters.AddWithValue("@Name", name);
                command.Parameters.AddWithValue("@Lastname", lastname);
                command.Parameters.AddWithValue("@Series", series);
                command.Parameters.AddWithValue("@Number", number);
                command.Parameters.AddWithValue("@DepartmentId", passportDepartmentId);
                command.Parameters.AddWithValue("@CityId", cityId);

                int rowsAffected = command.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    long userId = command.LastInsertedId;

                    query = "INSERT INTO logpass (logpassLogin, logpassPass, usersid) VALUES (@Login, @Password, @UserId)";
                    command = new MySqlCommand(query, DB.Get());
                    command.Parameters.AddWithValue("@Login", login);
                    command.Parameters.AddWithValue("@Password", password);
                    command.Parameters.AddWithValue("@UserId", userId);

                    rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        query = "INSERT INTO grouptostudent (groupid, studentid) VALUES (@GroupId, @UserId)";
                        command = new MySqlCommand(query, DB.Get());
                        command.Parameters.AddWithValue("@GroupId", groupId);
                        command.Parameters.AddWithValue("@UserId", userId);
                        command.ExecuteNonQuery();

                        MessageBox.Show("Данные успешно добавлены в таблицу.");

                        textBox1.Clear();
                        textBox2.Clear();
                        textBox3.Clear();
                        textBox4.Clear();
                        textBox5.Clear();
                        textBox6.Clear();
                        textBox7.Clear();
                        
                        comboBox2.SelectedIndex = 0;
                        comboBox3.SelectedIndex = 0;

                        currentPage = (int)Math.Ceiling((double)rowData.Count / pageSize);
                        UpdateTableLayout(); PrepareTableData();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при добавлении логина и пароля в таблицу.");
                    }
                }
                else
                {
                    MessageBox.Show("Ошибка при добавлении данных пользователя в таблицу.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
            finally
            {
                DB.CloseConnection();
            }
        }


        private void LoadPassportDepartmentsIntoComboBox()
        {
            comboBox2.Items.Clear();

            DB.OpenConnection();

            string query = "SELECT passportdepartmentName FROM passportdepartment";
            MySqlCommand command = new MySqlCommand(query, DB.Get());
            MySqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                string departmentName = reader.GetString(0);
                comboBox2.Items.Add(departmentName);
            }

            DB.CloseConnection();
        }

        private void LoadCitiesIntoComboBox()
        {
            comboBox3.Items.Clear(); 

            DB.OpenConnection();

            string query = "SELECT cityName FROM cities";
            MySqlCommand command = new MySqlCommand(query, DB.Get());
            MySqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                string cityName = reader.GetString(0);
                comboBox3.Items.Add(cityName);
            }

            DB.CloseConnection();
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
            DialogResult result = MessageBox.Show(
          "Вернуться назад на страницу?",
          "Подтверждение",
          MessageBoxButtons.YesNo,
          MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                secretar secretar = new secretar();
                secretar.Show();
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
            label11.Text = currentDateTime.ToLongDateString();
            label1.Text = currentDateTime.ToLongTimeString();
        }

        private void Profile_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
    }

 

