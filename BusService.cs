using BusControlSystem.Data;
using BusControlSystem.Entities;
using System;

namespace BusControlSystem.Business
{
    public class BusService
    {
        private BusRepository busRepository = new BusRepository();

        public void RegistrarBus(Bus bus)
        {
            if (string.IsNullOrWhiteSpace(bus.Marca))
                throw new Exception("La marca es obligatoria.");

            if (string.IsNullOrWhiteSpace(bus.Modelo))
                throw new Exception("El modelo es obligatorio.");

            if (string.IsNullOrWhiteSpace(bus.Placa))
                throw new Exception("La placa es obligatoria.");

            if (bus.Anio <= 1900)
                throw new Exception("Año de fabricación no válido.");

            busRepository.InsertBus(bus);
        }
    }
}
