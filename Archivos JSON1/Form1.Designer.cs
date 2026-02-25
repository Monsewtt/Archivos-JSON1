namespace Archivos_JSON1
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvDatos = new System.Windows.Forms.DataGridView();
            this.btnCargarPrueba = new System.Windows.Forms.Button();
            this.btnExportarJSON = new System.Windows.Forms.Button();
            this.btnImportarJSON = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvDatos
            // 
            this.dgvDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDatos.Location = new System.Drawing.Point(22, 30);
            this.dgvDatos.Name = "dgvDatos";
            this.dgvDatos.RowHeadersWidth = 51;
            this.dgvDatos.RowTemplate.Height = 24;
            this.dgvDatos.Size = new System.Drawing.Size(389, 386);
            this.dgvDatos.TabIndex = 0;
            // 
            // btnCargarPrueba
            // 
            this.btnCargarPrueba.Location = new System.Drawing.Point(493, 62);
            this.btnCargarPrueba.Name = "btnCargarPrueba";
            this.btnCargarPrueba.Size = new System.Drawing.Size(153, 42);
            this.btnCargarPrueba.TabIndex = 1;
            this.btnCargarPrueba.Text = "Cargar Prueba";
            this.btnCargarPrueba.UseVisualStyleBackColor = true;
            this.btnCargarPrueba.Click += new System.EventHandler(this.btnCargarPrueba_Click);
            // 
            // btnExportarJSON
            // 
            this.btnExportarJSON.Location = new System.Drawing.Point(493, 127);
            this.btnExportarJSON.Name = "btnExportarJSON";
            this.btnExportarJSON.Size = new System.Drawing.Size(153, 42);
            this.btnExportarJSON.TabIndex = 2;
            this.btnExportarJSON.Text = "Exportar";
            this.btnExportarJSON.UseVisualStyleBackColor = true;
            this.btnExportarJSON.Click += new System.EventHandler(this.btnExportarJSON_Click);
            // 
            // btnImportarJSON
            // 
            this.btnImportarJSON.Location = new System.Drawing.Point(493, 198);
            this.btnImportarJSON.Name = "btnImportarJSON";
            this.btnImportarJSON.Size = new System.Drawing.Size(153, 42);
            this.btnImportarJSON.TabIndex = 3;
            this.btnImportarJSON.Text = "Importar";
            this.btnImportarJSON.UseVisualStyleBackColor = true;
            this.btnImportarJSON.Click += new System.EventHandler(this.btnImportarJSON_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnImportarJSON);
            this.Controls.Add(this.btnExportarJSON);
            this.Controls.Add(this.btnCargarPrueba);
            this.Controls.Add(this.dgvDatos);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDatos;
        private System.Windows.Forms.Button btnCargarPrueba;
        private System.Windows.Forms.Button btnExportarJSON;
        private System.Windows.Forms.Button btnImportarJSON;
    }
}

