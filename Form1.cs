using OtelUygulamasi.Entities;

namespace OtelUygulamasi
{
    public partial class Form1 : Form
    {
        OtelContext db = new OtelContext();
        private static bool odaDurumlariGuncellendi;

        public Form1()
        {
            InitializeComponent();
           
        }



        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 form2 = new Form2();
            form2.Show();
        }

        private void txt_kayit_Click(object sender, EventArgs e)
        {
            this.Hide();
            kayit form3 = new kayit();
            form3.Show();
        }

        private void txt_kiralamageçmişi_Click(object sender, EventArgs e)
        {
            this.Hide();
            Gecmis form4 = new Gecmis();
            form4.Show();
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_oda_Click(object sender, EventArgs e)
        {
            this.Hide();
            odalar form5 = new odalar();
            form5.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Form tekrar açılırsa veya Load olayı yeniden tetiklenirse
            // durum güncellemesi ikinci kez yapılmaz.
            if (odaDurumlariGuncellendi)
            {
                return;
            }

            odaDurumlariGuncellendi = true;

            DateOnly bugun = DateOnly.FromDateTime(DateTime.Today);

            // Sadece süresi bitmiş rezervasyonu olan ve bugün veya
            // gelecekte geçerli başka rezervasyonu bulunmayan odalar boşaltılır.
            var bosaltilacakOdalar = db.Oda
                .Where(o => o.Durum == false)
                .Where(o => o.Rezervasyons.Any(r => r.Cikistarihi < bugun))
                .Where(o => !o.Rezervasyons.Any(r =>
                    r.Cikistarihi >= bugun))
                .ToList();

            if (bosaltilacakOdalar.Count > 0)
            {
                string bosaltilanOdalar = "Süresi dolup boşaltılan odalar:\n";

                foreach (var oda in bosaltilacakOdalar)
                {
                    oda.Durum = true;
                    bosaltilanOdalar += $"- Oda No: {oda.Odano}\n";
                }

                db.SaveChanges();

                MessageBox.Show(
                    bosaltilanOdalar,
                    "Rezervasyon Güncelleme",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
    }
}
