using SQLite; // Importamos las librerías de SQLite

namespace GestionEmpleadosApp.Modelos // Reemplaza 'GestionEmpleadosApp' con el nombre de tu proyecto
{
    // Las anotaciones de SQLite.NET definen cómo se mapea la clase a la tabla.
    public class Empleado
    {
        // 1. Id: Identificador único del empleado. Es la clave primaria y auto-incremental.
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        // 2. Nombre: Nombre completo del empleado.
        [NotNull, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        // 3. Puesto: Cargo o posición dentro de la empresa.
        [MaxLength(50)]
        public string Puesto { get; set; } = string.Empty;

        // 4. Correo: Correo electrónico del empleado.
        [Unique, NotNull]
        public string Correo { get; set; } = string.Empty;

        // 5. Fecha_Ingreso: Usamos DateTime para almacenar la fecha.
        public DateTime Fecha_Ingreso { get; set; }

        // 6. Foto (Base64): Imagen almacenada como una cadena de texto Base64.
        // Será una cadena larga, por lo que no limitamos la longitud.
        public string FotoBase64 { get; set; } = string.Empty;
    }
}