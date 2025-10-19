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
using Case_01;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Common;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;

namespace Case_01
{
    public partial class Form1 : Form
    {

        private bool textClear1 = false;
        private bool textClear2 = false;
        private DBConnection dbManager = new DBConnection();






        public Form1()
        {
            InitializeComponent();
            dbManager.OpenConnection();




        }

        private void Form1_Load(object sender, EventArgs e)
        {
  
        }

        private void textBox1_Click(object sender, EventArgs e)
        {
            if (!textClear1)
            {   textBox1.Text = "";
                textBox1.ForeColor = Color.Black;
                textBox1.Font = new Font(textBox1.Font.FontFamily, 12);
                textClear1 = true;
            }
        }

        private void textBox2_Click(object sender, EventArgs e)
        {
            if (!textClear2)
            {   textBox2.Text = "";
                 textBox2.ForeColor = Color.Black;
                 textBox2.Font = new Font(textBox2.Font.FontFamily, 12);
                 textBox2.UseSystemPasswordChar = true;
                 textClear2 = true;
            }
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            pictureBox1.Image = Image.FromFile(@"C:\Users\kab511students\Desktop\Оно работает\Case 01\Resources\close.png");
            textBox2.UseSystemPasswordChar = false;

        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {   
            pictureBox1.Image = Image.FromFile(@"C:\Users\kab511students\Desktop\Оно работает\Case 01\Resources\open.png");
            textBox2.UseSystemPasswordChar = true;

        }

        private void textBox1_MouseUp(object sender, MouseEventArgs e)
        {
          

        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
         



        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text;
            string password = textBox2.Text;

            string query = $"SELECT * FROM logpass WHERE logpassLogin = '{login}' AND logpassPass = '{password}'";
            MySqlCommand command = new MySqlCommand(query, dbManager.Get());
            MySqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                User.Id = Convert.ToInt32(reader["usersid"]);
                query = $"SELECT * FROM users WHERE idusers = {User.Id}";
                reader.Close();
                command = new MySqlCommand(query, dbManager.Get());
                reader = command.ExecuteReader();

                if (reader.Read())
                {
                    User.Role = Convert.ToInt32(reader["roleid"]);
                    User.FirstName = reader["usersName"].ToString();
                    User.LastName = reader["usersLastName"].ToString();
                    User.SecondName = reader["usersSurname"].ToString();

                    switch (User.Role)
                    {
                        case 1:
                            Student studentsForm = new Student();
                            studentsForm.Show();
                            this.Hide();
                            break;
                        case 2:
                            Osnova osnovaForm = new Osnova();
                            osnovaForm.Show();
                            this.Hide();
                            break;
                        case 3:
                            Zaved zavedForm = new Zaved();
                            zavedForm.Show();
                            this.Hide();
                            break;
                        case 4:
                            secretar secretarForm = new secretar();
                            secretarForm.Show();
                            this.Hide();
                            break;
                        default:
                            MessageBox.Show("Недопустимое значение roleid");
                            break;
                    }
                }
                else
                {
                    MessageBox.Show("Пользователь не найден");
                }
            }
            else
            {
                MessageBox.Show("Неправильный логин или пароль");
            }

            reader.Close();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }

}
        





