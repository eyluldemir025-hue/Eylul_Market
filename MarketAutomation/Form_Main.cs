using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MarketAutomation
{
    public partial class Form_Main : Form
    {
        // App.config içerisindeki bağlantı cümleciği
        private string connectionString;

        // Satış ekranında ürün seçildiğinde fiyatı otomatik doldurmak için
        private DataTable dtProductCombo;

        public Form_Main()
        {
            InitializeComponent();

            connectionString = ConfigurationManager.ConnectionStrings["MarketDBConnectionString"].ConnectionString;
        }

        private void Form_Main_Load(object sender, EventArgs e)
        {
            ComboLoadData();

            LoadCategories();
            LoadProducts();
            LoadCustomers();
            LoadEmployees();
            LoadSales();

            // Raporlar sekmesi varsayılan tarih aralığı: son 1 ay
            dtp_report_start.Value = DateTime.Today.AddMonths(-1);
            dtp_report_end.Value = DateTime.Today;

            LoadReports();
        }

        /* ============================================================
           ORTAK YARDIMCI METOTLAR
           ============================================================ */

        // ComboBox'ları SQL'den gelen verilerle doldurur.
        private void ComboLoadData()
        {
            try
            {
                // Ürün kategorileri
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT category_id, category_name FROM Table_Categories ORDER BY category_name";
                    SqlDataAdapter da = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    combo_product_category.DisplayMember = "category_name";
                    combo_product_category.ValueMember = "category_id";
                    combo_product_category.DataSource = dt;
                }

                // Satış ekranındaki ürünler (fiyat bilgisiyle birlikte)
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT product_id, product_name, product_price FROM Table_Products ORDER BY product_name";
                    SqlDataAdapter da = new SqlDataAdapter(query, connection);
                    dtProductCombo = new DataTable();
                    da.Fill(dtProductCombo);

                    combo_sale_product.DisplayMember = "product_name";
                    combo_sale_product.ValueMember = "product_id";
                    combo_sale_product.DataSource = dtProductCombo;
                }

                // Müşteriler
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT customer_id, customer_name + ' ' + customer_surname AS customer_fullname " +
                                   "FROM Table_Customers ORDER BY customer_name, customer_surname";
                    SqlDataAdapter da = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    combo_sale_customer.DisplayMember = "customer_fullname";
                    combo_sale_customer.ValueMember = "customer_id";
                    combo_sale_customer.DataSource = dt;
                }

                // Personel
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT employee_id, employee_name + ' ' + employee_surname AS employee_fullname " +
                                   "FROM Table_Employees ORDER BY employee_name, employee_surname";
                    SqlDataAdapter da = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    combo_sale_employee.DisplayMember = "employee_fullname";
                    combo_sale_employee.ValueMember = "employee_id";
                    combo_sale_employee.DataSource = dt;
                }

                // Rapor ekranındaki kategori filtresi ("Tüm Kategoriler" + kategoriler)
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT 0 AS sort_order, 0 AS category_id, N'Tüm Kategoriler' AS category_name " +
                                   "UNION ALL " +
                                   "SELECT 1 AS sort_order, category_id, category_name FROM Table_Categories " +
                                   "ORDER BY sort_order, category_name";
                    SqlDataAdapter da = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    combo_report_category.DisplayMember = "category_name";
                    combo_report_category.ValueMember = "category_id";
                    combo_report_category.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        // Verilen stored procedure'ü çalıştırıp sonucu DataGridView'a yükler.
        private void LoadGrid(string procedureName, DataGridView grid)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(procedureName, connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    DataTable dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    connection.Open();
                    da.Fill(dt);

                    grid.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private bool TryGetSelectedId(DataGridView grid, out int id)
        {
            id = 0;

            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir kayıt seçiniz.");
                return false;
            }

            return int.TryParse(grid.SelectedRows[0].Cells[0].Value.ToString(), out id);
        }

        private bool TryGetComboId(ComboBox combo, string fieldName, out int id)
        {
            id = 0;

            if (combo.SelectedIndex < 0 || combo.SelectedValue == null)
            {
                MessageBox.Show("Lütfen " + fieldName + " seçiniz.");
                return false;
            }

            if (!int.TryParse(combo.SelectedValue.ToString(), out id))
            {
                MessageBox.Show("Lütfen " + fieldName + " seçiniz.");
                return false;
            }

            return true;
        }

        private bool TryGetInt(TextBox textBox, string fieldName, out int value)
        {
            if (!int.TryParse(textBox.Text.Trim(), out value))
            {
                MessageBox.Show(fieldName + " alanına geçerli bir tam sayı giriniz.");
                return false;
            }

            return true;
        }

        private bool TryGetDecimal(TextBox textBox, string fieldName, out decimal value)
        {
            if (!decimal.TryParse(textBox.Text.Trim(), out value))
            {
                MessageBox.Show(fieldName + " alanına geçerli bir sayı giriniz.");
                return false;
            }

            return true;
        }

        // MaskedTextBox'tan telefon numarasını "05xxxxxxxxx" biçiminde döndürür.
        private string GetPhone(MaskedTextBox maskedTextBox)
        {
            string tel = maskedTextBox.Text
                .Replace("(", "")
                .Replace(")", "")
                .Replace("_", "")
                .Replace(" ", "")
                .Trim();

            if (!tel.StartsWith("0"))
            {
                tel = "0" + tel;
            }

            return tel;
        }

        // Veri tabanındaki "05xxxxxxxxx" telefonunu MaskedTextBox'a aktarır.
        private void SetPhone(MaskedTextBox maskedTextBox, string tel)
        {
            string digits = tel
                .Replace("(", "")
                .Replace(")", "")
                .Replace("_", "")
                .Replace(" ", "")
                .Trim();

            if (digits.StartsWith("0"))
            {
                digits = digits.Substring(1);
            }

            maskedTextBox.Text = digits;
        }

        private void LoadCategories()
        {
            LoadGrid("sp_new_select_Table_Categories", dgv_category);
        }

        private void LoadProducts()
        {
            LoadGrid("sp_new_select_Table_Products", dgv_product);
        }

        private void LoadCustomers()
        {
            LoadGrid("sp_new_select_Table_Customers", dgv_customer);
        }

        private void LoadEmployees()
        {
            LoadGrid("sp_new_select_Table_Employees", dgv_employee);
        }

        private void LoadSales()
        {
            LoadGrid("sp_new_select_Table_Sales", dgv_sale);
        }

        // Parametre alan stored procedure'leri çalıştırıp sonucu DataTable olarak döndürür.
        private DataTable GetTableFromProcedure(string procedureName, SqlParameter[] parameters)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(procedureName, connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);

                connection.Open();
                da.Fill(dt);

                return dt;
            }
        }

        private SqlParameter[] CreateReportParameters(DateTime startDate, DateTime endDate, int categoryId)
        {
            return new SqlParameter[]
            {
                new SqlParameter("@start_date", startDate),
                new SqlParameter("@end_date", endDate),
                new SqlParameter("@category_id", categoryId == 0 ? (object)DBNull.Value : categoryId)
            };
        }

        /* ============================================================
           6) RAPORLAR (Satış Raporları)
           ============================================================ */

        private void LoadReports()
        {
            if (dtp_report_start.Value.Date > dtp_report_end.Value.Date)
            {
                MessageBox.Show("Başlangıç tarihi bitiş tarihinden sonra olamaz.");
                return;
            }

            try
            {
                DateTime startDate = dtp_report_start.Value.Date;
                DateTime endDate = dtp_report_end.Value.Date;

                int categoryId = 0;
                if (combo_report_category.SelectedValue != null)
                {
                    int.TryParse(combo_report_category.SelectedValue.ToString(), out categoryId);
                }

                DataTable summary = GetTableFromProcedure("sp_new_report_SalesSummary",
                    CreateReportParameters(startDate, endDate, categoryId));

                int totalCount = 0;
                if (summary.Rows.Count > 0)
                {
                    DataRow row = summary.Rows[0];
                    totalCount = Convert.ToInt32(row["total_sales_count"]);

                    lbl_report_total_count.Text = totalCount.ToString();
                    lbl_report_total_quantity.Text = Convert.ToInt32(row["total_quantity"]).ToString();
                    lbl_report_total_revenue.Text = "₺" + Convert.ToDecimal(row["total_revenue"]).ToString("N2");
                    lbl_report_average_sale.Text = "₺" + Convert.ToDecimal(row["average_sale"]).ToString("N2");
                }

                dgv_report_top.DataSource = GetTableFromProcedure("sp_new_report_TopProducts",
                    new SqlParameter[]
                    {
                        new SqlParameter("@start_date", startDate),
                        new SqlParameter("@end_date", endDate),
                        new SqlParameter("@category_id", categoryId == 0 ? (object)DBNull.Value : categoryId),
                        new SqlParameter("@top_count", 5)
                    });

                dgv_report_category.DataSource = GetTableFromProcedure("sp_new_report_CategorySales",
                    CreateReportParameters(startDate, endDate, categoryId));

                if (totalCount == 0)
                {
                    lbl_report_info.Text = "Seçilen aralıkta satış kaydı bulunamadı.";
                    lbl_report_info.ForeColor = System.Drawing.Color.Firebrick;
                }
                else
                {
                    lbl_report_info.Text = "Rapor güncellendi: " + DateTime.Now.ToString("HH:mm:ss");
                    lbl_report_info.ForeColor = System.Drawing.Color.DimGray;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor yüklenirken hata oluştu: " + ex.Message);
            }
        }

        private void btn_report_list_Click(object sender, EventArgs e)
        {
            LoadReports();
        }

        private void btn_report_reset_Click(object sender, EventArgs e)
        {
            dtp_report_start.Value = DateTime.Today.AddMonths(-1);
            dtp_report_end.Value = DateTime.Today;

            if (combo_report_category.Items.Count > 0)
            {
                combo_report_category.SelectedIndex = 0;
            }

            LoadReports();
        }

        /* ============================================================
           1) KATEGORİLER
           ============================================================ */

        private void btn_category_save_Click(object sender, EventArgs e)
        {
            string categoryName = txt_category_name.Text.Trim();

            if (categoryName == "")
            {
                MessageBox.Show("Kategori adı boş olamaz.");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_new_insert_Table_Categories", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@category_name", categoryName);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Kategori başarıyla eklendi!");
                txt_category_name.Clear();

                ComboLoadData();
                LoadCategories();
                LoadReports();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void btn_category_select_Click(object sender, EventArgs e)
        {
            LoadCategories();
        }

        private void btn_category_start_update_Click(object sender, EventArgs e)
        {
            if (dgv_category.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen, güncellemek için bir kayıt seçiniz");
                return;
            }

            DataGridViewRow row = dgv_category.SelectedRows[0];
            txt_category_name.Text = row.Cells[1].Value.ToString();
        }

        private void btn_category_update_Click(object sender, EventArgs e)
        {
            int categoryId;

            if (!TryGetSelectedId(dgv_category, out categoryId))
            {
                return;
            }

            string categoryName = txt_category_name.Text.Trim();

            if (categoryName == "")
            {
                MessageBox.Show("Kategori adı boş olamaz.");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_new_update_Table_Categories", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@category_id", categoryId);
                    cmd.Parameters.AddWithValue("@category_name", categoryName);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Kategori başarıyla güncellendi.");
                txt_category_name.Clear();

                ComboLoadData();
                LoadCategories();
                LoadProducts();
                LoadReports();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme işlemi esnasında hata oluştu: " + ex.Message);
            }
        }

        private void btn_category_delete_Click(object sender, EventArgs e)
        {
            int categoryId;

            if (!TryGetSelectedId(dgv_category, out categoryId))
            {
                return;
            }

            DialogResult answer = MessageBox.Show("Seçili kategoriyi silmek istiyor musunuz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_new_delete_Table_Categories", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@category_id", categoryId);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Kategori başarıyla silindi.");
                txt_category_name.Clear();

                ComboLoadData();
                LoadCategories();
                LoadReports();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme işlemi esnasında bir sorun oluştu: " + ex.Message);
            }
        }

        /* ============================================================
           2) ÜRÜNLER
           ============================================================ */

        private void btn_product_save_Click(object sender, EventArgs e)
        {
            int categoryId;
            decimal price;
            int stock;

            string productName = txt_product_name.Text.Trim();

            if (productName == "")
            {
                MessageBox.Show("Ürün adı boş olamaz.");
                return;
            }

            if (!TryGetComboId(combo_product_category, "kategori", out categoryId)) return;
            if (!TryGetDecimal(txt_product_price, "Fiyat", out price)) return;
            if (!TryGetInt(txt_product_stock, "Stok", out stock)) return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_new_insert_Table_Products", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@product_name", productName);
                    cmd.Parameters.AddWithValue("@category_id", categoryId);
                    cmd.Parameters.AddWithValue("@product_price", price);
                    cmd.Parameters.AddWithValue("@product_stock", stock);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Ürün başarıyla eklendi!");
                txt_product_name.Clear();
                txt_product_price.Clear();
                txt_product_stock.Clear();

                ComboLoadData();
                LoadProducts();
                LoadReports();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void btn_product_select_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void btn_product_start_update_Click(object sender, EventArgs e)
        {
            if (dgv_product.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen, güncellemek için bir kayıt seçiniz");
                return;
            }

            DataGridViewRow row = dgv_product.SelectedRows[0];

            txt_product_name.Text = row.Cells[1].Value.ToString();
            combo_product_category.SelectedIndex = combo_product_category.FindStringExact(row.Cells[2].Value.ToString());
            txt_product_price.Text = row.Cells[3].Value.ToString();
            txt_product_stock.Text = row.Cells[4].Value.ToString();
        }

        private void btn_product_update_Click(object sender, EventArgs e)
        {
            int productId;

            if (!TryGetSelectedId(dgv_product, out productId))
            {
                return;
            }

            int categoryId;
            decimal price;
            int stock;

            string productName = txt_product_name.Text.Trim();

            if (productName == "")
            {
                MessageBox.Show("Ürün adı boş olamaz.");
                return;
            }

            if (!TryGetComboId(combo_product_category, "kategori", out categoryId)) return;
            if (!TryGetDecimal(txt_product_price, "Fiyat", out price)) return;
            if (!TryGetInt(txt_product_stock, "Stok", out stock)) return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_new_update_Table_Products", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@product_id", productId);
                    cmd.Parameters.AddWithValue("@product_name", productName);
                    cmd.Parameters.AddWithValue("@category_id", categoryId);
                    cmd.Parameters.AddWithValue("@product_price", price);
                    cmd.Parameters.AddWithValue("@product_stock", stock);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Ürün başarıyla güncellendi.");
                txt_product_name.Clear();
                txt_product_price.Clear();
                txt_product_stock.Clear();

                ComboLoadData();
                LoadProducts();
                LoadReports();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme işlemi esnasında hata oluştu: " + ex.Message);
            }
        }

        private void btn_product_delete_Click(object sender, EventArgs e)
        {
            int productId;

            if (!TryGetSelectedId(dgv_product, out productId))
            {
                return;
            }

            DialogResult answer = MessageBox.Show("Seçili ürünü silmek istiyor musunuz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_new_delete_Table_Products", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@product_id", productId);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Ürün başarıyla silindi.");
                txt_product_name.Clear();
                txt_product_price.Clear();
                txt_product_stock.Clear();

                ComboLoadData();
                LoadProducts();
                LoadReports();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme işlemi esnasında bir sorun oluştu: " + ex.Message);
            }
        }

        /* ============================================================
           3) MÜŞTERİLER
           ============================================================ */

        private void btn_customer_save_Click(object sender, EventArgs e)
        {
            string name = txt_customer_name.Text.Trim();
            string surname = txt_customer_surname.Text.Trim();
            string tel = GetPhone(masked_customer_tel);
            string mail = txt_customer_mail.Text.Trim();

            if (name == "" || surname == "")
            {
                MessageBox.Show("Müşteri adı ve soyadı boş olamaz.");
                return;
            }

            if (tel.Length != 11)
            {
                MessageBox.Show("Telefon numarasını eksiksiz giriniz.");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_new_insert_Table_Customers", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@customer_name", name);
                    cmd.Parameters.AddWithValue("@customer_surname", surname);
                    cmd.Parameters.AddWithValue("@customer_tel", tel);
                    cmd.Parameters.AddWithValue("@customer_mail", mail == "" ? (object)DBNull.Value : mail);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Müşteri başarıyla eklendi!");
                txt_customer_name.Clear();
                txt_customer_surname.Clear();
                masked_customer_tel.Clear();
                txt_customer_mail.Clear();

                ComboLoadData();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void btn_customer_select_Click(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void btn_customer_start_update_Click(object sender, EventArgs e)
        {
            if (dgv_customer.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen, güncellemek için bir kayıt seçiniz");
                return;
            }

            DataGridViewRow row = dgv_customer.SelectedRows[0];

            txt_customer_name.Text = row.Cells[1].Value.ToString();
            txt_customer_surname.Text = row.Cells[2].Value.ToString();
            SetPhone(masked_customer_tel, row.Cells[3].Value.ToString());
            txt_customer_mail.Text = row.Cells[4].Value == DBNull.Value ? "" : row.Cells[4].Value.ToString();
        }

        private void btn_customer_update_Click(object sender, EventArgs e)
        {
            int customerId;

            if (!TryGetSelectedId(dgv_customer, out customerId))
            {
                return;
            }

            string name = txt_customer_name.Text.Trim();
            string surname = txt_customer_surname.Text.Trim();
            string tel = GetPhone(masked_customer_tel);
            string mail = txt_customer_mail.Text.Trim();

            if (name == "" || surname == "")
            {
                MessageBox.Show("Müşteri adı ve soyadı boş olamaz.");
                return;
            }

            if (tel.Length != 11)
            {
                MessageBox.Show("Telefon numarasını eksiksiz giriniz.");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_new_update_Table_Customers", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@customer_id", customerId);
                    cmd.Parameters.AddWithValue("@customer_name", name);
                    cmd.Parameters.AddWithValue("@customer_surname", surname);
                    cmd.Parameters.AddWithValue("@customer_tel", tel);
                    cmd.Parameters.AddWithValue("@customer_mail", mail == "" ? (object)DBNull.Value : mail);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Müşteri başarıyla güncellendi.");
                txt_customer_name.Clear();
                txt_customer_surname.Clear();
                masked_customer_tel.Clear();
                txt_customer_mail.Clear();

                ComboLoadData();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme işlemi esnasında hata oluştu: " + ex.Message);
            }
        }

        private void btn_customer_delete_Click(object sender, EventArgs e)
        {
            int customerId;

            if (!TryGetSelectedId(dgv_customer, out customerId))
            {
                return;
            }

            DialogResult answer = MessageBox.Show("Seçili müşteriyi silmek istiyor musunuz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_new_delete_Table_Customers", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@customer_id", customerId);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Müşteri başarıyla silindi.");
                txt_customer_name.Clear();
                txt_customer_surname.Clear();
                masked_customer_tel.Clear();
                txt_customer_mail.Clear();

                ComboLoadData();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme işlemi esnasında bir sorun oluştu: " + ex.Message);
            }
        }

        /* ============================================================
           4) PERSONEL
           ============================================================ */

        private void btn_employee_save_Click(object sender, EventArgs e)
        {
            string name = txt_employee_name.Text.Trim();
            string surname = txt_employee_surname.Text.Trim();
            string tel = GetPhone(masked_employee_tel);
            decimal salary;

            if (name == "" || surname == "")
            {
                MessageBox.Show("Personel adı ve soyadı boş olamaz.");
                return;
            }

            if (tel.Length != 11)
            {
                MessageBox.Show("Telefon numarasını eksiksiz giriniz.");
                return;
            }

            if (!TryGetDecimal(txt_employee_salary, "Maaş", out salary)) return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_new_insert_Table_Employees", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@employee_name", name);
                    cmd.Parameters.AddWithValue("@employee_surname", surname);
                    cmd.Parameters.AddWithValue("@employee_tel", tel);
                    cmd.Parameters.AddWithValue("@employee_salary", salary);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Personel başarıyla eklendi!");
                txt_employee_name.Clear();
                txt_employee_surname.Clear();
                masked_employee_tel.Clear();
                txt_employee_salary.Clear();

                ComboLoadData();
                LoadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void btn_employee_select_Click(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void btn_employee_start_update_Click(object sender, EventArgs e)
        {
            if (dgv_employee.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen, güncellemek için bir kayıt seçiniz");
                return;
            }

            DataGridViewRow row = dgv_employee.SelectedRows[0];

            txt_employee_name.Text = row.Cells[1].Value.ToString();
            txt_employee_surname.Text = row.Cells[2].Value.ToString();
            SetPhone(masked_employee_tel, row.Cells[3].Value.ToString());
            txt_employee_salary.Text = row.Cells[4].Value.ToString();
        }

        private void btn_employee_update_Click(object sender, EventArgs e)
        {
            int employeeId;

            if (!TryGetSelectedId(dgv_employee, out employeeId))
            {
                return;
            }

            string name = txt_employee_name.Text.Trim();
            string surname = txt_employee_surname.Text.Trim();
            string tel = GetPhone(masked_employee_tel);
            decimal salary;

            if (name == "" || surname == "")
            {
                MessageBox.Show("Personel adı ve soyadı boş olamaz.");
                return;
            }

            if (tel.Length != 11)
            {
                MessageBox.Show("Telefon numarasını eksiksiz giriniz.");
                return;
            }

            if (!TryGetDecimal(txt_employee_salary, "Maaş", out salary)) return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_new_update_Table_Employees", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@employee_id", employeeId);
                    cmd.Parameters.AddWithValue("@employee_name", name);
                    cmd.Parameters.AddWithValue("@employee_surname", surname);
                    cmd.Parameters.AddWithValue("@employee_tel", tel);
                    cmd.Parameters.AddWithValue("@employee_salary", salary);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Personel başarıyla güncellendi.");
                txt_employee_name.Clear();
                txt_employee_surname.Clear();
                masked_employee_tel.Clear();
                txt_employee_salary.Clear();

                ComboLoadData();
                LoadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme işlemi esnasında hata oluştu: " + ex.Message);
            }
        }

        private void btn_employee_delete_Click(object sender, EventArgs e)
        {
            int employeeId;

            if (!TryGetSelectedId(dgv_employee, out employeeId))
            {
                return;
            }

            DialogResult answer = MessageBox.Show("Seçili personeli silmek istiyor musunuz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_new_delete_Table_Employees", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@employee_id", employeeId);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Personel başarıyla silindi.");
                txt_employee_name.Clear();
                txt_employee_surname.Clear();
                masked_employee_tel.Clear();
                txt_employee_salary.Clear();

                ComboLoadData();
                LoadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme işlemi esnasında bir sorun oluştu: " + ex.Message);
            }
        }

        /* ============================================================
           5) SATIŞLAR
           ============================================================ */

        private void combo_sale_product_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dtProductCombo == null || combo_sale_product.SelectedIndex < 0)
            {
                return;
            }

            try
            {
                int productId = Convert.ToInt32(combo_sale_product.SelectedValue);
                DataRow[] rows = dtProductCombo.Select("product_id = " + productId);

                if (rows.Length > 0)
                {
                    decimal price = Convert.ToDecimal(rows[0]["product_price"]);
                    txt_sale_price.Text = price.ToString("0.00");
                }
            }
            catch
            {
                // Form ilk yüklenirken ComboBox henüz hazır olmayabilir.
            }
        }

        private void btn_sale_save_Click(object sender, EventArgs e)
        {
            int productId;
            int customerId;
            int employeeId;
            int quantity;
            decimal unitPrice;

            if (!TryGetComboId(combo_sale_product, "ürün", out productId)) return;
            if (!TryGetComboId(combo_sale_customer, "müşteri", out customerId)) return;
            if (!TryGetComboId(combo_sale_employee, "personel", out employeeId)) return;
            if (!TryGetInt(txt_sale_quantity, "Adet", out quantity)) return;
            if (!TryGetDecimal(txt_sale_price, "Birim fiyat", out unitPrice)) return;

            if (quantity <= 0)
            {
                MessageBox.Show("Satış adedi 0'dan büyük olmalıdır.");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_new_insert_Table_Sales", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@product_id", productId);
                    cmd.Parameters.AddWithValue("@customer_id", customerId);
                    cmd.Parameters.AddWithValue("@employee_id", employeeId);
                    cmd.Parameters.AddWithValue("@sale_quantity", quantity);
                    cmd.Parameters.AddWithValue("@sale_unit_price", unitPrice);
                    cmd.Parameters.AddWithValue("@sale_date", dtp_sale_date.Value);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Satış başarıyla eklendi!");
                txt_sale_quantity.Clear();

                ComboLoadData();
                LoadProducts();
                LoadSales();
                LoadReports();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void btn_sale_select_Click(object sender, EventArgs e)
        {
            LoadSales();
        }

        private void btn_sale_start_update_Click(object sender, EventArgs e)
        {
            if (dgv_sale.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen, güncellemek için bir kayıt seçiniz");
                return;
            }

            DataGridViewRow row = dgv_sale.SelectedRows[0];

            combo_sale_product.SelectedIndex = combo_sale_product.FindStringExact(row.Cells[1].Value.ToString());
            combo_sale_customer.SelectedIndex = combo_sale_customer.FindStringExact(row.Cells[2].Value.ToString());
            combo_sale_employee.SelectedIndex = combo_sale_employee.FindStringExact(row.Cells[3].Value.ToString());

            txt_sale_quantity.Text = row.Cells[4].Value.ToString();
            // Ürün seçimi fiyatı otomatik doldurduğu için en son satırdaki fiyatı yazıyoruz.
            txt_sale_price.Text = row.Cells[5].Value.ToString();
            dtp_sale_date.Value = Convert.ToDateTime(row.Cells[7].Value);
        }

        private void btn_sale_update_Click(object sender, EventArgs e)
        {
            int saleId;

            if (!TryGetSelectedId(dgv_sale, out saleId))
            {
                return;
            }

            int productId;
            int customerId;
            int employeeId;
            int quantity;
            decimal unitPrice;

            if (!TryGetComboId(combo_sale_product, "ürün", out productId)) return;
            if (!TryGetComboId(combo_sale_customer, "müşteri", out customerId)) return;
            if (!TryGetComboId(combo_sale_employee, "personel", out employeeId)) return;
            if (!TryGetInt(txt_sale_quantity, "Adet", out quantity)) return;
            if (!TryGetDecimal(txt_sale_price, "Birim fiyat", out unitPrice)) return;

            if (quantity <= 0)
            {
                MessageBox.Show("Satış adedi 0'dan büyük olmalıdır.");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_new_update_Table_Sales", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@sale_id", saleId);
                    cmd.Parameters.AddWithValue("@product_id", productId);
                    cmd.Parameters.AddWithValue("@customer_id", customerId);
                    cmd.Parameters.AddWithValue("@employee_id", employeeId);
                    cmd.Parameters.AddWithValue("@sale_quantity", quantity);
                    cmd.Parameters.AddWithValue("@sale_unit_price", unitPrice);
                    cmd.Parameters.AddWithValue("@sale_date", dtp_sale_date.Value);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Satış başarıyla güncellendi.");
                txt_sale_quantity.Clear();

                ComboLoadData();
                LoadProducts();
                LoadSales();
                LoadReports();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme işlemi esnasında hata oluştu: " + ex.Message);
            }
        }

        private void btn_sale_delete_Click(object sender, EventArgs e)
        {
            int saleId;

            if (!TryGetSelectedId(dgv_sale, out saleId))
            {
                return;
            }

            DialogResult answer = MessageBox.Show("Seçili satış kaydını silmek istiyor musunuz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_new_delete_Table_Sales", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@sale_id", saleId);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Satış kaydı başarıyla silindi.");
                txt_sale_quantity.Clear();

                ComboLoadData();
                LoadProducts();
                LoadSales();
                LoadReports();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme işlemi esnasında bir sorun oluştu: " + ex.Message);
            }
        }
    }
}
