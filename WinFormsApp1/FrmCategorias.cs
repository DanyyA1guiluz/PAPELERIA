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
    public partial class FrmCategorias : Form
    {
        Conexion cn = new Conexion();
        int idCategoria = 0;
        public FrmCategorias()
        {
            InitializeComponent();
        }
        private void MostrarCategorias()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Categorias",
                cn.AbrirConexion());

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvCategorias.DataSource = dt;

            cn.CerrarConexion();
        }
        private void FrmCategorias_Load(object sender, EventArgs e)
        {
            MostrarCategorias();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "")
            {
                MessageBox.Show("Complete el nombre");
                return;
            }
            if (txtNombre.Text == "")
            {
                MessageBox.Show("Ingrese el nombre de la categoría");
                return;
            }

            if (txtDescripcion.Text == "")
            {
                MessageBox.Show("Ingrese la descripción");
                return;
            }

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Categorias(NombreCategoria, Descripcion) VALUES(@nombre,@descripcion)",
                cn.AbrirConexion());

            cmd.Parameters.AddWithValue("@nombre", txtNombre.Text);
            cmd.Parameters.AddWithValue("@descripcion", txtDescripcion.Text);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Categoría guardada");

            cn.CerrarConexion();

            MostrarCategorias();

            Limpiar();
        }
        private void Limpiar()
        {
            txtNombre.Clear();
            txtDescripcion.Clear();

            idCategoria = 0;
        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();

        }

        private void dgvCategorias_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                idCategoria = Convert.ToInt32(
                    dgvCategorias.Rows[e.RowIndex].Cells[0].Value);

                txtNombre.Text =
                    dgvCategorias.Rows[e.RowIndex].Cells[1].Value.ToString();

                txtDescripcion.Text =
                    dgvCategorias.Rows[e.RowIndex].Cells[2].Value.ToString();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand(
       "UPDATE Categorias SET NombreCategoria=@nombre, Descripcion=@descripcion WHERE IdCategoria=@id",
       cn.AbrirConexion());

            cmd.Parameters.AddWithValue("@nombre", txtNombre.Text);
            cmd.Parameters.AddWithValue("@descripcion", txtDescripcion.Text);
            cmd.Parameters.AddWithValue("@id", idCategoria);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Categoría actualizada");

            cn.CerrarConexion();

            MostrarCategorias();

            Limpiar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand(
       "DELETE FROM Categorias WHERE IdCategoria=@id",
       cn.AbrirConexion());

            cmd.Parameters.AddWithValue("@id", idCategoria);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Categoría eliminada");

            cn.CerrarConexion();

            MostrarCategorias();

            Limpiar();
        }
    }
}
