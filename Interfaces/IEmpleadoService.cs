using DSW1_T2_SejuroAlfaroWebApi.Models;

namespace DSW1_T2_SejuroAlfaroWebApi.Interfaces
{
    public interface IEmpleadoService
    {
        List<Empleado> list();
        List<Departamento> listDepartamentos();
        string actualizar(Empleado empleado);
    }
}