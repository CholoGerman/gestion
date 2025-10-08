using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEmpresa.Models
{
   public class Personal
    {
      

        public string? CI { get; set; }
        public string? NombreCompleto { get; set; }
        
        public string Cargo { get; set; }
        public Departamento Departamento { get; set; }
        public string? Telefono { get; set; }

        public Personal(string? cI, string? nombreCompleto, string cargo, Departamento departamento, string? telefono)
        {
            CI = cI;
            NombreCompleto = nombreCompleto;
            Cargo = cargo;
            Departamento = departamento;
            Telefono = telefono;
        }


    }

}
