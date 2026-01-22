using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace EwidencjaPojazdow
{
    public partial class Form1 : Form
    {
        private readonly BindingList<Pojazd> _pojazdy = new BindingList<Pojazd>();

        public Form1()
        {
            InitializeComponent();
            Pojazdy.AutoGenerateColumns = true;
            Pojazdy.DataSource = _pojazdy;
            Pojazdy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            btnDodaj.Click += btnDodaj_Click;
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRej.Text) || string.IsNullOrWhiteSpace(txtMarka.Text) || string.IsNullOrWhiteSpace(txtModel.Text) || string.IsNullOrWhiteSpace(txtWlasciciel.Text))
            {
                MessageBox.Show("Uzupełnij wszystkie pola.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRej.Focus();
                return;
            }

            var p = new Pojazd
            {
                NrRejestracyjny = txtRej.Text.Trim(),
                Marka = txtMarka.Text.Trim(),
                Model = txtModel.Text.Trim(),
                RokProdukcji = (int)nrRok.Value,
                DataPrzegladu = datePrzeglad.Value.Date,
                Wlasciciel = txtWlasciciel.Text.Trim()
            };

            _pojazdy.Add(p);

            txtRej.Clear();
            txtMarka.Clear();
            txtModel.Clear();
            txtWlasciciel.Clear();
            nrRok.Value = 2000;
            datePrzeglad.Value = DateTime.Today;

            txtRej.Focus();
        }
    }

    public class Pojazd
    {
        public string NrRejestracyjny { get; set; } = "";
        public string Marka { get; set; } = "";
        public string Model { get; set; } = "";
        public int RokProdukcji { get; set; }
        public DateTime DataPrzegladu { get; set; }
        public string Wlasciciel { get; set; } = "";
    }
}
