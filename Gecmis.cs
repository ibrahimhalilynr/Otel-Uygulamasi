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
    public partial class Gecmis : Form
    {
        OtelContext db = new OtelContext();
        Rezervasyon gecmis = new Rezervasyon();
        public Gecmis()
        {
            InitializeComponent();
            dataGridView1.DataSource = db.Rezervasyons.ToList();
        }

        private void back_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form1 = new Form1();
            form1.Show();
        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            var id = Convert.ToInt32(((DataGridView)sender).SelectedRows[0].Cells[0].EditedFormattedValue);
            gecmis = db.Rezervasyons.FirstOrDefault(x => x.Rezervasyonid == id);

        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (gecmis.Rezervasyonid < 1)
            {
                MessageBox.Show("Lütfen bir rezervasyon seçiniz.");
                return;
            }
            else
            {
                db.Rezervasyons.Remove(gecmis);
                db.SaveChanges();
                MessageBox.Show("Rezervasyon geçmişi silindi.");
                dataGridView1.DataSource = db.Rezervasyons.ToList();
                gecmis = null;
            }
        }
    }
}
