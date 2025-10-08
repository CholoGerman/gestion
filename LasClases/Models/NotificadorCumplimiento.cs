using GestionEmpresarial.WindowsForms;
using System;
using System.Collections.Generic;

namespace GestionEmpresarial
{
    public static class NotificadorCumplimiento
    {
        public static void VerificarYNotificar(Departamento departamento)
        {
            if (!departamento.EstaEnCumplimiento())
            {
                Console.WriteLine($"ALERTA: Departamento '{departamento.Nombre}' sin personal por más de 10 días. Notificar al administrador.");
            }

        }

        public static void VerificarTodosLosDepartamentos(List<Departamento> departamentos)
        {
            foreach (var depto in departamentos)
            {
                VerificarYNotificar(depto);
            }
        }
    }
}