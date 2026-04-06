using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace OnlineDocumentVerificationSystem
{
    public partial class FormUserDashboard : Form
    {
        string conString = "server=localhost;user=root;password=admin123;database=documentverificationdb;";
        int userId;
        public FormUserDashboard(int uid)
        {
            InitializeComponent();
            userId = uid;
            LoadDocuments();
        }
        void LoadDocuments()
        {
            MySqlConnection con = new MySqlConnection(conString);
            string query = "SELECT DocumentName, DocumentType, Status, UploadDate FROM Documents WHERE UserId=@uid";
            MySqlDataAdapter da = new MySqlDataAdapter(query, con);
            da.SelectCommand.Parameters.AddWithValue("@uid", userId);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvDocuments.DataSource = dt;
        }
        private void btnUpload_Click(object sender, EventArgs e)
        {
            new FormUploadDocument(userId).ShowDialog();
            LoadDocuments();
        }
        private void btnLogout_Click(object sender, EventArgs e)
        {
            new FormLogin().Show();
            this.Hide();
        }
    }
}
