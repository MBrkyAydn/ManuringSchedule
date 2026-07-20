using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.Net.Mail;

namespace TarimProje
{
    public partial class sonuc : System.Windows.Forms.Form
    { public string kullaniciEmail;
        private string kullanicikimlik;

        public sonuc(string email)
        {
            InitializeComponent();
            kullaniciEmail = email;
        }




        private void button1_Click_1(object sender, EventArgs e)
        {
             
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "PNG Resmi|*.png|JPEG Resmi|*.jpg|Bitmap Resmi|*.bmp";
                saveFileDialog.Title = "Resmi Kaydet";
                saveFileDialog.FileName = "Gübreleme Takvimi"; //   dosya adı

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // PictureBox  resmi kaydet
                    pictureBox1.Image.Save(saveFileDialog.FileName);
                    MessageBox.Show("Resim başarıyla kaydedildi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MailGonder(kullaniciEmail, saveFileDialog.FileName);
                }
            }
        }
        private async void MailGonder(string aliciEmail, string pngDosyaYolu)
        {
        
            string mailPassword = Environment.GetEnvironmentVariable("MAIL_PASSWORD", EnvironmentVariableTarget.User);

            if (string.IsNullOrEmpty(mailPassword))
            {
                MessageBox.Show("Hata: Bilgisayarınızda 'MAIL_PASSWORD' ortam değişkeni tanımlı değil!\nLütfen önce Windows ayarlarına şifrenizi ekleyin.",
                                "Güvenlik Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            
            using (MailMessage mesaj = new MailMessage())
            {
                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com"))
                {
                    mesaj.From = new MailAddress("manuringschedule@gmail.com");
                    mesaj.To.Add(aliciEmail);
                    mesaj.Subject = "Gübreleme Takviminiz Hazır!";
                    mesaj.Body = "Merhaba,\n\nGübreleme takviminiz ekte PNG dosyası olarak sunulmuştur.\n\nİyi günler dileriz.";

                    // PNG dosyasını ek olarak bağla
                    using (Attachment pngEki = new Attachment(pngDosyaYolu))
                    {
                        mesaj.Attachments.Add(pngEki);

                        smtp.Port = 587;
                        // Kodun içine şifreyi gömmek yerine yukarıda Windows'tan çektiğimiz değişkeni veriyoruz
                        smtp.Credentials = new NetworkCredential("manuringschedule@gmail.com", mailPassword);
                        smtp.EnableSsl = true;

                        try
                        {
                            smtp.Send(mesaj);
                            MessageBox.Show("Takvim başarıyla gönderildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Mail gönderilirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }
        private void ButonKonumunuAyarla()
        {
            int butonGenislik = button1.Width;
            int butonYukseklik = button1.Height;

            // Sağ alt köşeye yerleştir (150 piksel içeride)
            button1.Location = new Point(this.ClientSize.Width - butonGenislik - 150,
                                          this.ClientSize.Height - butonYukseklik - 100);

            //// Form boyutu değiştiğinde de düzeltilmesi için Anchor kullan
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        }

        private void sonuc_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized; // Tam ekran yap
            ButonKonumunuAyarla(); // Butonun konumunu ayarla

        }

        private void sonuc_FormClosing(object sender, FormClosingEventArgs e)
        {
            Form1 form1 = Application.OpenForms["Form1"] as Form1;
            if (form1 != null)
            {
                form1.Show();
                form1.BringToFront(); // Ön plana getir
            }


        }

    }
}
