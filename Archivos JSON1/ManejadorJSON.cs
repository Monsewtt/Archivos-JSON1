using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace Archivos_JSON
{
    public class ManejadorJSON
    {
        public void ExportarGridAJSON(DataGridView grid)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Archivo JSON|*.json";
            sfd.Title = "Guardar exportación JSON";
            sfd.FileName = "MiReporte.json";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var listaRegistros = new List<Dictionary<string, string>>();

                foreach (DataGridViewRow fila in grid.Rows)
                {
                    if (!fila.IsNewRow)
                    {
                        var registroDiccionario = new Dictionary<string, string>();

                        for (int i = 0; i < grid.Columns.Count; i++)
                        {
                            string nombreColumna = grid.Columns[i].HeaderText;
                            string valorCelda = fila.Cells[i].Value?.ToString() ?? "";
                            registroDiccionario[nombreColumna] = valorCelda;
                        }
                        listaRegistros.Add(registroDiccionario);
                    }
                }
                var opciones = new JsonSerializerOptions { WriteIndented = true };
                string jsonString = JsonSerializer.Serialize(listaRegistros, opciones);

                File.WriteAllText(sfd.FileName, jsonString);
                MessageBox.Show("¡Archivo JSON exportado al cien!", "Éxito");
            }
        }
        public void ImportarJSONAGrid(DataGridView grid)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Archivo JSON|*.json";
            ofd.Title = "Abrir archivo JSON";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                grid.Rows.Clear();
                grid.Columns.Clear();

                string jsonString = File.ReadAllText(ofd.FileName);
                var listaRegistros = JsonSerializer.Deserialize<List<Dictionary<string, string>>>(jsonString);

                if (listaRegistros != null && listaRegistros.Count > 0)
                {
                    foreach (var llave in listaRegistros[0].Keys)
                    {
                        grid.Columns.Add(llave, llave);
                    }
                    foreach (var registro in listaRegistros)
                    {
                        string[] datosFila = new string[grid.Columns.Count];
                        int i = 0;
                        foreach (var valor in registro.Values)
                        {
                            datosFila[i] = valor;
                            i++;
                        }
                        grid.Rows.Add(datosFila);
                    }
                }
                MessageBox.Show("¡Datos del JSON cargados al Grid!", "Éxito");
            }
        }
    }
}