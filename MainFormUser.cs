using BusControlSystem.Entities;
using System;
using System.Windows.Forms;

namespace BusControlSystem
{
    public partial class MainFormUser : Form
    {
        private readonly User usuarioLogueado;

        public MainFormUser(User user)
        {
            InitializeComponent();
            usuarioLogueado = user;
            lblUsuario.Text = $"Usuario: {user.Usuario}";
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
