using DSW1_T2_SejuroAlfaroWebApi.Interfaces;
using DSW1_T2_SejuroAlfaroWebApi.Models;
using Microsoft.Data.SqlClient;

namespace DSW1_T2_SejuroAlfaroWebApi.Services
{
    public class EmpleadoService : IEmpleadoService
    {
        private readonly string? conexion;

        public EmpleadoService(IConfiguration configuration)
        {
            conexion = configuration.GetConnectionString("conexion");
        }

        public List<Empleado> list()
        {
            List<Empleado> temporal = new List<Empleado>();

            using (SqlConnection con = new SqlConnection(conexion))
            {
                using (SqlCommand command = new SqlCommand("sp_get_empleados", con))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    con.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Empleado empleado = new Empleado
                            {
                                CodigoEmpleado = reader.GetInt32(0),
                                NombresEmpleado = reader.GetString(1),
                                CodigoDepartamento = reader.GetInt32(2),
                                NombreDepartamento = reader.GetString(3),
                                Cargo = reader.GetString(4),
                                Salario = reader.GetDecimal(5),
                                FechaIngreso = reader.GetDateTime(6)
                            };
                            temporal.Add(empleado);
                        }
                    }
                }
            }
            return temporal;
        }

        public List<Departamento> listDepartamentos()
        {
            List<Departamento> temporal = new List<Departamento>();

            using (SqlConnection con = new SqlConnection(conexion))
            {
                using (SqlCommand command = new SqlCommand("sp_get_departamentos", con))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    con.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Departamento departamento = new Departamento
                            {
                                CodigoDepartamento = reader.GetInt32(0),
                                NombreDepartamento = reader.GetString(1)
                            };
                            temporal.Add(departamento);
                        }
                    }
                }
            }
            return temporal;
        }

        public string actualizar(Empleado empleado)
        {
            string mensaje = "";
            bool realizado = false;

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();
                try
                {
                    using (SqlCommand command = new SqlCommand("sp_actualizar_empleado", con))
                    {
                        command.Transaction = tran;
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@cod_empleado", empleado.CodigoEmpleado);
                        command.Parameters.AddWithValue("@nombres", empleado.NombresEmpleado);
                        command.Parameters.AddWithValue("@cod_departamento", empleado.CodigoDepartamento);
                        command.Parameters.AddWithValue("@cargo", empleado.Cargo);
                        command.Parameters.AddWithValue("@salario", empleado.Salario);

                        realizado = command.ExecuteNonQuery() > 0;
                        tran.Commit();
                    }
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    mensaje = "Ocurrió un error al actualizar el empleado: " + ex.Message;
                    return mensaje;
                }
            }

            mensaje = realizado
                ? "Empleado actualizado correctamente!"
                : "No se encontró el empleado a actualizar!";

            return mensaje;
        }
    }
}