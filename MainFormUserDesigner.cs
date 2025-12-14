using System;
using System.Drawing;
using System.Windows.Forms;

// 1. Abre el namespace (si tu proyecto usa uno)
namespace FormAssignment
{
    // 2. Abre la CLASE PRINCIPAL que hereda de Form
    public class FormAsignaciones : Form
    {
        // 3. DECLARACIÓN DE CAMPOS: Aquí van tus botones y etiqueta
        private System.Windows.Forms.Button btnAsignaciones;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Label lblUsuario;

        // (OPCIONAL) Constructor de la clase
        public FormAsignaciones()
        {
            // Puedes llamar a InitializeComponent desde el constructor
            // Necesitas definir un tamaño (Size) aquí o cambiar la firma de InitializeComponent
            InitializeComponent(new Size(300, 200));
        }

        // 4. MÉTODO DE INICIALIZACIÓN: (InitializeComponent)
        // Todo el código de la última imagen (image_067b5c.png) va aquí, SIN las llaves de los métodos de evento.
        private void InitializeComponent(System.Drawing.Size size)
        {
            // Creación de las instancias
            btnAsignaciones = new Button();
            btnSalir = new Button();
            lblUsuario = new Label();

            // Configuración de lblUsuario
            lblUsuario.Location = new Point(20, 20);
            lblUsuario.Size = new Size(250, 25);

            // Configuración y eventos de btnAsignaciones
            btnAsignaciones.Text = "Asignaciones";
            btnAsignaciones.Location = new Point(20, 70);
            btnAsignaciones.Click += btnAsignaciones_Click;

            // Configuración y eventos de btnSalir
            btnSalir.Text = "Salir";
            btnSalir.Location = new Point(20, 110);
            btnSalir.Click += btnSalir_Click;

            // Adición de Controles
            this.Controls.Add(lblUsuario);
            this.Controls.Add(btnAsignaciones);
            this.Controls.Add(btnSalir);

            this.ClientSize = size;
            this.Text = "Panel Usuario";
        }

        // 5. MÉTODOS DE EVENTO: (DEBEN IR FUERA de InitializeComponent, pero DENTRO de la clase)
        private void btnAsignaciones_Click(object sender, EventArgs e)
        {
            // Lógica aquí
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            // Lógica aquí
        }
    } // 6. Cierra la CLASE PRINCIPAL
} // 7. Cierra el namespace