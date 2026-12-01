using Microsoft.Data.SqlClient;
using System.Data;
using Vehiculo3capasBM.Models;

namespace Vehiculo3capasBM.Datos;

public class MantenimientoRepositorio
{
    private readonly string _cadenaConexion;

    public MantenimientoRepositorio(IConfiguration configuration)
    {
        _cadenaConexion = configuration.GetConnectionString("VehiculoConnection")
            ?? throw new InvalidOperationException("No se encontró la conexión 'VehiculoConnection'.");
    }

    private SqlConnection CrearConexion() => new(_cadenaConexion);

    public List<Mantenimiento> Listar()
    {
        const string sql = """
            SELECT m.Id, m.IdVehiculo, m.IdTipoMantenimiento, m.Fecha, m.Hora,
                   m.Kilometraje, m.Estado, m.Observaciones, v.Placa, t.Nombre
            FROM dbo.Mantenimientos AS m
            INNER JOIN dbo.Vehiculos AS v ON v.Id = m.IdVehiculo
            INNER JOIN dbo.TiposMantenimiento AS t ON t.Id = m.IdTipoMantenimiento
            ORDER BY m.Fecha DESC, m.Hora DESC, m.Id DESC;
            """;

        using var conexion = CrearConexion();
        using var comando = new SqlCommand(sql, conexion);
        conexion.Open();
        using var lector = comando.ExecuteReader();

        var resultado = new List<Mantenimiento>();
        while (lector.Read())
            resultado.Add(Leer(lector));
        return resultado;
    }

    public Mantenimiento? BuscarId(int id)
    {
        const string sql = """
            SELECT m.Id, m.IdVehiculo, m.IdTipoMantenimiento, m.Fecha, m.Hora,
                   m.Kilometraje, m.Estado, m.Observaciones, v.Placa, t.Nombre
            FROM dbo.Mantenimientos AS m
            INNER JOIN dbo.Vehiculos AS v ON v.Id = m.IdVehiculo
            INNER JOIN dbo.TiposMantenimiento AS t ON t.Id = m.IdTipoMantenimiento
            WHERE m.Id = @Id;
            """;

        using var conexion = CrearConexion();
        using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        conexion.Open();
        using var lector = comando.ExecuteReader();
        return lector.Read() ? Leer(lector) : null;
    }

    public List<Vehiculo> ListarVehiculos()
    {
        const string sql = "SELECT Id, Placa, Make, Model, Yr, Km FROM dbo.Vehiculos ORDER BY Placa;";
        using var conexion = CrearConexion();
        using var comando = new SqlCommand(sql, conexion);
        conexion.Open();
        using var lector = comando.ExecuteReader();

        var resultado = new List<Vehiculo>();
        while (lector.Read())
            resultado.Add(VehiculoRepositorio.LeerVehiculo(lector));
        return resultado;
    }

    public List<TipoMantenimiento> ListarTipos()
    {
        const string sql = "SELECT Id, Nombre, Descripcion FROM dbo.TiposMantenimiento ORDER BY Nombre;";
        using var conexion = CrearConexion();
        using var comando = new SqlCommand(sql, conexion);
        conexion.Open();
        using var lector = comando.ExecuteReader();

        var resultado = new List<TipoMantenimiento>();
        while (lector.Read())
        {
            resultado.Add(new TipoMantenimiento
            {
                Id = lector.GetInt32(0),
                Nombre = lector.GetString(1),
                Descripcion = lector.IsDBNull(2) ? null : lector.GetString(2)
            });
        }
        return resultado;
    }

    public bool ExisteVehiculo(int id) => Existe("dbo.Vehiculos", id);
    public bool ExisteTipo(int id) => Existe("dbo.TiposMantenimiento", id);

    private bool Existe(string tabla, int id)
    {
        // El nombre de tabla solo proviene de los dos métodos privados anteriores.
        using var conexion = CrearConexion();
        using var comando = new SqlCommand($"SELECT COUNT(1) FROM {tabla} WHERE Id = @Id;", conexion);
        comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        conexion.Open();
        return Convert.ToInt32(comando.ExecuteScalar()) == 1;
    }

    public void Insertar(Mantenimiento mantenimiento)
    {
        const string sql = """
            INSERT INTO dbo.Mantenimientos
                (IdVehiculo, IdTipoMantenimiento, Fecha, Hora, Kilometraje, Estado, Observaciones)
            OUTPUT INSERTED.Id
            VALUES (@IdVehiculo, @IdTipoMantenimiento, @Fecha, @Hora, @Kilometraje, @Estado, @Observaciones);
            """;

        using var conexion = CrearConexion();
        using var comando = CrearComandoGuardar(sql, mantenimiento, conexion);
        conexion.Open();
        mantenimiento.Id = Convert.ToInt32(comando.ExecuteScalar());
    }

    public bool Actualizar(Mantenimiento mantenimiento)
    {
        const string sql = """
            UPDATE dbo.Mantenimientos
            SET IdVehiculo = @IdVehiculo,
                IdTipoMantenimiento = @IdTipoMantenimiento,
                Fecha = @Fecha,
                Hora = @Hora,
                Kilometraje = @Kilometraje,
                Estado = @Estado,
                Observaciones = @Observaciones
            WHERE Id = @Id;
            """;

        using var conexion = CrearConexion();
        using var comando = CrearComandoGuardar(sql, mantenimiento, conexion);
        comando.Parameters.Add("@Id", SqlDbType.Int).Value = mantenimiento.Id;
        conexion.Open();
        return comando.ExecuteNonQuery() == 1;
    }

    public bool Eliminar(int id)
    {
        using var conexion = CrearConexion();
        using var comando = new SqlCommand("DELETE FROM dbo.Mantenimientos WHERE Id = @Id;", conexion);
        comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        conexion.Open();
        return comando.ExecuteNonQuery() == 1;
    }

    private static SqlCommand CrearComandoGuardar(string sql, Mantenimiento mantenimiento, SqlConnection conexion)
    {
        var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@IdVehiculo", SqlDbType.Int).Value = mantenimiento.IdVehiculo;
        comando.Parameters.Add("@IdTipoMantenimiento", SqlDbType.Int).Value = mantenimiento.IdTipoMantenimiento;
        comando.Parameters.Add("@Fecha", SqlDbType.Date).Value = mantenimiento.Fecha!.Value.Date;
        comando.Parameters.Add("@Hora", SqlDbType.Time).Value = mantenimiento.Hora!.Value;
        comando.Parameters.Add("@Kilometraje", SqlDbType.Int).Value = mantenimiento.Kilometraje!.Value;
        comando.Parameters.Add("@Estado", SqlDbType.NVarChar, 30).Value = mantenimiento.Estado;
        comando.Parameters.Add("@Observaciones", SqlDbType.NVarChar, 500).Value =
            string.IsNullOrWhiteSpace(mantenimiento.Observaciones) ? DBNull.Value : mantenimiento.Observaciones.Trim();
        return comando;
    }

    private static Mantenimiento Leer(SqlDataReader lector) => new()
    {
        Id = lector.GetInt32(0),
        IdVehiculo = lector.GetInt32(1),
        IdTipoMantenimiento = lector.GetInt32(2),
        Fecha = lector.GetDateTime(3),
        Hora = lector.GetTimeSpan(4),
        Kilometraje = lector.GetInt32(5),
        Estado = lector.GetString(6),
        Observaciones = lector.IsDBNull(7) ? null : lector.GetString(7),
        PlacaVehiculo = lector.GetString(8),
        TipoNombre = lector.GetString(9)
    };
}
