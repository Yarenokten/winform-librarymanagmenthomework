namespace librarymanagementsystem
{
    partial class giris
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_kaydol = new System.Windows.Forms.Button();
            this.btn_giris = new System.Windows.Forms.Button();
            this.lbl_sifretekrar = new System.Windows.Forms.Label();
            this.txt_sifrekaydol = new System.Windows.Forms.TextBox();
            this.txt_sifretekrar = new System.Windows.Forms.TextBox();
            this.lbl_sifrekaydol = new System.Windows.Forms.Label();
            this.txt_mailkaydol = new System.Windows.Forms.TextBox();
            this.lbl_mailkaydol = new System.Windows.Forms.Label();
            this.lbl_kayıt = new System.Windows.Forms.Label();
            this.lbl_giris = new System.Windows.Forms.Label();
            this.lbl_sifregiris = new System.Windows.Forms.Label();
            this.lbl_mail = new System.Windows.Forms.Label();
            this.txt_girissifre = new System.Windows.Forms.TextBox();
            this.txt_girismail = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightYellow;
            this.panel1.Controls.Add(this.btn_kaydol);
            this.panel1.Controls.Add(this.btn_giris);
            this.panel1.Controls.Add(this.lbl_sifretekrar);
            this.panel1.Controls.Add(this.txt_sifrekaydol);
            this.panel1.Controls.Add(this.txt_sifretekrar);
            this.panel1.Controls.Add(this.lbl_sifrekaydol);
            this.panel1.Controls.Add(this.txt_mailkaydol);
            this.panel1.Controls.Add(this.lbl_mailkaydol);
            this.panel1.Controls.Add(this.lbl_kayıt);
            this.panel1.Controls.Add(this.lbl_giris);
            this.panel1.Controls.Add(this.lbl_sifregiris);
            this.panel1.Controls.Add(this.lbl_mail);
            this.panel1.Controls.Add(this.txt_girissifre);
            this.panel1.Controls.Add(this.txt_girismail);
            this.panel1.Location = new System.Drawing.Point(39, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(388, 553);
            this.panel1.TabIndex = 0;
            // 
            // btn_kaydol
            // 
            this.btn_kaydol.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_kaydol.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_kaydol.Location = new System.Drawing.Point(145, 484);
            this.btn_kaydol.Name = "btn_kaydol";
            this.btn_kaydol.Size = new System.Drawing.Size(113, 33);
            this.btn_kaydol.TabIndex = 13;
            this.btn_kaydol.Text = "kaydol";
            this.btn_kaydol.UseVisualStyleBackColor = false;
            this.btn_kaydol.Click += new System.EventHandler(this.btn_kaydol_Click);
            // 
            // btn_giris
            // 
            this.btn_giris.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btn_giris.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_giris.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btn_giris.Location = new System.Drawing.Point(145, 201);
            this.btn_giris.Name = "btn_giris";
            this.btn_giris.Size = new System.Drawing.Size(113, 38);
            this.btn_giris.TabIndex = 12;
            this.btn_giris.Text = "giriş yap";
            this.btn_giris.UseVisualStyleBackColor = false;
            this.btn_giris.Click += new System.EventHandler(this.btn_giris_Click);
            // 
            // lbl_sifretekrar
            // 
            this.lbl_sifretekrar.AutoSize = true;
            this.lbl_sifretekrar.BackColor = System.Drawing.Color.White;
            this.lbl_sifretekrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_sifretekrar.Location = new System.Drawing.Point(49, 423);
            this.lbl_sifretekrar.Name = "lbl_sifretekrar";
            this.lbl_sifretekrar.Size = new System.Drawing.Size(85, 48);
            this.lbl_sifretekrar.TabIndex = 11;
            this.lbl_sifretekrar.Text = "şifre tekrar:\r\n\r\n\r\n";
            // 
            // txt_sifrekaydol
            // 
            this.txt_sifrekaydol.Location = new System.Drawing.Point(145, 378);
            this.txt_sifrekaydol.Name = "txt_sifrekaydol";
            this.txt_sifrekaydol.Size = new System.Drawing.Size(192, 20);
            this.txt_sifrekaydol.TabIndex = 10;
            // 
            // txt_sifretekrar
            // 
            this.txt_sifretekrar.Location = new System.Drawing.Point(145, 423);
            this.txt_sifretekrar.Name = "txt_sifretekrar";
            this.txt_sifretekrar.Size = new System.Drawing.Size(192, 20);
            this.txt_sifretekrar.TabIndex = 9;
            // 
            // lbl_sifrekaydol
            // 
            this.lbl_sifrekaydol.AutoSize = true;
            this.lbl_sifrekaydol.BackColor = System.Drawing.Color.White;
            this.lbl_sifrekaydol.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_sifrekaydol.Location = new System.Drawing.Point(93, 378);
            this.lbl_sifrekaydol.Name = "lbl_sifrekaydol";
            this.lbl_sifrekaydol.Size = new System.Drawing.Size(41, 32);
            this.lbl_sifrekaydol.TabIndex = 8;
            this.lbl_sifrekaydol.Text = "şifre:\r\n\r\n";
            // 
            // txt_mailkaydol
            // 
            this.txt_mailkaydol.Location = new System.Drawing.Point(145, 335);
            this.txt_mailkaydol.Name = "txt_mailkaydol";
            this.txt_mailkaydol.Size = new System.Drawing.Size(192, 20);
            this.txt_mailkaydol.TabIndex = 7;
            // 
            // lbl_mailkaydol
            // 
            this.lbl_mailkaydol.AutoSize = true;
            this.lbl_mailkaydol.BackColor = System.Drawing.Color.White;
            this.lbl_mailkaydol.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_mailkaydol.Location = new System.Drawing.Point(25, 337);
            this.lbl_mailkaydol.Name = "lbl_mailkaydol";
            this.lbl_mailkaydol.Size = new System.Drawing.Size(114, 18);
            this.lbl_mailkaydol.TabIndex = 6;
            this.lbl_mailkaydol.Text = "kullanıcı maili:\r\n";
            // 
            // lbl_kayıt
            // 
            this.lbl_kayıt.AutoSize = true;
            this.lbl_kayıt.BackColor = System.Drawing.Color.White;
            this.lbl_kayıt.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_kayıt.Location = new System.Drawing.Point(80, 251);
            this.lbl_kayıt.Name = "lbl_kayıt";
            this.lbl_kayıt.Size = new System.Drawing.Size(206, 54);
            this.lbl_kayıt.TabIndex = 5;
            this.lbl_kayıt.Text = "hesabınız yoksa kaydolun:\r\n\r\n\r\n";
            // 
            // lbl_giris
            // 
            this.lbl_giris.AutoSize = true;
            this.lbl_giris.BackColor = System.Drawing.Color.White;
            this.lbl_giris.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_giris.Location = new System.Drawing.Point(93, 33);
            this.lbl_giris.Name = "lbl_giris";
            this.lbl_giris.Size = new System.Drawing.Size(236, 36);
            this.lbl_giris.TabIndex = 4;
            this.lbl_giris.Text = "sistemde kayıtlı kullanıcı girişi:\r\n\r\n";
            // 
            // lbl_sifregiris
            // 
            this.lbl_sifregiris.AutoSize = true;
            this.lbl_sifregiris.BackColor = System.Drawing.Color.White;
            this.lbl_sifregiris.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_sifregiris.Location = new System.Drawing.Point(93, 165);
            this.lbl_sifregiris.Name = "lbl_sifregiris";
            this.lbl_sifregiris.Size = new System.Drawing.Size(41, 32);
            this.lbl_sifregiris.TabIndex = 3;
            this.lbl_sifregiris.Text = "şifre:\r\n\r\n";
            // 
            // lbl_mail
            // 
            this.lbl_mail.AutoSize = true;
            this.lbl_mail.BackColor = System.Drawing.Color.White;
            this.lbl_mail.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_mail.Location = new System.Drawing.Point(25, 99);
            this.lbl_mail.Name = "lbl_mail";
            this.lbl_mail.Size = new System.Drawing.Size(114, 18);
            this.lbl_mail.TabIndex = 2;
            this.lbl_mail.Text = "kullanıcı maili:\r\n";
            // 
            // txt_girissifre
            // 
            this.txt_girissifre.Location = new System.Drawing.Point(145, 165);
            this.txt_girissifre.Name = "txt_girissifre";
            this.txt_girissifre.Size = new System.Drawing.Size(192, 20);
            this.txt_girissifre.TabIndex = 1;
            // 
            // txt_girismail
            // 
            this.txt_girismail.Location = new System.Drawing.Point(145, 99);
            this.txt_girismail.Name = "txt_girismail";
            this.txt_girismail.Size = new System.Drawing.Size(192, 20);
            this.txt_girismail.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.LightYellow;
            this.label3.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(850, 528);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(216, 63);
            this.label3.TabIndex = 27;
            this.label3.Text = "YAREN ÖKTEN 222503212\r\n\r\n\r\n";
            // 
            // giris
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::librarymanagementsystem.Properties.Resources._800X600_Blog09_Hero;
            this.ClientSize = new System.Drawing.Size(1068, 600);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.panel1);
            this.Name = "giris";
            this.Text = "giriş";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lbl_mail;
        private System.Windows.Forms.TextBox txt_girissifre;
        private System.Windows.Forms.TextBox txt_girismail;
        private System.Windows.Forms.Label lbl_sifregiris;
        private System.Windows.Forms.Label lbl_sifretekrar;
        private System.Windows.Forms.TextBox txt_sifrekaydol;
        private System.Windows.Forms.TextBox txt_sifretekrar;
        private System.Windows.Forms.Label lbl_sifrekaydol;
        private System.Windows.Forms.TextBox txt_mailkaydol;
        private System.Windows.Forms.Label lbl_mailkaydol;
        private System.Windows.Forms.Label lbl_kayıt;
        private System.Windows.Forms.Label lbl_giris;
        private System.Windows.Forms.Button btn_kaydol;
        private System.Windows.Forms.Button btn_giris;
        private System.Windows.Forms.Label label3;
    }
}

