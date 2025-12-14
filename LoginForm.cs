using BusControlSystem.Business;
using BusControlSystem.Entities;
using System;
using System.Drawing; // Added for Point and Size
using System.Windows.Forms;

namespace BusControlSystem
{
    public partial class FormAssignment : Form
    {
        // Service Instantiation
        private readonly AssignmentService assignmentService = new AssignmentService();
        private readonly DriverService driverService = new DriverService();
        private readonly BusService busService = new BusService();
        private readonly RouteService routeService = new RouteService();

        // UI Controls (These were missing from your snippet)
        private ComboBox cboDrivers;
        private ComboBox cboBuses;
        private ComboBox cboRoutes;
        private Button btnGuardar;
        private Button btnCancelar;
        private Label lblDriver;
        private Label lblBus;
        private Label lblRoute;

        public FormAssignment()
        {
            InitializeComponent();
            CargarCombos();
        }

        private void CargarCombos()
        {
            // Ensure services return data to avoid runtime null errors
            try
            {
                cboDrivers.DataSource = driverService.ObtenerChoferesDisponibles();
                cboDrivers.DisplayMember = "NombreCompleto";
                cboDrivers.ValueMember = "Id";

                cboBuses.DataSource = busService.ObtenerBusesDisponibles();
                cboBuses.DisplayMember = "Placa";
                cboBuses.ValueMember = "Id";

                cboRoutes.DataSource = routeService.ObtenerRutasDisponibles();
                cboRoutes.DisplayMember = "NombreRuta";
                cboRoutes.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando listas: " + ex.Message);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validation: Ensure items are selected
            if (cboDrivers.SelectedValue == null || cboBuses.SelectedValue == null || cboRoutes.SelectedValue == null)
            {
                MessageBox.Show("Por favor seleccione un Chofer, un Autobús y una Ruta.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Assignment a = new Assignment
                {
                    IdDriver = Convert.ToInt32(cboDrivers.SelectedValue),
                    IdBus = Convert.ToInt32(cboBuses.SelectedValue),
                    IdRoute = Convert.ToInt32(cboRoutes.SelectedValue),
                    FechaAsignacion = DateTime.Now
                };

                assignmentService.RegistrarAsignacion(a);

                MessageBox.Show("Asignación registrada correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh combos to filter out the driver/bus just assigned (if your logic supports availability)
                CargarCombos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormAssignment_Load(object sender, EventArgs e)
        {
            // Optional: Logic to run when form opens
        }

        // --- DESIGNER CODE (Usually in FormAssignment.Designer.cs) ---
        private void InitializeComponent()
        {
            this.cboDrivers = new System.Windows.Forms.ComboBox();
            this.cboBuses = new System.Windows.Forms.ComboBox();
            this.cboRoutes = new System.Windows.Forms.ComboBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.lblDriver = new System.Windows.Forms.Label();
            this.lblBus = new System.Windows.Forms.Label();
            this.lblRoute = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // 
            // lblDriver
            // 
            this.lblDriver.AutoSize = true;
            this.lblDriver.Location = new System.Drawing.Point(30, 30);
            this.lblDriver.Text = "Chofer:";

            // 
            // cboDrivers
            // 
            this.cboDrivers.FormattingEnabled = true;
            this.cboDrivers.Location = new System.Drawing.Point(120, 27);
            this.cboDrivers.Name = "cboDrivers";
            this.cboDrivers.Size = new System.Drawing.Size(200, 21);
            this.cboDrivers.DropDownStyle = ComboBoxStyle.DropDownList; // Prevents typing custom text

            // 
            //