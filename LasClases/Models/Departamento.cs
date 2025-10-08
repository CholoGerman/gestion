using System;
using System.Collections.Generic;
using System;


namespace GestionEmpresarial.WindowsForms
{
    public class Departamento
    {
        public string Nombre { get; set; }
        public DateTime FechaCreacion { get; set; }
        public List<Empleado> Empleados { get; set; }

        public Departamento(string nombre)
        {
            Nombre = nombre;
            FechaCreacion = DateTime.Now;
            Empleados = new List<Empleado>();
        }

        public bool EstaEnCumplimiento()
        {
            if (!Empleados.Any())
            {
                return (DateTime.Now - FechaCreacion).TotalDays <= 10;
            }
            return true;
        }

        public int DiasSinPersonal()
        {
            if (!Empleados.Any())
            {
                return (int)(DateTime.Now - FechaCreacion).TotalDays;
            }
            return 0;
        }

        // Este método es importante para que el ComboBox muestre el nombre
        public override string ToString()
        {
            return Nombre;
        }
    }
}