using GestionEmpresarial.WindowsForms;
using System;

namespace GestionEmpresarial
{
    public class Empleado
    {
        public string NombreCompleto { get; set; }
        public string Puesto { get; set; }
        public string Telefono { get; set; }
        public Departamento Departamento { get; set; }
        public DateTime FechaContratacion { get; set; }

        public Empleado(string nombreCompleto, string puesto, string telefono, Departamento departamento)
        {
            NombreCompleto = nombreCompleto;
            Puesto = puesto;
            Telefono = telefono;
            Departamento = departamento;
            FechaContratacion = DateTime.Now;
        }
    }
}