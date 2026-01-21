using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ewidencja_Pojazdow
{
    public partial class FormRaport : Form
    {
        private readonly List<Pojazd> _dane;

        public FormRaport(IEnumerable<Pojazd> pojazdy)
        {
            InitializeComponent();
            _dane = FiltrujNaBiezacyMiesiac(pojazdy).ToList();
        }

        private IEnumerable<Pojazd> FiltrujNaBiezacyMiesiac(IEnumerable<Pojazd> pojazdy)
        {
            var dzis = DateTime.Today;
            return pojazdy.Where(p =>
                p.DataPrzegladu.Year == dzis.Year &&
                p.DataPrzegladu.Month == dzis.Month);
        }

        private void FormRaport_Load(object sender, EventArgs e)
        {
            reportViewer1.LocalReport.DataSources.Clear();

            var rds = new ReportDataSource("DataSet1", _dane);
            reportViewer1.LocalReport.DataSources.Add(rds);

            reportViewer1.LocalReport.ReportEmbeddedResource = "Ewidencja_Pojazdow.Pojazdy.rdlc";

            reportViewer1.RefreshReport();
        }
    }
}
