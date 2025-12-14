using BusControlSystem.Data;
using BusControlSystem.Entities;
using System.Collections.Generic;

namespace BusControlSystem.Business
{
    public class DriverService
    {
        private readonly DriverRepository repository = new DriverRepository();

        public void RegistrarDriver(Driver driver)
        {
            repository.InsertDriver(driver);
        }

        public List<Driver> ObtenerDrivers()
        {
            return repository.GetDrivers();
        }
    }
}
