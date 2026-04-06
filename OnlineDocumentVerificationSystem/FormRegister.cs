using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace OnlineDocumentVerificationSystem
{
    public partial class FormRegister : Form
    {
        string conString = "server=localhost;user=root;password=admin123;database=documentverificationdb;";

        public FormRegister()
        {
            InitializeComponent();
        }
        private void btnRegister_Click(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlConnection(conString);

            string query = "INSERT INTO Users (FullName, Email, Password, Role) VALUES (@name,@email,@password,'User')";
            MySqlCommand cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@name", txtFullName.Text);
            cmd.Parameters.AddWithValue("@email", txtEmail.Text);
            cmd.Parameters.AddWithValue("@password", txtPassword.Text);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Registration Successful");
            new FormLogin().Show();
            this.Hide();
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            new FormLogin().Show();
            this.Hide();
        }
    }
}
