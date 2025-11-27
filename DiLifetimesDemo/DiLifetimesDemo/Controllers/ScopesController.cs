using DiLifetimesDemo.Services;
using Microsoft.AspNetCore.Mvc;


namespace DiLifetimesDemo.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ScopesController : ControllerBase
    {
        private readonly IScopedService _requestScopedService;
        private readonly IServiceProvider _serviceProvider;

        public ScopesController(IScopedService scopedService, IServiceProvider serviceProvider)
        {
            _requestScopedService = scopedService;
            _serviceProvider = serviceProvider;
        }

        [HttpGet("compare")]
        public IActionResult CompareScopes()
        {
            // Scoped service del request actual
            var requestScopedId = _requestScopedService.GetId();

            // Scoped service de un nuevo scope manual
            Guid manualScopeId;
            using (var scope = _serviceProvider.CreateScope())
            {
                var manualScopedService = scope.ServiceProvider.GetRequiredService<IScopedService>();
                manualScopeId = manualScopedService.GetId();
            }
            var result = new
            {
                RequestScopedId = requestScopedId,
                ManualScopeId = manualScopeId,
                AreEqual = requestScopedId == manualScopeId,
                Observation = "Los IDs deben ser diferentes porque pertenecen a scopes distintos"
            };

            return Ok(result);
        }
    }

}