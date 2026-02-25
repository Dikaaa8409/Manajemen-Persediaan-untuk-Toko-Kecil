namespace Manajemen_Persediaan_untuk_Toko_Kecil
{
    partial class FormDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelTotalBarang = new System.Windows.Forms.Panel();
            this.lblTotalBarang = new System.Windows.Forms.Label();
            this.lblTitleBarang = new System.Windows.Forms.Label();
            this.panelTotalUser = new System.Windows.Forms.Panel();
            this.lblTotalUser = new System.Windows.Forms.Label();
            this.lblTitleUser = new System.Windows.Forms.Label();
            this.panelTotalStok = new System.Windows.Forms.Panel();
            this.lblTotalStok = new System.Windows.Forms.Label();
            this.lblTitleStok = new System.Windows.Forms.Label();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnPenjualan = new System.Windows.Forms.Button();
            this.btnBarang = new System.Windows.Forms.Button();
            this.panelContent = new System.Windows.Forms.Panel();
            this.lstTerlaris = new System.Windows.Forms.ListBox();
            this.panelTotalBarang.SuspendLayout();
            this.panelTotalUser.SuspendLayout();
            this.panelTotalStok.SuspendLayout();
            this.panelMenu.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTotalBarang
            // 
            this.panelTotalBarang.BackColor = System.Drawing.Color.MediumTurquoise;
            this.panelTotalBarang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTotalBarang.Controls.Add(this.lblTotalBarang);
            this.panelTotalBarang.Controls.Add(this.lblTitleBarang);
            this.panelTotalBarang.Location = new System.Drawing.Point(209, 508);
            this.panelTotalBarang.Name = "panelTotalBarang";
            this.panelTotalBarang.Size = new System.Drawing.Size(200, 100);
            this.panelTotalBarang.TabIndex = 0;
            this.panelTotalBarang.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // lblTotalBarang
            // 
            this.lblTotalBarang.AutoSize = true;
            this.lblTotalBarang.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalBarang.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblTotalBarang.Location = new System.Drawing.Point(73, 52);
            this.lblTotalBarang.Name = "lblTotalBarang";
            this.lblTotalBarang.Size = new System.Drawing.Size(43, 46);
            this.lblTotalBarang.TabIndex = 1;
            this.lblTotalBarang.Text = "0";
            // 
            // lblTitleBarang
            // 
            this.lblTitleBarang.AutoSize = true;
            this.lblTitleBarang.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleBarang.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblTitleBarang.Location = new System.Drawing.Point(42, 19);
            this.lblTitleBarang.Name = "lblTitleBarang";
            this.lblTitleBarang.Size = new System.Drawing.Size(117, 20);
            this.lblTitleBarang.TabIndex = 0;
            this.lblTitleBarang.Text = "Total Barang";
            // 
            // panelTotalUser
            // 
            this.panelTotalUser.BackColor = System.Drawing.Color.MediumTurquoise;
            this.panelTotalUser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTotalUser.Controls.Add(this.lblTotalUser);
            this.panelTotalUser.Controls.Add(this.lblTitleUser);
            this.panelTotalUser.Location = new System.Drawing.Point(3, 507);
            this.panelTotalUser.Name = "panelTotalUser";
            this.panelTotalUser.Size = new System.Drawing.Size(200, 100);
            this.panelTotalUser.TabIndex = 2;
            // 
            // lblTotalUser
            // 
            this.lblTotalUser.AutoSize = true;
            this.lblTotalUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalUser.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblTotalUser.Location = new System.Drawing.Point(73, 52);
            this.lblTotalUser.Name = "lblTotalUser";
            this.lblTotalUser.Size = new System.Drawing.Size(43, 46);
            this.lblTotalUser.TabIndex = 1;
            this.lblTotalUser.Text = "0";
            // 
            // lblTitleUser
            // 
            this.lblTitleUser.AutoSize = true;
            this.lblTitleUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleUser.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblTitleUser.Location = new System.Drawing.Point(40, 20);
            this.lblTitleUser.Name = "lblTitleUser";
            this.lblTitleUser.Size = new System.Drawing.Size(97, 20);
            this.lblTitleUser.TabIndex = 0;
            this.lblTitleUser.Text = "Total User";
            // 
            // panelTotalStok
            // 
            this.panelTotalStok.BackColor = System.Drawing.Color.MediumTurquoise;
            this.panelTotalStok.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTotalStok.Controls.Add(this.lblTotalStok);
            this.panelTotalStok.Controls.Add(this.lblTitleStok);
            this.panelTotalStok.Location = new System.Drawing.Point(415, 508);
            this.panelTotalStok.Name = "panelTotalStok";
            this.panelTotalStok.Size = new System.Drawing.Size(200, 100);
            this.panelTotalStok.TabIndex = 2;
            // 
            // lblTotalStok
            // 
            this.lblTotalStok.AutoSize = true;
            this.lblTotalStok.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalStok.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblTotalStok.Location = new System.Drawing.Point(73, 52);
            this.lblTotalStok.Name = "lblTotalStok";
            this.lblTotalStok.Size = new System.Drawing.Size(43, 46);
            this.lblTotalStok.TabIndex = 1;
            this.lblTotalStok.Text = "0";
            // 
            // lblTitleStok
            // 
            this.lblTitleStok.AutoSize = true;
            this.lblTitleStok.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleStok.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblTitleStok.Location = new System.Drawing.Point(50, 20);
            this.lblTitleStok.Name = "lblTitleStok";
            this.lblTitleStok.Size = new System.Drawing.Size(94, 20);
            this.lblTitleStok.TabIndex = 0;
            this.lblTitleStok.Text = "Total Stok";
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.DarkSlateGray;
            this.panelMenu.Controls.Add(this.btnBarang);
            this.panelMenu.Controls.Add(this.btnPenjualan);
            this.panelMenu.Controls.Add(this.btnLogout);
            this.panelMenu.Controls.Add(this.btnDashboard);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(235, 611);
            this.panelMenu.TabIndex = 3;
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnDashboard.Location = new System.Drawing.Point(12, 24);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(91, 30);
            this.btnDashboard.TabIndex = 0;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnLogout.Location = new System.Drawing.Point(124, 569);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(91, 30);
            this.btnLogout.TabIndex = 1;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            // 
            // btnPenjualan
            // 
            this.btnPenjualan.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnPenjualan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPenjualan.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnPenjualan.Location = new System.Drawing.Point(12, 119);
            this.btnPenjualan.Name = "btnPenjualan";
            this.btnPenjualan.Size = new System.Drawing.Size(91, 30);
            this.btnPenjualan.TabIndex = 2;
            this.btnPenjualan.Text = "Penjualan";
            this.btnPenjualan.UseVisualStyleBackColor = false;
            this.btnPenjualan.Click += new System.EventHandler(this.btnPenjualan_Click);
            // 
            // btnBarang
            // 
            this.btnBarang.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnBarang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBarang.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnBarang.Location = new System.Drawing.Point(12, 71);
            this.btnBarang.Name = "btnBarang";
            this.btnBarang.Size = new System.Drawing.Size(91, 30);
            this.btnBarang.TabIndex = 3;
            this.btnBarang.Text = "Barang";
            this.btnBarang.UseVisualStyleBackColor = false;
            this.btnBarang.Click += new System.EventHandler(this.btnBarang_Click);
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.SystemColors.MenuBar;
            this.panelContent.Controls.Add(this.lstTerlaris);
            this.panelContent.Controls.Add(this.panelTotalUser);
            this.panelContent.Controls.Add(this.panelTotalBarang);
            this.panelContent.Controls.Add(this.panelTotalStok);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(235, 0);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(753, 611);
            this.panelContent.TabIndex = 4;
            // 
            // lstTerlaris
            // 
            this.lstTerlaris.FormattingEnabled = true;
            this.lstTerlaris.ItemHeight = 16;
            this.lstTerlaris.Location = new System.Drawing.Point(621, 522);
            this.lstTerlaris.Name = "lstTerlaris";
            this.lstTerlaris.Size = new System.Drawing.Size(120, 84);
            this.lstTerlaris.TabIndex = 3;
            // 
            // FormDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(988, 611);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelMenu);
            this.Name = "FormDashboard";
            this.Text = "FormDashboard";
            this.Load += new System.EventHandler(this.FormDashboard_Load);
            this.panelTotalBarang.ResumeLayout(false);
            this.panelTotalBarang.PerformLayout();
            this.panelTotalUser.ResumeLayout(false);
            this.panelTotalUser.PerformLayout();
            this.panelTotalStok.ResumeLayout(false);
            this.panelTotalStok.PerformLayout();
            this.panelMenu.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTotalBarang;
        private System.Windows.Forms.Label lblTotalBarang;
        private System.Windows.Forms.Label lblTitleBarang;
        private System.Windows.Forms.Panel panelTotalUser;
        private System.Windows.Forms.Label lblTotalUser;
        private System.Windows.Forms.Label lblTitleUser;
        private System.Windows.Forms.Panel panelTotalStok;
        private System.Windows.Forms.Label lblTotalStok;
        private System.Windows.Forms.Label lblTitleStok;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnBarang;
        private System.Windows.Forms.Button btnPenjualan;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.ListBox lstTerlaris;
    }
}