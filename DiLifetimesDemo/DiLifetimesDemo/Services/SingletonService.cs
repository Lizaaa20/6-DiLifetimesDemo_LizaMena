
using System;

namespace DiLifetimesDemo.Services
{

    public interface ISingletonService
    {
        Guid GetId();
        Guid GetScopedIdSafely(IServiceProvider serviceProvider);
    }

    public class SingletonService : ISingletonService
    {
        private readonly Guid _id;

        public SingletonService()
        {
            _id = Guid.NewGuid();
            Console.WriteLine($"SingletonService creado con ID: {_id}");
        }

        public Guid GetId()
        {
            return _id;
        }

        public Guid GetScopedIdSafely(IServiceProvider serviceProvider)
        {
            // Patrón correcto: crear un scope temporal para resolver servicios Scoped
            using var scope = serviceProvider.CreateScope();
            var scopedService = scope.ServiceProvider.GetRequiredService<IScopedService>();
            return scopedService.GetId();
        }
    }
}
