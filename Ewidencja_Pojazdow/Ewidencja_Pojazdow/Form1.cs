using System;
using System.ComponentModel;
using System.Reflection;
using System.Windows.Forms;

namespace Ewidencja_Pojazdow
{
    public partial class Form1 : Form
    {
        private BindingList<Pojazd> lista = new BindingList<Pojazd>();

        public Form1()
        {
            InitializeComponent();
            dataGridView1.DataSource = lista;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var okno = new FormRaport(lista);
            okno.ShowDialog();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            var nowy = new Pojazd
            (
                nr_rej.Text,
                marka.Text,
                model.Text,
                int.Parse(rok_produkcji.Text),
                data_przegladu.Value,
                wlasciciel.Text
            );
            lista.Add(nowy);
        }
    }
}
