using BusControlSystem.Business;
using BusControlSystem.Entities;
using System;
using System.Collections.Generic; // Agregamos si las listas son necesarias
using System.Windows.Forms;


namespace BusControlSystem
{
    public partial class FormAssignment : Form
    {
        // Uso de inyección de dependencia o Factory si el proyecto crece.
        // Por ahora, inicialización directa es aceptable en un proyecto pequeño.
        private readonly AssignmentService assignmentService = new AssignmentService();
        private readonly DriverService driverService = new DriverService();
        private readonly BusService busService = new BusService();
        private readonly RouteService routeService = new RouteService();

        public FormAssignment()
        {
            InitializeComponent();
            CargarDatos();
        }

        private void CargarDatos()
        {
            // Nota: Es importante que ObtenerChoferesDisponibles() devuelva una List<Driver> o similar
            cboDrivers.DataSource = driverService.ObtenerChoferesDisponibles();
            cboDrivers.DisplayMember = "NombreCompleto";
            cboDrivers.ValueMember = "Id";

            cboBuses.DataSource = busService.ObtenerBusesDisponibles();
            cboBuses.DisplayMember = "Placa";
            cboBuses.ValueMember = "Id";

            cboRoutes.DataSource = routeService.ObtenerRutasDisponibles();
            cboRoutes.DisplayMember = "NombreRuta";
            cboRoutes.ValueMember = "Id";

            // Sugerencia: Añadir un elemento nulo o de "Seleccionar" para evitar que el primer elemento se seleccione automáticamente.
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // MEJORA 1: Inicialización de variables para verificación de datos seleccionados.
            if (cboDrivers.SelectedValue == null || cboBuses.SelectedValue == null || cboRoutes.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar un Chofer, un Bus y una Ruta antes de guardar.", "Datos Faltantes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Detiene la ejecución si faltan datos esenciales.
            }

            try
            {
                // MEJORA 2: Uso de int.Parse() o una conversión más estricta/segura. 
                // Convert.ToInt32() puede ocultar errores si el SelectedValue no es una cadena esperada.
                // Asumimos que SelectedValue devuelve un objeto que es una cadena o un entero.
                int idDriver = Convert.ToInt32(cboDrivers.SelectedValue);
                int idBus = Convert.ToInt32(cboBuses.SelectedValue);
                int idRoute = Convert.ToInt32(cboRoutes.SelectedValue);

                Assignment asignacion = new Assignment
                {
                    IdDriver = idDriver,
                    IdBus = idBus,
                    IdRoute = idRoute,
                    FechaAsignacion = DateTime.Now
                };

                assignmentService.RegistrarAsignacion(asignacion);

                MessageBox.Show("Asignación registrada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos(); // Vuelve a cargar datos, lo que podría actualizar listas de disponibles.
            }
            // MEJORA 3: Captura de excepciones específicas para dar mejor feedback.
            catch (FormatException ex)
            {
                // Esto ocurriría si SelectedValue no es convertible a entero.
                MessageBox.Show("Error de formato de datos. Los IDs seleccionados no son números válidos. " + ex.Message, "Error de Conversión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Captura cualquier otro error, probablemente de la capa de servicio/negocio o base de datos.
                MessageBox.Show("Error al registrar la asignación: " + ex.Message, "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}