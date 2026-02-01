using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace librarymanagementsystem
{
    public partial class giris : Form
    {
        public giris()
        {
            InitializeComponent();
        }
        SqlConnection connection = new SqlConnection(@"Data Source=YAREN;Initial Catalog=DTOlibrarymanagementsystem;Integrated Security=True");
        private void Form1_Load(object sender, EventArgs e)
        {

        }



        private void btn_kaydol_Click(object sender, EventArgs e)
        {
            connection.Open();
            SqlCommand cmd = new SqlCommand("insert into TBL_USERS(usermail,userpassword) values(@usermail,@userpassword)", connection);
            cmd.Parameters.AddWithValue("@usermail", txt_mailkaydol.Text);
            cmd.Parameters.AddWithValue("@userpassword", txt_sifrekaydol.Text);
            cmd.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Kayıt işlemi gerçekleştirildi.");

            txt_mailkaydol.Clear();
            txt_sifrekaydol.Clear();
            txt_sifretekrar.Clear();    
        }


        private void btn_giris_Click(object sender, EventArgs e)
        {
           
            string usermail = txt_girismail.Text;
            string userpassword = txt_girissifre.Text;

            string query = "SELECT * FROM TBL_USERS WHERE usermail = @usermail AND userpassword = @userpassword";

            using (SqlConnection connection = new SqlConnection(@"Data Source=YAREN;Initial Catalog=DTOlibrarymanagementsystem;Integrated Security=True"))
            {
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                   
                    cmd.Parameters.AddWithValue("@usermail", usermail);
                    cmd.Parameters.AddWithValue("@userpassword", userpassword);

                    connection.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        
                        MessageBox.Show("Giriş başarılı, yönlendiriliyorsunuz.");
                        uyeislemleri uyeislemleri = new uyeislemleri();
                        uyeislemleri.Show();
                        this.Hide();
                     
                        txt_girismail.Clear();
                        txt_girissifre.Clear();
                    }
                    else
                    {
                     
                        MessageBox.Show("Giriş bilgilerinizi kontrol ediniz.");
                    }

                    reader.Close();
                }
            }
        }

    }
}