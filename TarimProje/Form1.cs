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
using System.IO;

using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Microsoft.Office.Interop.Word;
namespace TarimProje
{
    public partial class Form1 : System.Windows.Forms.Form
    {

        public string kullaniciEmail;
        public string kullaniciKimlik;

        public Form1(string kimlik, string email)
        {
            InitializeComponent();
            kullaniciKimlik = kimlik;
            kullaniciEmail = email;
        }


        /// <BAĞLANTI>
        OleDbConnection baglan = new OleDbConnection("provider=microsoft.ace.oledb.12.0; data source=bilgiler.accdb");
       
  
        /// <BAĞLANTI>

 

        string  tuz, su,ph, kirec, OM, fosfor, potasyum;
    
        DialogResult msj;
     

        void guncelle()
        {

            string sql = "SELECT * FROM sonuc WHERE KIMLIK = @kimlik";
            OleDbDataAdapter adaptor = new OleDbDataAdapter();
            OleDbCommand komut = new OleDbCommand(sql, baglan);
            komut.Parameters.AddWithValue("@kimlik", Form2.kullanıcıKimlik); // giriş yapan kullanıcıya özel filtreleme
            adaptor.SelectCommand = komut;

            System.Data.DataTable tablo = new System.Data.DataTable();

            adaptor.Fill(tablo);
            dataGridView1.DataSource = tablo;
            baglan.Close();




        }
      
        
        private void comboBox2_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (comboBox2.SelectedIndex == 0) { su = "KUMLU"; }
            if (comboBox2.SelectedIndex == 1) { su = "TIN"; }
            if (comboBox2.SelectedIndex == 2) { su = "KİLLİ-TIN"; }
            if (comboBox2.SelectedIndex == 3) { su = "KİLLİ"; }
            if (comboBox2.SelectedIndex == 4) { su = "AĞIR-KİLLİ"; }
        
        }

