using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusControlSystem.Entities
{
    public class Assignment
    {
        public int Id { get; set; }
        public int IdDriver { get; set; }
        public int IdBus { get; set; }
        public int IdRoute { get; set; }
        public DateTime FechaAsignacion { get; set; }
        public bool Activa { get; set; }
    }
}
