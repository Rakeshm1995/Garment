using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GarmentApp
{
    public partial class DatabaseBackup : Form
    {
        public DatabaseBackup()
        {
            InitializeComponent();
            CaretHelper.Attach(this);
        }

        private void DatabaseBackup_Load(object sender, EventArgs e)
        {
            progressBar1.Style = ProgressBarStyle.Marquee;
            progressBar1.Visible = false;
            lblStatus.Text = string.Empty;
        }

        private async void btnBackup_Click(object sender, EventArgs e)
        {
            string initialDir = Properties.Settings.Default.LastBackupFolder;
            if (string.IsNullOrWhiteSpace(initialDir) || !Directory.Exists(initialDir))
            {
                initialDir = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            }

            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Title = "Select Backup Location";
                dlg.Filter = "SQL Server Backup (*.bak)|*.bak";
                dlg.InitialDirectory = initialDir;
                dlg.FileName = "Garment_Plus_Backup_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bak";

                if (dlg.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                string backupPath = dlg.FileName;

                btnBackup.Enabled = false;
                progressBar1.Visible = true;
                lblStatus.ForeColor = System.Drawing.Color.Black;
                lblStatus.Text = "Backing up database, please wait...";

                try
                {
                    await Task.Run(() => RunBackup(backupPath));

                    Properties.Settings.Default.LastBackupFolder = Path.GetDirectoryName(backupPath);
                    Properties.Settings.Default.Save();

                    lblStatus.ForeColor = System.Drawing.Color.Green;
                    lblStatus.Text = "Backup completed successfully.";
                    MessageBox.Show("Backup completed successfully.\n" + backupPath, "Database Backup", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    lblStatus.Text = "Backup failed.";
                    MessageBox.Show("Backup failed:\n" + ex.Message, "Database Backup", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    progressBar1.Visible = false;
                    btnBackup.Enabled = true;
                }
            }
        }

        private static void RunBackup(string backupPath)
        {
            string connStr = ConfigurationManager.ConnectionStrings["MyDatabaseConnection"].ConnectionString;
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(connStr);
            string databaseName = builder.InitialCatalog;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandTimeout = 600;
                    cmd.CommandText = "BACKUP DATABASE [" + databaseName + "] TO DISK = @BackupPath WITH INIT, STATS = 10";
                    cmd.Parameters.AddWithValue("@BackupPath", backupPath);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
