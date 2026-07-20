using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TarimProje
{
    public partial class AdminPanelForm : Form
    {
        public AdminPanelForm()
        {
            InitializeComponent();
        }
        OleDbConnection baglan = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=bilgiler.accdb");

        public void VerileriListele()
        {
            using (OleDbConnection baglanti = new OleDbConnection("provider=microsoft.ace.oledb.12.0; data source=bilgiler.accdb"))
            {
                baglanti.Open();
                OleDbDataAdapter da = new OleDbDataAdapter("SELECT * FROM tablo1", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
                baglanti.Close();
            }
        }
        private void AdminPanelForm_Load(object sender, EventArgs e)
        {
            VerileriListele();
        }

        private void button1_Click(object sender, EventArgs e)  // kişi verilerini ve kişiyi siler
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("Seçili kullanıcıyı ve ona ait tüm verilerini silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    string secilenKimlik = dataGridView1.SelectedRows[0].Cells["KIMLIK"].Value.ToString();

                    try
                    {
                        baglan.Open();

                        // 1. Adım: Kullanıcıyı sil
                        OleDbCommand silKullanici = new OleDbCommand("DELETE FROM tablo1 WHERE KIMLIK = @kimlik", baglan);
                        silKullanici.Parameters.AddWithValue("@kimlik", secilenKimlik);
                        silKullanici.ExecuteNonQuery();

                        // 2. Adım: Kullanıcının verilerini sil (sonuc tablosunda)
                        OleDbCommand silVeri = new OleDbCommand("DELETE FROM sonuc WHERE KIMLIK = @kimlik", baglan);
                        silVeri.Parameters.AddWithValue("@kimlik", secilenKimlik);
                        silVeri.ExecuteNonQuery();

                        baglan.Close();

                        MessageBox.Show("Kullanıcı ve verileri başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Verileri yeniden listele
                        VerileriListele();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Hata oluştu: " + ex.Message);
                        if (baglan.State == ConnectionState.Open)
                            baglan.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek istediğiniz kullanıcıyı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            YeniKullaniciForm yeniKullaniciForm = new YeniKullaniciForm();
            yeniKullaniciForm.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)

        {
            if (textBox2.Text!="" || textBox3.Text!="" || textBox4.Text != "") { 

            if (dataGridView1.SelectedRows.Count > 0)
            {
                // DataGrid'den kimlik alınır (değiştirilmeyecek)
                string kimlik = dataGridView1.SelectedRows[0].Cells["KIMLIK"].Value.ToString();

                // TextBox'lardan yeni değerler alınır
                string isim = textBox2.Text.Trim();
                string soyisim = textBox3.Text.Trim();
                string eposta = textBox4.Text.Trim();

                // Veritabanı bağlantı bilgisi
                string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=bilgiler.accdb";

                using (OleDbConnection baglanti = new OleDbConnection(connectionString))
                {
                    try
                    {
                        baglanti.Open();
                        string sorgu = "UPDATE Tablo1 SET ISIM = ?, SOYISIM = ?, E_POSTA = ? WHERE KIMLIK = ?";
                        using (OleDbCommand komut = new OleDbCommand(sorgu, baglanti))
                        {
                            komut.Parameters.AddWithValue("?", isim);
                            komut.Parameters.AddWithValue("?", soyisim);
                            komut.Parameters.AddWithValue("?", eposta);
                            komut.Parameters.AddWithValue("?", kimlik); // Sayı ise int'e çevir

                            int sonuc = komut.ExecuteNonQuery();
                            if (sonuc > 0)
                            {
                                MessageBox.Show("Kayıt başarıyla güncellendi.");
                                // Grid yenilensin istersen:
                                VerileriListele();
                            }
                            else
                            {
                                MessageBox.Show("Güncelleme başarısız. Kayıt bulunamadı.");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Hata: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen bir satır seçin.");
          
        }
            VerileriListele();
        }
        }
        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == 13)
                if (e.KeyChar == 8)
                {
                    e.Handled = true;

                }
            if (e.KeyChar >= 48 && e.KeyChar <= 57)
            {
                e.Handled = true;

            }
            else
            {

                e.Handled = false;
            }
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == 13)
                if (e.KeyChar == 8)
                {
                    e.Handled = true;

                }
            if (e.KeyChar >= 48 && e.KeyChar <= 57)
            {
                e.Handled = true;

            }
            else
            {

                e.Handled = false;
            }
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == 13)
                if (e.KeyChar == 8)
                {
                    e.Handled = true;

                }
            if (e.KeyChar >= 48 && e.KeyChar <= 57)
            {
                e.Handled = true;

            }
            else
            {

                e.Handled = false;
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                //  veritabanında şu alanlar  ad, soyad, eposta
             
                textBox2.Text = row.Cells["ISIM"].Value.ToString();
                textBox3.Text = row.Cells["SOYISIM"].Value.ToString();
                textBox4.Text = row.Cells["E_POSTA"].Value.ToString();
                
            }
        }
    }
    }




