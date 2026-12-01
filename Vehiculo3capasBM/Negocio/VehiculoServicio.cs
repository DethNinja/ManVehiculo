using Vehiculo3capasBM.Datos;
using Vehiculo3capasBM.Models;

namespace Vehiculo3capasBM.Negocio
{
    public class VehiculoServicio
    {
        private readonly VehiculoRepositorio _repositorio;

        public VehiculoServicio(VehiculoRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public List<Vehiculo> Listar()
        {
            return _repositorio.ObtenerVehiculos();
        }

        public Vehiculo? Buscar(int id) => _repositorio.BuscarId(id);

        public string? Guardar(Vehiculo vehiculo)
        {
            vehiculo.Placa = (vehiculo.Placa ?? "").Trim().ToLowerInvariant();
            vehiculo.Make = (vehiculo.Make ?? "").Trim();
            vehiculo.Model = (vehiculo.Model ?? "").Trim();

            if (_repositorio.ExistePlaca(vehiculo.Placa, vehiculo.Id))
                return "Ya existe otro vehiculo con esta placa";                                                                                                                                                
            if (vehiculo.Yr > DateTime.Now.Year + 1)
                return "tenemos un auto del futuro, o que?";
            if (vehiculo.Id == 0)
                _repositorio.Agregar(vehiculo);
            else if (!_repositorio.Update(vehiculo))
                return "No se encuentra el vehiculo a actualizar";

            return null;

        }
       
        public bool Eliminar(int id) => _repositorio.Delete(id);

    }
}
