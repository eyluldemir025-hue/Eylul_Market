using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Windows.Forms;

namespace MarketAutomation
{
    public partial class Form1 : Form
    {
        private string connectionString;

        public Form1()
        {
            InitializeComponent();

            connectionString = ConfigurationManager.ConnectionStrings["MarketDBConnectionString"].ConnectionString;
        }

        private void btn_connection_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    if (connection.State == ConnectionState.Open)
                    {
                        MessageBox.Show("1 saniye sonra yönlendirileceksiniz",
                            "Bağlantı AÇIK",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }

                Thread.Sleep(1000);

                Form_Main form2 = new Form_Main();
                this.Hide();
                form2.ShowDialog();

                if (form2.LoggedOut)
                {
                    this.Show();
                    this.Activate();
                }
                else
                {
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message,
                    "Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void lbl_title_Click(object sender, EventArgs e)
        {

        }
    }
}
