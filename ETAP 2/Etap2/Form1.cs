using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using Etap2.Data;

namespace Etap2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            btnGeneruj.Click += btnGeneruj_Click;
            btnPDF.Click += btnPDF_Click;

            btnPDF.Enabled = false;
        }


        private void PrepareReport()
        {
            var dane = PojazdRepository.DoPrzegladuWTymMiesiacu();

            var ds = new RaportDS();
            ds.Pojazdy.Clear();

            foreach (var p in dane)
            {
                ds.Pojazdy.AddPojazdyRow(
                    p.NrRejestracyjny,
                    p.Marka,
                    p.Wlasciciel,
                    p.DataPrzegladu
                );
            }

            reportViewer1.Reset();
            reportViewer1.ProcessingMode = ProcessingMode.Local;

            reportViewer1.LocalReport.ReportEmbeddedResource = "Etap2.Reports.ListaPojazdow.rdlc";

            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(
                new ReportDataSource("Pojazdy", (DataTable)ds.Pojazdy)
            );
        }

        private void btnGeneruj_Click(object sender, EventArgs e)
        {
            try
            {
                PrepareReport();
                reportViewer1.RefreshReport();

                btnPDF.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Błąd generowania raportu:\n" + ex.Message);
            }
        }
        private void btnPDF_Click(object sender, EventArgs e)
        {
            try
            {
                PrepareReport();
                reportViewer1.RefreshReport();

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "PDF (*.pdf)|*.pdf";
                    sfd.FileName = "ListaPojazdow.pdf";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        ReportPrinter.PrintToPdf(reportViewer1, sfd.FileName);
                        MessageBox.Show("PDF zapisany.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Błąd PDF:\n" + ex.Message);
            }
        }
    }
}
