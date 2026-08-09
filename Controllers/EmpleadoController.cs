using DSW1_T2_SejuroAlfaroWebApi.Interfaces;
using DSW1_T2_SejuroAlfaroWebApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace DSW1_T2_SejuroAlfaroWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpleadoController : ControllerBase
    {
        private readonly IEmpleadoService _service;

        public EmpleadoController(IEmpleadoService service)
        {
            _service = service;
        }

        [HttpGet("GetEmpleados")]
        public async Task<IActionResult> GetEmpleados()
        {
            var empleados = _service.list();
            return Ok(await Task.Run(() => empleados));
        }

        [HttpGet("GetDepartamentos")]
        public async Task<IActionResult> GetDepartamentos()
        {
            var departamentos = _service.listDepartamentos();
            return Ok(await Task.Run(() => departamentos));
        }

        [HttpPut("ActualizarEmpleado")]
        public async Task<IActionResult> ActualizarEmpleado([FromBody] Empleado empleado)
        {
            var mensaje = _service.actualizar(empleado);
            return Ok(await Task.Run(() => new ApiResponse<Empleado>
            {
                message = mensaje,
                success = true,
                data = empleado
            }));
        }
    }
}