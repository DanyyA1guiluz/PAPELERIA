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
    public partial class FrmProveedores : Form
    {
        Conexion cn = new Conexion();
        int idProveedor = 0;
        public FrmProveedores()
        {
            InitializeComponent();
        }
        private void MostrarProveedores()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Proveedores",
                cn.AbrirConexion());

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvProveedores.DataSource = dt;

            cn.CerrarConexion();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtEmpresa.Text == "")
            {
                MessageBox.Show("Ingrese la empresa");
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
    @"INSERT INTO Proveedores
    (NombreEmpresa, Telefono, Correo, Direccion)

    VALUES
    (@empresa,@telefono,@correo,@direccion)",
    cn.AbrirConexion());

            cmd.Parameters.AddWithValue("@empresa", txtEmpresa.Text);
            cmd.Parameters.AddWithValue("@telefono", txtTelefono.Text);
            cmd.Parameters.AddWithValue("@correo", txtCorreo.Text);
            cmd.Parameters.AddWithValue("@direccion", txtDireccion.Text);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Proveedor guardado");

            cn.CerrarConexion();

            MostrarProveedores();

            Limpiar();
        }
        private void Limpiar()
        {
            txtEmpresa.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtDireccion.Clear();

            idProveedor = 0;
        }

        private void FrmProveedores_Load(object sender, EventArgs e)
        {
            MostrarProveedores();
        }

        private void dgvProveedores_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 &&
      dgvProveedores.Rows[e.RowIndex].Cells[0].Value != DBNull.Value)
            {
                idProveedor = Convert.ToInt32(
                    dgvProveedores.Rows[e.RowIndex].Cells[0].Value);

                txtEmpresa.Text =
                    dgvProveedores.Rows[e.RowIndex].Cells[1].Value.ToString();

                txtTelefono.Text =
                    dgvProveedores.Rows[e.RowIndex].Cells[2].Value.ToString();

                txtCorreo.Text =
                    dgvProveedores.Rows[e.RowIndex].Cells[3].Value.ToString();

                txtDireccion.Text =
                    dgvProveedores.Rows[e.RowIndex].Cells[4].Value.ToString();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand(
    @"UPDATE Proveedores SET
    NombreEmpresa=@empresa,
    Telefono=@telefono,
    Correo=@correo,
    Direccion=@direccion
    WHERE IdProveedor=@id",
    cn.AbrirConexion());

            cmd.Parameters.AddWithValue("@empresa", txtEmpresa.Text);
            cmd.Parameters.AddWithValue("@telefono", txtTelefono.Text);
            cmd.Parameters.AddWithValue("@correo", txtCorreo.Text);
            cmd.Parameters.AddWithValue("@direccion", txtDireccion.Text);
            cmd.Parameters.AddWithValue("@id", idProveedor);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Proveedor actualizado");

            cn.CerrarConexion();

            MostrarProveedores();

            Limpiar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand(
       "DELETE FROM Proveedores WHERE IdProveedor=@id",
       cn.AbrirConexion());

            cmd.Parameters.AddWithValue("@id", idProveedor);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Proveedor eliminado");

            cn.CerrarConexion();

            MostrarProveedores();

            Limpiar();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void label4_Click(object sender, EventArgs e)
        {

        }
        private void txtEmpresa_TextChanged(object sender, EventArgs e)
        {

        }
        private void txtTelefono_TextChanged(object sender, EventArgs e)
        {

        }
        private void txtCorreo_TextChanged(object sender, EventArgs e)
        {

        }
        private void txtDireccion_TextChanged(object sender, EventArgs e)
        {

        }

      
    }
}
