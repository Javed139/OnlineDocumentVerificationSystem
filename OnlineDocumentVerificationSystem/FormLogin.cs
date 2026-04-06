using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace OnlineDocumentVerificationSystem
{
    public partial class FormLogin : Form
    {
        string conString = "server=localhost;user=root;password=admin123;database=documentverificationdb;";
        public FormLogin()
        {
            InitializeComponent();
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtEmail.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Please enter Email and Password");
                return;
            }

            try
            {
                using (MySqlConnection con = new MySqlConnection(conString))
                {
                    string query = "SELECT UserId, Role FROM Users WHERE Email=@Email AND Password=@Password";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@Password", txtPassword.Text);

                    con.Open();
                    MySqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        int userId = Convert.ToInt32(dr["UserId"]);
                        string role = dr["Role"].ToString();
                        if (role == "Admin")
                            new FormAdminDashboard().Show();
                        else
                            new FormUserDashboard(userId).Show();

                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Email or Password");
                    }

                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error connecting to database: " + ex.Message);
            }
        }
        private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormRegister registerForm = new FormRegister();
            registerForm.Show();
            this.Hide(); 
        }
    }
}
