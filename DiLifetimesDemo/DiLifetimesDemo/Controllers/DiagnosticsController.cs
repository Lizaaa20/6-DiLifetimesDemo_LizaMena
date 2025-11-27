using DiLifetimesDemo.Services;
using Microsoft.AspNetCore.Mvc;

namespace DiLifetimesDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DiagnosticsController : ControllerBase
    {
        private readonly ITransientService _transientService1;
        private readonly ITransientService _transientService2;
        private readonly IScopedService _scopedService1;
        private readonly IScopedService _scopedService2;
        private readonly ISingletonService _singletonService1;
        private readonly ISingletonService _singletonService2;

        public DiagnosticsController(
           ITransientService transientService1,
           ITransientService transientService2,
           IScopedService scopedService1,
           IScopedService scopedService2,
           ISingletonService singletonService1,
           ISingletonService singletonService2)
        {
            _transientService1 = transientService1;
            _transientService2 = transientService2;
            _scopedService1 = scopedService1;
            _scopedService2 = scopedService2;
            _singletonService1 = singletonService1;
            _singletonService2 = singletonService2;
        }

        [HttpGet("lifetimes")]
        public IActionResult GetLifetimes()
        {
            var result = new
            {
                Transient1 = _transientService1.GetId(),
                Transient2 = _transientService2.GetId(),
                Scoped1 = _scopedService1.GetId(),
                Scoped2 = _scopedService2.GetId(),
                Singleton1 = _singletonService1.GetId(),
                Singleton2 = _singletonService2.GetId(),
                Observations = new
                {
                    TransientsAreEqual = _transientService1.GetId() == _transientService2.GetId(),
                    ScopedsAreEqual = _scopedService1.GetId() == _scopedService2.GetId(),
                    SingletonsAreEqual = _singletonService1.GetId() == _singletonService2.GetId()
                }
            };

            return Ok(result);

        }
    }

}