        private void comboBox3_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (comboBox3.SelectedIndex == 0) { tuz = "TUZSUZ"; }
            if (comboBox3.SelectedIndex == 1) { tuz = "AZ TUZLU"; }
            if (comboBox3.SelectedIndex == 2) { tuz = "ORTA DERECEDE TUZLU"; }
            if (comboBox3.SelectedIndex == 3) { tuz = "ÇOK TUZLU"; }
        
        }

        private void comboBox4_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (comboBox4.SelectedIndex == 0) { ph = "KUVVETLİ ASİT"; }
            if (comboBox4.SelectedIndex == 1) { ph = "ORTA DERECELİ ASİT"; }
            if (comboBox4.SelectedIndex == 2) { ph = "HAFİF DERECELİ ASİT"; }
            if (comboBox4.SelectedIndex == 3) { ph = "NÖTR"; }
            if (comboBox4.SelectedIndex == 4) { ph = "HAFİF ALKALİ"; }
            if (comboBox4.SelectedIndex == 3) { ph = "NÖTR"; }
            if (comboBox4.SelectedIndex == 5) { ph = "KUVVETLİ ALKALİ"; }
        

        }

        private void comboBox5_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (comboBox5.SelectedIndex == 0) { kirec = "AZ KİREÇLİ"; }
            if (comboBox5.SelectedIndex == 1) { kirec = "KİREÇLİ"; }
            if (comboBox5.SelectedIndex == 2) { kirec = "ORTA KİREÇLİ"; }
            if (comboBox5.SelectedIndex == 3) { kirec = "FAZLA KİREÇLİ"; }
            if (comboBox5.SelectedIndex == 4) { kirec = "ÇOK YÜKSEK KİREÇLİ"; }
         
        }

        private void comboBox6_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (comboBox6.SelectedIndex == 0) { OM = "ÇOK AZ"; }
            if (comboBox6.SelectedIndex == 1) { OM = "AZ"; }
            if (comboBox6.SelectedIndex == 2) { OM = "ORTA"; }
            if (comboBox6.SelectedIndex == 3) { OM = "İYİ"; }
            if (comboBox6.SelectedIndex == 4) { OM = "YÜKSEK"; }
      
        }

        private void comboBox7_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (comboBox7.SelectedIndex == 0) { fosfor = "ÇOK AZ 0-1"; }
            if (comboBox7.SelectedIndex == 1) { fosfor = "ÇOK AZ 1-2"; }
            if (comboBox7.SelectedIndex == 2) { fosfor = "ÇOK AZ 2-3"; }
            if (comboBox7.SelectedIndex == 3) { fosfor = "AZ 3-4"; }
            if (comboBox7.SelectedIndex == 4) { fosfor = "AZ 4-5"; }
            if (comboBox7.SelectedIndex == 5) { fosfor = "AZ 5-6"; }
            if (comboBox7.SelectedIndex == 6) { fosfor = "ORTA 6-7"; }
            if (comboBox7.SelectedIndex == 7) { fosfor = "ORTA 7-8"; }
            if (comboBox7.SelectedIndex == 8) { fosfor = "YÜKSEK"; }
            if (comboBox7.SelectedIndex == 9) { fosfor = "ÇOK YÜKSEK"; }
          

        }

     

        private void comboBox8_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (comboBox8.SelectedIndex == 0) { potasyum = "ÇOK AZ"; }
            if (comboBox8.SelectedIndex == 1) { potasyum = "AZ"; }
            if (comboBox8.SelectedIndex == 2) { potasyum = "ORTA"; }
            if (comboBox8.SelectedIndex == 3) { potasyum = "ORTA-YETERLİ"; }
            if (comboBox8.SelectedIndex == 4) { potasyum = "YETERLİ"; }
            if (comboBox8.SelectedIndex == 5) { potasyum = "FAZLA"; }
          
        }
        private void armut()
        {
            if (comboBox1.SelectedIndex == 0)
            {

                if (comboBox2.SelectedIndex == 2 &&
                comboBox3.SelectedIndex == 0 &&
                comboBox4.SelectedIndex == 4 &&
                    comboBox5.SelectedIndex == 1 &&
                    comboBox6.SelectedIndex == 0 &&
                    comboBox7.SelectedIndex == 0 &&
                       comboBox8.SelectedIndex == 2)
                {
                    Image resim = Image.FromFile(@"..\..\resimler\armut.png");

                    sonuc form2 = new sonuc(kullaniciEmail);

                    form2.pictureBox1.Image = resim;

                    this.Hide(); // Form1'i gizle
                    form2.ShowDialog(); // Form2 kapandığında kod devam eder
                    this.Show();


                }
                else {
                    Image resim = Image.FromFile(@"..\..\resimler\armut.png");

                    sonuc form2 = new sonuc(kullaniciEmail);

                    form2.pictureBox1.Image = resim;

                    this.Hide(); // Form1'i gizle
                    form2.ShowDialog(); // Form2 kapandığında kod devam eder
                    this.Show();
                }

                //UYARI : BU KISIM PROTOTİPİN FARKLI DEĞERLERLE DE ÇALIŞABİLMESİ İÇİN BİLEREK BÖYLE BIRAKILMIŞTIR.///
            }

        }
        private void aycicegi()
        {
            if (comboBox1.SelectedIndex == 1)
            {

                if (comboBox2.SelectedIndex == 2 &&
                comboBox3.SelectedIndex == 0 &&
                comboBox4.SelectedIndex == 4 &&
                    comboBox5.SelectedIndex == 1 &&
                    comboBox6.SelectedIndex == 0 &&
                    comboBox7.SelectedIndex == 0 &&
                       comboBox8.SelectedIndex == 2)
                {
                    Image resim = Image.FromFile(@"..\..\resimler\aycicegi.png");

                    sonuc form2 = new sonuc(kullaniciEmail);

                    form2.pictureBox1.Image = resim;

                    this.Hide(); // Form1'i gizle
                    form2.ShowDialog(); // Form2 kapandığında kod devam eder
                    this.Show();


                }
                else {
                    Image resim = Image.FromFile(@"..\..\resimler\aycicegi.png");

                    sonuc form2 = new sonuc(kullaniciEmail);

                    form2.pictureBox1.Image = resim;

                    this.Hide(); // Form1'i gizle
                    form2.ShowDialog(); // Form2 kapandığında kod devam eder
                    this.Show();
                }
                //UYARI : BU KISIM PROTOTİPİN FARKLI DEĞERLERLE DE ÇALIŞABİLMESİ İÇİN BİLEREK BÖYLE BIRAKILMIŞTIR.///
            }


        }
        private void badem()
        {
            if (comboBox1.SelectedIndex == 2)
            {

                if (comboBox2.SelectedIndex == 2 &&
                comboBox3.SelectedIndex == 0 &&
                comboBox4.SelectedIndex == 4 &&
                    comboBox5.SelectedIndex == 1 &&
                    comboBox6.SelectedIndex == 0 &&
                    comboBox7.SelectedIndex == 0 &&
                       comboBox8.SelectedIndex == 2)
                {
                    Image resim = Image.FromFile(@"..\..\resimler\badem.png");

                    sonuc form2 = new sonuc(kullaniciEmail);

                    form2.pictureBox1.Image = resim;

                    this.Hide(); // Form1'i gizle
                    form2.ShowDialog(); // Form2 kapandığında kod devam eder
                    this.Show();


                }
                //UYARI : BU KISIM PROTOTİPİN FARKLI DEĞERLERLE DE ÇALIŞABİLMESİ İÇİN BİLEREK BÖYLE BIRAKILMIŞTIR.///
                else
                {
                    Image resim = Image.FromFile(@"..\..\resimler\badem.png");

                    sonuc form2 = new sonuc(kullaniciEmail);

                    form2.pictureBox1.Image = resim;

                    this.Hide(); // Form1'i gizle
                    form2.ShowDialog(); // Form2 kapandığında kod devam eder
                    this.Show();
                }
            }


        }
        private void biber()
        {
            if (comboBox1.SelectedIndex == 3)
            {

                if (comboBox2.SelectedIndex == 2 &&
                comboBox3.SelectedIndex == 0 &&
                comboBox4.SelectedIndex == 4 &&
                    comboBox5.SelectedIndex == 1 &&
                    comboBox6.SelectedIndex == 0 &&
                    comboBox7.SelectedIndex == 0 &&
                       comboBox8.SelectedIndex == 2)
                {
                    Image resim = Image.FromFile(@"..\..\resimler\biber.png");

                    sonuc form2 = new sonuc(kullaniciEmail);

                    form2.pictureBox1.Image = resim;

                    this.Hide(); // Form1'i gizle
                    form2.ShowDialog(); // Form2 kapandığında kod devam eder
                    this.Show();


                }
                //UYARI : BU KISIM PROTOTİPİN FARKLI DEĞERLERLE DE ÇALIŞABİLMESİ İÇİN BİLEREK BÖYLE BIRAKILMIŞTIR.///
                else {
                    Image resim = Image.FromFile(@"..\..\resimler\biber.png");

                    sonuc form2 = new sonuc(kullaniciEmail);

                    form2.pictureBox1.Image = resim;

                    this.Hide(); // Form1'i gizle
                    form2.ShowDialog(); // Form2 kapandığında kod devam eder
                    this.Show();
                }
            }


        }
        private void bugday()
        {
            if (comboBox1.SelectedIndex == 4)
            {

                if (comboBox2.SelectedIndex == 2 &&
                comboBox3.SelectedIndex == 0 &&
                comboBox4.SelectedIndex == 4 &&
                    comboBox5.SelectedIndex == 1 &&
                    comboBox6.SelectedIndex == 0 &&
                    comboBox7.SelectedIndex == 0 &&
                       comboBox8.SelectedIndex == 2)
                {
                    Image resim = Image.FromFile(@"..\..\resimler\bugday.png");

                    sonuc form2 = new sonuc(kullaniciEmail);

                    form2.pictureBox1.Image = resim;

                    this.Hide(); // Form1'i gizle
                    form2.ShowDialog(); // Form2 kapandığında kod devam eder
                    this.Show();


                }
                //UYARI : BU KISIM PROTOTİPİN FARKLI DEĞERLERLE DE ÇALIŞABİLMESİ İÇİN BİLEREK BÖYLE BIRAKILMIŞTIR.///
                else
                {
                    Image resim = Image.FromFile(@"..\..\resimler\bugday.png");

                    sonuc form2 = new sonuc(kullaniciEmail);

                    form2.pictureBox1.Image = resim;

                    this.Hide(); // Form1'i gizle
                    form2.ShowDialog(); // Form2 kapandığında kod devam eder
                    this.Show();

                }
            }


        }
        private void celtik()
        {
            if (comboBox1.SelectedIndex == 6)
            {

                if (comboBox2.SelectedIndex == 2 &&
                comboBox3.SelectedIndex == 0 &&
                comboBox4.SelectedIndex == 4 &&
                    comboBox5.SelectedIndex == 1 &&
                    comboBox6.SelectedIndex == 0 &&
                    comboBox7.SelectedIndex == 0 &&
                       comboBox8.SelectedIndex == 2)
                {
                    Image resim = Image.FromFile(@"..\..\resimler\celtik.png");

                    sonuc form2 = new sonuc(kullaniciEmail);

                    form2.pictureBox1.Image = resim;

                    this.Hide(); // Form1'i gizle
                    form2.ShowDialog(); // Form2 kapandığında kod devam eder
                    this.Show();


                }
                else
                {
                    Image resim = Image.FromFile(@"..\..\resimler\celtik.png");

                    sonuc form2 = new sonuc(kullaniciEmail);

                    form2.pictureBox1.Image = resim;

                    this.Hide(); // Form1'i gizle
                    form2.ShowDialog(); // Form2 kapandığında kod devam eder
                    this.Show();
                }
                //UYARI : BU KISIM PROTOTİPİN FARKLI DEĞERLERLE DE ÇALIŞABİLMESİ İÇİN BİLEREK BÖYLE BIRAKILMIŞTIR.///
            }


        }
        private void ceviz()
        {
            if (comboBox1.SelectedIndex == 5)
            {

                if (comboBox2.SelectedIndex == 2 &&
                comboBox3.SelectedIndex == 0 &&
                comboBox4.SelectedIndex == 4 &&
                    comboBox5.SelectedIndex == 1 &&
                    comboBox6.SelectedIndex == 0 &&
                    comboBox7.SelectedIndex == 0 &&
                       comboBox8.SelectedIndex == 2)
                {
                    Image resim = Image.FromFile(@"..\..\resimler\ceviz.png");

                    sonuc form2 = new sonuc(kullaniciEmail);

                    form2.pictureBox1.Image = resim;

                    this.Hide(); // Form1'i gizle
                    form2.ShowDialog(); // Form2 kapandığında kod devam eder
                    this.Show();


                }
                else
                {
                    Image resim = Image.FromFile(@"..\..\resimler\ceviz.png");

                    sonuc form2 = new sonuc(kullaniciEmail);

                    form2.pictureBox1.Image = resim;

                    this.Hide(); // Form1'i gizle
                    form2.ShowDialog(); // Form2 kapandığında kod devam eder
                    this.Show();

                }
                //UYARI : BU KISIM PROTOTİPİN FARKLI DEĞERLERLE DE ÇALIŞABİLMESİ İÇİN BİLEREK BÖYLE BIRAKILMIŞTIR.///
            }


        }
        private void cilek()
        {
            if (comboBox1.SelectedIndex == 7)
            {

                if (comboBox2.SelectedIndex == 2 &&
                comboBox3.SelectedIndex == 0 &&
                comboBox4.SelectedIndex == 4 &&
                    comboBox5.SelectedIndex == 1 &&
                    comboBox6.SelectedIndex == 0 &&
                    comboBox7.SelectedIndex == 0 &&
                       comboBox8.SelectedIndex == 2)
                {
                    Image resim = Image.FromFile(@"..\..\resimler\cilek.png");

                    sonuc form2 = new sonuc(kullaniciEmail);

                    form2.pictureBox1.Image = resim;

                    this.Hide(); // Form1'i gizle
                    form2.ShowDialog(); // Form2 kapandığında kod devam eder
                    this.Show();


                    
                }
                else {
                    Image resim = Image.FromFile(@"..\..\resimler\cilek.png");

                    sonuc form2 = new sonuc(kullaniciEmail);

                    form2.pictureBox1.Image = resim;

                    this.Hide(); // Form1'i gizle
                    form2.ShowDialog(); // Form2 kapandığında kod devam eder
                    this.Show();

                }
                //UYARI : BU KISIM PROTOTİPİN FARKLI DEĞERLERLE DE ÇALIŞABİLMESİ İÇİN BİLEREK BÖYLE BIRAKILMIŞTIR.///
            }


        }
        private void kabak()
        {
            if (comboBox1.SelectedIndex == 8)
            {

                if (comboBox2.SelectedIndex == 2 &&
                comboBox3.SelectedIndex == 0 &&
                comboBox4.SelectedIndex == 4 &&
                    comboBox5.SelectedIndex == 1 &&
                    comboBox6.SelectedIndex == 0 &&
                    comboBox7.SelectedIndex == 0 &&
                       comboBox8.SelectedIndex == 2)
                {
                    Image resim = Image.FromFile(@"..\..\resimler\kabak.png");

                    sonuc form2 = new sonuc(kullaniciEmail);

                    form2.pictureBox1.Image = resim;

                    this.Hide(); // Form1'i gizle
                    form2.ShowDialog(); // Form2 kapandığında kod devam eder
                    this.Show();


                }
                else
                {
                    Image resim = Image.FromFile(@"..\..\resimler\kabak.png");

                    sonuc form2 = new sonuc(kullaniciEmail);

                    form2.pictureBox1.Image = resim;

                    this.Hide(); // Form1'i gizle
                    form2.ShowDialog(); // Form2 kapandığında kod devam eder
                    this.Show();
                }
                //UYARI : BU KISIM PROTOTİPİN FARKLI DEĞERLERLE DE ÇALIŞABİLMESİ İÇİN BİLEREK BÖYLE BIRAKILMIŞTIR.///
            }


        }
        private void misir()
        {
            if (comboBox1.SelectedIndex == 9)
            {

                if (comboBox2.SelectedIndex == 2 &&
                comboBox3.SelectedIndex == 0 &&
                comboBox4.SelectedIndex == 4 &&
                    comboBox5.SelectedIndex == 1 &&
                    comboBox6.SelectedIndex == 0 &&
                    comboBox7.SelectedIndex == 0 &&
                       comboBox8.SelectedIndex == 2)
                {
                    Image resim = Image.FromFile(@"..\..\resimler\misir.png");

                    sonuc form2 = new sonuc(kullaniciEmail);

                    form2.pictureBox1.Image = resim;

                    this.Hide(); // Form1'i gizle
                    form2.ShowDialog(); // Form2 kapandığında kod devam eder
                    this.Show();


                }
                else
                {
                    Image resim = Image.FromFile(@"..\..\resimler\misir.png");

                    sonuc form2 = new sonuc(kullaniciEmail);

                    form2.pictureBox1.Image = resim;

                    this.Hide(); // Form1'i gizle
                    form2.ShowDialog(); // Form2 kapandığında kod devam eder
                    this.Show();
                }
                //UYARI : BU KISIM PROTOTİPİN FARKLI DEĞERLERLE DE ÇALIŞABİLMESİ İÇİN BİLEREK BÖYLE BIRAKILMIŞTIR.///
            }


        }



        int seciliSatirIndex = -1;

        private void dataGridView1_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                seciliSatirIndex = e.RowIndex; // Satır index’ini kaydet
                dataGridView1.ClearSelection();
                dataGridView1.Rows[e.RowIndex].Selected = true;
                contextMenuStrip1.Show(Cursor.Position);
            }
        }


        private void contextMenuStrip1_Click(object sender, EventArgs e)
        {
            if (seciliSatirIndex >= 0)
            {
                string secilenKimlik = dataGridView1.Rows[seciliSatirIndex].Cells["KIMLIK"].Value.ToString();

                if (secilenKimlik == Form2.kullanıcıKimlik)
                {
                    DialogResult sonuc = MessageBox.Show("Kaydınızı silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo);
                    if (sonuc == DialogResult.Yes)
                    {
                        using (OleDbConnection baglan = new OleDbConnection("provider=microsoft.ace.oledb.12.0; data source=bilgiler.accdb"))
                        {
                            baglan.Open();
                            OleDbCommand cmd = new OleDbCommand("DELETE FROM sonuc WHERE KIMLIK = @kimlik", baglan);
                            cmd.Parameters.AddWithValue("@kimlik", secilenKimlik);
                            int silinen = cmd.ExecuteNonQuery();
                            baglan.Close();

                            if (silinen > 0)
                            {
                                MessageBox.Show("Kayıt silindi.");
                                guncelle(); // datagrid’i yenile
                            }
                            else
                            {
                                MessageBox.Show("Kayıt bulunamadı.");
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Sadece kendi kaydınızı silebilirsiniz.");
                }
            }
        }



        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void kişiyiSilToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            msj = MessageBox.Show("Elde Edilen Değerler Veri Tabanına Kayıt Edilsin mi?", "Kayıt İşlemi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (msj == DialogResult.Yes)
            {
                baglan.Open();

                string sql = "INSERT INTO sonuc (KIMLIK, URUN, SU_ILE_DOYMUSLUK, TOPLAM_TUZ, PH, KIREC, ORGANIK_MADDE, FOSFOR, POTASYUM) " +
                             "VALUES (@kimlik, @urun, @su, @tuz, @ph, @kirec, @om, @fosfor, @potasyum)";

                OleDbCommand komut = new OleDbCommand(sql, baglan);

                komut.Parameters.AddWithValue("@kimlik", Form2.kullanıcıKimlik);
                komut.Parameters.AddWithValue("@urun", comboBox1.Text);
                komut.Parameters.AddWithValue("@su", su);
                komut.Parameters.AddWithValue("@tuz", tuz);
                komut.Parameters.AddWithValue("@ph", ph);
                komut.Parameters.AddWithValue("@kirec", kirec);
                komut.Parameters.AddWithValue("@om", OM);
                komut.Parameters.AddWithValue("@fosfor", fosfor);
                komut.Parameters.AddWithValue("@potasyum", potasyum);

                komut.ExecuteNonQuery();

                MessageBox.Show("Tüm Bilgiler Başarıyla Kayıt Edildi...", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Kayıt İşleminden Vazgeçildi...", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            guncelle();
            baglan.Close();
            sonuc sonucFormu = new sonuc(kullaniciEmail);
            sonucFormu.Show();






            {
                //////////////////////////SONUC EKRANI //////////////////////////////



                {
                    armut(); bugday();
                    aycicegi(); celtik();
                    badem(); ceviz();
                    biber(); cilek();
                    kabak(); misir();
                    guncelle();





                }
             
            }

        }


                void combof()
                {
                    comboBox2.Enabled = false;
                    comboBox3.Enabled = false;
                    comboBox4.Enabled = false;
                    comboBox5.Enabled = false;
                    comboBox6.Enabled = false;
                    comboBox7.Enabled = false;
                    comboBox8.Enabled = false;


                    button1.Enabled = false;
                }
            

        private void timer2_Tick(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1)
            {
                combof();
            }
             
            else
            {
                button1.Enabled = true;
                foreach (System.Windows.Forms.ComboBox ac in this.Controls.OfType<System.Windows.Forms.ComboBox>())
                {
                    ac.Enabled = true;
                }
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {
           

            guncelle();
            baglan.Open();
            OleDbCommand combo = new OleDbCommand("select * from urunler",baglan);
            OleDbDataReader blg=combo.ExecuteReader();
            while (blg.Read())
            {
            comboBox1.Items.Add(blg["urunler"]);
            
            }

            baglan.Close();


            baglan.Open();
            OleDbCommand combolar = new OleDbCommand("select * from degerler", baglan);
            OleDbDataReader oku = combolar.ExecuteReader();
            while (oku.Read())
            {
                string su_degeri = oku["su_degerleri"].ToString();
                if (!string.IsNullOrEmpty(su_degeri))
                {
                    comboBox2.Items.Add(su_degeri);
                }
                string tuz_degeri = oku["tuz_degerleri"].ToString();
                if (!string.IsNullOrEmpty(tuz_degeri))
                {
                    comboBox3.Items.Add(tuz_degeri);
                }
                string ph_degeri = oku["ph_degerleri"].ToString();
                if (!string.IsNullOrEmpty(ph_degeri))
                {
                    comboBox4.Items.Add(ph_degeri);
                }
                string kirec_degeri = oku["kirec_degerleri"].ToString();
                if (!string.IsNullOrEmpty(kirec_degeri))
                {
                    comboBox5.Items.Add(kirec_degeri);
                }
                string organik_m = oku["organikm_degerleri"].ToString();
                if (!string.IsNullOrEmpty(organik_m))
                {
                    comboBox6.Items.Add(organik_m);
                }
                string fosfor_degeri = oku["fosfor_degerleri"].ToString();
                if (!string.IsNullOrEmpty(fosfor_degeri))
                {
                    comboBox7.Items.Add(fosfor_degeri);
                }
                string potasyum_degeri = oku["potasyum_degerleri"].ToString();
                if (!string.IsNullOrEmpty(potasyum_degeri))
                {
                    comboBox8.Items.Add(potasyum_degeri);
                }
            }
            baglan.Close();

        }

      
  
      
 

        private void Form1_FormClosed_1(object sender, FormClosedEventArgs e)
        {

            System.Windows.Forms.Application.Exit();


        }

        private void timer1_Tick(object sender, EventArgs e)
        {
        
            this.Text = "TARIM PROJE  " + DateTime.Now.ToLongTimeString();
        }

       
 



        }



    }
 

