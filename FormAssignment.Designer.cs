namespace BusControlSystem
{
    partial class FormAssignment
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.ComboBox cboDrivers;
        private System.Windows.Forms.ComboBox cboBuses;
        private System.Windows.Forms.ComboBox cboRoutes;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Label lblTitulo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.cboDrivers = new System.Windows.Forms.ComboBox();
            this.cboBuses = new System.Windows.Forms.ComboBox();
            this.cboRoutes = new System.Windows.Forms.ComboBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(90, 20);
            this.lblTitulo.Text = "Asignación de Ruta";

            // cboDrivers
            this.cboDrivers.Location = new System.Drawing.Point(40, 80);
            this.cboDrivers.Size = new System.Drawing.Size(250, 28);

            // cboBuses
            this.cboBuses.Location = new System.Drawing.Point(40, 130);
            this.cboBuses.Size = new System.Drawing.Size(250, 28);

            // cboRoutes
            this.cboRoutes.Location = new System.Drawing.Point(40, 180);
            this.cboRoutes.Size = new System.Drawing.Size(250, 28);

            // btnGuardar
            this.btnGuardar.Location = new System.Drawing.Point(40, 240);
            this.btnGuardar.Size = new System.Drawing.Size(120, 35);
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            // btnCancelar
            this.btnCancelar.Location = new System.Drawing.Point(170, 240);
            this.btnCancelar.Size = new System.Drawing.Size(120, 35);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);

            // Form
            this.ClientSize = new System.Drawing.Size(330, 320);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.cboDrivers);
            this.Controls.Add(this.cboBuses);
            this.Controls.Add(this.cboRoutes);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnCancelar);
            this.Text = "Asignaciones";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
