namespace WinFormsApp1
{
    partial class FrmProveedores
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtEmpresa = new TextBox();
            txtTelefono = new TextBox();
            txtCorreo = new TextBox();
            txtDireccion = new TextBox();
            btnGuardar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            dgvProveedores = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvProveedores).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 9F);
            label1.Location = new Point(115, 83);
            label1.Name = "label1";
            label1.Size = new Size(75, 18);
            label1.TabIndex = 0;
            label1.Text = "Empresa";
            label1.Click += this.label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Stencil", 9F);
            label2.Location = new Point(272, 83);
            label2.Name = "label2";
            label2.Size = new Size(87, 18);
            label2.TabIndex = 1;
            label2.Text = "Direccion";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Stencil", 9F);
            label3.Location = new Point(435, 83);
            label3.Name = "label3";
            label3.Size = new Size(81, 18);
            label3.TabIndex = 2;
            label3.Text = "TELEFONO";
            label3.Click += this.label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Stencil", 9F);
            label4.Location = new Point(614, 85);
            label4.Name = "label4";
            label4.Size = new Size(66, 18);
            label4.TabIndex = 3;
            label4.Text = "CORREO";
            label4.Click += this.label4_Click;
            // 
            // txtEmpresa
            // 
            txtEmpresa.Font = new Font("Stencil", 9F);
            txtEmpresa.Location = new Point(99, 106);
            txtEmpresa.Name = "txtEmpresa";
            txtEmpresa.Size = new Size(125, 25);
            txtEmpresa.TabIndex = 4;
            txtEmpresa.TextChanged += this.txtEmpresa_TextChanged;
            // 
            // txtTelefono
            // 
            txtTelefono.Font = new Font("Stencil", 9F);
            txtTelefono.Location = new Point(419, 106);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(125, 25);
            txtTelefono.TabIndex = 5;
            txtTelefono.TextChanged += this.txtTelefono_TextChanged;
            // 
            // txtCorreo
            // 
            txtCorreo.Font = new Font("Stencil", 9F);
            txtCorreo.Location = new Point(583, 106);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(125, 25);
            txtCorreo.TabIndex = 6;
            txtCorreo.TextChanged += this.txtCorreo_TextChanged;
            // 
            // txtDireccion
            // 
            txtDireccion.Font = new Font("Stencil", 9F);
            txtDireccion.Location = new Point(255, 106);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(125, 25);
            txtDireccion.TabIndex = 7;
            txtDireccion.TextChanged += this.txtDireccion_TextChanged;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.White;
            btnGuardar.Font = new Font("Stencil", 9F);
            btnGuardar.Location = new Point(115, 183);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 38);
            btnGuardar.TabIndex = 8;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.White;
            btnEditar.Font = new Font("Stencil", 9F);
            btnEditar.Location = new Point(272, 183);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(94, 38);
            btnEditar.TabIndex = 9;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.White;
            btnEliminar.Font = new Font("Stencil", 9F);
            btnEliminar.Location = new Point(602, 183);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 38);
            btnEliminar.TabIndex = 10;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.White;
            btnLimpiar.Font = new Font("Stencil", 9F);
            btnLimpiar.Location = new Point(435, 183);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 38);
            btnLimpiar.TabIndex = 11;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // dgvProveedores
            // 
            dgvProveedores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProveedores.Location = new Point(12, 239);
            dgvProveedores.Name = "dgvProveedores";
            dgvProveedores.RowHeadersWidth = 51;
            dgvProveedores.Size = new Size(776, 188);
            dgvProveedores.TabIndex = 12;
            dgvProveedores.CellContentClick += dgvProveedores_CellContentClick;
            // 
            // FrmProveedores
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvProveedores);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnGuardar);
            Controls.Add(txtDireccion);
            Controls.Add(txtCorreo);
            Controls.Add(txtTelefono);
            Controls.Add(txtEmpresa);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmProveedores";
            Text = "FrmProveedores";
            Load += FrmProveedores_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProveedores).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtEmpresa;
        private TextBox txtTelefono;
        private TextBox txtCorreo;
        private TextBox txtDireccion;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private DataGridView dgvProveedores;
    }
}