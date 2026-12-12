using OtelUygulamasi.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;

namespace OtelUygulamasi
{
    public partial class odalar : Form
    {
        OtelContext db = new OtelContext();

        public odalar()
        {
            InitializeComponent();
            db_oda.DataSource = db.Oda.ToList();
        }

        private void btn_kayit_Click(object sender, EventArgs e)
        {
            try
            {
                int no;
                if (!int.TryParse(txt_odano.Text, out  no))
                {
                    MessageBox.Show("Lütfen geçerli bir oda numarası girin.");
                    return;
                }
                if (!int.TryParse(Txt_kat.Text, out int no2))
                {
                    MessageBox.Show("Lütfen geçerli bir kat numarası girin.");
                    return;
                }

                if (!int.TryParse(txt_tsay.Text, out int no3))
                {
                    MessageBox.Show("Lütfen geçerli bir yatak sayısı girin.");
                    return;
                }

                if (!decimal.TryParse(txt_price.Text, out decimal no4))
                {
                    MessageBox.Show("Lütfen geçerli bir fiyat girin.");
                    return;
                }

               




                Odum mevcut = db.Oda.FirstOrDefault(x => x.Odano == no);

                if (mevcut != null)
                {
                    MessageBox.Show("Bu Oda Numarası Zaten Var");
                    return;
                }


                Odum oda = new Odum
                {
                    Odano = no,
                    Durum = true,
                    Kat = no2,
                    YatakSayisi = no3,
                    Fiyat = no4,

                };

                db.Oda.Add(oda);
                db.SaveChanges();

                txt_odano.Clear();
                txt_price.Clear();
                txt_tsay.Clear();
                Txt_kat.Clear();

                MessageBox.Show("Oda kaydedildi.");
                db_oda.DataSource = db.Oda.ToList();
            }
            catch (Exception ex)
            {
                
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
        Odum oda = new Odum();

        private void db_oda_DoubleClick(object sender, EventArgs e)
        {
            var id = Convert.ToInt32(((DataGridView)sender).SelectedRows[0].Cells[0].FormattedValue);
            oda = db.Oda.FirstOrDefault(x => x.Odaid == id);

        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (oda.Odaid < 1)
            {
                MessageBox.Show("Lütfen silinecek bir oda seçin.");
                return;
            }
            else
            {
                DialogResult result = MessageBox.Show("Bu oda silinecek. Emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    db.Oda.Remove(oda);
                    db.SaveChanges();
                    MessageBox.Show("Oda silindi.");
                    db_oda.DataSource = db.Oda.ToList();

                }
                else
                {
                    MessageBox.Show("Oda silme işlemi iptal edildi.");
                    return;
                }
            }
        }
        Odum mevcut = new Odum();

        private void btn_update_Click(object sender, EventArgs e)
        {
            int.TryParse(txt_odano.Text, out int odaNo);

            if (oda.Odaid < 1)
            {
                MessageBox.Show("Lütfen güncellenecek bir oda seçin.");
                return;
            }
            if (!string.IsNullOrWhiteSpace(txt_odano.Text))
            {

                if (!int.TryParse(txt_odano.Text, out int no))
                {
                    MessageBox.Show("Lütfen geçerli bir oda numarası gir.");
                    return;
                }
                
                oda.Odano = odaNo;
               

            }

            if (!string.IsNullOrWhiteSpace(Txt_kat.Text))
            {
                if (!int.TryParse(Txt_kat.Text, out int no2))
                {
                    MessageBox.Show("Lütfen geçerli bir kat numarası girin.");
                    return;
                }
                int.TryParse(Txt_kat.Text, out int kat);
                oda.Kat = kat;
            }
            

            if (!string.IsNullOrWhiteSpace(txt_tsay.Text))
            {
                if (!int.TryParse(txt_tsay.Text, out int no3))
                {
                    MessageBox.Show("Lütfen geçerli bir yatak sayısı girin.");
                    return;
                }
                int.TryParse(txt_tsay.Text, out int yatakSayisi);
                oda.YatakSayisi = yatakSayisi;
            }
            
            if (!string.IsNullOrWhiteSpace(txt_price.Text))
            {
                if (!decimal.TryParse(txt_price.Text, out decimal no4))
                {
                    MessageBox.Show("Lütfen geçerli bir fiyat girin.");
                    return;
                }
                decimal.TryParse(txt_price.Text, out decimal fiyat);
                oda.Fiyat = fiyat;
            }
            

            
            mevcut = db.Oda.FirstOrDefault(x => x.Odano == odaNo);
            if (!string.IsNullOrWhiteSpace(txt_odano.Text))
            {
                if (mevcut != null)
                {
                    MessageBox.Show("Bu Oda Numarası Zaten Var");
                    return;
                }
            }

            
            if (checkBox1.Checked)
            {
                oda.Durum = true;
            }
            if (checkBox2.Checked)
            {
                oda.Durum = false;
            }



            db.SaveChanges();
            MessageBox.Show("Oda güncellendi.");
            db_oda.DataSource = db.Oda.ToList();
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
          
            Form1 goster = new Form1();
            goster.Show();
            this.Close();
        }
    }
}
