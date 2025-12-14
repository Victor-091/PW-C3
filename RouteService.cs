using BusControlSystem.Data;
using BusControlSystem.Entities;
using System.Collections.Generic;

namespace BusControlSystem.Business
{
    public class RouteService
    {
        private readonly RouteRepository repository = new RouteRepository();

        public void RegistrarRuta(Route route)
        {
            repository.InsertRoute(route);
        }

        public List<Route> ObtenerRutasDisponibles()
        {
            return repository.GetAvailableRoutes();
        }
    }
}
