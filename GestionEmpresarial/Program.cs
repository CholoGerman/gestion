using GestionEmpresarial;
using GestionEmpresarial.WindowsForms;
using System;
using System.Collections.Generic;
using System.Linq;

List<Departamento> departamentos = new List<Departamento>();
List<Empleado> empleados = new List<Empleado>();

bool salir = false;

while (!salir)
{
    Console.WriteLine("=== SISTEMA DE GESTIÓN EMPRESARIAL ===");
    Console.WriteLine("1. Agregar Departamento");
    Console.WriteLine("2. Agregar Empleado");
    Console.WriteLine("3. Verificar Cumplimiento");
    Console.WriteLine("4. Listar Departamentos");
    Console.WriteLine("5. Listar Personal por Departamento");
    Console.WriteLine("6. Salir");
    Console.Write("Seleccione una opción: ");

    string opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            AgregarDepartamento();
            break;
        case "2":
            AgregarEmpleado();
            break;
        case "3":
            VerificarCumplimiento();
            break;
        case "4":
            ListarDepartamentos();
            break;
        case "5":
            ListarPersonalPorDepartamento();
            break;
        case "6":
            salir = true;
            break;
        default:
            Console.WriteLine("Opción no válida.");
            break;
    }
}

void AgregarDepartamento()
{
    Console.Write("Ingrese nombre del departamento: ");
    string nombre = Console.ReadLine();

    var nuevoDepto = new Departamento(nombre);
    departamentos.Add(nuevoDepto);

    Console.WriteLine($"Departamento '{nombre}' creado exitosamente.");
    Console.ReadKey();
}

void AgregarEmpleado()
{
    if (departamentos.Count == 0)
    {
        Console.WriteLine("No hay departamentos disponibles. Cree uno primero.");
        return;
    }

    Console.Write("Ingrese nombre completo del empleado: ");
    string nombre = Console.ReadLine();
    Console.Write("Ingrese puesto del empleado: ");
    string puesto = Console.ReadLine();
    Console.Write("Ingrese teléfono del empleado: ");
    string telefono = Console.ReadLine();

    Console.WriteLine("Seleccione el departamento:");
    for (int i = 0; i < departamentos.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {departamentos[i].Nombre}");
    }
    int deptoIndex = int.Parse(Console.ReadLine()) - 1;

    if (deptoIndex < 0 || deptoIndex >= departamentos.Count)
    {
        Console.WriteLine("Departamento no válido.");
        return;
    }

    var nuevoEmpleado = new Empleado(nombre, puesto, telefono, departamentos[deptoIndex]);
    empleados.Add(nuevoEmpleado);
    departamentos[deptoIndex].Empleados.Add(nuevoEmpleado);

    Console.WriteLine($"Empleado '{nombre}' agregado al departamento '{departamentos[deptoIndex].Nombre}'.");
    Console.ReadKey();
}

void VerificarCumplimiento()
{
    NotificadorCumplimiento.VerificarTodosLosDepartamentos(departamentos);
    Console.ReadKey();
}

void ListarDepartamentos()
{
    Console.WriteLine("=== LISTA DE DEPARTAMENTOS ===");
    if (departamentos.Count == 0)
    {
        Console.WriteLine("No hay departamentos registrados.");
        return;
    }

    foreach (var depto in departamentos)
    {
        string estado = depto.EstaEnCumplimiento() ? "EN REGLA" : "FUERA DE REGLA";
        Console.WriteLine($"- {depto.Nombre} | Empleados: {depto.Empleados.Count} | Estado: {estado}");
    }
    Console.ReadKey();
}

void ListarPersonalPorDepartamento()
{
    if (departamentos.Count == 0)
    {
        Console.WriteLine("No hay departamentos registrados.");
        return;
    }

    Console.WriteLine("LISTAR PERSONAL POR DEPARTAMENTO");


    Console.WriteLine("Departamentos disponibles:");
    for (int i = 0; i < departamentos.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {departamentos[i].Nombre} ({departamentos[i].Empleados.Count} empleados)");
    }

    Console.Write("Seleccione el número del departamento: ");
    if (int.TryParse(Console.ReadLine(), out int seleccion) && seleccion >= 1 && seleccion <= departamentos.Count)
    {
        var departamentoSeleccionado = departamentos[seleccion - 1];

        Console.WriteLine($"---PERSONAL DEL DEPARTAMENTO: {departamentoSeleccionado.Nombre} ---");

        if (departamentoSeleccionado.Empleados.Count == 0)
        {
            Console.WriteLine("No hay empleados en este departamento.");
            Console.WriteLine($"Departamento creado el: {departamentoSeleccionado.FechaCreacion.ToShortDateString()}");
            Console.WriteLine($"Días sin personal: {departamentoSeleccionado.DiasSinPersonal()}");
        }
        else
        {
            Console.WriteLine($"Total de empleados: {departamentoSeleccionado.Empleados.Count}");
            Console.WriteLine("----------------------------------------");

            foreach (var empleado in departamentoSeleccionado.Empleados)
            {
                Console.WriteLine($"Nombre: {empleado.NombreCompleto}");
                Console.WriteLine($"Puesto: {empleado.Puesto}");
                Console.WriteLine($"Teléfono: {empleado.Telefono}");
                Console.WriteLine($"Fecha de contratación: {empleado.FechaContratacion.ToShortDateString()}");
                Console.WriteLine("----------------------------------------");
            }
        }
    }
    else
    {
        Console.WriteLine("Selección no válida.");
    }
    Console.ReadKey();
}
