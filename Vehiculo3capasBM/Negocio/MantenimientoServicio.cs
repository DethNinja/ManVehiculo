using Vehiculo3capasBM.Datos;
using Vehiculo3capasBM.Models;

namespace Vehiculo3capasBM.Negocio;

public class MantenimientoServicio
{
    private readonly MantenimientoRepositorio _repositorio;

    public MantenimientoServicio(MantenimientoRepositorio repositorio) => _repositorio = repositorio;

    public List<Mantenimiento> Listar() => _repositorio.Listar();
    public Mantenimiento? Buscar(int id) => _repositorio.BuscarId(id);
    public List<Vehiculo> ListarVehiculos() => _repositorio.ListarVehiculos();
    public List<TipoMantenimiento> ListarTipos() => _repositorio.ListarTipos();

    public string? Guardar(Mantenimiento mantenimiento)
    {
        if (!_repositorio.ExisteVehiculo(mantenimiento.IdVehiculo))
            return "El vehículo seleccionado ya no existe. Actualiza la página e inténtalo de nuevo.";
        if (!_repositorio.ExisteTipo(mantenimiento.IdTipoMantenimiento))
            return "El tipo de mantenimiento seleccionado ya no existe. Actualiza la página e inténtalo de nuevo.";
        if (!Mantenimiento.Estados.Contains(mantenimiento.Estado, StringComparer.Ordinal))
            return "Selecciona un estado válido.";

        mantenimiento.Observaciones = string.IsNullOrWhiteSpace(mantenimiento.Observaciones)
            ? null
            : mantenimiento.Observaciones.Trim();

        if (mantenimiento.Id == 0)
            _repositorio.Insertar(mantenimiento);
        else if (!_repositorio.Actualizar(mantenimiento))
            return "No se encontró el mantenimiento que intentas actualizar.";

        return null;
    }

    public bool Eliminar(int id) => _repositorio.Eliminar(id);
}
