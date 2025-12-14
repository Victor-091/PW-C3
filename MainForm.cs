using BusControlSystem.Entities;
using System.Windows.Forms;

namespace BusControlSystem
{
    public partial class MainForm : Form
    {
        private readonly User currentUser;

        public MainForm(User user)
        {
            InitializeComponent();
            currentUser = user;
            ValidarRol();
        }

        private void ValidarRol()
        {
            if (currentUser.Role == "User")
            {
                btnDrivers.Enabled = false;
                btnBuses.Enabled = false;
                btnRoutes.Enabled = false;
            }
        }
    }
}
