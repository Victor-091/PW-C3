using BusControlSystem.Data;
using BusControlSystem.Entities;
using System;
using MySql.Data.MySqlClient;

namespace BusControlSystem.Business
{
    public class AssignmentService
    {
        private readonly AssignmentRepository assignmentRepository;

        public AssignmentService()
        {
            assignmentRepository = new AssignmentRepository();
        }

        // -----------------------------------
        // Registrar una nueva asignación
        // -----------------------------------
        public void RegistrarAsignacion(Assignment a)
        {
            if (a == null)
                throw new Exception("La asignación no puede ser nula.");

            if (a.IdDriver <= 0)
                throw new Exception("Debe seleccionar un chofer válido.");

            if (a.IdBus <= 0)
                throw new Exception("Debe seleccionar un autobús válido.");

            if (a.IdRoute <= 0)
                throw new Exception("Debe seleccionar una ruta válida.");

            // Validar disponibilidad
            if (!assignmentRepository.IsDriverAvailable(a.IdDriver))
                throw new Exception("El chofer no está disponible.");

            if (!assignmentRepository.IsBusAvailable(a.IdBus))
                throw new Exception("El autobús no está disponible.");

            if (!assignmentRepository.IsRouteAvailable(a.IdRoute))
                throw new Exception("La ruta no está disponible.");

            // Registrar
            assignmentRepository.InsertAssignment(a);
        }

        // -----------------------------------
        // Liberar una asignación
        // -----------------------------------
        public void LiberarAsignacion(int assignmentId)
        {
            if (assignmentId <= 0)
                throw new Exception("Asignación inválida.");

            assignmentRepository.ReleaseAssignment(assignmentId);
        }

        // -----------------------------------
        // Métodos de validación individual
        // -----------------------------------
        public bool ChoferDisponible(int idDriver)
        {
            return assignmentRepository.IsDriverAvailable(idDriver);
        }

        public bool BusDisponible(int idBus)
        {
            return assignmentRepository.IsBusAvailable(idBus);
        }

        public bool RutaDisponible(int idRoute)
        {
            return assignmentRepository.IsRouteAvailable(idRoute);
        }
    }

    public static class MySqlConnectionFactory
    {
        // Replace with your actual connection string
        private static readonly string _connectionString = "server=localhost;user id=root;password=090909;database=BusControlDB;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}
