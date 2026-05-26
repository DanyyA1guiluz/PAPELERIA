using SistemaPapeleria;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace WinFormsApp1
{
    public partial class FrmProductos : Form
    {
        Conexion cn = new Conexion();
        int idProducto = 0;
        public FrmProductos()
        {
            InitializeComponent();
        }
        private void CargarCategorias()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Categorias",
                cn.AbrirConexion());

            DataTable dt = new DataTable();

            da.Fill(dt);

            cbCategoria.DataSource = dt;
            cbCategoria.DisplayMember = "NombreCategoria";
            cbCategoria.ValueMember = "IdCategoria";

            cn.CerrarConexion();
        }
        private void CargarProveedores()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Proveedores",
                cn.AbrirConexion());

            DataTable dt = new DataTable();

            da.Fill(dt);

            cbProveedor.DataSource = dt;
            cbProveedor.DisplayMember = "NombreEmpresa";
            cbProveedor.ValueMember = "IdProveedor";

            cn.CerrarConexion();
        }
        private void MostrarProductos()
        {
            SqlDataAdapter da = new SqlDataAdapter(
            @"SELECT
        P.IdProducto,
        P.CodigoBarra,
        P.NombreProducto,
        P.Descripcion,
        P.PrecioCompra,
          P.PrecioVenta,
        P.Stock,
        C.NombreCategoria,
         PR.NombreEmpresa
          FROM Productos P
    INNER JOIN Categorias C
        ON P.IdCategoria = C.IdCategoria
    INNER JOIN Proveedores PR
        ON P.IdProveedor = PR.IdProveedor",
                cn.AbrirConexion());

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvProductos.DataSource = dt;

            cn.CerrarConexion();
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void FrmProductos_Load(object sender, EventArgs e)
        {
            CargarCategorias();
            CargarProveedores();
            MostrarProductos();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtCodigo.Text == "")
            {
                MessageBox.Show("Ingrese el código");
                return;
            }

            if (txtNombre.Text == "")
            {
                MessageBox.Show("Ingrese el nombre del producto");
                return;
            }

            if (txtPrecioCompra.Text == "")
            {
                MessageBox.Show("Ingrese el precio de compra");
                return;
            }

            if (txtPrecioVenta.Text == "")
            {
                MessageBox.Show("Ingrese el precio de venta");
                return;
            }

            if (nudStock.Value <= 0)
            {
                MessageBox.Show("Ingrese el stock");
                return;
            }
            SqlCommand cmd = new SqlCommand(
    @"INSERT INTO Productos
    (CodigoBarra, NombreProducto, Descripcion,
    PrecioCompra, PrecioVenta, Stock,
    IdCategoria, IdProveedor)

    VALUES
    (@codigo,@nombre,@descripcion,
    @compra,@venta,@stock,
    @categoria,@proveedor)",
    cn.AbrirConexion());

            cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text);
            cmd.Parameters.AddWithValue("@nombre", txtNombre.Text);
            cmd.Parameters.AddWithValue("@descripcion", txtDescripcion.Text);

            cmd.Parameters.AddWithValue("@compra",
                Convert.ToDecimal(txtPrecioCompra.Text));

            cmd.Parameters.AddWithValue("@venta",
                Convert.ToDecimal(txtPrecioVenta.Text));

            cmd.Parameters.AddWithValue("@stock",
                Convert.ToInt32(nudStock.Value));

            cmd.Parameters.AddWithValue("@categoria",
                cbCategoria.SelectedValue);

            cmd.Parameters.AddWithValue("@proveedor",
                cbProveedor.SelectedValue);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Producto guardado");

            cn.CerrarConexion();

            MostrarProductos();

            Limpiar();
        }
        private void Limpiar()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtPrecioCompra.Clear();
            txtPrecioVenta.Clear();

            nudStock.Value = 0;

            idProducto = 0;
        }

        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                idProducto = Convert.ToInt32(
                    dgvProductos.Rows[e.RowIndex].Cells[0].Value);

                txtCodigo.Text =
                    dgvProductos.Rows[e.RowIndex].Cells[1].Value.ToString();

                txtNombre.Text =
                    dgvProductos.Rows[e.RowIndex].Cells[2].Value.ToString();

                txtDescripcion.Text =
                    dgvProductos.Rows[e.RowIndex].Cells[3].Value.ToString();

                txtPrecioCompra.Text =
                    dgvProductos.Rows[e.RowIndex].Cells[4].Value.ToString();

                txtPrecioVenta.Text =
                    dgvProductos.Rows[e.RowIndex].Cells[5].Value.ToString();

                nudStock.Value = Convert.ToDecimal(
                    dgvProductos.Rows[e.RowIndex].Cells[6].Value);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand(
  @"UPDATE Productos SET
    CodigoBarra=@codigo,
    NombreProducto=@nombre,
    Descripcion=@descripcion,
    PrecioCompra=@compra,
    PrecioVenta=@venta,
    Stock=@stock,
    IdCategoria=@categoria,
    IdProveedor=@proveedor
    WHERE IdProducto=@id",
  cn.AbrirConexion());

            cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text);
            cmd.Parameters.AddWithValue("@nombre", txtNombre.Text);
            cmd.Parameters.AddWithValue("@descripcion", txtDescripcion.Text);

            cmd.Parameters.AddWithValue("@compra",
                Convert.ToDecimal(txtPrecioCompra.Text));

            cmd.Parameters.AddWithValue("@venta",
                Convert.ToDecimal(txtPrecioVenta.Text));

            cmd.Parameters.AddWithValue("@stock",
                Convert.ToInt32(nudStock.Value));

            cmd.Parameters.AddWithValue("@categoria",
                cbCategoria.SelectedValue);

            cmd.Parameters.AddWithValue("@proveedor",
                cbProveedor.SelectedValue);

            cmd.Parameters.AddWithValue("@id", idProducto);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Producto actualizado");

            cn.CerrarConexion();

            MostrarProductos();

            Limpiar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand(
     "DELETE FROM Productos WHERE IdProducto=@id",
     cn.AbrirConexion());

            cmd.Parameters.AddWithValue("@id", idProducto);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Producto eliminado");

            cn.CerrarConexion();

            MostrarProductos();

            Limpiar();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter(
   @"SELECT
        P.IdProducto,
        P.CodigoBarra,
        P.NombreProducto,
        P.Descripcion,
        P.PrecioCompra,
        P.PrecioVenta,
        P.Stock,
        C.NombreCategoria,
        PR.NombreEmpresa
    FROM Productos P
    INNER JOIN Categorias C
        ON P.IdCategoria = C.IdCategoria
    INNER JOIN Proveedores PR
        ON P.IdProveedor = PR.IdProveedor
    WHERE P.NombreProducto LIKE @buscar",
       cn.AbrirConexion());

            da.SelectCommand.Parameters.AddWithValue(
                "@buscar",
                "%" + txtBuscar.Text + "%");

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvProductos.DataSource = dt;

            cn.CerrarConexion();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {

            if (txtBuscar.Text == "")
            {
                MostrarProductos();
            }
        }
    }
}
