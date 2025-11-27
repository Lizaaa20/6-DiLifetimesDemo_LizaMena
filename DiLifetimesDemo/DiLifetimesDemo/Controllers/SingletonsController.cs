using DiLifetimesDemo.Services;
using Microsoft.AspNetCore.Mvc;


namespace DiLifetimesDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SingletonsController : ControllerBase
    {
        private readonly ISingletonService _singletonService;
        private readonly IServiceProvider _serviceProvider;

        public SingletonsController(ISingletonService singletonService, IServiceProvider serviceProvider)
        {
            _singletonService = singletonService;
            _serviceProvider = serviceProvider;
        }

        [HttpGet("safe-scoped")]
        public IActionResult GetSafeScoped()
        {
            // Usando el patrón correcto para evitar captive dependency
            var scopedId = _singletonService.GetScopedIdSafely(_serviceProvider);

            var result = new
            {
                SingletonId = _singletonService.GetId(),
                SafeScopedId = scopedId,
                Observation = "El Scoped ID fue obtenido correctamente desde un scope temporal, evitando captive dependency"
            };

            return Ok(result);

        }
    }

}
