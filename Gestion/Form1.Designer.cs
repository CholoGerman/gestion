namespace GestionEmpresarial.WindowsForms
{
    partial class Form1
    {
       
        private System.ComponentModel.IContainer components = null;

       
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms


        private void InitializeComponent()
        {
            txtNombreCompleto = new TextBox();
            txtPuesto = new TextBox();
            txtTelefono = new TextBox();
            btnAgregarEmpleado = new Button();
            lblNombreCompleto = new Label();
            lblPuesto = new Label();
            lblTelefono = new Label();
            lbEmpleados = new ListBox();
            lblDepartamento = new Label();
            txtDepartamento = new TextBox();
            lblDepartamentos = new Label();
            btnAgregarDepartamento = new Button();
            lbSeleccionDepartamento = new ListBox();
            cbDepartamentos = new ComboBox();
            lblListado = new Label();
            btnVerificarCumplimiento = new Button();
            lblMensajes = new Label();
            lblTituloEmpleados = new Label();
            lblTituloDepartamentos = new Label();
            btnEditarEmpleado = new Button();
            btnCancelarEdicion = new Button();
            btnEliminarEmpleado = new Button();
            SuspendLayout();
            // 
            // txtNombreCompleto
            // 
            txtNombreCompleto.Location = new Point(18, 40);
            txtNombreCompleto.Margin = new Padding(4, 3, 4, 3);
            txtNombreCompleto.Name = "txtNombreCompleto";
            txtNombreCompleto.Size = new Size(233, 23);
            txtNombreCompleto.TabIndex = 0;
            // 
            // txtPuesto
            // 
            txtPuesto.Location = new Point(18, 98);
            txtPuesto.Margin = new Padding(4, 3, 4, 3);
            txtPuesto.Name = "txtPuesto";
            txtPuesto.Size = new Size(233, 23);
            txtPuesto.TabIndex = 1;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(18, 156);
            txtTelefono.Margin = new Padding(4, 3, 4, 3);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(233, 23);
            txtTelefono.TabIndex = 2;
            // 
            // btnAgregarEmpleado
            // 
            btnAgregarEmpleado.BackColor = Color.LimeGreen;
            btnAgregarEmpleado.Cursor = Cursors.Hand;
            btnAgregarEmpleado.FlatStyle = FlatStyle.Popup;
            btnAgregarEmpleado.Location = new Point(18, 189);
            btnAgregarEmpleado.Margin = new Padding(4, 3, 4, 3);
            btnAgregarEmpleado.Name = "btnAgregarEmpleado";
            btnAgregarEmpleado.Size = new Size(103, 35);
            btnAgregarEmpleado.TabIndex = 3;
            btnAgregarEmpleado.Text = "Agregar";
            btnAgregarEmpleado.UseVisualStyleBackColor = false;
            btnAgregarEmpleado.Click += btnAgregarEmpleado_Click;
            // 
            // lblNombreCompleto
            // 
            lblNombreCompleto.AutoSize = true;
            lblNombreCompleto.Location = new Point(14, 22);
            lblNombreCompleto.Margin = new Padding(4, 0, 4, 0);
            lblNombreCompleto.Name = "lblNombreCompleto";
            lblNombreCompleto.Size = new Size(107, 15);
            lblNombreCompleto.TabIndex = 4;
            lblNombreCompleto.Text = "Nombre Completo";
            // 
            // lblPuesto
            // 
            lblPuesto.AutoSize = true;
            lblPuesto.Location = new Point(14, 80);
            lblPuesto.Margin = new Padding(4, 0, 4, 0);
            lblPuesto.Name = "lblPuesto";
            lblPuesto.Size = new Size(43, 15);
            lblPuesto.TabIndex = 5;
            lblPuesto.Text = "Puesto";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(14, 137);
            lblTelefono.Margin = new Padding(4, 0, 4, 0);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(52, 15);
            lblTelefono.TabIndex = 6;
            lblTelefono.Text = "Teléfono";
            // 
            // lbEmpleados
            // 
            lbEmpleados.FormattingEnabled = true;
            lbEmpleados.ItemHeight = 15;
            lbEmpleados.Location = new Point(534, 40);
            lbEmpleados.Margin = new Padding(4, 3, 4, 3);
            lbEmpleados.Name = "lbEmpleados";
            lbEmpleados.Size = new Size(349, 184);
            lbEmpleados.TabIndex = 7;
            lbEmpleados.SelectedIndexChanged += lbEmpleados_SelectedIndexChanged;
            // 
            // lblDepartamento
            // 
            lblDepartamento.AutoSize = true;
            lblDepartamento.Location = new Point(14, 254);
            lblDepartamento.Margin = new Padding(4, 0, 4, 0);
            lblDepartamento.Name = "lblDepartamento";
            lblDepartamento.Size = new Size(149, 15);
            lblDepartamento.TabIndex = 8;
            lblDepartamento.Text = "Nombre del Departamento";
            // 
            // txtDepartamento
            // 
            txtDepartamento.Location = new Point(18, 272);
            txtDepartamento.Margin = new Padding(4, 3, 4, 3);
            txtDepartamento.Name = "txtDepartamento";
            txtDepartamento.Size = new Size(233, 23);
            txtDepartamento.TabIndex = 9;
            // 
            // lblDepartamentos
            // 
            lblDepartamentos.AutoSize = true;
            lblDepartamentos.Location = new Point(14, 312);
            lblDepartamentos.Margin = new Padding(4, 0, 4, 0);
            lblDepartamentos.Name = "lblDepartamentos";
            lblDepartamentos.Size = new Size(147, 15);
            lblDepartamentos.TabIndex = 10;
            lblDepartamentos.Text = "Departamento (Empleado)";
            // 
            // btnAgregarDepartamento
            // 
            btnAgregarDepartamento.BackColor = Color.LimeGreen;
            btnAgregarDepartamento.Location = new Point(18, 369);
            btnAgregarDepartamento.Margin = new Padding(4, 3, 4, 3);
            btnAgregarDepartamento.Name = "btnAgregarDepartamento";
            btnAgregarDepartamento.Size = new Size(233, 35);
            btnAgregarDepartamento.TabIndex = 11;
            btnAgregarDepartamento.Text = "Agregar Departamento";
            btnAgregarDepartamento.UseVisualStyleBackColor = false;
            btnAgregarDepartamento.Click += btnAgregarDepartamento_Click;
            // 
            // lbSeleccionDepartamento
            // 
            lbSeleccionDepartamento.FormattingEnabled = true;
            lbSeleccionDepartamento.ItemHeight = 15;
            lbSeleccionDepartamento.Location = new Point(534, 272);
            lbSeleccionDepartamento.Margin = new Padding(4, 3, 4, 3);
            lbSeleccionDepartamento.Name = "lbSeleccionDepartamento";
            lbSeleccionDepartamento.Size = new Size(349, 184);
            lbSeleccionDepartamento.TabIndex = 12;
            // 
            // cbDepartamentos
            // 
            cbDepartamentos.Cursor = Cursors.Hand;
            cbDepartamentos.DropDownStyle = ComboBoxStyle.DropDownList;
            cbDepartamentos.FormattingEnabled = true;
            cbDepartamentos.Location = new Point(18, 330);
            cbDepartamentos.Margin = new Padding(4, 3, 4, 3);
            cbDepartamentos.Name = "cbDepartamentos";
            cbDepartamentos.Size = new Size(233, 23);
            cbDepartamentos.TabIndex = 13;
            // 
            // lblListado
            // 
            lblListado.AutoSize = true;
            lblListado.Location = new Point(530, 22);
            lblListado.Margin = new Padding(4, 0, 4, 0);
            lblListado.Name = "lblListado";
            lblListado.Size = new Size(122, 15);
            lblListado.TabIndex = 14;
            lblListado.Text = "Listado de Empleados";
            // 
            // btnVerificarCumplimiento
            // 
            btnVerificarCumplimiento.BackColor = Color.LimeGreen;
            btnVerificarCumplimiento.Location = new Point(18, 415);
            btnVerificarCumplimiento.Margin = new Padding(4, 3, 4, 3);
            btnVerificarCumplimiento.Name = "btnVerificarCumplimiento";
            btnVerificarCumplimiento.Size = new Size(233, 35);
            btnVerificarCumplimiento.TabIndex = 15;
            btnVerificarCumplimiento.Text = "Verificar Cumplimiento";
            btnVerificarCumplimiento.UseVisualStyleBackColor = false;
            btnVerificarCumplimiento.Click += btnVerificarCumplimiento_Click;
            // 
            // lblMensajes
            // 
            lblMensajes.AutoSize = true;
            lblMensajes.ForeColor = Color.Blue;
            lblMensajes.Location = new Point(14, 462);
            lblMensajes.Margin = new Padding(4, 0, 4, 0);
            lblMensajes.Name = "lblMensajes";
            lblMensajes.Size = new Size(0, 15);
            lblMensajes.TabIndex = 16;
            // 
            // lblTituloEmpleados
            // 
            lblTituloEmpleados.AutoSize = true;
            lblTituloEmpleados.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloEmpleados.Location = new Point(14, 6);
            lblTituloEmpleados.Margin = new Padding(4, 0, 4, 0);
            lblTituloEmpleados.Name = "lblTituloEmpleados";
            lblTituloEmpleados.Size = new Size(141, 13);
            lblTituloEmpleados.TabIndex = 17;
            lblTituloEmpleados.Text = "GESTIÓN EMPLEADOS";
            // 
            // lblTituloDepartamentos
            // 
            lblTituloDepartamentos.AutoSize = true;
            lblTituloDepartamentos.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloDepartamentos.Location = new Point(14, 237);
            lblTituloDepartamentos.Margin = new Padding(4, 0, 4, 0);
            lblTituloDepartamentos.Name = "lblTituloDepartamentos";
            lblTituloDepartamentos.Size = new Size(176, 13);
            lblTituloDepartamentos.TabIndex = 18;
            lblTituloDepartamentos.Text = "GESTIÓN DEPARTAMENTOS";
            // 
            // btnEditarEmpleado
            // 
            btnEditarEmpleado.BackColor = Color.Yellow;
            btnEditarEmpleado.Cursor = Cursors.Hand;
            btnEditarEmpleado.FlatStyle = FlatStyle.Popup;
            btnEditarEmpleado.Location = new Point(150, 189);
            btnEditarEmpleado.Name = "btnEditarEmpleado";
            btnEditarEmpleado.Size = new Size(101, 35);
            btnEditarEmpleado.TabIndex = 19;
            btnEditarEmpleado.Text = "Editar";
            btnEditarEmpleado.UseVisualStyleBackColor = false;
            btnEditarEmpleado.Click += btnEditarEmpleado_Click;
            // 
            // btnCancelarEdicion
            // 
            btnCancelarEdicion.BackColor = Color.LightSkyBlue;
            btnCancelarEdicion.Cursor = Cursors.Hand;
            btnCancelarEdicion.FlatStyle = FlatStyle.Popup;
            btnCancelarEdicion.Location = new Point(405, 191);
            btnCancelarEdicion.Name = "btnCancelarEdicion";
            btnCancelarEdicion.Size = new Size(107, 33);
            btnCancelarEdicion.TabIndex = 19;
            btnCancelarEdicion.Text = "Cancelar Edición";
            btnCancelarEdicion.UseVisualStyleBackColor = false;
            btnCancelarEdicion.Visible = false;
            btnCancelarEdicion.Click += btnCancelarEdicion_Click;
            // 
            // btnEliminarEmpleado
            // 
            btnEliminarEmpleado.BackColor = Color.Firebrick;
            btnEliminarEmpleado.BackgroundImageLayout = ImageLayout.Center;
            btnEliminarEmpleado.Cursor = Cursors.Hand;
            btnEliminarEmpleado.FlatStyle = FlatStyle.Popup;
            btnEliminarEmpleado.Location = new Point(274, 191);
            btnEliminarEmpleado.Name = "btnEliminarEmpleado";
            btnEliminarEmpleado.Size = new Size(101, 33);
            btnEliminarEmpleado.TabIndex = 21;
            btnEliminarEmpleado.Text = "Eliminar";
            btnEliminarEmpleado.UseCompatibleTextRendering = true;
            btnEliminarEmpleado.UseVisualStyleBackColor = false;
            btnEliminarEmpleado.Click += btnEliminarEmpleado_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuHighlight;
            ClientSize = new Size(896, 485);
            Controls.Add(btnEliminarEmpleado);
            Controls.Add(btnCancelarEdicion);
            Controls.Add(btnEditarEmpleado);
            Controls.Add(lblTituloDepartamentos);
            Controls.Add(lblTituloEmpleados);
            Controls.Add(lblMensajes);
            Controls.Add(btnVerificarCumplimiento);
            Controls.Add(lblListado);
            Controls.Add(cbDepartamentos);
            Controls.Add(lbSeleccionDepartamento);
            Controls.Add(btnAgregarDepartamento);
            Controls.Add(lblDepartamentos);
            Controls.Add(txtDepartamento);
            Controls.Add(lblDepartamento);
            Controls.Add(lbEmpleados);
            Controls.Add(lblTelefono);
            Controls.Add(lblPuesto);
            Controls.Add(lblNombreCompleto);
            Controls.Add(btnAgregarEmpleado);
            Controls.Add(txtTelefono);
            Controls.Add(txtPuesto);
            Controls.Add(txtNombreCompleto);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form1";
            Text = "Sistema de Gestión Empresarial";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtNombreCompleto;
        private System.Windows.Forms.TextBox txtPuesto;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Button btnAgregarEmpleado;
        private System.Windows.Forms.Label lblNombreCompleto;
        private System.Windows.Forms.Label lblPuesto;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.ListBox lbEmpleados;
        private System.Windows.Forms.Label lblDepartamento;
        private System.Windows.Forms.TextBox txtDepartamento;
        private System.Windows.Forms.Label lblDepartamentos;
        private System.Windows.Forms.Button btnAgregarDepartamento;
        private System.Windows.Forms.ListBox lbSeleccionDepartamento;
        private System.Windows.Forms.ComboBox cbDepartamentos;
        private System.Windows.Forms.Label lblListado;
        private System.Windows.Forms.Button btnVerificarCumplimiento;
        private System.Windows.Forms.Label lblMensajes;
        private System.Windows.Forms.Label lblTituloEmpleados;
        private System.Windows.Forms.Label lblTituloDepartamentos;
        private Button btnEditarEmpleado;
        private Button btnCancelarEdicion;
        private Button btnEliminarEmpleado;
    }
}