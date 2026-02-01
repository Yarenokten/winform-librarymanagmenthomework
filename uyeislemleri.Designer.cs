namespace librarymanagementsystem
{
    partial class uyeislemleri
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_listele = new System.Windows.Forms.Button();
            this.lbl_available = new System.Windows.Forms.Label();
            this.cmb_durum = new System.Windows.Forms.ComboBox();
            this.btn_kitapara = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_Gitsil = new System.Windows.Forms.Button();
            this.txt_author = new System.Windows.Forms.TextBox();
            this.txt_ısbn = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.lbl_author = new System.Windows.Forms.Label();
            this.lbl_kitapadı = new System.Windows.Forms.Label();
            this.txt_kitapadı = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_gitekle = new System.Windows.Forms.Button();
            this.txt_ara = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightCyan;
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txt_ara);
            this.panel1.Controls.Add(this.btn_listele);
            this.panel1.Controls.Add(this.lbl_available);
            this.panel1.Controls.Add(this.cmb_durum);
            this.panel1.Controls.Add(this.btn_kitapara);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.btn_Gitsil);
            this.panel1.Controls.Add(this.txt_author);
            this.panel1.Controls.Add(this.txt_ısbn);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.lbl_author);
            this.panel1.Controls.Add(this.lbl_kitapadı);
            this.panel1.Controls.Add(this.txt_kitapadı);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btn_gitekle);
            this.panel1.Location = new System.Drawing.Point(71, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(993, 631);
            this.panel1.TabIndex = 0;
            // 
            // btn_listele
            // 
            this.btn_listele.BackColor = System.Drawing.Color.PeachPuff;
            this.btn_listele.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_listele.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btn_listele.Location = new System.Drawing.Point(108, 376);
            this.btn_listele.Name = "btn_listele";
            this.btn_listele.Size = new System.Drawing.Size(113, 38);
            this.btn_listele.TabIndex = 24;
            this.btn_listele.Text = "KİTAP LİSTE\r\n";
            this.btn_listele.UseVisualStyleBackColor = false;
            this.btn_listele.Click += new System.EventHandler(this.btn_listele_Click);
            // 
            // lbl_available
            // 
            this.lbl_available.AutoSize = true;
            this.lbl_available.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_available.Location = new System.Drawing.Point(3, 249);
            this.lbl_available.Name = "lbl_available";
            this.lbl_available.Size = new System.Drawing.Size(100, 51);
            this.lbl_available.TabIndex = 23;
            this.lbl_available.Text = "KİTAP DURUM:\r\n\r\n\r\n";
            // 
            // cmb_durum
            // 
            this.cmb_durum.FormattingEnabled = true;
            this.cmb_durum.Location = new System.Drawing.Point(108, 249);
            this.cmb_durum.Name = "cmb_durum";
            this.cmb_durum.Size = new System.Drawing.Size(184, 21);
            this.cmb_durum.TabIndex = 22;
            // 
            // btn_kitapara
            // 
            this.btn_kitapara.BackColor = System.Drawing.Color.PeachPuff;
            this.btn_kitapara.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_kitapara.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btn_kitapara.Location = new System.Drawing.Point(31, 494);
            this.btn_kitapara.Name = "btn_kitapara";
            this.btn_kitapara.Size = new System.Drawing.Size(113, 38);
            this.btn_kitapara.TabIndex = 21;
            this.btn_kitapara.Text = "KİTAP ARA";
            this.btn_kitapara.UseVisualStyleBackColor = false;
            this.btn_kitapara.Click += new System.EventHandler(this.btn_kitapara_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(413, 58);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(541, 474);
            this.dataGridView1.TabIndex = 20;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Stencil", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(610, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(163, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "KİTAP LİSTELE\r\n";
            // 
            // btn_Gitsil
            // 
            this.btn_Gitsil.BackColor = System.Drawing.Color.PeachPuff;
            this.btn_Gitsil.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_Gitsil.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btn_Gitsil.Location = new System.Drawing.Point(188, 310);
            this.btn_Gitsil.Name = "btn_Gitsil";
            this.btn_Gitsil.Size = new System.Drawing.Size(113, 38);
            this.btn_Gitsil.TabIndex = 16;
            this.btn_Gitsil.Text = "SİL";
            this.btn_Gitsil.UseVisualStyleBackColor = false;
            this.btn_Gitsil.Click += new System.EventHandler(this.btn_Gitsil_Click);
            // 
            // txt_author
            // 
            this.txt_author.Location = new System.Drawing.Point(101, 157);
            this.txt_author.Name = "txt_author";
            this.txt_author.Size = new System.Drawing.Size(184, 20);
            this.txt_author.TabIndex = 19;
            // 
            // txt_ısbn
            // 
            this.txt_ısbn.Location = new System.Drawing.Point(101, 208);
            this.txt_ısbn.Name = "txt_ısbn";
            this.txt_ısbn.Size = new System.Drawing.Size(184, 20);
            this.txt_ısbn.TabIndex = 18;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(54, 208);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(41, 51);
            this.label5.TabIndex = 17;
            this.label5.Text = "ISBN:\r\n\r\n\r\n";
            // 
            // lbl_author
            // 
            this.lbl_author.AutoSize = true;
            this.lbl_author.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_author.Location = new System.Drawing.Point(3, 157);
            this.lbl_author.Name = "lbl_author";
            this.lbl_author.Size = new System.Drawing.Size(99, 51);
            this.lbl_author.TabIndex = 16;
            this.lbl_author.Text = "KİTAP YAZARI:\r\n\r\n\r\n";
            // 
            // lbl_kitapadı
            // 
            this.lbl_kitapadı.AutoSize = true;
            this.lbl_kitapadı.Font = new System.Drawing.Font("Segoe UI", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_kitapadı.Location = new System.Drawing.Point(19, 98);
            this.lbl_kitapadı.Name = "lbl_kitapadı";
            this.lbl_kitapadı.Size = new System.Drawing.Size(76, 34);
            this.lbl_kitapadı.TabIndex = 15;
            this.lbl_kitapadı.Text = "KİTAP ADI:\r\n\r\n";
            // 
            // txt_kitapadı
            // 
            this.txt_kitapadı.Location = new System.Drawing.Point(101, 98);
            this.txt_kitapadı.Name = "txt_kitapadı";
            this.txt_kitapadı.Size = new System.Drawing.Size(184, 20);
            this.txt_kitapadı.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Stencil", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(73, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(135, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "KİTAP EKLE\r\n";
            // 
            // btn_gitekle
            // 
            this.btn_gitekle.BackColor = System.Drawing.Color.PeachPuff;
            this.btn_gitekle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_gitekle.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btn_gitekle.Location = new System.Drawing.Point(22, 310);
            this.btn_gitekle.Name = "btn_gitekle";
            this.btn_gitekle.Size = new System.Drawing.Size(113, 38);
            this.btn_gitekle.TabIndex = 14;
            this.btn_gitekle.Text = "EKLE\r\n";
            this.btn_gitekle.UseVisualStyleBackColor = false;
            this.btn_gitekle.Click += new System.EventHandler(this.btn_gitekle_Click);
            // 
            // txt_ara
            // 
            this.txt_ara.Location = new System.Drawing.Point(163, 504);
            this.txt_ara.Name = "txt_ara";
            this.txt_ara.Size = new System.Drawing.Size(184, 20);
            this.txt_ara.TabIndex = 25;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(761, 568);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(216, 63);
            this.label3.TabIndex = 26;
            this.label3.Text = "YAREN ÖKTEN 222503212\r\n\r\n\r\n";
            // 
            // uyeislemleri
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::librarymanagementsystem.Properties.Resources._1236270;
            this.ClientSize = new System.Drawing.Size(1137, 668);
            this.Controls.Add(this.panel1);
            this.Name = "uyeislemleri";
            this.Text = "uyeislemleri";
            this.Load += new System.EventHandler(this.uyeislemleri_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_gitekle;
        private System.Windows.Forms.Button btn_Gitsil;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_author;
        private System.Windows.Forms.TextBox txt_ısbn;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lbl_author;
        private System.Windows.Forms.Label lbl_kitapadı;
        private System.Windows.Forms.TextBox txt_kitapadı;
        private System.Windows.Forms.Label lbl_available;
        private System.Windows.Forms.ComboBox cmb_durum;
        private System.Windows.Forms.Button btn_kitapara;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btn_listele;
        private System.Windows.Forms.TextBox txt_ara;
        private System.Windows.Forms.Label label3;
    }
}