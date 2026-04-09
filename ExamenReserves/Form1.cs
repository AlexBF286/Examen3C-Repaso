//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Linq;
//using System.Windows.Forms;
//using Microsoft.Reporting.WinForms; // Asegúrate de tener la referencia NuGet
//using System.IO;

//namespace ExamenReserves
//{
//    public partial class Form1 : Form
//    {
//        // Declaramos el visor manualmente para que no salga en rojo
//        private ReportViewer reportViewer1;

//        // Datos del examen
//        List<Sala> LlistaSales = new List<Sala> {
//            new Sala("Sala A1", "Pavelló Nord", 30),
//            new Sala("Sala A2", "Pavelló Nord", 25),
//            new Sala("Laboratori 1", "Edifici Central", 20),
//            new Sala("Laboratori 2", "Edifici Central", 150),
//            new Sala("Sala Actes", "Edifici Central", 150),
//            new Sala("Aula B1", "Pavelló Sud", 40)
//        };

//        public Form1()
//        {
//            InitializeComponent();
//            InicializarReportViewer();
//        }

//        private void InicializarReportViewer()
//        {
//            reportViewer1 = new ReportViewer();
//            reportViewer1.Dock = DockStyle.Fill;
//            // 'panelContenidor' debe ser el nombre del recuadro gris en tu diseño
//            // Si no sabes el nombre, usa: this.Controls.Add(reportViewer1);
//            panelContenidor.Controls.Add(reportViewer1);
//        }

//        private void Form1_Load(object sender, EventArgs e)
//        {
//            dgvSales.DataSource = LlistaSales;
//            cmbEdifici.Items.AddRange(new string[] { "Pavelló Nord", "Edifici Central", "Pavelló Sud" });
//        }

//        private void btnReservar_Click(object sender, EventArgs e)
//        {
//            if (dgvSales.CurrentRow != null)
//            {
//                string nom = dgvSales.CurrentRow.Cells["Nom"].Value.ToString();
//                DialogResult res = MessageBox.Show($"Segur de reservar {nom}?", "Confirmar", MessageBoxButtons.YesNo);
//                if (res == DialogResult.Yes)
//                {
//                    Form2 f2 = new Form2(nom);
//                    f2.ShowDialog(); // MODAL
//                }
//            }
//        }

//        private void cmbEdifici_SelectedIndexChanged(object sender, EventArgs e)
//        {
//            string sel = cmbEdifici.SelectedItem.ToString();
//            var filtrado = LlistaSales.Where(s => s.Edifici == sel).ToList();

//            reportViewer1.LocalReport.DataSources.Clear();
//            // "DataSet1" es el nombre que pusiste DENTRO del archivo .rdlc
//            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSet1", filtrado));
//            reportViewer1.LocalReport.ReportPath = "InformeOcupacio.rdlc";
//            reportViewer1.RefreshReport();
//        }

//        private void btnAjuda_Click(object sender, EventArgs e)
//        {
//            FormAjuda fA = new FormAjuda();
//            fA.Show(); // NO MODAL
//        }
//    }
//}
