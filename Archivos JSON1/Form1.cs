using Archivos_JSON;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
namespace Archivos_JSON1
{
    public partial class Form1 : Form
    {
        ManejadorJSON logicJSON = new ManejadorJSON();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCargarPrueba_Click(object sender, EventArgs e)
        {
            List<Registro> datosPrueba = new List<Registro>
            {
                new Registro { ID = "1", Nombre = "The Sims 4", Categoria = "Simulación", Precio = "799" },
                new Registro { ID = "2", Nombre = "Stardew Valley", Categoria = "Indie", Precio = "149" }
            };
            dgvDatos.DataSource = datosPrueba;
        }

        private void btnExportarJSON_Click(object sender, EventArgs e)
        {
            logicJSON.ExportarGridAJSON(dgvDatos);
        }

        private void btnImportarJSON_Click(object sender, EventArgs e)
        {
            dgvDatos.DataSource = null;
            logicJSON.ImportarJSONAGrid(dgvDatos);
        }
        public class Registro
        {
            public string ID { get; set; }
            public string Nombre { get; set; }
            public string Categoria { get; set; }
            public string Precio { get; set; }
        }
    }
}
