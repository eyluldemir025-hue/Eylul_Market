namespace MarketAutomation
{
    partial class Form_Main
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tab_main = new System.Windows.Forms.TabControl();
            this.tab_categories = new System.Windows.Forms.TabPage();
            this.lbl_category_name = new System.Windows.Forms.Label();
            this.txt_category_name = new System.Windows.Forms.TextBox();
            this.btn_category_save = new System.Windows.Forms.Button();
            this.btn_category_select = new System.Windows.Forms.Button();
            this.btn_category_start_update = new System.Windows.Forms.Button();
            this.btn_category_update = new System.Windows.Forms.Button();
            this.btn_category_delete = new System.Windows.Forms.Button();
            this.dgv_category = new System.Windows.Forms.DataGridView();
            this.tab_products = new System.Windows.Forms.TabPage();
            this.lbl_product_name = new System.Windows.Forms.Label();
            this.txt_product_name = new System.Windows.Forms.TextBox();
            this.lbl_product_category = new System.Windows.Forms.Label();
            this.combo_product_category = new System.Windows.Forms.ComboBox();
            this.lbl_product_price = new System.Windows.Forms.Label();
            this.txt_product_price = new System.Windows.Forms.TextBox();
            this.lbl_product_stock = new System.Windows.Forms.Label();
            this.txt_product_stock = new System.Windows.Forms.TextBox();
            this.btn_product_save = new System.Windows.Forms.Button();
            this.btn_product_select = new System.Windows.Forms.Button();
            this.btn_product_start_update = new System.Windows.Forms.Button();
            this.btn_product_update = new System.Windows.Forms.Button();
            this.btn_product_delete = new System.Windows.Forms.Button();
            this.dgv_product = new System.Windows.Forms.DataGridView();
            this.tab_customers = new System.Windows.Forms.TabPage();
            this.lbl_customer_name = new System.Windows.Forms.Label();
            this.txt_customer_name = new System.Windows.Forms.TextBox();
            this.lbl_customer_surname = new System.Windows.Forms.Label();
            this.txt_customer_surname = new System.Windows.Forms.TextBox();
            this.lbl_customer_tel = new System.Windows.Forms.Label();
            this.masked_customer_tel = new System.Windows.Forms.MaskedTextBox();
            this.lbl_customer_mail = new System.Windows.Forms.Label();
            this.txt_customer_mail = new System.Windows.Forms.TextBox();
            this.btn_customer_save = new System.Windows.Forms.Button();
            this.btn_customer_select = new System.Windows.Forms.Button();
            this.btn_customer_start_update = new System.Windows.Forms.Button();
            this.btn_customer_update = new System.Windows.Forms.Button();
            this.btn_customer_delete = new System.Windows.Forms.Button();
            this.dgv_customer = new System.Windows.Forms.DataGridView();
            this.tab_employees = new System.Windows.Forms.TabPage();
            this.lbl_employee_name = new System.Windows.Forms.Label();
            this.txt_employee_name = new System.Windows.Forms.TextBox();
            this.lbl_employee_surname = new System.Windows.Forms.Label();
            this.txt_employee_surname = new System.Windows.Forms.TextBox();
            this.lbl_employee_tel = new System.Windows.Forms.Label();
            this.masked_employee_tel = new System.Windows.Forms.MaskedTextBox();
            this.lbl_employee_salary = new System.Windows.Forms.Label();
            this.txt_employee_salary = new System.Windows.Forms.TextBox();
            this.btn_employee_save = new System.Windows.Forms.Button();
            this.btn_employee_select = new System.Windows.Forms.Button();
            this.btn_employee_start_update = new System.Windows.Forms.Button();
            this.btn_employee_update = new System.Windows.Forms.Button();
            this.btn_employee_delete = new System.Windows.Forms.Button();
            this.dgv_employee = new System.Windows.Forms.DataGridView();
            this.tab_sales = new System.Windows.Forms.TabPage();
            this.lbl_sale_product = new System.Windows.Forms.Label();
            this.combo_sale_product = new System.Windows.Forms.ComboBox();
            this.lbl_sale_customer = new System.Windows.Forms.Label();
            this.combo_sale_customer = new System.Windows.Forms.ComboBox();
            this.lbl_sale_employee = new System.Windows.Forms.Label();
            this.combo_sale_employee = new System.Windows.Forms.ComboBox();
            this.lbl_sale_quantity = new System.Windows.Forms.Label();
            this.txt_sale_quantity = new System.Windows.Forms.TextBox();
            this.lbl_sale_price = new System.Windows.Forms.Label();
            this.txt_sale_price = new System.Windows.Forms.TextBox();
            this.lbl_sale_date = new System.Windows.Forms.Label();
            this.dtp_sale_date = new System.Windows.Forms.DateTimePicker();
            this.btn_sale_save = new System.Windows.Forms.Button();
            this.btn_sale_select = new System.Windows.Forms.Button();
            this.btn_sale_start_update = new System.Windows.Forms.Button();
            this.btn_sale_update = new System.Windows.Forms.Button();
            this.btn_sale_delete = new System.Windows.Forms.Button();
            this.dgv_sale = new System.Windows.Forms.DataGridView();
            this.tab_reports = new System.Windows.Forms.TabPage();
            this.lbl_report_start = new System.Windows.Forms.Label();
            this.dtp_report_start = new System.Windows.Forms.DateTimePicker();
            this.lbl_report_end = new System.Windows.Forms.Label();
            this.dtp_report_end = new System.Windows.Forms.DateTimePicker();
            this.lbl_report_category = new System.Windows.Forms.Label();
            this.combo_report_category = new System.Windows.Forms.ComboBox();
            this.btn_report_list = new System.Windows.Forms.Button();
            this.btn_report_reset = new System.Windows.Forms.Button();
            this.lbl_report_info = new System.Windows.Forms.Label();
            this.panel_report_card1 = new System.Windows.Forms.Panel();
            this.lbl_report_card1_title = new System.Windows.Forms.Label();
            this.lbl_report_total_count = new System.Windows.Forms.Label();
            this.panel_report_card2 = new System.Windows.Forms.Panel();
            this.lbl_report_card2_title = new System.Windows.Forms.Label();
            this.lbl_report_total_quantity = new System.Windows.Forms.Label();
            this.panel_report_card3 = new System.Windows.Forms.Panel();
            this.lbl_report_card3_title = new System.Windows.Forms.Label();
            this.lbl_report_total_revenue = new System.Windows.Forms.Label();
            this.panel_report_card4 = new System.Windows.Forms.Panel();
            this.lbl_report_card4_title = new System.Windows.Forms.Label();
            this.lbl_report_average_sale = new System.Windows.Forms.Label();
            this.lbl_report_top_title = new System.Windows.Forms.Label();
            this.dgv_report_top = new System.Windows.Forms.DataGridView();
            this.lbl_report_category_title = new System.Windows.Forms.Label();
            this.dgv_report_category = new System.Windows.Forms.DataGridView();
            this.tab_main.SuspendLayout();
            this.tab_categories.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_category)).BeginInit();
            this.tab_products.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_product)).BeginInit();
            this.tab_customers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_customer)).BeginInit();
            this.tab_employees.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_employee)).BeginInit();
            this.tab_sales.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_sale)).BeginInit();
            this.tab_reports.SuspendLayout();
            this.panel_report_card1.SuspendLayout();
            this.panel_report_card2.SuspendLayout();
            this.panel_report_card3.SuspendLayout();
            this.panel_report_card4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_report_top)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_report_category)).BeginInit();
            this.SuspendLayout();
            //
            // tab_main
            //
            this.tab_main.Controls.Add(this.tab_categories);
            this.tab_main.Controls.Add(this.tab_products);
            this.tab_main.Controls.Add(this.tab_customers);
            this.tab_main.Controls.Add(this.tab_employees);
            this.tab_main.Controls.Add(this.tab_sales);
            this.tab_main.Controls.Add(this.tab_reports);
            this.tab_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tab_main.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.tab_main.Location = new System.Drawing.Point(0, 0);
            this.tab_main.Name = "tab_main";
            this.tab_main.SelectedIndex = 0;
            this.tab_main.Size = new System.Drawing.Size(1200, 700);
            this.tab_main.TabIndex = 0;
            //
            // tab_categories
            //
            this.tab_categories.BackColor = System.Drawing.Color.White;
            this.tab_categories.Controls.Add(this.lbl_category_name);
            this.tab_categories.Controls.Add(this.txt_category_name);
            this.tab_categories.Controls.Add(this.btn_category_save);
            this.tab_categories.Controls.Add(this.btn_category_select);
            this.tab_categories.Controls.Add(this.btn_category_start_update);
            this.tab_categories.Controls.Add(this.btn_category_update);
            this.tab_categories.Controls.Add(this.btn_category_delete);
            this.tab_categories.Controls.Add(this.dgv_category);
            this.tab_categories.Location = new System.Drawing.Point(4, 26);
            this.tab_categories.Name = "tab_categories";
            this.tab_categories.Padding = new System.Windows.Forms.Padding(3);
            this.tab_categories.Size = new System.Drawing.Size(1192, 670);
            this.tab_categories.TabIndex = 0;
            this.tab_categories.Text = "Kategoriler";
            //
            // lbl_category_name
            //
            this.lbl_category_name.AutoSize = true;
            this.lbl_category_name.Location = new System.Drawing.Point(20, 20);
            this.lbl_category_name.Name = "lbl_category_name";
            this.lbl_category_name.Size = new System.Drawing.Size(78, 17);
            this.lbl_category_name.TabIndex = 0;
            this.lbl_category_name.Text = "Kategori Adı:";
            //
            // txt_category_name
            //
            this.txt_category_name.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_category_name.Location = new System.Drawing.Point(20, 44);
            this.txt_category_name.Name = "txt_category_name";
            this.txt_category_name.Size = new System.Drawing.Size(300, 25);
            this.txt_category_name.TabIndex = 1;
            //
            // btn_category_save
            //
            this.btn_category_save.BackColor = System.Drawing.Color.SeaGreen;
            this.btn_category_save.FlatAppearance.BorderSize = 0;
            this.btn_category_save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_category_save.ForeColor = System.Drawing.Color.White;
            this.btn_category_save.Location = new System.Drawing.Point(20, 100);
            this.btn_category_save.Name = "btn_category_save";
            this.btn_category_save.Size = new System.Drawing.Size(300, 32);
            this.btn_category_save.TabIndex = 2;
            this.btn_category_save.Text = "EKLE";
            this.btn_category_save.UseVisualStyleBackColor = false;
            this.btn_category_save.Click += new System.EventHandler(this.btn_category_save_Click);
            //
            // btn_category_select
            //
            this.btn_category_select.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_category_select.FlatAppearance.BorderSize = 0;
            this.btn_category_select.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_category_select.ForeColor = System.Drawing.Color.White;
            this.btn_category_select.Location = new System.Drawing.Point(20, 140);
            this.btn_category_select.Name = "btn_category_select";
            this.btn_category_select.Size = new System.Drawing.Size(300, 32);
            this.btn_category_select.TabIndex = 3;
            this.btn_category_select.Text = "LİSTELE";
            this.btn_category_select.UseVisualStyleBackColor = false;
            this.btn_category_select.Click += new System.EventHandler(this.btn_category_select_Click);
            //
            // btn_category_start_update
            //
            this.btn_category_start_update.BackColor = System.Drawing.Color.DarkOrange;
            this.btn_category_start_update.FlatAppearance.BorderSize = 0;
            this.btn_category_start_update.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_category_start_update.ForeColor = System.Drawing.Color.White;
            this.btn_category_start_update.Location = new System.Drawing.Point(20, 180);
            this.btn_category_start_update.Name = "btn_category_start_update";
            this.btn_category_start_update.Size = new System.Drawing.Size(300, 32);
            this.btn_category_start_update.TabIndex = 4;
            this.btn_category_start_update.Text = "GÜNCELLEME BAŞLAT";
            this.btn_category_start_update.UseVisualStyleBackColor = false;
            this.btn_category_start_update.Click += new System.EventHandler(this.btn_category_start_update_Click);
            //
            // btn_category_update
            //
            this.btn_category_update.BackColor = System.Drawing.Color.Goldenrod;
            this.btn_category_update.FlatAppearance.BorderSize = 0;
            this.btn_category_update.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_category_update.ForeColor = System.Drawing.Color.White;
            this.btn_category_update.Location = new System.Drawing.Point(20, 220);
            this.btn_category_update.Name = "btn_category_update";
            this.btn_category_update.Size = new System.Drawing.Size(300, 32);
            this.btn_category_update.TabIndex = 5;
            this.btn_category_update.Text = "GÜNCELLE";
            this.btn_category_update.UseVisualStyleBackColor = false;
            this.btn_category_update.Click += new System.EventHandler(this.btn_category_update_Click);
            //
            // btn_category_delete
            //
            this.btn_category_delete.BackColor = System.Drawing.Color.Firebrick;
            this.btn_category_delete.FlatAppearance.BorderSize = 0;
            this.btn_category_delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_category_delete.ForeColor = System.Drawing.Color.White;
            this.btn_category_delete.Location = new System.Drawing.Point(20, 260);
            this.btn_category_delete.Name = "btn_category_delete";
            this.btn_category_delete.Size = new System.Drawing.Size(300, 32);
            this.btn_category_delete.TabIndex = 6;
            this.btn_category_delete.Text = "SİL";
            this.btn_category_delete.UseVisualStyleBackColor = false;
            this.btn_category_delete.Click += new System.EventHandler(this.btn_category_delete_Click);
            //
            // dgv_category
            //
            this.dgv_category.AllowUserToAddRows = false;
            this.dgv_category.AllowUserToDeleteRows = false;
            this.dgv_category.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_category.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_category.BackgroundColor = System.Drawing.Color.White;
            this.dgv_category.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_category.Location = new System.Drawing.Point(360, 20);
            this.dgv_category.MultiSelect = false;
            this.dgv_category.Name = "dgv_category";
            this.dgv_category.ReadOnly = true;
            this.dgv_category.RowHeadersVisible = false;
            this.dgv_category.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_category.Size = new System.Drawing.Size(790, 600);
            this.dgv_category.TabIndex = 7;
            //
            // tab_products
            //
            this.tab_products.BackColor = System.Drawing.Color.White;
            this.tab_products.Controls.Add(this.lbl_product_name);
            this.tab_products.Controls.Add(this.txt_product_name);
            this.tab_products.Controls.Add(this.lbl_product_category);
            this.tab_products.Controls.Add(this.combo_product_category);
            this.tab_products.Controls.Add(this.lbl_product_price);
            this.tab_products.Controls.Add(this.txt_product_price);
            this.tab_products.Controls.Add(this.lbl_product_stock);
            this.tab_products.Controls.Add(this.txt_product_stock);
            this.tab_products.Controls.Add(this.btn_product_save);
            this.tab_products.Controls.Add(this.btn_product_select);
            this.tab_products.Controls.Add(this.btn_product_start_update);
            this.tab_products.Controls.Add(this.btn_product_update);
            this.tab_products.Controls.Add(this.btn_product_delete);
            this.tab_products.Controls.Add(this.dgv_product);
            this.tab_products.Location = new System.Drawing.Point(4, 26);
            this.tab_products.Name = "tab_products";
            this.tab_products.Padding = new System.Windows.Forms.Padding(3);
            this.tab_products.Size = new System.Drawing.Size(1192, 670);
            this.tab_products.TabIndex = 1;
            this.tab_products.Text = "Ürünler";
            //
            // lbl_product_name
            //
            this.lbl_product_name.AutoSize = true;
            this.lbl_product_name.Location = new System.Drawing.Point(20, 20);
            this.lbl_product_name.Name = "lbl_product_name";
            this.lbl_product_name.Size = new System.Drawing.Size(61, 17);
            this.lbl_product_name.TabIndex = 0;
            this.lbl_product_name.Text = "Ürün Adı:";
            //
            // txt_product_name
            //
            this.txt_product_name.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_product_name.Location = new System.Drawing.Point(20, 44);
            this.txt_product_name.Name = "txt_product_name";
            this.txt_product_name.Size = new System.Drawing.Size(300, 25);
            this.txt_product_name.TabIndex = 1;
            //
            // lbl_product_category
            //
            this.lbl_product_category.AutoSize = true;
            this.lbl_product_category.Location = new System.Drawing.Point(20, 84);
            this.lbl_product_category.Name = "lbl_product_category";
            this.lbl_product_category.Size = new System.Drawing.Size(58, 17);
            this.lbl_product_category.TabIndex = 2;
            this.lbl_product_category.Text = "Kategori:";
            //
            // combo_product_category
            //
            this.combo_product_category.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_product_category.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.combo_product_category.FormattingEnabled = true;
            this.combo_product_category.Location = new System.Drawing.Point(20, 108);
            this.combo_product_category.Name = "combo_product_category";
            this.combo_product_category.Size = new System.Drawing.Size(300, 25);
            this.combo_product_category.TabIndex = 3;
            //
            // lbl_product_price
            //
            this.lbl_product_price.AutoSize = true;
            this.lbl_product_price.Location = new System.Drawing.Point(20, 148);
            this.lbl_product_price.Name = "lbl_product_price";
            this.lbl_product_price.Size = new System.Drawing.Size(40, 17);
            this.lbl_product_price.TabIndex = 4;
            this.lbl_product_price.Text = "Fiyat:";
            //
            // txt_product_price
            //
            this.txt_product_price.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_product_price.Location = new System.Drawing.Point(20, 172);
            this.txt_product_price.Name = "txt_product_price";
            this.txt_product_price.Size = new System.Drawing.Size(300, 25);
            this.txt_product_price.TabIndex = 5;
            //
            // lbl_product_stock
            //
            this.lbl_product_stock.AutoSize = true;
            this.lbl_product_stock.Location = new System.Drawing.Point(20, 212);
            this.lbl_product_stock.Name = "lbl_product_stock";
            this.lbl_product_stock.Size = new System.Drawing.Size(38, 17);
            this.lbl_product_stock.TabIndex = 6;
            this.lbl_product_stock.Text = "Stok:";
            //
            // txt_product_stock
            //
            this.txt_product_stock.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_product_stock.Location = new System.Drawing.Point(20, 236);
            this.txt_product_stock.Name = "txt_product_stock";
            this.txt_product_stock.Size = new System.Drawing.Size(300, 25);
            this.txt_product_stock.TabIndex = 7;
            //
            // btn_product_save
            //
            this.btn_product_save.BackColor = System.Drawing.Color.SeaGreen;
            this.btn_product_save.FlatAppearance.BorderSize = 0;
            this.btn_product_save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_product_save.ForeColor = System.Drawing.Color.White;
            this.btn_product_save.Location = new System.Drawing.Point(20, 292);
            this.btn_product_save.Name = "btn_product_save";
            this.btn_product_save.Size = new System.Drawing.Size(300, 32);
            this.btn_product_save.TabIndex = 8;
            this.btn_product_save.Text = "EKLE";
            this.btn_product_save.UseVisualStyleBackColor = false;
            this.btn_product_save.Click += new System.EventHandler(this.btn_product_save_Click);
            //
            // btn_product_select
            //
            this.btn_product_select.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_product_select.FlatAppearance.BorderSize = 0;
            this.btn_product_select.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_product_select.ForeColor = System.Drawing.Color.White;
            this.btn_product_select.Location = new System.Drawing.Point(20, 332);
            this.btn_product_select.Name = "btn_product_select";
            this.btn_product_select.Size = new System.Drawing.Size(300, 32);
            this.btn_product_select.TabIndex = 9;
            this.btn_product_select.Text = "LİSTELE";
            this.btn_product_select.UseVisualStyleBackColor = false;
            this.btn_product_select.Click += new System.EventHandler(this.btn_product_select_Click);
            //
            // btn_product_start_update
            //
            this.btn_product_start_update.BackColor = System.Drawing.Color.DarkOrange;
            this.btn_product_start_update.FlatAppearance.BorderSize = 0;
            this.btn_product_start_update.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_product_start_update.ForeColor = System.Drawing.Color.White;
            this.btn_product_start_update.Location = new System.Drawing.Point(20, 372);
            this.btn_product_start_update.Name = "btn_product_start_update";
            this.btn_product_start_update.Size = new System.Drawing.Size(300, 32);
            this.btn_product_start_update.TabIndex = 10;
            this.btn_product_start_update.Text = "GÜNCELLEME BAŞLAT";
            this.btn_product_start_update.UseVisualStyleBackColor = false;
            this.btn_product_start_update.Click += new System.EventHandler(this.btn_product_start_update_Click);
            //
            // btn_product_update
            //
            this.btn_product_update.BackColor = System.Drawing.Color.Goldenrod;
            this.btn_product_update.FlatAppearance.BorderSize = 0;
            this.btn_product_update.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_product_update.ForeColor = System.Drawing.Color.White;
            this.btn_product_update.Location = new System.Drawing.Point(20, 412);
            this.btn_product_update.Name = "btn_product_update";
            this.btn_product_update.Size = new System.Drawing.Size(300, 32);
            this.btn_product_update.TabIndex = 11;
            this.btn_product_update.Text = "GÜNCELLE";
            this.btn_product_update.UseVisualStyleBackColor = false;
            this.btn_product_update.Click += new System.EventHandler(this.btn_product_update_Click);
            //
            // btn_product_delete
            //
            this.btn_product_delete.BackColor = System.Drawing.Color.Firebrick;
            this.btn_product_delete.FlatAppearance.BorderSize = 0;
            this.btn_product_delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_product_delete.ForeColor = System.Drawing.Color.White;
            this.btn_product_delete.Location = new System.Drawing.Point(20, 452);
            this.btn_product_delete.Name = "btn_product_delete";
            this.btn_product_delete.Size = new System.Drawing.Size(300, 32);
            this.btn_product_delete.TabIndex = 12;
            this.btn_product_delete.Text = "SİL";
            this.btn_product_delete.UseVisualStyleBackColor = false;
            this.btn_product_delete.Click += new System.EventHandler(this.btn_product_delete_Click);
            //
            // dgv_product
            //
            this.dgv_product.AllowUserToAddRows = false;
            this.dgv_product.AllowUserToDeleteRows = false;
            this.dgv_product.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_product.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_product.BackgroundColor = System.Drawing.Color.White;
            this.dgv_product.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_product.Location = new System.Drawing.Point(360, 20);
            this.dgv_product.MultiSelect = false;
            this.dgv_product.Name = "dgv_product";
            this.dgv_product.ReadOnly = true;
            this.dgv_product.RowHeadersVisible = false;
            this.dgv_product.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_product.Size = new System.Drawing.Size(790, 600);
            this.dgv_product.TabIndex = 13;
            //
            // tab_customers
            //
            this.tab_customers.BackColor = System.Drawing.Color.White;
            this.tab_customers.Controls.Add(this.lbl_customer_name);
            this.tab_customers.Controls.Add(this.txt_customer_name);
            this.tab_customers.Controls.Add(this.lbl_customer_surname);
            this.tab_customers.Controls.Add(this.txt_customer_surname);
            this.tab_customers.Controls.Add(this.lbl_customer_tel);
            this.tab_customers.Controls.Add(this.masked_customer_tel);
            this.tab_customers.Controls.Add(this.lbl_customer_mail);
            this.tab_customers.Controls.Add(this.txt_customer_mail);
            this.tab_customers.Controls.Add(this.btn_customer_save);
            this.tab_customers.Controls.Add(this.btn_customer_select);
            this.tab_customers.Controls.Add(this.btn_customer_start_update);
            this.tab_customers.Controls.Add(this.btn_customer_update);
            this.tab_customers.Controls.Add(this.btn_customer_delete);
            this.tab_customers.Controls.Add(this.dgv_customer);
            this.tab_customers.Location = new System.Drawing.Point(4, 26);
            this.tab_customers.Name = "tab_customers";
            this.tab_customers.Padding = new System.Windows.Forms.Padding(3);
            this.tab_customers.Size = new System.Drawing.Size(1192, 670);
            this.tab_customers.TabIndex = 2;
            this.tab_customers.Text = "Müşteriler";
            //
            // lbl_customer_name
            //
            this.lbl_customer_name.AutoSize = true;
            this.lbl_customer_name.Location = new System.Drawing.Point(20, 20);
            this.lbl_customer_name.Name = "lbl_customer_name";
            this.lbl_customer_name.Size = new System.Drawing.Size(27, 17);
            this.lbl_customer_name.TabIndex = 0;
            this.lbl_customer_name.Text = "Ad:";
            //
            // txt_customer_name
            //
            this.txt_customer_name.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_customer_name.Location = new System.Drawing.Point(20, 44);
            this.txt_customer_name.Name = "txt_customer_name";
            this.txt_customer_name.Size = new System.Drawing.Size(300, 25);
            this.txt_customer_name.TabIndex = 1;
            //
            // lbl_customer_surname
            //
            this.lbl_customer_surname.AutoSize = true;
            this.lbl_customer_surname.Location = new System.Drawing.Point(20, 84);
            this.lbl_customer_surname.Name = "lbl_customer_surname";
            this.lbl_customer_surname.Size = new System.Drawing.Size(48, 17);
            this.lbl_customer_surname.TabIndex = 2;
            this.lbl_customer_surname.Text = "Soyad:";
            //
            // txt_customer_surname
            //
            this.txt_customer_surname.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_customer_surname.Location = new System.Drawing.Point(20, 108);
            this.txt_customer_surname.Name = "txt_customer_surname";
            this.txt_customer_surname.Size = new System.Drawing.Size(300, 25);
            this.txt_customer_surname.TabIndex = 3;
            //
            // lbl_customer_tel
            //
            this.lbl_customer_tel.AutoSize = true;
            this.lbl_customer_tel.Location = new System.Drawing.Point(20, 148);
            this.lbl_customer_tel.Name = "lbl_customer_tel";
            this.lbl_customer_tel.Size = new System.Drawing.Size(50, 17);
            this.lbl_customer_tel.TabIndex = 4;
            this.lbl_customer_tel.Text = "Telefon:";
            //
            // masked_customer_tel
            //
            this.masked_customer_tel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.masked_customer_tel.Location = new System.Drawing.Point(20, 172);
            this.masked_customer_tel.Mask = "(999) 999 99 99";
            this.masked_customer_tel.Name = "masked_customer_tel";
            this.masked_customer_tel.Size = new System.Drawing.Size(300, 25);
            this.masked_customer_tel.TabIndex = 5;
            //
            // lbl_customer_mail
            //
            this.lbl_customer_mail.AutoSize = true;
            this.lbl_customer_mail.Location = new System.Drawing.Point(20, 212);
            this.lbl_customer_mail.Name = "lbl_customer_mail";
            this.lbl_customer_mail.Size = new System.Drawing.Size(50, 17);
            this.lbl_customer_mail.TabIndex = 6;
            this.lbl_customer_mail.Text = "E-posta:";
            //
            // txt_customer_mail
            //
            this.txt_customer_mail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_customer_mail.Location = new System.Drawing.Point(20, 236);
            this.txt_customer_mail.Name = "txt_customer_mail";
            this.txt_customer_mail.Size = new System.Drawing.Size(300, 25);
            this.txt_customer_mail.TabIndex = 7;
            //
            // btn_customer_save
            //
            this.btn_customer_save.BackColor = System.Drawing.Color.SeaGreen;
            this.btn_customer_save.FlatAppearance.BorderSize = 0;
            this.btn_customer_save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_customer_save.ForeColor = System.Drawing.Color.White;
            this.btn_customer_save.Location = new System.Drawing.Point(20, 292);
            this.btn_customer_save.Name = "btn_customer_save";
            this.btn_customer_save.Size = new System.Drawing.Size(300, 32);
            this.btn_customer_save.TabIndex = 8;
            this.btn_customer_save.Text = "EKLE";
            this.btn_customer_save.UseVisualStyleBackColor = false;
            this.btn_customer_save.Click += new System.EventHandler(this.btn_customer_save_Click);
            //
            // btn_customer_select
            //
            this.btn_customer_select.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_customer_select.FlatAppearance.BorderSize = 0;
            this.btn_customer_select.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_customer_select.ForeColor = System.Drawing.Color.White;
            this.btn_customer_select.Location = new System.Drawing.Point(20, 332);
            this.btn_customer_select.Name = "btn_customer_select";
            this.btn_customer_select.Size = new System.Drawing.Size(300, 32);
            this.btn_customer_select.TabIndex = 9;
            this.btn_customer_select.Text = "LİSTELE";
            this.btn_customer_select.UseVisualStyleBackColor = false;
            this.btn_customer_select.Click += new System.EventHandler(this.btn_customer_select_Click);
            //
            // btn_customer_start_update
            //
            this.btn_customer_start_update.BackColor = System.Drawing.Color.DarkOrange;
            this.btn_customer_start_update.FlatAppearance.BorderSize = 0;
            this.btn_customer_start_update.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_customer_start_update.ForeColor = System.Drawing.Color.White;
            this.btn_customer_start_update.Location = new System.Drawing.Point(20, 372);
            this.btn_customer_start_update.Name = "btn_customer_start_update";
            this.btn_customer_start_update.Size = new System.Drawing.Size(300, 32);
            this.btn_customer_start_update.TabIndex = 10;
            this.btn_customer_start_update.Text = "GÜNCELLEME BAŞLAT";
            this.btn_customer_start_update.UseVisualStyleBackColor = false;
            this.btn_customer_start_update.Click += new System.EventHandler(this.btn_customer_start_update_Click);
            //
            // btn_customer_update
            //
            this.btn_customer_update.BackColor = System.Drawing.Color.Goldenrod;
            this.btn_customer_update.FlatAppearance.BorderSize = 0;
            this.btn_customer_update.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_customer_update.ForeColor = System.Drawing.Color.White;
            this.btn_customer_update.Location = new System.Drawing.Point(20, 412);
            this.btn_customer_update.Name = "btn_customer_update";
            this.btn_customer_update.Size = new System.Drawing.Size(300, 32);
            this.btn_customer_update.TabIndex = 11;
            this.btn_customer_update.Text = "GÜNCELLE";
            this.btn_customer_update.UseVisualStyleBackColor = false;
            this.btn_customer_update.Click += new System.EventHandler(this.btn_customer_update_Click);
            //
            // btn_customer_delete
            //
            this.btn_customer_delete.BackColor = System.Drawing.Color.Firebrick;
            this.btn_customer_delete.FlatAppearance.BorderSize = 0;
            this.btn_customer_delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_customer_delete.ForeColor = System.Drawing.Color.White;
            this.btn_customer_delete.Location = new System.Drawing.Point(20, 452);
            this.btn_customer_delete.Name = "btn_customer_delete";
            this.btn_customer_delete.Size = new System.Drawing.Size(300, 32);
            this.btn_customer_delete.TabIndex = 12;
            this.btn_customer_delete.Text = "SİL";
            this.btn_customer_delete.UseVisualStyleBackColor = false;
            this.btn_customer_delete.Click += new System.EventHandler(this.btn_customer_delete_Click);
            //
            // dgv_customer
            //
            this.dgv_customer.AllowUserToAddRows = false;
            this.dgv_customer.AllowUserToDeleteRows = false;
            this.dgv_customer.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_customer.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_customer.BackgroundColor = System.Drawing.Color.White;
            this.dgv_customer.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_customer.Location = new System.Drawing.Point(360, 20);
            this.dgv_customer.MultiSelect = false;
            this.dgv_customer.Name = "dgv_customer";
            this.dgv_customer.ReadOnly = true;
            this.dgv_customer.RowHeadersVisible = false;
            this.dgv_customer.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_customer.Size = new System.Drawing.Size(790, 600);
            this.dgv_customer.TabIndex = 13;
            //
            // tab_employees
            //
            this.tab_employees.BackColor = System.Drawing.Color.White;
            this.tab_employees.Controls.Add(this.lbl_employee_name);
            this.tab_employees.Controls.Add(this.txt_employee_name);
            this.tab_employees.Controls.Add(this.lbl_employee_surname);
            this.tab_employees.Controls.Add(this.txt_employee_surname);
            this.tab_employees.Controls.Add(this.lbl_employee_tel);
            this.tab_employees.Controls.Add(this.masked_employee_tel);
            this.tab_employees.Controls.Add(this.lbl_employee_salary);
            this.tab_employees.Controls.Add(this.txt_employee_salary);
            this.tab_employees.Controls.Add(this.btn_employee_save);
            this.tab_employees.Controls.Add(this.btn_employee_select);
            this.tab_employees.Controls.Add(this.btn_employee_start_update);
            this.tab_employees.Controls.Add(this.btn_employee_update);
            this.tab_employees.Controls.Add(this.btn_employee_delete);
            this.tab_employees.Controls.Add(this.dgv_employee);
            this.tab_employees.Location = new System.Drawing.Point(4, 26);
            this.tab_employees.Name = "tab_employees";
            this.tab_employees.Padding = new System.Windows.Forms.Padding(3);
            this.tab_employees.Size = new System.Drawing.Size(1192, 670);
            this.tab_employees.TabIndex = 3;
            this.tab_employees.Text = "Personel";
            //
            // lbl_employee_name
            //
            this.lbl_employee_name.AutoSize = true;
            this.lbl_employee_name.Location = new System.Drawing.Point(20, 20);
            this.lbl_employee_name.Name = "lbl_employee_name";
            this.lbl_employee_name.Size = new System.Drawing.Size(27, 17);
            this.lbl_employee_name.TabIndex = 0;
            this.lbl_employee_name.Text = "Ad:";
            //
            // txt_employee_name
            //
            this.txt_employee_name.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_employee_name.Location = new System.Drawing.Point(20, 44);
            this.txt_employee_name.Name = "txt_employee_name";
            this.txt_employee_name.Size = new System.Drawing.Size(300, 25);
            this.txt_employee_name.TabIndex = 1;
            //
            // lbl_employee_surname
            //
            this.lbl_employee_surname.AutoSize = true;
            this.lbl_employee_surname.Location = new System.Drawing.Point(20, 84);
            this.lbl_employee_surname.Name = "lbl_employee_surname";
            this.lbl_employee_surname.Size = new System.Drawing.Size(48, 17);
            this.lbl_employee_surname.TabIndex = 2;
            this.lbl_employee_surname.Text = "Soyad:";
            //
            // txt_employee_surname
            //
            this.txt_employee_surname.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_employee_surname.Location = new System.Drawing.Point(20, 108);
            this.txt_employee_surname.Name = "txt_employee_surname";
            this.txt_employee_surname.Size = new System.Drawing.Size(300, 25);
            this.txt_employee_surname.TabIndex = 3;
            //
            // lbl_employee_tel
            //
            this.lbl_employee_tel.AutoSize = true;
            this.lbl_employee_tel.Location = new System.Drawing.Point(20, 148);
            this.lbl_employee_tel.Name = "lbl_employee_tel";
            this.lbl_employee_tel.Size = new System.Drawing.Size(50, 17);
            this.lbl_employee_tel.TabIndex = 4;
            this.lbl_employee_tel.Text = "Telefon:";
            //
            // masked_employee_tel
            //
            this.masked_employee_tel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.masked_employee_tel.Location = new System.Drawing.Point(20, 172);
            this.masked_employee_tel.Mask = "(999) 999 99 99";
            this.masked_employee_tel.Name = "masked_employee_tel";
            this.masked_employee_tel.Size = new System.Drawing.Size(300, 25);
            this.masked_employee_tel.TabIndex = 5;
            //
            // lbl_employee_salary
            //
            this.lbl_employee_salary.AutoSize = true;
            this.lbl_employee_salary.Location = new System.Drawing.Point(20, 212);
            this.lbl_employee_salary.Name = "lbl_employee_salary";
            this.lbl_employee_salary.Size = new System.Drawing.Size(43, 17);
            this.lbl_employee_salary.TabIndex = 6;
            this.lbl_employee_salary.Text = "Maaş:";
            //
            // txt_employee_salary
            //
            this.txt_employee_salary.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_employee_salary.Location = new System.Drawing.Point(20, 236);
            this.txt_employee_salary.Name = "txt_employee_salary";
            this.txt_employee_salary.Size = new System.Drawing.Size(300, 25);
            this.txt_employee_salary.TabIndex = 7;
            //
            // btn_employee_save
            //
            this.btn_employee_save.BackColor = System.Drawing.Color.SeaGreen;
            this.btn_employee_save.FlatAppearance.BorderSize = 0;
            this.btn_employee_save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_employee_save.ForeColor = System.Drawing.Color.White;
            this.btn_employee_save.Location = new System.Drawing.Point(20, 292);
            this.btn_employee_save.Name = "btn_employee_save";
            this.btn_employee_save.Size = new System.Drawing.Size(300, 32);
            this.btn_employee_save.TabIndex = 8;
            this.btn_employee_save.Text = "EKLE";
            this.btn_employee_save.UseVisualStyleBackColor = false;
            this.btn_employee_save.Click += new System.EventHandler(this.btn_employee_save_Click);
            //
            // btn_employee_select
            //
            this.btn_employee_select.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_employee_select.FlatAppearance.BorderSize = 0;
            this.btn_employee_select.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_employee_select.ForeColor = System.Drawing.Color.White;
            this.btn_employee_select.Location = new System.Drawing.Point(20, 332);
            this.btn_employee_select.Name = "btn_employee_select";
            this.btn_employee_select.Size = new System.Drawing.Size(300, 32);
            this.btn_employee_select.TabIndex = 9;
            this.btn_employee_select.Text = "LİSTELE";
            this.btn_employee_select.UseVisualStyleBackColor = false;
            this.btn_employee_select.Click += new System.EventHandler(this.btn_employee_select_Click);
            //
            // btn_employee_start_update
            //
            this.btn_employee_start_update.BackColor = System.Drawing.Color.DarkOrange;
            this.btn_employee_start_update.FlatAppearance.BorderSize = 0;
            this.btn_employee_start_update.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_employee_start_update.ForeColor = System.Drawing.Color.White;
            this.btn_employee_start_update.Location = new System.Drawing.Point(20, 372);
            this.btn_employee_start_update.Name = "btn_employee_start_update";
            this.btn_employee_start_update.Size = new System.Drawing.Size(300, 32);
            this.btn_employee_start_update.TabIndex = 10;
            this.btn_employee_start_update.Text = "GÜNCELLEME BAŞLAT";
            this.btn_employee_start_update.UseVisualStyleBackColor = false;
            this.btn_employee_start_update.Click += new System.EventHandler(this.btn_employee_start_update_Click);
            //
            // btn_employee_update
            //
            this.btn_employee_update.BackColor = System.Drawing.Color.Goldenrod;
            this.btn_employee_update.FlatAppearance.BorderSize = 0;
            this.btn_employee_update.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_employee_update.ForeColor = System.Drawing.Color.White;
            this.btn_employee_update.Location = new System.Drawing.Point(20, 412);
            this.btn_employee_update.Name = "btn_employee_update";
            this.btn_employee_update.Size = new System.Drawing.Size(300, 32);
            this.btn_employee_update.TabIndex = 11;
            this.btn_employee_update.Text = "GÜNCELLE";
            this.btn_employee_update.UseVisualStyleBackColor = false;
            this.btn_employee_update.Click += new System.EventHandler(this.btn_employee_update_Click);
            //
            // btn_employee_delete
            //
            this.btn_employee_delete.BackColor = System.Drawing.Color.Firebrick;
            this.btn_employee_delete.FlatAppearance.BorderSize = 0;
            this.btn_employee_delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_employee_delete.ForeColor = System.Drawing.Color.White;
            this.btn_employee_delete.Location = new System.Drawing.Point(20, 452);
            this.btn_employee_delete.Name = "btn_employee_delete";
            this.btn_employee_delete.Size = new System.Drawing.Size(300, 32);
            this.btn_employee_delete.TabIndex = 12;
            this.btn_employee_delete.Text = "SİL";
            this.btn_employee_delete.UseVisualStyleBackColor = false;
            this.btn_employee_delete.Click += new System.EventHandler(this.btn_employee_delete_Click);
            //
            // dgv_employee
            //
            this.dgv_employee.AllowUserToAddRows = false;
            this.dgv_employee.AllowUserToDeleteRows = false;
            this.dgv_employee.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_employee.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_employee.BackgroundColor = System.Drawing.Color.White;
            this.dgv_employee.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_employee.Location = new System.Drawing.Point(360, 20);
            this.dgv_employee.MultiSelect = false;
            this.dgv_employee.Name = "dgv_employee";
            this.dgv_employee.ReadOnly = true;
            this.dgv_employee.RowHeadersVisible = false;
            this.dgv_employee.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_employee.Size = new System.Drawing.Size(790, 600);
            this.dgv_employee.TabIndex = 13;
            //
            // tab_sales
            //
            this.tab_sales.BackColor = System.Drawing.Color.White;
            this.tab_sales.Controls.Add(this.lbl_sale_product);
            this.tab_sales.Controls.Add(this.combo_sale_product);
            this.tab_sales.Controls.Add(this.lbl_sale_customer);
            this.tab_sales.Controls.Add(this.combo_sale_customer);
            this.tab_sales.Controls.Add(this.lbl_sale_employee);
            this.tab_sales.Controls.Add(this.combo_sale_employee);
            this.tab_sales.Controls.Add(this.lbl_sale_quantity);
            this.tab_sales.Controls.Add(this.txt_sale_quantity);
            this.tab_sales.Controls.Add(this.lbl_sale_price);
            this.tab_sales.Controls.Add(this.txt_sale_price);
            this.tab_sales.Controls.Add(this.lbl_sale_date);
            this.tab_sales.Controls.Add(this.dtp_sale_date);
            this.tab_sales.Controls.Add(this.btn_sale_save);
            this.tab_sales.Controls.Add(this.btn_sale_select);
            this.tab_sales.Controls.Add(this.btn_sale_start_update);
            this.tab_sales.Controls.Add(this.btn_sale_update);
            this.tab_sales.Controls.Add(this.btn_sale_delete);
            this.tab_sales.Controls.Add(this.dgv_sale);
            this.tab_sales.Location = new System.Drawing.Point(4, 26);
            this.tab_sales.Name = "tab_sales";
            this.tab_sales.Padding = new System.Windows.Forms.Padding(3);
            this.tab_sales.Size = new System.Drawing.Size(1192, 670);
            this.tab_sales.TabIndex = 4;
            this.tab_sales.Text = "Satışlar";
            //
            // lbl_sale_product
            //
            this.lbl_sale_product.AutoSize = true;
            this.lbl_sale_product.Location = new System.Drawing.Point(20, 20);
            this.lbl_sale_product.Name = "lbl_sale_product";
            this.lbl_sale_product.Size = new System.Drawing.Size(38, 17);
            this.lbl_sale_product.TabIndex = 0;
            this.lbl_sale_product.Text = "Ürün:";
            //
            // combo_sale_product
            //
            this.combo_sale_product.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_sale_product.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.combo_sale_product.FormattingEnabled = true;
            this.combo_sale_product.Location = new System.Drawing.Point(20, 44);
            this.combo_sale_product.Name = "combo_sale_product";
            this.combo_sale_product.Size = new System.Drawing.Size(300, 25);
            this.combo_sale_product.TabIndex = 1;
            this.combo_sale_product.SelectedIndexChanged += new System.EventHandler(this.combo_sale_product_SelectedIndexChanged);
            //
            // lbl_sale_customer
            //
            this.lbl_sale_customer.AutoSize = true;
            this.lbl_sale_customer.Location = new System.Drawing.Point(20, 84);
            this.lbl_sale_customer.Name = "lbl_sale_customer";
            this.lbl_sale_customer.Size = new System.Drawing.Size(54, 17);
            this.lbl_sale_customer.TabIndex = 2;
            this.lbl_sale_customer.Text = "Müşteri:";
            //
            // combo_sale_customer
            //
            this.combo_sale_customer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_sale_customer.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.combo_sale_customer.FormattingEnabled = true;
            this.combo_sale_customer.Location = new System.Drawing.Point(20, 108);
            this.combo_sale_customer.Name = "combo_sale_customer";
            this.combo_sale_customer.Size = new System.Drawing.Size(300, 25);
            this.combo_sale_customer.TabIndex = 3;
            //
            // lbl_sale_employee
            //
            this.lbl_sale_employee.AutoSize = true;
            this.lbl_sale_employee.Location = new System.Drawing.Point(20, 148);
            this.lbl_sale_employee.Name = "lbl_sale_employee";
            this.lbl_sale_employee.Size = new System.Drawing.Size(54, 17);
            this.lbl_sale_employee.TabIndex = 4;
            this.lbl_sale_employee.Text = "Personel:";
            //
            // combo_sale_employee
            //
            this.combo_sale_employee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_sale_employee.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.combo_sale_employee.FormattingEnabled = true;
            this.combo_sale_employee.Location = new System.Drawing.Point(20, 172);
            this.combo_sale_employee.Name = "combo_sale_employee";
            this.combo_sale_employee.Size = new System.Drawing.Size(300, 25);
            this.combo_sale_employee.TabIndex = 5;
            //
            // lbl_sale_quantity
            //
            this.lbl_sale_quantity.AutoSize = true;
            this.lbl_sale_quantity.Location = new System.Drawing.Point(20, 212);
            this.lbl_sale_quantity.Name = "lbl_sale_quantity";
            this.lbl_sale_quantity.Size = new System.Drawing.Size(41, 17);
            this.lbl_sale_quantity.TabIndex = 6;
            this.lbl_sale_quantity.Text = "Adet:";
            //
            // txt_sale_quantity
            //
            this.txt_sale_quantity.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_sale_quantity.Location = new System.Drawing.Point(20, 236);
            this.txt_sale_quantity.Name = "txt_sale_quantity";
            this.txt_sale_quantity.Size = new System.Drawing.Size(300, 25);
            this.txt_sale_quantity.TabIndex = 7;
            //
            // lbl_sale_price
            //
            this.lbl_sale_price.AutoSize = true;
            this.lbl_sale_price.Location = new System.Drawing.Point(20, 276);
            this.lbl_sale_price.Name = "lbl_sale_price";
            this.lbl_sale_price.Size = new System.Drawing.Size(69, 17);
            this.lbl_sale_price.TabIndex = 8;
            this.lbl_sale_price.Text = "Birim Fiyat:";
            //
            // txt_sale_price
            //
            this.txt_sale_price.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_sale_price.Location = new System.Drawing.Point(20, 300);
            this.txt_sale_price.Name = "txt_sale_price";
            this.txt_sale_price.Size = new System.Drawing.Size(300, 25);
            this.txt_sale_price.TabIndex = 9;
            //
            // lbl_sale_date
            //
            this.lbl_sale_date.AutoSize = true;
            this.lbl_sale_date.Location = new System.Drawing.Point(20, 340);
            this.lbl_sale_date.Name = "lbl_sale_date";
            this.lbl_sale_date.Size = new System.Drawing.Size(39, 17);
            this.lbl_sale_date.TabIndex = 10;
            this.lbl_sale_date.Text = "Tarih:";
            //
            // dtp_sale_date
            //
            this.dtp_sale_date.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtp_sale_date.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp_sale_date.Location = new System.Drawing.Point(20, 364);
            this.dtp_sale_date.Name = "dtp_sale_date";
            this.dtp_sale_date.Size = new System.Drawing.Size(300, 25);
            this.dtp_sale_date.TabIndex = 11;
            //
            // btn_sale_save
            //
            this.btn_sale_save.BackColor = System.Drawing.Color.SeaGreen;
            this.btn_sale_save.FlatAppearance.BorderSize = 0;
            this.btn_sale_save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_sale_save.ForeColor = System.Drawing.Color.White;
            this.btn_sale_save.Location = new System.Drawing.Point(20, 410);
            this.btn_sale_save.Name = "btn_sale_save";
            this.btn_sale_save.Size = new System.Drawing.Size(300, 32);
            this.btn_sale_save.TabIndex = 12;
            this.btn_sale_save.Text = "EKLE";
            this.btn_sale_save.UseVisualStyleBackColor = false;
            this.btn_sale_save.Click += new System.EventHandler(this.btn_sale_save_Click);
            //
            // btn_sale_select
            //
            this.btn_sale_select.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_sale_select.FlatAppearance.BorderSize = 0;
            this.btn_sale_select.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_sale_select.ForeColor = System.Drawing.Color.White;
            this.btn_sale_select.Location = new System.Drawing.Point(20, 450);
            this.btn_sale_select.Name = "btn_sale_select";
            this.btn_sale_select.Size = new System.Drawing.Size(300, 32);
            this.btn_sale_select.TabIndex = 13;
            this.btn_sale_select.Text = "LİSTELE";
            this.btn_sale_select.UseVisualStyleBackColor = false;
            this.btn_sale_select.Click += new System.EventHandler(this.btn_sale_select_Click);
            //
            // btn_sale_start_update
            //
            this.btn_sale_start_update.BackColor = System.Drawing.Color.DarkOrange;
            this.btn_sale_start_update.FlatAppearance.BorderSize = 0;
            this.btn_sale_start_update.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_sale_start_update.ForeColor = System.Drawing.Color.White;
            this.btn_sale_start_update.Location = new System.Drawing.Point(20, 490);
            this.btn_sale_start_update.Name = "btn_sale_start_update";
            this.btn_sale_start_update.Size = new System.Drawing.Size(300, 32);
            this.btn_sale_start_update.TabIndex = 14;
            this.btn_sale_start_update.Text = "GÜNCELLEME BAŞLAT";
            this.btn_sale_start_update.UseVisualStyleBackColor = false;
            this.btn_sale_start_update.Click += new System.EventHandler(this.btn_sale_start_update_Click);
            //
            // btn_sale_update
            //
            this.btn_sale_update.BackColor = System.Drawing.Color.Goldenrod;
            this.btn_sale_update.FlatAppearance.BorderSize = 0;
            this.btn_sale_update.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_sale_update.ForeColor = System.Drawing.Color.White;
            this.btn_sale_update.Location = new System.Drawing.Point(20, 530);
            this.btn_sale_update.Name = "btn_sale_update";
            this.btn_sale_update.Size = new System.Drawing.Size(300, 32);
            this.btn_sale_update.TabIndex = 15;
            this.btn_sale_update.Text = "GÜNCELLE";
            this.btn_sale_update.UseVisualStyleBackColor = false;
            this.btn_sale_update.Click += new System.EventHandler(this.btn_sale_update_Click);
            //
            // btn_sale_delete
            //
            this.btn_sale_delete.BackColor = System.Drawing.Color.Firebrick;
            this.btn_sale_delete.FlatAppearance.BorderSize = 0;
            this.btn_sale_delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_sale_delete.ForeColor = System.Drawing.Color.White;
            this.btn_sale_delete.Location = new System.Drawing.Point(20, 570);
            this.btn_sale_delete.Name = "btn_sale_delete";
            this.btn_sale_delete.Size = new System.Drawing.Size(300, 32);
            this.btn_sale_delete.TabIndex = 16;
            this.btn_sale_delete.Text = "SİL";
            this.btn_sale_delete.UseVisualStyleBackColor = false;
            this.btn_sale_delete.Click += new System.EventHandler(this.btn_sale_delete_Click);
            //
            // dgv_sale
            //
            this.dgv_sale.AllowUserToAddRows = false;
            this.dgv_sale.AllowUserToDeleteRows = false;
            this.dgv_sale.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_sale.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_sale.BackgroundColor = System.Drawing.Color.White;
            this.dgv_sale.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_sale.Location = new System.Drawing.Point(360, 20);
            this.dgv_sale.MultiSelect = false;
            this.dgv_sale.Name = "dgv_sale";
            this.dgv_sale.ReadOnly = true;
            this.dgv_sale.RowHeadersVisible = false;
            this.dgv_sale.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_sale.Size = new System.Drawing.Size(790, 600);
            this.dgv_sale.TabIndex = 17;
            //
            // tab_reports
            //
            this.tab_reports.BackColor = System.Drawing.Color.White;
            this.tab_reports.Controls.Add(this.lbl_report_start);
            this.tab_reports.Controls.Add(this.dtp_report_start);
            this.tab_reports.Controls.Add(this.lbl_report_end);
            this.tab_reports.Controls.Add(this.dtp_report_end);
            this.tab_reports.Controls.Add(this.lbl_report_category);
            this.tab_reports.Controls.Add(this.combo_report_category);
            this.tab_reports.Controls.Add(this.btn_report_list);
            this.tab_reports.Controls.Add(this.btn_report_reset);
            this.tab_reports.Controls.Add(this.lbl_report_info);
            this.tab_reports.Controls.Add(this.panel_report_card1);
            this.tab_reports.Controls.Add(this.panel_report_card2);
            this.tab_reports.Controls.Add(this.panel_report_card3);
            this.tab_reports.Controls.Add(this.panel_report_card4);
            this.tab_reports.Controls.Add(this.lbl_report_top_title);
            this.tab_reports.Controls.Add(this.dgv_report_top);
            this.tab_reports.Controls.Add(this.lbl_report_category_title);
            this.tab_reports.Controls.Add(this.dgv_report_category);
            this.tab_reports.Location = new System.Drawing.Point(4, 26);
            this.tab_reports.Name = "tab_reports";
            this.tab_reports.Padding = new System.Windows.Forms.Padding(3);
            this.tab_reports.Size = new System.Drawing.Size(1192, 670);
            this.tab_reports.TabIndex = 5;
            this.tab_reports.Text = "Raporlar";
            //
            // lbl_report_start
            //
            this.lbl_report_start.AutoSize = true;
            this.lbl_report_start.Location = new System.Drawing.Point(20, 22);
            this.lbl_report_start.Name = "lbl_report_start";
            this.lbl_report_start.Size = new System.Drawing.Size(108, 17);
            this.lbl_report_start.TabIndex = 0;
            this.lbl_report_start.Text = "Başlangıç Tarihi:";
            //
            // dtp_report_start
            //
            this.dtp_report_start.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtp_report_start.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp_report_start.Location = new System.Drawing.Point(20, 46);
            this.dtp_report_start.Name = "dtp_report_start";
            this.dtp_report_start.Size = new System.Drawing.Size(150, 25);
            this.dtp_report_start.TabIndex = 1;
            //
            // lbl_report_end
            //
            this.lbl_report_end.AutoSize = true;
            this.lbl_report_end.Location = new System.Drawing.Point(185, 22);
            this.lbl_report_end.Name = "lbl_report_end";
            this.lbl_report_end.Size = new System.Drawing.Size(80, 17);
            this.lbl_report_end.TabIndex = 2;
            this.lbl_report_end.Text = "Bitiş Tarihi:";
            //
            // dtp_report_end
            //
            this.dtp_report_end.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtp_report_end.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp_report_end.Location = new System.Drawing.Point(185, 46);
            this.dtp_report_end.Name = "dtp_report_end";
            this.dtp_report_end.Size = new System.Drawing.Size(150, 25);
            this.dtp_report_end.TabIndex = 3;
            //
            // lbl_report_category
            //
            this.lbl_report_category.AutoSize = true;
            this.lbl_report_category.Location = new System.Drawing.Point(350, 22);
            this.lbl_report_category.Name = "lbl_report_category";
            this.lbl_report_category.Size = new System.Drawing.Size(63, 17);
            this.lbl_report_category.TabIndex = 4;
            this.lbl_report_category.Text = "Kategori:";
            //
            // combo_report_category
            //
            this.combo_report_category.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_report_category.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.combo_report_category.FormattingEnabled = true;
            this.combo_report_category.Location = new System.Drawing.Point(350, 46);
            this.combo_report_category.Name = "combo_report_category";
            this.combo_report_category.Size = new System.Drawing.Size(230, 25);
            this.combo_report_category.TabIndex = 5;
            //
            // btn_report_list
            //
            this.btn_report_list.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_report_list.FlatAppearance.BorderSize = 0;
            this.btn_report_list.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_report_list.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btn_report_list.ForeColor = System.Drawing.Color.White;
            this.btn_report_list.Location = new System.Drawing.Point(595, 42);
            this.btn_report_list.Name = "btn_report_list";
            this.btn_report_list.Size = new System.Drawing.Size(160, 32);
            this.btn_report_list.TabIndex = 6;
            this.btn_report_list.Text = "RAPORU GETİR";
            this.btn_report_list.UseVisualStyleBackColor = false;
            this.btn_report_list.Click += new System.EventHandler(this.btn_report_list_Click);
            //
            // btn_report_reset
            //
            this.btn_report_reset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btn_report_reset.FlatAppearance.BorderSize = 0;
            this.btn_report_reset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_report_reset.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btn_report_reset.ForeColor = System.Drawing.Color.White;
            this.btn_report_reset.Location = new System.Drawing.Point(770, 42);
            this.btn_report_reset.Name = "btn_report_reset";
            this.btn_report_reset.Size = new System.Drawing.Size(170, 32);
            this.btn_report_reset.TabIndex = 7;
            this.btn_report_reset.Text = "FİLTRELERİ SIFIRLA";
            this.btn_report_reset.UseVisualStyleBackColor = false;
            this.btn_report_reset.Click += new System.EventHandler(this.btn_report_reset_Click);
            //
            // lbl_report_info
            //
            this.lbl_report_info.AutoSize = true;
            this.lbl_report_info.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_report_info.ForeColor = System.Drawing.Color.DimGray;
            this.lbl_report_info.Location = new System.Drawing.Point(955, 51);
            this.lbl_report_info.Name = "lbl_report_info";
            this.lbl_report_info.TabIndex = 8;
            //
            // panel_report_card1
            //
            this.panel_report_card1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(245)))), ((int)(((byte)(233)))));
            this.panel_report_card1.Controls.Add(this.lbl_report_card1_title);
            this.panel_report_card1.Controls.Add(this.lbl_report_total_count);
            this.panel_report_card1.Location = new System.Drawing.Point(20, 92);
            this.panel_report_card1.Name = "panel_report_card1";
            this.panel_report_card1.Size = new System.Drawing.Size(276, 82);
            this.panel_report_card1.TabIndex = 9;
            //
            // lbl_report_card1_title
            //
            this.lbl_report_card1_title.AutoSize = true;
            this.lbl_report_card1_title.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lbl_report_card1_title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lbl_report_card1_title.Location = new System.Drawing.Point(14, 10);
            this.lbl_report_card1_title.Name = "lbl_report_card1_title";
            this.lbl_report_card1_title.Size = new System.Drawing.Size(130, 16);
            this.lbl_report_card1_title.TabIndex = 0;
            this.lbl_report_card1_title.Text = "TOPLAM SATIŞ ADEDİ";
            //
            // lbl_report_total_count
            //
            this.lbl_report_total_count.AutoSize = true;
            this.lbl_report_total_count.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lbl_report_total_count.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(94)))), ((int)(((byte)(32)))));
            this.lbl_report_total_count.Location = new System.Drawing.Point(12, 34);
            this.lbl_report_total_count.Name = "lbl_report_total_count";
            this.lbl_report_total_count.TabIndex = 1;
            this.lbl_report_total_count.Text = "0";
            //
            // panel_report_card2
            //
            this.panel_report_card2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(242)))), ((int)(((byte)(253)))));
            this.panel_report_card2.Controls.Add(this.lbl_report_card2_title);
            this.panel_report_card2.Controls.Add(this.lbl_report_total_quantity);
            this.panel_report_card2.Location = new System.Drawing.Point(312, 92);
            this.panel_report_card2.Name = "panel_report_card2";
            this.panel_report_card2.Size = new System.Drawing.Size(276, 82);
            this.panel_report_card2.TabIndex = 10;
            //
            // lbl_report_card2_title
            //
            this.lbl_report_card2_title.AutoSize = true;
            this.lbl_report_card2_title.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lbl_report_card2_title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lbl_report_card2_title.Location = new System.Drawing.Point(14, 10);
            this.lbl_report_card2_title.Name = "lbl_report_card2_title";
            this.lbl_report_card2_title.Size = new System.Drawing.Size(132, 16);
            this.lbl_report_card2_title.TabIndex = 0;
            this.lbl_report_card2_title.Text = "SATILAN ÜRÜN ADEDİ";
            //
            // lbl_report_total_quantity
            //
            this.lbl_report_total_quantity.AutoSize = true;
            this.lbl_report_total_quantity.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lbl_report_total_quantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.lbl_report_total_quantity.Location = new System.Drawing.Point(12, 34);
            this.lbl_report_total_quantity.Name = "lbl_report_total_quantity";
            this.lbl_report_total_quantity.TabIndex = 1;
            this.lbl_report_total_quantity.Text = "0";
            //
            // panel_report_card3
            //
            this.panel_report_card3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(225)))));
            this.panel_report_card3.Controls.Add(this.lbl_report_card3_title);
            this.panel_report_card3.Controls.Add(this.lbl_report_total_revenue);
            this.panel_report_card3.Location = new System.Drawing.Point(604, 92);
            this.panel_report_card3.Name = "panel_report_card3";
            this.panel_report_card3.Size = new System.Drawing.Size(276, 82);
            this.panel_report_card3.TabIndex = 11;
            //
            // lbl_report_card3_title
            //
            this.lbl_report_card3_title.AutoSize = true;
            this.lbl_report_card3_title.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lbl_report_card3_title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lbl_report_card3_title.Location = new System.Drawing.Point(14, 10);
            this.lbl_report_card3_title.Name = "lbl_report_card3_title";
            this.lbl_report_card3_title.Size = new System.Drawing.Size(88, 16);
            this.lbl_report_card3_title.TabIndex = 0;
            this.lbl_report_card3_title.Text = "TOPLAM CİRO";
            //
            // lbl_report_total_revenue
            //
            this.lbl_report_total_revenue.AutoSize = true;
            this.lbl_report_total_revenue.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lbl_report_total_revenue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(64)))), ((int)(((byte)(14)))));
            this.lbl_report_total_revenue.Location = new System.Drawing.Point(12, 34);
            this.lbl_report_total_revenue.Name = "lbl_report_total_revenue";
            this.lbl_report_total_revenue.TabIndex = 1;
            this.lbl_report_total_revenue.Text = "₺0,00";
            //
            // panel_report_card4
            //
            this.panel_report_card4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(229)))), ((int)(((byte)(245)))));
            this.panel_report_card4.Controls.Add(this.lbl_report_card4_title);
            this.panel_report_card4.Controls.Add(this.lbl_report_average_sale);
            this.panel_report_card4.Location = new System.Drawing.Point(896, 92);
            this.panel_report_card4.Name = "panel_report_card4";
            this.panel_report_card4.Size = new System.Drawing.Size(276, 82);
            this.panel_report_card4.TabIndex = 12;
            //
            // lbl_report_card4_title
            //
            this.lbl_report_card4_title.AutoSize = true;
            this.lbl_report_card4_title.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lbl_report_card4_title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lbl_report_card4_title.Location = new System.Drawing.Point(14, 10);
            this.lbl_report_card4_title.Name = "lbl_report_card4_title";
            this.lbl_report_card4_title.Size = new System.Drawing.Size(152, 16);
            this.lbl_report_card4_title.TabIndex = 0;
            this.lbl_report_card4_title.Text = "ORTALAMA SATIŞ TUTARI";
            //
            // lbl_report_average_sale
            //
            this.lbl_report_average_sale.AutoSize = true;
            this.lbl_report_average_sale.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lbl_report_average_sale.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(33)))), ((int)(((byte)(168)))));
            this.lbl_report_average_sale.Location = new System.Drawing.Point(12, 34);
            this.lbl_report_average_sale.Name = "lbl_report_average_sale";
            this.lbl_report_average_sale.TabIndex = 1;
            this.lbl_report_average_sale.Text = "₺0,00";
            //
            // lbl_report_top_title
            //
            this.lbl_report_top_title.AutoSize = true;
            this.lbl_report_top_title.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_report_top_title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lbl_report_top_title.Location = new System.Drawing.Point(20, 192);
            this.lbl_report_top_title.Name = "lbl_report_top_title";
            this.lbl_report_top_title.Size = new System.Drawing.Size(210, 19);
            this.lbl_report_top_title.TabIndex = 13;
            this.lbl_report_top_title.Text = "En Çok Satan Ürünler (İlk 5)";
            //
            // dgv_report_top
            //
            this.dgv_report_top.AllowUserToAddRows = false;
            this.dgv_report_top.AllowUserToDeleteRows = false;
            this.dgv_report_top.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dgv_report_top.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_report_top.BackgroundColor = System.Drawing.Color.White;
            this.dgv_report_top.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_report_top.Location = new System.Drawing.Point(20, 218);
            this.dgv_report_top.MultiSelect = false;
            this.dgv_report_top.Name = "dgv_report_top";
            this.dgv_report_top.ReadOnly = true;
            this.dgv_report_top.RowHeadersVisible = false;
            this.dgv_report_top.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_report_top.Size = new System.Drawing.Size(565, 430);
            this.dgv_report_top.TabIndex = 14;
            //
            // lbl_report_category_title
            //
            this.lbl_report_category_title.AutoSize = true;
            this.lbl_report_category_title.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_report_category_title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lbl_report_category_title.Location = new System.Drawing.Point(600, 192);
            this.lbl_report_category_title.Name = "lbl_report_category_title";
            this.lbl_report_category_title.Size = new System.Drawing.Size(212, 19);
            this.lbl_report_category_title.TabIndex = 15;
            this.lbl_report_category_title.Text = "Kategori Bazında Satış Özeti";
            //
            // dgv_report_category
            //
            this.dgv_report_category.AllowUserToAddRows = false;
            this.dgv_report_category.AllowUserToDeleteRows = false;
            this.dgv_report_category.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_report_category.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_report_category.BackgroundColor = System.Drawing.Color.White;
            this.dgv_report_category.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_report_category.Location = new System.Drawing.Point(600, 218);
            this.dgv_report_category.MultiSelect = false;
            this.dgv_report_category.Name = "dgv_report_category";
            this.dgv_report_category.ReadOnly = true;
            this.dgv_report_category.RowHeadersVisible = false;
            this.dgv_report_category.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_report_category.Size = new System.Drawing.Size(572, 430);
            this.dgv_report_category.TabIndex = 16;
            //
            // Form_Main
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.tab_main);
            this.MinimumSize = new System.Drawing.Size(1024, 700);
            this.Name = "Form_Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Eylül Market";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form_Main_Load);
            this.tab_main.ResumeLayout(false);
            this.tab_categories.ResumeLayout(false);
            this.tab_categories.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_category)).EndInit();
            this.tab_products.ResumeLayout(false);
            this.tab_products.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_product)).EndInit();
            this.tab_customers.ResumeLayout(false);
            this.tab_customers.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_customer)).EndInit();
            this.tab_employees.ResumeLayout(false);
            this.tab_employees.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_employee)).EndInit();
            this.tab_sales.ResumeLayout(false);
            this.tab_sales.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_sale)).EndInit();
            this.tab_reports.ResumeLayout(false);
            this.tab_reports.PerformLayout();
            this.panel_report_card1.ResumeLayout(false);
            this.panel_report_card1.PerformLayout();
            this.panel_report_card2.ResumeLayout(false);
            this.panel_report_card2.PerformLayout();
            this.panel_report_card3.ResumeLayout(false);
            this.panel_report_card3.PerformLayout();
            this.panel_report_card4.ResumeLayout(false);
            this.panel_report_card4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_report_top)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_report_category)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tab_main;
        private System.Windows.Forms.TabPage tab_categories;
        private System.Windows.Forms.Label lbl_category_name;
        private System.Windows.Forms.TextBox txt_category_name;
        private System.Windows.Forms.Button btn_category_save;
        private System.Windows.Forms.Button btn_category_select;
        private System.Windows.Forms.Button btn_category_start_update;
        private System.Windows.Forms.Button btn_category_update;
        private System.Windows.Forms.Button btn_category_delete;
        private System.Windows.Forms.DataGridView dgv_category;
        private System.Windows.Forms.TabPage tab_products;
        private System.Windows.Forms.Label lbl_product_name;
        private System.Windows.Forms.TextBox txt_product_name;
        private System.Windows.Forms.Label lbl_product_category;
        private System.Windows.Forms.ComboBox combo_product_category;
        private System.Windows.Forms.Label lbl_product_price;
        private System.Windows.Forms.TextBox txt_product_price;
        private System.Windows.Forms.Label lbl_product_stock;
        private System.Windows.Forms.TextBox txt_product_stock;
        private System.Windows.Forms.Button btn_product_save;
        private System.Windows.Forms.Button btn_product_select;
        private System.Windows.Forms.Button btn_product_start_update;
        private System.Windows.Forms.Button btn_product_update;
        private System.Windows.Forms.Button btn_product_delete;
        private System.Windows.Forms.DataGridView dgv_product;
        private System.Windows.Forms.TabPage tab_customers;
        private System.Windows.Forms.Label lbl_customer_name;
        private System.Windows.Forms.TextBox txt_customer_name;
        private System.Windows.Forms.Label lbl_customer_surname;
        private System.Windows.Forms.TextBox txt_customer_surname;
        private System.Windows.Forms.Label lbl_customer_tel;
        private System.Windows.Forms.MaskedTextBox masked_customer_tel;
        private System.Windows.Forms.Label lbl_customer_mail;
        private System.Windows.Forms.TextBox txt_customer_mail;
        private System.Windows.Forms.Button btn_customer_save;
        private System.Windows.Forms.Button btn_customer_select;
        private System.Windows.Forms.Button btn_customer_start_update;
        private System.Windows.Forms.Button btn_customer_update;
        private System.Windows.Forms.Button btn_customer_delete;
        private System.Windows.Forms.DataGridView dgv_customer;
        private System.Windows.Forms.TabPage tab_employees;
        private System.Windows.Forms.Label lbl_employee_name;
        private System.Windows.Forms.TextBox txt_employee_name;
        private System.Windows.Forms.Label lbl_employee_surname;
        private System.Windows.Forms.TextBox txt_employee_surname;
        private System.Windows.Forms.Label lbl_employee_tel;
        private System.Windows.Forms.MaskedTextBox masked_employee_tel;
        private System.Windows.Forms.Label lbl_employee_salary;
        private System.Windows.Forms.TextBox txt_employee_salary;
        private System.Windows.Forms.Button btn_employee_save;
        private System.Windows.Forms.Button btn_employee_select;
        private System.Windows.Forms.Button btn_employee_start_update;
        private System.Windows.Forms.Button btn_employee_update;
        private System.Windows.Forms.Button btn_employee_delete;
        private System.Windows.Forms.DataGridView dgv_employee;
        private System.Windows.Forms.TabPage tab_sales;
        private System.Windows.Forms.Label lbl_sale_product;
        private System.Windows.Forms.ComboBox combo_sale_product;
        private System.Windows.Forms.Label lbl_sale_customer;
        private System.Windows.Forms.ComboBox combo_sale_customer;
        private System.Windows.Forms.Label lbl_sale_employee;
        private System.Windows.Forms.ComboBox combo_sale_employee;
        private System.Windows.Forms.Label lbl_sale_quantity;
        private System.Windows.Forms.TextBox txt_sale_quantity;
        private System.Windows.Forms.Label lbl_sale_price;
        private System.Windows.Forms.TextBox txt_sale_price;
        private System.Windows.Forms.Label lbl_sale_date;
        private System.Windows.Forms.DateTimePicker dtp_sale_date;
        private System.Windows.Forms.Button btn_sale_save;
        private System.Windows.Forms.Button btn_sale_select;
        private System.Windows.Forms.Button btn_sale_start_update;
        private System.Windows.Forms.Button btn_sale_update;
        private System.Windows.Forms.Button btn_sale_delete;
        private System.Windows.Forms.DataGridView dgv_sale;
        private System.Windows.Forms.TabPage tab_reports;
        private System.Windows.Forms.Label lbl_report_start;
        private System.Windows.Forms.DateTimePicker dtp_report_start;
        private System.Windows.Forms.Label lbl_report_end;
        private System.Windows.Forms.DateTimePicker dtp_report_end;
        private System.Windows.Forms.Label lbl_report_category;
        private System.Windows.Forms.ComboBox combo_report_category;
        private System.Windows.Forms.Button btn_report_list;
        private System.Windows.Forms.Button btn_report_reset;
        private System.Windows.Forms.Label lbl_report_info;
        private System.Windows.Forms.Panel panel_report_card1;
        private System.Windows.Forms.Label lbl_report_card1_title;
        private System.Windows.Forms.Label lbl_report_total_count;
        private System.Windows.Forms.Panel panel_report_card2;
        private System.Windows.Forms.Label lbl_report_card2_title;
        private System.Windows.Forms.Label lbl_report_total_quantity;
        private System.Windows.Forms.Panel panel_report_card3;
        private System.Windows.Forms.Label lbl_report_card3_title;
        private System.Windows.Forms.Label lbl_report_total_revenue;
        private System.Windows.Forms.Panel panel_report_card4;
        private System.Windows.Forms.Label lbl_report_card4_title;
        private System.Windows.Forms.Label lbl_report_average_sale;
        private System.Windows.Forms.Label lbl_report_top_title;
        private System.Windows.Forms.DataGridView dgv_report_top;
        private System.Windows.Forms.Label lbl_report_category_title;
        private System.Windows.Forms.DataGridView dgv_report_category;
    }
}
