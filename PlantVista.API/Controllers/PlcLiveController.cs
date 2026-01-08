using Microsoft.AspNetCore.Mvc;

namespace PlantVista.API.Controllers
{
    [ApiController]
    [Route("api/plc/live")]
    public class PlcLiveController : ControllerBase
    {
        private readonly PlcQueryService _service;

        public PlcLiveController(PlcQueryService service)
        {
            _service = service;
        }

        [HttpGet("{plcId}")]
        public async Task<IActionResult> GetLive(int plcId)
        {
            var data = await _service.GetLiveValuesAsync(plcId);
            return Ok(data);
        }
    }
}
