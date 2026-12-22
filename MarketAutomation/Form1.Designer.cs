namespace MarketAutomation
{
    partial class Form1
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
            this.lbl_title = new System.Windows.Forms.Label();
            this.lbl_info = new System.Windows.Forms.Label();
            this.btn_connection = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.lbl_title.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lbl_title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(127)))), ((int)(((byte)(140)))));
            this.lbl_title.Location = new System.Drawing.Point(32, 30);
            this.lbl_title.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_title.Name = "lbl_title";
            this.lbl_title.Size = new System.Drawing.Size(603, 49);
            this.lbl_title.TabIndex = 0;
            this.lbl_title.Text = "EYLÜL MARKET";
            this.lbl_title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_title.Click += new System.EventHandler(this.lbl_title_Click);
            this.lbl_info.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_info.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(122)))), ((int)(((byte)(128)))));
            this.lbl_info.Location = new System.Drawing.Point(32, 89);
            this.lbl_info.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_info.Name = "lbl_info";
            this.lbl_info.Size = new System.Drawing.Size(603, 62);
            this.lbl_info.TabIndex = 1;
            this.lbl_info.Text = "Sisteme giriş yapmak için aşağıdaki butona tıklayınız.";
            this.lbl_info.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btn_connection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(169)))), ((int)(((byte)(184)))));
            this.btn_connection.FlatAppearance.BorderSize = 0;
            this.btn_connection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_connection.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btn_connection.ForeColor = System.Drawing.Color.White;
            this.btn_connection.Location = new System.Drawing.Point(200, 172);
            this.btn_connection.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_connection.Name = "btn_connection";
            this.btn_connection.Size = new System.Drawing.Size(267, 62);
            this.btn_connection.TabIndex = 2;
            this.btn_connection.Text = "SİSTEME GİRİŞ";
            this.btn_connection.UseVisualStyleBackColor = false;
            this.btn_connection.Click += new System.EventHandler(this.btn_connection_Click);
            this.AcceptButton = this.btn_connection;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(243)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(667, 283);
            this.Controls.Add(this.btn_connection);
            this.Controls.Add(this.lbl_info);
            this.Controls.Add(this.lbl_title);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Eylül Market - Bağlantı";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbl_title;
        private System.Windows.Forms.Label lbl_info;
        private System.Windows.Forms.Button btn_connection;
    }
}
