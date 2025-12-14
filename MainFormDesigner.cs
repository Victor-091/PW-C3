using BusControlSystem.Entities;
using System;
using System.Windows.Forms;

namespace BusControlSystem
{
    // Asegúrate de que esta clase sea la que tiene el diseño que se muestra en la primera imagen.
    // Si la primera imagen es de un diseñador de administrador, ¡cuidado con los nombres!
    public partial class MainFormUser : Form
    {
        private readonly User usuarioLogueado;

        // ¡ERROR CORREGIDO AQUI!
        // Debes declarar la etiqueta que usas en el constructor
        private System.Windows.Forms.Label lblUsuario; // <--- AGREGAR ESTA LÍNEA

        public MainFormUser(User user)
        {
            InitializeComponent();
            usuarioLogueado = user;

            // ERROR CORREGIDO: Inicializar lblUsuario antes de usarlo. 
            // Esto se hace generalmente en InitializeComponent(), pero si no lo está,
            // puedes forzar la inicialización aquí si es necesario, 
            // aunque si existe en el Designer.cs no debería ser necesario.

            // Asumiendo que InitializeComponent() ya crea lblUsuario, el error de la línea 15
            // DEBE ser que lblUsuario no está declarado en la clase MainFormUser.
            // La línea 15 ahora es CORRECTA si agregaste la declaración de arriba.
            lblUsuario.Text = $"Usuario: {user.Usuario}";
        }

        private void btnAsignaciones_Click(object sender, EventArgs e)
        {
            // La línea 20 ahora es CORRECTA, asumiendo que FormAssignment existe.
            new FormAssignment().ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}