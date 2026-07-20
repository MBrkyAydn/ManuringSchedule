using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;


namespace TarimProje
{
    public partial class Form_kayit : System.Windows.Forms.Form
    {
        public Form_kayit()
        {
            InitializeComponent();
        }
        DialogResult uyari;
        private void button1_Click(object sender, EventArgs e)
        {
            string kimlik = textBox1.Text.Trim();
            string isim = textBox2.Text.Trim();
            string soyisim = textBox3.Text.Trim();
            string e_posta = textBox4.Text.Trim();

            if ( textBox1.Text=="" || textBox1.Text.Trim().Length !=11) { uyari= MessageBox.Show("Lütfen geçerli bir T.C kimlik numarası giriniz....","DİKKAT!", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
      else 
            if (textBox2.Text == "") { uyari = MessageBox.Show("Lütfen geçerli bir isim giriniz....", "DİKKAT!", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
      else
                if (textBox3.Text == "") { uyari = MessageBox.Show("Lütfen geçerli bir isim giriniz....", "DİKKAT!", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
      else
            if (textBox4.Text == "")
            {
                uyari = MessageBox.Show("Lütfen geçerli bir isim giriniz....", "DİKKAT!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
           
            }
            else
             



            { // veritabanı baglantısı

                OleDbConnection baglanti = new OleDbConnection("provider=microsoft.ace.oledb.12.0; data source=bilgiler.accdb");
                try
                {
                    baglanti.Open();
                    // E-posta ve kimlik kontrolü
                    string checkQuery = "SELECT COUNT(*) FROM Tablo1 WHERE KIMLIK = @kimlik OR E_POSTA = @e_posta";
                    using (OleDbCommand checkCommand = new OleDbCommand(checkQuery, baglanti))
                    {
                        checkCommand.Parameters.AddWithValue("@kimlik", kimlik);
                        checkCommand.Parameters.AddWithValue("@e_posta", e_posta);

                        int userCount = (int)checkCommand.ExecuteScalar();

                        if (userCount > 0)
                        {
                            // Eğer e-posta ya da kimlik zaten varsa uyarı göster
                            MessageBox.Show("E-posta veya kimlik zaten kayıtlı.",
                                            "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            
                             
                        
                        }
                        else
                        {
                            // Kayıt işlemi
                            string query = "INSERT INTO Tablo1 (KIMLIK,ISIM, SOYISIM,E_POSTA) VALUES (@kimlik,@isim, @soyisim,@e_posta)";
                            using (OleDbCommand komut = new OleDbCommand(query, baglanti))
                            {
                                komut.Parameters.AddWithValue("@kimlik", kimlik);
                                komut.Parameters.AddWithValue("@isim", isim);
                                komut.Parameters.AddWithValue("@soyisim", soyisim);
                                komut.Parameters.AddWithValue("@e_posta", e_posta);

                                komut.ExecuteNonQuery();
                            }

                            MessageBox.Show("Kayıt başarıyla tamamlandı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        }
                    }
                }
                    catch (Exception ex)
                {
                    MessageBox.Show("Bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                finally
                {

                  
                    baglanti.Close();
                }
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
            if (e.KeyChar == 13) { textBox4.Focus(); }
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
        private void Form_kayit_Load(object sender, EventArgs e)
        {
            SetPlaceholder(textBox1, "T.C. Kimlik Numarası");
            SetPlaceholder(textBox2, "Adınızı Girin");
            SetPlaceholder(textBox3, "Soyadınızı Girin");
            SetPlaceholder(textBox4, "E-mail Adresinizi Girin");
        }
    }
    } 

       
    
