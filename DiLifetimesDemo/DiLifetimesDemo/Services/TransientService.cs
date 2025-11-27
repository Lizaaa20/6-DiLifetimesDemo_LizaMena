using System;
using System.Security.Cryptography;




namespace DiLifetimesDemo.Services
{


    public interface ITransientService
    {
        Guid GetId();
    }
    public class TransientService : ITransientService
    {
        private readonly Guid _id;

        public TransientService()
        {
            _id = Guid.NewGuid();
            Console.WriteLine($"TransientService creado con ID: {_id}");
        }

        public Guid GetId()
        {
            return _id;
        }

    }

}

