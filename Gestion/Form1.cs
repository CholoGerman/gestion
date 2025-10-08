using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using GestionEmpresarial;

namespace GestionEmpresarial.WindowsForms
{
    public partial class Form1 : Form
    {
        private List<Departamento> departamentos = new List<Departamento>();
        private List<Empleado> empleados = new List<Empleado>();
        private Empleado? empleadoSeleccionado = null;
        private bool modoEdicion = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ActualizarComboboxDepartamentos();
            ActualizarListaDepartamentos();
            HabilitarModoEdicion(false); // Iniciar en modo normal (AGREGAR)
        }

        private void ActualizarComboboxDepartamentos()
        {
            cbDepartamentos.Items.Clear();
            foreach (var depto in departamentos)
            {
                cbDepartamentos.Items.Add(depto);
            }

            if (cbDepartamentos.Items.Count > 0)
                cbDepartamentos.SelectedIndex = 0;
        }

        private void ActualizarListaDepartamentos()
        {
            lbSeleccionDepartamento.Items.Clear();
            foreach (var depto in departamentos)
            {
                string estado = depto.EstaEnCumplimiento() ? "EN REGLA" : "FUERA DE REGLA";
                lbSeleccionDepartamento.Items.Add($"{depto.Nombre} - {depto.Empleados.Count} empleados - {estado}");
            }
        }

        private void ActualizarListaEmpleados()
        {
            lbEmpleados.Items.Clear();
            foreach (var emp in empleados)
            {
                lbEmpleados.Items.Add($"{emp.NombreCompleto} - {emp.Puesto} - {emp.Departamento.Nombre}");
            }
        }

        private void btnAgregarDepartamento_Click(object sender, EventArgs e)
        {
            string nombre = txtDepartamento.Text.Trim();

            if (string.IsNullOrEmpty(nombre))
            {
                MostrarMensaje("El nombre del departamento no puede estar vacío.", Color.Red);
                return;
            }

            var nuevoDepto = new Departamento(nombre);
            departamentos.Add(nuevoDepto);

            ActualizarComboboxDepartamentos();
            ActualizarListaDepartamentos();

            txtDepartamento.Clear();
            MostrarMensaje($"Departamento '{nombre}' creado exitosamente.", Color.Green);
        }

        private void btnAgregarEmpleado_Click(object sender, EventArgs e)
        {
            if (modoEdicion)
            {
                // MODO EDICIÓN: Guardar cambios
                GuardarCambiosEmpleado();
            }
            else
            {
                // MODO NORMAL: Agregar nuevo empleado
                AgregarNuevoEmpleado();
            }
        }

        private void GuardarCambiosEmpleado()
        {
            if (empleadoSeleccionado == null) return;

            // Validaciones
            if (string.IsNullOrEmpty(txtNombreCompleto.Text.Trim()))
            {
                MostrarMensaje("El nombre del empleado no puede estar vacío.", Color.Red);
                return;
            }

            if (string.IsNullOrEmpty(txtPuesto.Text.Trim()))
            {
                MostrarMensaje("El puesto no puede estar vacío.", Color.Red);
                return;
            }

            if (cbDepartamentos.SelectedItem == null)
            {
                MostrarMensaje("Debe seleccionar un departamento.", Color.Red);
                return;
            }

            try
            {
                // Guardar cambios
                string nombreAnterior = empleadoSeleccionado.NombreCompleto;

                empleadoSeleccionado.NombreCompleto = txtNombreCompleto.Text.Trim();
                empleadoSeleccionado.Puesto = txtPuesto.Text.Trim();
                empleadoSeleccionado.Telefono = txtTelefono.Text.Trim();

                Departamento nuevoDepartamento = (Departamento)cbDepartamentos.SelectedItem;

                // Si cambió de departamento, actualizar las relaciones
                if (empleadoSeleccionado.Departamento != nuevoDepartamento)
                {
                    // Remover del departamento anterior
                    empleadoSeleccionado.Departamento.Empleados.Remove(empleadoSeleccionado);
                    // Agregar al nuevo departamento
                    empleadoSeleccionado.Departamento = nuevoDepartamento;
                    nuevoDepartamento.Empleados.Add(empleadoSeleccionado);
                }

                // Actualizar listas
                ActualizarListaEmpleados();
                ActualizarListaDepartamentos();

                // Volver al modo normal (AGREGAR)
                HabilitarModoEdicion(false);

                MostrarMensaje($"Empleado '{nombreAnterior}' actualizado correctamente.", Color.Green);
            }
            catch (Exception ex)
            {
                MostrarMensaje($"Error al guardar cambios: {ex.Message}", Color.Red);
            }
        }

        private void AgregarNuevoEmpleado()
        {
            // Validar que haya departamentos
            if (departamentos.Count == 0)
            {
                MostrarMensaje("No hay departamentos disponibles. Cree uno primero.", Color.Red);
                return;
            }

            // Validar campos del empleado
            if (string.IsNullOrEmpty(txtNombreCompleto.Text.Trim()))
            {
                MostrarMensaje("El nombre del empleado no puede estar vacío.", Color.Red);
                return;
            }

            if (string.IsNullOrEmpty(txtPuesto.Text.Trim()))
            {
                MostrarMensaje("❌ El puesto no puede estar vacío.", Color.Red);
                return;
            }

            if (cbDepartamentos.SelectedItem == null)
            {
                MostrarMensaje("Debe seleccionar un departamento.", Color.Red);
                return;
            }

            // Obtener datos
            string nombre = txtNombreCompleto.Text.Trim();
            string puesto = txtPuesto.Text.Trim();
            string telefono = txtTelefono.Text.Trim();
            Departamento departamentoSeleccionado = (Departamento)cbDepartamentos.SelectedItem;

            // Crear y agregar empleado
            var nuevoEmpleado = new Empleado(nombre, puesto, telefono, departamentoSeleccionado);
            empleados.Add(nuevoEmpleado);
            departamentoSeleccionado.Empleados.Add(nuevoEmpleado);

            // Actualizar interfaces
            ActualizarListaEmpleados();
            ActualizarListaDepartamentos();

            // Limpiar campos para nuevo registro
            LimpiarCampos();

            MostrarMensaje($"Empleado '{nombre}' agregado exitosamente.", Color.Green);
        }

