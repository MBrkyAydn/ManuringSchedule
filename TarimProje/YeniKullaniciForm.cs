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

namespace TarimProje
{
    public partial class YeniKullaniciForm : Form
    {
        public YeniKullaniciForm()
        {
            InitializeComponent();
        }

        public void button1_Click(object sender, EventArgs e)
        {
            string kimlik = textBox1.Text.Trim();
            string isim = textBox2.Text.Trim();
            string soyisim = textBox3.Text.Trim();
            string eposta = textBox4.Text.Trim();

            if (string.IsNullOrWhiteSpace(kimlik) || kimlik.Length != 11)
            {
                MessageBox.Show("Geçerli bir T.C. Kimlik Numarası girin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(isim) || string.IsNullOrWhiteSpace(soyisim) || string.IsNullOrWhiteSpace(eposta))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Veritabanı bağlantısı ve kullanıcı ekleme işlemi
            OleDbConnection baglan = new OleDbConnection("provider=microsoft.ace.oledb.12.0; data source=bilgiler.accdb");
            try
            {
                baglan.Open();
                string query = "INSERT INTO Tablo1 (KIMLIK, ISIM, SOYISIM, E_POSTA) VALUES (@kimlik, @isim, @soyisim, @eposta)";
                OleDbCommand komut = new OleDbCommand(query, baglan);
                komut.Parameters.AddWithValue("@kimlik", kimlik);
                komut.Parameters.AddWithValue("@isim", isim);
                komut.Parameters.AddWithValue("@soyisim", soyisim);
                komut.Parameters.AddWithValue("@eposta", eposta);
                komut.ExecuteNonQuery();

                MessageBox.Show("Yeni kullanıcı başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AdminPanelForm adminPanel = Application.OpenForms["AdminPanelForm"] as AdminPanelForm;
                if (adminPanel != null)
                {
                    adminPanel.VerileriListele();
                }

                this.Close(); // Formu kapat
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                baglan.Close();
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

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13) { textBox2.Focus(); }
            if (e.KeyChar >= 48 && e.KeyChar <= 57 || e.KeyChar == 8)
            {
                e.Handled = false;
            }
            else
            { e.Handled = true; }
        }
        private void SetPlaceholder(TextBox textBox, string placeholder) //TEXTBOXLARA AÇIKLAMA PROSEDÜRÜ
        {
            textBox.Text = placeholder;
            textBox.ForeColor = Color.Gray;

            textBox.Enter += (s, e) =>
            {
                if (textBox.Text == placeholder)
                {
                    textBox.Text = "";
                    textBox.ForeColor = Color.Black;
                }
            };

            textBox.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = placeholder;
                    textBox.ForeColor = Color.Gray;
                }
            };
        }

      
        private void YeniKullaniciForm_Load(object sender, EventArgs e)
        {
            SetPlaceholder(textBox1, "T.C. Kimlik Numarası");
            SetPlaceholder(textBox2, "Adınızı Girin");
            SetPlaceholder(textBox3, "Soyadınızı Girin");
            SetPlaceholder(textBox4, "E-mail Adresinizi Girin");
        }
    }
}
