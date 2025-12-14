using BusControlSystem.Data;
using BusControlSystem.Entities;

namespace BusControlSystem.Business
{
    public class UserService
    {
        private readonly UserRepository userRepository = new UserRepository();

        public User Login(string usuario, string clave)
        {
            return userRepository.Login(usuario, clave);
        }
    }
}
