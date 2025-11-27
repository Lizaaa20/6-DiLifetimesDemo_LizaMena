using System;

namespace DiLifetimesDemo.Services
{

    public interface IScopedService
    {
        Guid GetId();
    }
    public class ScopedService : IScopedService
    {

        private readonly Guid _id;

        public ScopedService()
        {
            _id = Guid.NewGuid();
            Console.WriteLine($"ScopedService creado con ID: {_id}");
        }

        public Guid GetId()
        {
            return _id;
        }

    }
}
