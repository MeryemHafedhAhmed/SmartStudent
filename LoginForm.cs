using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace SmartStudent
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            lblForgotPassword.Click += lblForgotPassword_Click;


        }

        private void lblBrand_Click(object sender, EventArgs e)
        {



        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {

        }

        private void lblUsername_Click(object sender, EventArgs e)
        {

        }

        private void lblNoAccount_Click(object sender, EventArgs e)
        {

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void lblRegister_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.Show();
            this.Hide();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }

            try
            {
                using (SQLiteConnection connection = Database.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT UserID FROM Users
                 WHERE Username = @username
                 AND PasswordHash = @passwordHash";

                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);

                        using (SHA256 sha256 = SHA256.Create())
                        {
                            byte[] bytes = Encoding.UTF8.GetBytes(password);
                            byte[] hash = sha256.ComputeHash(bytes);
                            string passwordHash = Convert.ToBase64String(hash);

                            command.Parameters.AddWithValue("@passwordHash", passwordHash);
                        }

                        object result = command.ExecuteScalar();

                        if (result != null)
                        {
                            Session.CurrentUserID = Convert.ToInt32(result);

                            MessageBox.Show("Login successful!");

                            DashboardForm dashboardForm = new DashboardForm();
                            dashboardForm.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Invalid username or password!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login failed: " + ex.Message);
            }
        }

        private void lblForgotPassword_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.Show();
            this.Hide();
        }
    }
}
