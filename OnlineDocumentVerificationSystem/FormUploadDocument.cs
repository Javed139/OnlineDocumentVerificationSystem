using System;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace OnlineDocumentVerificationSystem
{
    public partial class FormUploadDocument : Form
    {
        string conString = "server=localhost;user=root;password=admin123;database=documentverificationdb;";
        int userId;
        public FormUploadDocument(int uid)
        {
            InitializeComponent();
            userId = uid;
            cmbDocType.Items.AddRange(new string[] { "CNIC", "Degree", "Certificate", "Passport" , "CV" });
        }
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "All Supported Files|*.pdf;*.jpg;*.jpeg;*.png;*.doc;*.docx;*.txt|PDF Files|*.pdf|" +
                "Image Files|*.jpg;*.jpeg;*.png|Word Documents|*.doc;*.docx|Text Files|*.txt|All Files|*.*";

            if (ofd.ShowDialog() == DialogResult.OK)
                txtFilePath.Text = ofd.FileName;
        }
        private void btnUpload_Click(object sender, EventArgs e)
        {
            string folder = Application.StartupPath + "\\Documents\\";
            Directory.CreateDirectory(folder);
            string fileName = Path.GetFileName(txtFilePath.Text);
            string savePath = folder + fileName;
            File.Copy(txtFilePath.Text, savePath, true);
            MySqlConnection con = new MySqlConnection(conString);
            string query = @"INSERT INTO Documents 
            (UserId, DocumentName, DocumentType, DocumentPath, Status, UploadDate)
            VALUES (@uid,@name,@type,@path,'Pending',NOW())";
            MySqlCommand cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@name", txtDocName.Text);
            cmd.Parameters.AddWithValue("@type", cmbDocType.Text);
            cmd.Parameters.AddWithValue("@path", savePath);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Document Uploaded");
            this.Close();
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
