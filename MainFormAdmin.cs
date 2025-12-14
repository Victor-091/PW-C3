using BusControlSystem.Entities;
using System;
using System.Windows.Forms;

namespace BusControlSystem
{
    public partial class MainFormAdmin : Form
    {
        private readonly User usuarioLogueado;

        public MainFormAdmin(User user)
        {
            InitializeComponent();
            usuarioLogueado = user;
            lblUsuario.Text = $"Usuario: {user.Usuario} (Admin)";
        }

        private void btnChoferes_Click(object sender, EventArgs e)
        {
            new FormDrivers().ShowDialog();
        }

        private void btnAutobuses_Click(object sender, EventArgs e)
        {
            new FormBuses().ShowDialog();
        }

        private void btnRutas_Click(object sender, EventArgs e)
        {
            new FormRoutes().ShowDialog();
        }

        private void btnAsignaciones_Click(object sender, EventArgs e)
        {
            new FormAssignment().ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