        private void btnVerificarCumplimiento_Click(object sender, EventArgs e)
        {
            string resultado = "";

            foreach (var depto in departamentos)
            {
                if (!depto.EstaEnCumplimiento())
                {
                    resultado += $"ALERTA: Departamento '{depto.Nombre}' sin personal por {depto.DiasSinPersonal()} días.\n";
                }
            }

            if (string.IsNullOrEmpty(resultado))
            {
                MostrarMensaje("Todos los departamentos están en regla.", Color.Green);
            }
            else
            {
                MostrarMensaje(resultado, Color.Orange);
                MessageBox.Show(resultado, "Alertas de Cumplimiento", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void MostrarMensaje(string mensaje, Color color)
        {
            lblMensajes.Text = mensaje;
            lblMensajes.ForeColor = color;
        }

        // MÉTODO CORREGIDO: Los campos SIEMPRE están habilitados para escribir
        private void HabilitarModoEdicion(bool edicion)
        {
            // LOS CAMPOS NUNCA SE DESHABILITAN - siempre se puede escribir
            if (edicion)
            {
                // MODO EDICIÓN
                btnAgregarEmpleado.Text = "Guardar Cambios";
                btnAgregarEmpleado.BackColor = Color.LightGreen;
                btnCancelarEdicion.Visible = true;
            }
            else
            {
                // MODO NORMAL (AGREGAR)
                btnAgregarEmpleado.Text = "Agregar Empleado";
                btnAgregarEmpleado.BackColor = SystemColors.Control;
                btnCancelarEdicion.Visible = false;
                LimpiarCampos();
            }

            modoEdicion = edicion;
        }

        private void LimpiarCampos()
        {
            txtNombreCompleto.Clear();
            txtPuesto.Clear();
            txtTelefono.Clear();
            if (cbDepartamentos.Items.Count > 0)
                cbDepartamentos.SelectedIndex = 0;
            empleadoSeleccionado = null;
            lbEmpleados.SelectedIndex = -1;
        }

        private void lbEmpleados_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbEmpleados.SelectedItem != null)
            {
                // Obtener el empleado seleccionado
                string empleadoInfo = lbEmpleados.SelectedItem.ToString();

                // Buscar el empleado en la lista
                empleadoSeleccionado = empleados.FirstOrDefault(emp =>
                    $"{emp.NombreCompleto} - {emp.Puesto} - {emp.Departamento.Nombre}" == empleadoInfo);

                if (empleadoSeleccionado != null)
                {
                    // Cargar datos en los campos
                    txtNombreCompleto.Text = empleadoSeleccionado.NombreCompleto;
                    txtPuesto.Text = empleadoSeleccionado.Puesto;
                    txtTelefono.Text = empleadoSeleccionado.Telefono;

                    // Seleccionar el departamento correcto
                    foreach (Departamento depto in cbDepartamentos.Items)
                    {
                        if (depto.Nombre == empleadoSeleccionado.Departamento.Nombre)
                        {
                            cbDepartamentos.SelectedItem = depto;
                            break;
                        }
                    }

                    // Cambiar a modo EDICIÓN
                    HabilitarModoEdicion(true);
                }
            }
        }

        private void btnCancelarEdicion_Click(object sender, EventArgs e)
        {
            // Volver al modo normal (AGREGAR)
            HabilitarModoEdicion(false);
        }

    

        private void btnEliminarEmpleado_Click(object sender, EventArgs e)
        {
            if (lbEmpleados.SelectedItem == null)
            {
                MostrarMensaje("Por favor, seleccione un empleado para eliminar.", Color.Red);
                return;
            }

            string empleadoInfo = lbEmpleados.SelectedItem.ToString();
            Empleado empleadoAEliminar = empleados.FirstOrDefault(emp =>
                $"{emp.NombreCompleto} - {emp.Puesto} - {emp.Departamento.Nombre}" == empleadoInfo);

            if (empleadoAEliminar != null)
            {
                var resultado = MessageBox.Show(
                    $"¿Está seguro de que desea eliminar al empleado '{empleadoAEliminar.NombreCompleto}'?",
                    "Confirmar Eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    // Remover de la lista de empleados
                    empleados.Remove(empleadoAEliminar);

                    // Remover del departamento
                    empleadoAEliminar.Departamento.Empleados.Remove(empleadoAEliminar);

                    // Actualizar listas
                    ActualizarListaEmpleados();
                    ActualizarListaDepartamentos();

                    // Volver al modo normal si estaba en edición
                    if (modoEdicion)
                        HabilitarModoEdicion(false);

                    MostrarMensaje($"Empleado '{empleadoAEliminar.NombreCompleto}' eliminado correctamente.", Color.Green);
                }
            }
        }

        private void btnEditarEmpleado_Click(object sender, EventArgs e)
        {
            // Método auxiliar para forzar edición si es necesario
            if (lbEmpleados.SelectedItem != null && !modoEdicion)
            {
                lbEmpleados_SelectedIndexChanged(sender, e);
            }
            else if (modoEdicion)
            {
                MessageBox.Show("Ya está en modo edición. Termine la edición actual primero.",
                              "Información",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Seleccione un empleado de la lista para editar.",
                              "Selección Requerida",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information);
            }
        }
    }
}