using GestionEmpleadosApp.Modelos; // Importamos el modelo Empleado

namespace GestionEmpleadosApp.Servicios
{
    public class EmpleadoService
    {
        private SQLiteAsyncConnection _conexion;

        // Propiedad que devuelve la ruta completa del archivo de la base de datos
      //  private string RutaBaseDatos => Path.Combine(Microsoft.VisualBasic.FileSystem.AppDataDirectory, "empleados.db3");

        public EmpleadoService()
        {
            // Inicializa la conexión de forma asíncrona
         //   _conexion = new SQLiteAsyncConnection(RutaBaseDatos);
            // Llama al método para inicializar la base de datos (crear la tabla si no existe)
            InicializarBaseDatos();
        }

        // Método para crear la tabla si no existe
        private async void InicializarBaseDatos()
        {
            // Crea la tabla 'Empleado' basada en la clase Empleado
            await _conexion.CreateTableAsync<Empleado>();
        }

        // 1. Funcionalidad: Agregar nuevos empleados
        public async Task<int> AgregarEmpleado(Empleado empleado)
        {
            // Inserta el nuevo objeto Empleado en la tabla
            return await _conexion.InsertAsync(empleado);
        }

        // 2. Funcionalidad: Visualizar lista de empleados
        public async Task<List<Empleado>> ObtenerTodosLosEmpleados() =>
            // Retorna todos los registros de la tabla Empleado ordenados por nombre
          //  await _conexion.CreateTableAsync<Empleado>()
           // .OrderBy(e => e.Nombre)
           // .ToListAsync();

        // Opcional: Para eliminar un empleado
        public async Task<int> EliminarEmpleado(Empleado empleado)
        {
            return await _conexion.DeleteAsync(empleado);
        }
    }
}

namespace GestionEmpleadosApp
{
    public class SQLiteAsyncConnection
    {
        public SQLiteAsyncConnection(string rutaBaseDatos)
        {
        }

        internal async Task CreateTableAsync<T>()
        {
            throw new NotImplementedException();
        }

        internal async Task<int> DeleteAsync(Empleado empleado)
        {
            throw new NotImplementedException();
        }

        internal async Task<int> InsertAsync(Empleado empleado)
        {
            throw new NotImplementedException();
        }
    }
}