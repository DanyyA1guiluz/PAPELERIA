namespace WinFormsApp1
{
    partial class FrmProductos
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
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtCodigo = new TextBox();
            txtNombre = new TextBox();
            txtDescripcion = new TextBox();
            txtPrecioCompra = new TextBox();
            txtPrecioVenta = new TextBox();
            txtBuscar = new TextBox();
            cbCategoria = new ComboBox();
            cbProveedor = new ComboBox();
            nudStock = new NumericUpDown();
            btnGuardar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            btnBuscar = new Button();
            dgvProductos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 9F);
            label1.Location = new Point(38, 57);
            label1.Name = "label1";
            label1.Size = new Size(114, 18);
            label1.TabIndex = 0;
            label1.Text = "Código Barra";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Stencil", 9F);
            label2.Location = new Point(168, 57);
            label2.Name = "label2";
            label2.Size = new Size(151, 18);
            label2.TabIndex = 1;
            label2.Text = "Nombre Producto";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Stencil", 9F);
            label3.Location = new Point(469, 57);
            label3.Name = "label3";
            label3.Size = new Size(105, 18);
            label3.TabIndex = 2;
            label3.Text = "Descripción";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Stencil", 9F);
            label4.Location = new Point(337, 57);
            label4.Name = "label4";
            label4.Size = new Size(126, 18);
            label4.TabIndex = 3;
            label4.Text = "Precio Compra";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Stencil", 9F);
            label5.Location = new Point(599, 57);
            label5.Name = "label5";
            label5.Size = new Size(112, 18);
            label5.TabIndex = 4;
            label5.Text = "Precio Venta";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Stencil", 9F);
            label6.Location = new Point(348, 140);
            label6.Name = "label6";
            label6.Size = new Size(55, 18);
            label6.TabIndex = 5;
            label6.Text = "Stock";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Stencil", 9F);
            label7.Location = new Point(49, 140);
            label7.Name = "label7";
            label7.Size = new Size(88, 18);
            label7.TabIndex = 6;
            label7.Text = "Categoría";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Stencil", 9F);
            label8.Location = new Point(613, 140);
            label8.Name = "label8";
            label8.Size = new Size(95, 18);
            label8.TabIndex = 7;
            label8.Text = "Proveedor";
            // 
            // txtCodigo
            // 
            txtCodigo.Font = new Font("Stencil", 9F);
            txtCodigo.Location = new Point(25, 80);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(125, 25);
            txtCodigo.TabIndex = 8;
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Stencil", 9F);
            txtNombre.Location = new Point(184, 80);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 25);
            txtNombre.TabIndex = 9;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Font = new Font("Stencil", 9F);
            txtDescripcion.Location = new Point(468, 80);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(125, 25);
            txtDescripcion.TabIndex = 10;
            // 
            // txtPrecioCompra
            // 
            txtPrecioCompra.Font = new Font("Stencil", 9F);
            txtPrecioCompra.Location = new Point(337, 80);
            txtPrecioCompra.Name = "txtPrecioCompra";
            txtPrecioCompra.Size = new Size(125, 25);
            txtPrecioCompra.TabIndex = 11;
            // 
            // txtPrecioVenta
            // 
            txtPrecioVenta.Font = new Font("Stencil", 9F);
            txtPrecioVenta.Location = new Point(599, 80);
            txtPrecioVenta.Name = "txtPrecioVenta";
            txtPrecioVenta.Size = new Size(125, 25);
            txtPrecioVenta.TabIndex = 12;
            // 
            // txtBuscar
            // 
            txtBuscar.Font = new Font("Stencil", 9F);
            txtBuscar.Location = new Point(549, 278);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(125, 25);
            txtBuscar.TabIndex = 13;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // cbCategoria
            // 
            cbCategoria.Font = new Font("Stencil", 9F);
            cbCategoria.FormattingEnabled = true;
            cbCategoria.Location = new Point(25, 163);
            cbCategoria.Name = "cbCategoria";
            cbCategoria.Size = new Size(151, 26);
            cbCategoria.TabIndex = 14;
            // 
            // cbProveedor
            // 
            cbProveedor.Font = new Font("Stencil", 9F);
            cbProveedor.FormattingEnabled = true;
            cbProveedor.Location = new Point(564, 163);
            cbProveedor.Name = "cbProveedor";
            cbProveedor.Size = new Size(151, 26);
            cbProveedor.TabIndex = 15;
            // 
            // nudStock
            // 
            nudStock.Font = new Font("Stencil", 9F);
            nudStock.Location = new Point(291, 163);
            nudStock.Name = "nudStock";
            nudStock.Size = new Size(150, 25);
            nudStock.TabIndex = 16;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.White;
            btnGuardar.Font = new Font("Stencil", 9F);
            btnGuardar.Location = new Point(38, 208);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 52);
            btnGuardar.TabIndex = 17;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += button1_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.White;
            btnEditar.Font = new Font("Stencil", 9F);
            btnEditar.Location = new Point(148, 208);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(94, 52);
            btnEditar.TabIndex = 18;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.White;
            btnEliminar.Font = new Font("Stencil", 9F);
            btnEliminar.Location = new Point(281, 208);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 52);
            btnEliminar.TabIndex = 19;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.White;
            btnLimpiar.Font = new Font("Stencil", 9F);
            btnLimpiar.Location = new Point(412, 208);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 52);
            btnLimpiar.TabIndex = 20;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.White;
            btnBuscar.Font = new Font("Stencil", 9F);
            btnBuscar.Location = new Point(564, 208);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(94, 52);
            btnBuscar.TabIndex = 21;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // dgvProductos
            // 
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Location = new Point(25, 338);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.RowHeadersWidth = 51;
            dgvProductos.Size = new Size(740, 251);
            dgvProductos.TabIndex = 22;
            dgvProductos.CellContentClick += dgvProductos_CellContentClick;
            // 
            // FrmProductos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gray;
            ClientSize = new Size(777, 623);
            Controls.Add(dgvProductos);
            Controls.Add(btnBuscar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnGuardar);
            Controls.Add(nudStock);
            Controls.Add(cbProveedor);
            Controls.Add(cbCategoria);
            Controls.Add(txtBuscar);
            Controls.Add(txtPrecioVenta);
            Controls.Add(txtPrecioCompra);
            Controls.Add(txtDescripcion);
            Controls.Add(txtNombre);
            Controls.Add(txtCodigo);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmProductos";
            Text = "FrmProductos";
            Load += FrmProductos_Load;
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox txtCodigo;
        private TextBox txtNombre;
        private TextBox txtDescripcion;
        private TextBox txtPrecioCompra;
        private TextBox txtPrecioVenta;
        private TextBox txtBuscar;
        private ComboBox cbCategoria;
        private ComboBox cbProveedor;
        private NumericUpDown nudStock;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private Button btnBuscar;
        private DataGridView dgvProductos;
    }
}