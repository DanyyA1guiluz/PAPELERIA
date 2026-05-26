using SistemaPapeleria;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class FrmClientes : Form
    {
        Conexion cn = new Conexion();
        int idCliente = 0;
        public FrmClientes()
        {
            InitializeComponent();
        }
        private void MostrarClientes()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Clientes",
                cn.AbrirConexion());

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvClientes.DataSource = dt;

            cn.CerrarConexion();
        }
        private void FrmClientes_Load(object sender, EventArgs e)
        {
            MostrarClientes();
        }
        private void Limpiar()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtDireccion.Clear();

            idCliente = 0;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "")
            {
                MessageBox.Show("Ingrese el nombre");
                return;
            }

            if (txtTelefono.Text == "")
            {
                MessageBox.Show("Ingrese el teléfono");
                return;
            }

            if (txtCorreo.Text == "")
            {
                MessageBox.Show("Ingrese el correo");
                return;
            }
            SqlCommand cmd = new SqlCommand(
   @"INSERT INTO Clientes
    (NombreCompleto, Telefono, Correo, Direccion)

    VALUES
    (@nombre,@telefono,@correo,@direccion)",
   cn.AbrirConexion());

            cmd.Parameters.AddWithValue("@nombre", txtNombre.Text);
            cmd.Parameters.AddWithValue("@telefono", txtTelefono.Text);
            cmd.Parameters.AddWithValue("@correo", txtCorreo.Text);
            cmd.Parameters.AddWithValue("@direccion", txtDireccion.Text);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Cliente guardado");

            cn.CerrarConexion();

            MostrarClientes();

            Limpiar();
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                idCliente = Convert.ToInt32(
                    dgvClientes.Rows[e.RowIndex].Cells[0].Value);

                txtNombre.Text =
                    dgvClientes.Rows[e.RowIndex].Cells[1].Value.ToString();

                txtTelefono.Text =
                    dgvClientes.Rows[e.RowIndex].Cells[2].Value.ToString();

                txtCorreo.Text =
                    dgvClientes.Rows[e.RowIndex].Cells[3].Value.ToString();

                txtDireccion.Text =
                    dgvClientes.Rows[e.RowIndex].Cells[4].Value.ToString();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand(
    @"UPDATE Clientes SET
    NombreCompleto=@nombre,
    Telefono=@telefono,
    Correo=@correo,
    Direccion=@direccion
    WHERE IdCliente=@id",
    cn.AbrirConexion());

            cmd.Parameters.AddWithValue("@nombre", txtNombre.Text);
            cmd.Parameters.AddWithValue("@telefono", txtTelefono.Text);
            cmd.Parameters.AddWithValue("@correo", txtCorreo.Text);
            cmd.Parameters.AddWithValue("@direccion", txtDireccion.Text);
            cmd.Parameters.AddWithValue("@id", idCliente);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Cliente actualizado");

            cn.CerrarConexion();

            MostrarClientes();

            Limpiar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand(
       "DELETE FROM Clientes WHERE IdCliente=@id",
       cn.AbrirConexion());

            cmd.Parameters.AddWithValue("@id", idCliente);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Cliente eliminado");

            cn.CerrarConexion();

            MostrarClientes();

            Limpiar();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }
    }
}
