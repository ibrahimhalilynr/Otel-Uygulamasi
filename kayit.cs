using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using OtelUygulamasi.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace OtelUygulamasi
{
    public partial class kayit : Form
    {
        public kayit()
        {
            InitializeComponent();
            dataGridView1.DataSource = db.Musteris.ToList();
        }
        OtelContext db = new OtelContext();



        private void back_Click(object sender, EventArgs e)
        {


            Form1 form1 = new Form1();
            form1.Show();
            this.Close();


        }

        private void txt_kayit_Click(object sender, EventArgs e)
        {
            try
            {
                string tc = txt_Tc.Text;

                Musteri m = db.Musteris.FirstOrDefault(m => m.Tc == tc);

                if (m != null)
                {
                    MessageBox.Show("Bu TC numarası zaten kayıtlı.");
                    return;
                }

                string tel = txt_tel.Text;
                Musteri t = db.Musteris.FirstOrDefault(m => m.Telefon == tel);

                if (t != null)
                {
                    MessageBox.Show("Bu telefon numarası zaten kayıtlı.");
                    return;
                }

                Musteri musteri = new Musteri
                {
                    Tc = txt_Tc.Text,
                    Ad = txt_name.Text,
                    Soyad = txt_surname.Text,
                    Adres = txt_adres.Text,
                    Telefon = tel
                };

                db.Musteris.Add(musteri);
                db.SaveChanges();
                dataGridView1.DataSource = db.Musteris.ToList();

                MessageBox.Show("Kayıt başarılı!");

                txt_adres.Clear();
                txt_name.Clear();
                txt_surname.Clear();
                txt_tel.Clear();
                txt_Tc.Clear();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }

        }
        Musteri csm = new Musteri();


        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            var id = Convert.ToInt32(((DataGridView)sender).SelectedRows[0].Cells[0].FormattedValue);

            csm = db.Musteris.FirstOrDefault(x => x.Musteriid == id);

        }


        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (csm.Musteriid < 1)
            {
                MessageBox.Show("Lütfen silinecek müşteriyi seçin.");
                return;
            }
            else
            {
                DialogResult result = MessageBox.Show("Bu müşteri silinecek. Emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    db.Musteris.Remove(csm);
                    db.SaveChanges();
                    MessageBox.Show("Müşteri silindi.");
                    dataGridView1.DataSource = db.Musteris.ToList();
                }

            }
        }

        private void kayit_Load(object sender, EventArgs e)
        {

        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            string tc = txt_Tc.Text;
            Musteri C = db.Musteris.FirstOrDefault(m => m.Tc == tc);
            if(!string.IsNullOrWhiteSpace(txt_Tc.Text))
            { 
                if (C != null)
                {
                    MessageBox.Show("Bu TC numarası zaten kayıtlı.");
                    return;
                }
                csm.Tc = txt_Tc.Text;

            }
           
            
            string tel = txt_tel.Text;
            Musteri s = db.Musteris.FirstOrDefault(m => m.Telefon == tel);
            if (!string.IsNullOrWhiteSpace(txt_tel.Text))
            {
                if (s != null)
                {
                    MessageBox.Show("Bu telefon numarası zaten kayıtlı.");
                    return;
                } 
                csm.Telefon = txt_tel.Text;
            }

            
            
            
            if (!string.IsNullOrWhiteSpace(txt_adres.Text))
            {
                csm.Adres = txt_adres.Text;

            }
            if(!string.IsNullOrWhiteSpace(txt_name.Text))
            {
                csm.Ad = txt_name.Text;
            }
            if (!string.IsNullOrWhiteSpace(txt_surname.Text))
            {
                csm.Soyad = txt_surname.Text;
            }
            
            db.SaveChanges();
            MessageBox.Show("Müşteri bilgileri güncellendi.");
            dataGridView1.DataSource = db.Musteris.ToList();
            
            txt_adres.Clear();
            txt_name.Clear();
            txt_surname.Clear();
            txt_tel.Clear();
            txt_Tc.Clear();

        }
    }
}
