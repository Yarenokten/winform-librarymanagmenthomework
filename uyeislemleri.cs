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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace librarymanagementsystem
{
    public partial class uyeislemleri : Form
    {
        SqlConnection connection = new SqlConnection(@"Data Source=YAREN;Initial Catalog=DTOlibrarymanagementsystem;Integrated Security=True");

        public uyeislemleri()
        {
            InitializeComponent();
        }

        private void uyeislemleri_Load(object sender, EventArgs e)
        {
            RefreshDataGridView(); 
        }

        private void btn_gitekle_Click(object sender, EventArgs e)
        {
            try
            {
                connection.Open();
                SqlCommand cmd3 = new SqlCommand("INSERT INTO TBL_BOOKS(Title, author, ISBN, Available) VALUES (@Title, @Author, @ISBN, @Available)", connection);
                cmd3.Parameters.AddWithValue("@Title", txt_kitapadı.Text);
                cmd3.Parameters.AddWithValue("@Author", txt_author.Text);
                cmd3.Parameters.AddWithValue("@ISBN", txt_ısbn.Text);

                if (cmb_durum.SelectedItem != null)
                {
                    string availability = cmb_durum.SelectedItem.ToString();
                    cmd3.Parameters.AddWithValue("@Available", availability.ToLower() == "available" ? 1 : 0);
                }
                else
                {
                  
                    cmd3.Parameters.AddWithValue("@Available", 0);
                }

                cmd3.ExecuteNonQuery();
                MessageBox.Show("Kitap başarıyla eklendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitap eklenirken bir hata oluştu: " + ex.Message);
            }
            finally
            {
                connection.Close();
                RefreshDataGridView(); 
            }
        }

        private void btn_Gitsil_Click(object sender, EventArgs e)
        {
            try
            {
                connection.Open();
                SqlCommand cmd4 = new SqlCommand("DELETE FROM TBL_BOOKS WHERE ISBN = @ISBN", connection);
                cmd4.Parameters.AddWithValue("@ISBN", txt_ısbn.Text);
                cmd4.ExecuteNonQuery();
                MessageBox.Show("Kitap silme işlemi gerçekleşti");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitap silme işleminde bir hata oluştu: " + ex.Message);
            }
            finally
            {
                connection.Close();
                RefreshDataGridView(); 
            }
        }

        private void btn_listele_Click(object sender, EventArgs e)
        {
            RefreshDataGridView(); 
        }

     
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
            {
                txt_author.Text = dataGridView1.Rows[e.RowIndex].Cells["author"].Value?.ToString() ?? "";
                txt_kitapadı.Text = dataGridView1.Rows[e.RowIndex].Cells["Title"].Value?.ToString() ?? "";
                txt_ısbn.Text = dataGridView1.Rows[e.RowIndex].Cells["ISBN"].Value?.ToString() ?? "";
            }
        }

        private void RefreshDataGridView()
        {
            try
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM TBL_BOOKS", connection);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;

              
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.Cells["Available"].Value != null && row.Cells["Available"].Value.ToString() == "1")
                    {
                        row.Cells["Available"].Value = true;
                    }
                    else
                    {
                        row.Cells["Available"].Value = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Verileri güncelleme işleminde bir hata oluştu: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }
        DataSet ds=new DataSet();
        private void btn_kitapara_Click(object sender, EventArgs e)
        {
            try
            {
                connection.Open();
                SqlCommand cmd5 = new SqlCommand("SELECT * FROM TBL_BOOKS WHERE ISBN = @ISBN", connection);
                cmd5.Parameters.AddWithValue("@ISBN", txt_ara.Text);

                SqlDataAdapter da = new SqlDataAdapter(cmd5);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitap arama işleminde bir hata oluştu: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

    }

}

