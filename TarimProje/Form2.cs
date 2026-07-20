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
using Microsoft.VisualBasic;

namespace TarimProje
{
    public partial class Form2 : System.Windows.Forms.Form
    {
      

        public Form2()
        {
            InitializeComponent();
        }
        OleDbConnection baglan = new OleDbConnection("provider=microsoft.ace.oledb.12.0; data source=bilgiler.accdb");
 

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
  
        private void Form2_Load(object sender, EventArgs e)  
        {
            SetPlaceholder(textBox1, "T.C. Kimlik Numarası");
            SetPlaceholder(textBox2, "Adınızı Girin");
            SetPlaceholder(textBox3, "Soyadınızı Girin");
            SetPlaceholder(textBox4, "E-mail Adresinizi Girin");
        }
        DialogResult hata;
       public static string kullanıcıKimlik=""; // Kullanıcının kimlik ID'si global değişken olarak tutuluyor  
        
        string dogruSifre = "";
        private async void button1_Click(object sender, EventArgs e)
        {
          

            int kalanHak = 3;
            bool girisBasarili = false;
            kullanıcıKimlik = textBox1.Text;

            // T.C. Kimlik Numarası kontrolü
            if (textBox1.Text.Trim().Length != 11)
            {
                hata = MessageBox.Show("Lütfen T.C. Kimlik Numarasını Kontrol Ediniz...", "DİKKAT!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                // İsim kontrolü
                if (textBox2.Text == "")
                {
                    hata = MessageBox.Show("Lütfen İsminizi Giriniz...", "DİKKAT!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                // Soyisim kontrolü
                else if (textBox3.Text == "")
                {
                    hata = MessageBox.Show("Lütfen Soyisminizi Giriniz...", "DİKKAT", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                // E-posta kontrolü
                else if (textBox4.Text == "")
                {
                    hata = MessageBox.Show("Lütfen E-mail Adresinizi Giriniz...", "DİKKAT", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    // Veritabanı bağlantısı ve admin kontrolü
                    baglan.Open();
                    OleDbCommand kontrol = new OleDbCommand("SELECT KIMLIK FROM tablo1 WHERE KIMLIK = @kimlik AND ISIM = @isim AND SOYISIM = @soyisim AND E_POSTA = @eposta", baglan);
                    kontrol.Parameters.AddWithValue("@kimlik", textBox1.Text.Trim());
                    kontrol.Parameters.AddWithValue("@isim", textBox2.Text.Trim());
                    kontrol.Parameters.AddWithValue("@soyisim", textBox3.Text.Trim());
                    kontrol.Parameters.AddWithValue("@eposta", textBox4.Text.Trim());

                    OleDbDataReader oku = kontrol.ExecuteReader();

                    if (oku.Read())
                    {
                        kullanıcıKimlik = oku["KIMLIK"].ToString();

                        // Admin kontrolü buraya ekleniyor
                        oku.Close(); // ÖNEMLİ: ikinci sorgu için önceki DataReader'ı kapat
                        OleDbCommand adminKontrol = new OleDbCommand("SELECT * FROM admins WHERE KIMLIK = @kimlik AND ISIM = @isim", baglan);
                        adminKontrol.Parameters.AddWithValue("@kimlik", textBox1.Text.Trim());
                        adminKontrol.Parameters.AddWithValue("@isim", textBox2.Text.Trim());

                        OleDbDataReader adminOku = adminKontrol.ExecuteReader();
                        if (adminOku.Read())
                        {
                            adminOku.Close();

                            // Admin bulundu, şimdi şifreyi sor

                            // Şifreyi veritabanından al
                            OleDbCommand sifreGetir = new OleDbCommand("SELECT SIFRE FROM admins WHERE KIMLIK = @kimlik", baglan);
                            sifreGetir.Parameters.AddWithValue("@kimlik", textBox1.Text.Trim());
                            OleDbDataReader sifreOku = sifreGetir.ExecuteReader();
                            if (sifreOku.Read())
                            {
                                dogruSifre = sifreOku["SIFRE"].ToString();
                            }
                            sifreOku.Close();

                            // Şifre girişi haklarını kontrol et
                            while (kalanHak > 0 && !girisBasarili)
                            {
                                string adminSifre = Interaction.InputBox("Lütfen admin şifresini girin:", $"Admin Giriş (Kalan Hakkınız: {kalanHak})");
                                // Eğer kullanıcı iptal'e bastıysa ya da çarpıdan kapattıysa, şifre istemeyi bırak
                                if (string.IsNullOrEmpty(adminSifre))
                                {
                                    
                                    break; // Döngüden çık, hak düşmez
                                }
                                if (adminSifre == dogruSifre)
                                {
                                    girisBasarili = true;
                                    AdminPanelForm adminForm = new AdminPanelForm();
                                    this.Hide();
                                    adminForm.ShowDialog();
                                    this.Show();
                                }
                                else
                                {
                                    kalanHak--;
                                    if (kalanHak > 0)
                                    {
                                        MessageBox.Show($"Hatalı şifre girdiniz. Kalan deneme hakkınız: {kalanHak}", "Hatalı Şifre", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    }
                                    else
                                    {
                                        MessageBox.Show("Şifre deneme hakkınız kalmadı. Giriş başarısız.Tekrar Giriş İçin Bir Süre Bekleyiniz...", "Giriş Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        button1.Enabled = false;
                                        // 10 saniye beklet
                                        await Task.Delay(10000);
                                        button1.Enabled = true;
                                    }
                                }
                            }
                        }
                        else
                        {
                            // Admin değilse normal kullanıcı olarak giriş yapar
                            string kullaniciKimlik = textBox1.Text.Trim();  // Kimlik al
                            string kullaniciEmail = textBox4.Text.Trim();  // E-posta al
                            Form1 anaForm = new Form1(kullaniciKimlik, kullaniciEmail);

                            this.Hide();
                            anaForm.ShowDialog();
                            this.Show();
                        }
                    }
                    else
                    {
                        hata = MessageBox.Show("Kayıt Bulunamadı", "HATA!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    baglan.Close();
                }
            }
        }
        






        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13) { textBox2.Focus(); }
            if (e.KeyChar >= 48 && e.KeyChar <= 57 || e.KeyChar == 8 )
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

        
      
        private void timer1_Tick(object sender, EventArgs e)
        {
            this.Text = "KULLANICI GİRİŞİ  " + DateTime.Now.ToLongTimeString();
        }


        //private string tcKimlik;
        //private void Form2_Load_1(object sender, EventArgs e)
        //{
        //    InitializeComponent();
        //    tcKimlik = textBox1.Text;  // Değeri animasyon başlamadan al
           
        //    timer2.Tick += timer2_Tick;
        //    timer2.Start();

        //}





        private void timer2_Tick(object sender, EventArgs e)
        {
            if (this.Opacity < 1)
            {
                this.Opacity += 0.05;
                this.Enabled = false;  // Formun tam olarak yüklenene kadar giriş yapılmasını engelle
            }
            else
            {
                this.Enabled = true;  // Opacity %100 olduğunda girişleri aç
                timer2.Stop();
            }
        }

        private void Form2_Shown(object sender, EventArgs e)
        {
            timer2.Start();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form_kayit kayitformu = new Form_kayit();
            kayitformu.ShowDialog();
        }

        
    }
}
