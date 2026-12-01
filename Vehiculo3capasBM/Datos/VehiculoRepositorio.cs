using Microsoft.Data.SqlClient;
using System.Data;
using Vehiculo3capasBM.Models;

namespace Vehiculo3capasBM.Datos
{
    public class VehiculoRepositorio
    {
        private readonly string cadenaConexion;
        public VehiculoRepositorio(IConfiguration configuration) => cadenaConexion = configuration.GetConnectionString("VehiculoConnection") ?? throw new InvalidOperationException("No se encontro la conexion");
        private SqlConnection CrearConexion() => new(cadenaConexion);

        public static Vehiculo LeerVehiculo(SqlDataReader lector) => new()
        {
            Id = lector.GetInt32(0),
            Placa = lector.GetString(1),
            Make = lector.GetString(2),
            Model = lector.GetString(3),
            Yr = lector.GetInt32(4),
            Km = lector.GetInt32(5),
        };

        public static void Add(SqlCommand command, Vehiculo vehiculo)
        {
            command.Parameters.Add("@Placa", SqlDbType.NVarChar, 8).Value = vehiculo.Placa;
            command.Parameters.Add("@Make", SqlDbType.NVarChar, 100).Value = vehiculo.Make;
            command.Parameters.Add("@Model", SqlDbType.NVarChar, 100).Value = vehiculo.Model;
            command.Parameters.Add("@Yr", SqlDbType.Int).Value = vehiculo.Yr;
            command.Parameters.Add("@Km", SqlDbType.Int).Value = vehiculo.Km;
        }

        public List<Vehiculo> ObtenerVehiculos()
        {
            var vehiculos = new List<Vehiculo>();
            using var conexion = CrearConexion();
            using var comando = new SqlCommand(" select Id, Placa, Make, Model, Yr, Km from dbo.Vehiculos order by Id", conexion);
            conexion.Open();
            using var lector = comando.ExecuteReader();
            while (lector.Read())
                vehiculos.Add(LeerVehiculo(lector));
            return vehiculos;
        }

        public Vehiculo? BuscarId(int id)
        {
            using var conexion = CrearConexion();
            using var comando = new SqlCommand("select Id, Placa, Make, Model, Yr, Km from dbo.Vehiculos where Id = @id", conexion);
            comando.Parameters.Add("@id", SqlDbType.Int).Value = id;
            conexion.Open();
            using var lector = comando.ExecuteReader();
            return lector.Read() ? LeerVehiculo(lector) : null;
        }

        public bool ExistePlaca(string placa, int exceptoid = 0)
        {
            using var conexion = CrearConexion();
            using var comando = new SqlCommand("select count(1) from dbo.Vehiculos where Placa = @Placa and Id <> @exceptoid", conexion);
            comando.Parameters.Add("@Placa", SqlDbType.NVarChar, 10).Value = placa;
            comando.Parameters.Add("@exceptoid", SqlDbType.Int).Value = exceptoid;
            conexion.Open();
            return Convert.ToInt32(comando.ExecuteScalar()) > 0;
        }
        public bool ExisteKilomtraje(int km)
        {
            return km > 0;
        }

        public void Agregar(Vehiculo vehiculo)
        {
            using var conexion = CrearConexion();
            using var comando = new SqlCommand("""

                insert into dbo.Vehiculos (Placa, Make, Model, Yr, Km)
                output inserted.Id values
                (@Placa, @Make, @Model, @Yr, @Km)
                """, conexion);
            Add(comando, vehiculo);
            conexion.Open();
            vehiculo.Id = Convert.ToInt32(comando.ExecuteScalar());
        }

        public bool Update(Vehiculo vehiculo)
        {
            using var conexion = CrearConexion();
            using var comando = new SqlCommand("""

                update dbo.Vehiculos set
                Placa = @Placa,         
                Make = @Make,           
                Model = @Model,         
                Yr = @Yr,               
                Km = @Km                
                where Id = @Id          
                """, conexion);         
            Add(comando, vehiculo);
            comando.Parameters.Add("@Id", SqlDbType.Int).Value = vehiculo.Id;
            conexion.Open();
            return comando.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var conexion = CrearConexion();
            using var comando = new SqlCommand("""

                delete from dbo.Vehiculos where Id = @id
                """, conexion);
            comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            conexion.Open();
            return comando.ExecuteNonQuery() > 0;
        }
    }
}
