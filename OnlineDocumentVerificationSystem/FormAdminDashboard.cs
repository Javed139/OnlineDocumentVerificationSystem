using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace OnlineDocumentVerificationSystem
{
    public partial class FormAdminDashboard : Form
    {
        string conString = "server=localhost;user=root;password=admin123;database=documentverificationdb;";
        public FormAdminDashboard()
        {
            InitializeComponent();
            LoadAllDocuments();
        }
        void LoadAllDocuments()
        {
            MySqlConnection con = new MySqlConnection(conString);

            MySqlDataAdapter da = new MySqlDataAdapter(
                "SELECT DocumentId, DocumentName, DocumentType, Status FROM Documents", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvAllDocuments.DataSource = dt;
        }
        private void btnVerify_Click(object sender, EventArgs e)
        {
            int docId = Convert.ToInt32(dgvAllDocuments.SelectedRows[0].Cells["DocumentId"].Value);
            UpdateStatus(docId, "Verified");
        }
        private void btnReject_Click(object sender, EventArgs e)
        {
            int docId = Convert.ToInt32(dgvAllDocuments.SelectedRows[0].Cells["DocumentId"].Value);
            UpdateStatus(docId, "Rejected");
        }
        void UpdateStatus(int id, string status)
        {
            MySqlConnection con = new MySqlConnection(conString);

            MySqlCommand cmd = new MySqlCommand(
                "UPDATE Documents SET Status=@status WHERE DocumentId=@id", con);
            cmd.Parameters.AddWithValue("@status", status);
            cmd.Parameters.AddWithValue("@id", id);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            LoadAllDocuments();
        }
        private void btnLogout_Click(object sender, EventArgs e)
        {
            new FormLogin().Show();
            this.Hide();
        }
    }
}
