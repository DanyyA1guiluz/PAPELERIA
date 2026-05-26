namespace WinFormsApp1
{
    partial class FrmUsuarios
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
            txtNombre = new TextBox();
            txtUsuario = new TextBox();
            txtPassword = new TextBox();
            cbRol = new ComboBox();
            btnGuardar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            dgvUsuarios = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 9F);
            label1.Location = new Point(154, 60);
            label1.Name = "label1";
            label1.Size = new Size(69, 18);
            label1.TabIndex = 0;
            label1.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Stencil", 9F);
            label2.Location = new Point(286, 60);
            label2.Name = "label2";
            label2.Size = new Size(71, 18);
            label2.TabIndex = 1;
            label2.Text = "Usuario";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Stencil", 9F);
            label3.Location = new Point(483, 60);
            label3.Name = "label3";
            label3.Size = new Size(85, 18);
            label3.TabIndex = 2;
            label3.Text = "Password";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Stencil", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(671, 60);
            label4.Name = "label4";
            label4.Size = new Size(36, 18);
            label4.TabIndex = 3;
            label4.Text = "ROL";
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Stencil", 9F);
            txtNombre.Location = new Point(128, 83);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 25);
            txtNombre.TabIndex = 4;
            // 
            // txtUsuario
            // 
            txtUsuario.Font = new Font("Stencil", 9F);
            txtUsuario.Location = new Point(268, 84);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(125, 25);
            txtUsuario.TabIndex = 5;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Stencil", 9F);
            txtPassword.Location = new Point(450, 83);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(125, 25);
            txtPassword.TabIndex = 6;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // cbRol
            // 
            cbRol.Font = new Font("Stencil", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbRol.FormattingEnabled = true;
            cbRol.Location = new Point(612, 83);
            cbRol.Name = "cbRol";
            cbRol.Size = new Size(151, 26);
            cbRol.TabIndex = 7;
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Stencil", 9F);
            btnGuardar.Location = new Point(117, 168);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 45);
            btnGuardar.TabIndex = 8;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Font = new Font("Stencil", 9F);
            btnEditar.Location = new Point(286, 168);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(94, 45);
            btnEditar.TabIndex = 9;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Font = new Font("Stencil", 9F);
            btnEliminar.Location = new Point(469, 168);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 45);
            btnEliminar.TabIndex = 10;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Stencil", 9F);
            btnLimpiar.Location = new Point(625, 168);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 45);
            btnLimpiar.TabIndex = 11;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuarios.Location = new Point(73, 250);
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.RowHeadersWidth = 51;
            dgvUsuarios.Size = new Size(716, 188);
            dgvUsuarios.TabIndex = 12;
            dgvUsuarios.CellContentClick += dataGridView1_CellContentClick;
            // 
            // FrmUsuarios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(814, 450);
            Controls.Add(dgvUsuarios);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnGuardar);
            Controls.Add(cbRol);
            Controls.Add(txtPassword);
            Controls.Add(txtUsuario);
            Controls.Add(txtNombre);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmUsuarios";
            Text = "FrmUsuarios";
            Load += FrmUsuarios_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtNombre;
        private TextBox txtUsuario;
        private TextBox txtPassword;
        private ComboBox cbRol;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private DataGridView dgvUsuarios;
    }
}