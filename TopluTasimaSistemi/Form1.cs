using Proje.TopluTasimaSistemi;

namespace TopluTasimaSistemi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Btnaracekle_Click(object sender, EventArgs e)
        {
            if (cbaracturu.SelectedItem.ToString() == "Otobüs")
            {
                Proje.TopluTasimaSistemi.Otobus otobus = new Proje.TopluTasimaSistemi.Otobus(int.Parse(txtkapasite.Text), txtguzergah.Text, int.Parse(txtfiyat.Text));
                listBox1.Items.Add(otobus);
                cbarac.Items.Add(otobus);
            }

            else if (cbaracturu.SelectedItem.ToString() == "Metro")
            {
                Proje.TopluTasimaSistemi.Metro metro = new Proje.TopluTasimaSistemi.Metro(int.Parse(txtkapasite.Text), txtguzergah.Text, int.Parse(txtfiyat.Text));
                listBox1.Items.Add(metro);
                cbarac.Items.Add(metro);
            }

            else
            {
                MessageBox.Show("Lütfen araç türünü seçiniz");
            }
            cbaracturu.SelectedIndex = -1;
            txtkapasite.Text = "";
            txtguzergah.Text = "";
            txtfiyat.Text = "";


        }

        private void BtnYolcual_Click(object sender, EventArgs e)
        {
            if (cbarac.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen araç seçiniz");
            }
            else
            {
                ITasimaAraci arac = (ITasimaAraci)cbarac.SelectedItem;
                string Mesaj = arac.YolcuAl();
                MessageBox.Show(Mesaj);
            }
        }

        private void BtnUcrettahsilet_Click(object sender, EventArgs e)
        {
            if (cbarac.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen araç seçiniz");
            }
            else
            {
                ITasimaAraci arac = (ITasimaAraci)cbarac.SelectedItem;
                string mesaj = arac.UcretTahsilEt();
                MessageBox.Show(mesaj);
            }
        }

        private void BtnYolcuindir_Click(object sender, EventArgs e)
        {
            if (cbarac.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen araç seçiniz");
            }
            else
            {
                ITasimaAraci arac = (ITasimaAraci)cbarac.SelectedItem;
                string Mesaj = arac.YolcuIndir();
                MessageBox.Show(Mesaj);
            }
        }

        private void BtnSeferbitir_Click(object sender, EventArgs e)
        {
            if (cbarac.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen araç seçiniz");
            }
            else
            {
                ITasimaAraci arac = (ITasimaAraci)cbarac.SelectedItem;
                string kazanc = arac.SefefBitir();
                MessageBox.Show(kazanc);
            }
        }
    }
}
