namespace GestionEmpresa.Models

{
    public class Departamento(string nombre, int id, string administrador, DateTime fechaCreacion, DateTime? ultimaVerificacionCumplimiento, List<Personal> personales)
    {


        public string Nombre { get; set; } = nombre;
        public int Id { get; set; } = id;
        public string Administrador { get; set; } = administrador;
        public DateTime FechaCreacion { get; set; } = fechaCreacion;
        public DateTime? UltimaVerificacionCumplimiento { get; set; } = ultimaVerificacionCumplimiento;

        public List<Personal> Personales { get; set; } = personales;

        public bool EstaEnCumplimiento()
        {
            // Verificar si el departamento no tiene empleados
            if (!Personales.Any())
            {
                // Si ha estado vacío por más de 10 días, no cumple
                return (DateTime.Now - FechaCreacion).TotalDays <= 10;
            }
            return true; // Departamento con empleados siempre cumple
        }
    }




}
}
