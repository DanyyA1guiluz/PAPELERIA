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
    public partial class FrmUsuarios : Form
    {
        Conexion cn = new Conexion();
        int idUsuario = 0;
        public FrmUsuarios()
        {
            InitializeComponent();
        }
        private void CargarRoles()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Roles",
                cn.AbrirConexion());

            DataTable dt = new DataTable();

            da.Fill(dt);

            cbRol.DataSource = dt;
            cbRol.DisplayMember = "NombreRol";
            cbRol.ValueMember = "IdRol";

            cn.CerrarConexion();
        }

        private void MostrarUsuarios()
        {
            SqlDataAdapter da = new SqlDataAdapter(
            @"SELECT
        U.IdUsuario,
        U.Nombre,
        U.Usuario,
        U.Password,
        R.NombreRol
    FROM Usuarios U
    INNER JOIN Roles R
        ON U.IdRol = R.IdRol",
                cn.AbrirConexion());

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvUsuarios.DataSource = dt;

            cn.CerrarConexion();
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                idUsuario = Convert.ToInt32(
                    dgvUsuarios.Rows[e.RowIndex].Cells[0].Value);

                txtNombre.Text =
                    dgvUsuarios.Rows[e.RowIndex].Cells[1].Value.ToString();

                txtUsuario.Text =
                    dgvUsuarios.Rows[e.RowIndex].Cells[2].Value.ToString();

                txtPassword.Text =
                    dgvUsuarios.Rows[e.RowIndex].Cells[3].Value.ToString();
            }
        }

        private void FrmUsuarios_Load(object sender, EventArgs e)
        {
            CargarRoles();
            MostrarUsuarios();
        }
        private void Limpiar()
        {
            txtNombre.Clear();
            txtUsuario.Clear();
            txtPassword.Clear();

            idUsuario = 0;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "")
            {
                MessageBox.Show("Ingrese el nombre");
                return;
            }

            if (txtUsuario.Text == "")
            {
                MessageBox.Show("Ingrese el usuario");
                return;
            }

            if (txtPassword.Text == "")
            {
                MessageBox.Show("Ingrese la contraseña");
                return;
            }
            SqlCommand cmd = new SqlCommand(
    @"INSERT INTO Usuarios
    (Nombre, Usuario, Password, IdRol)

    VALUES
    (@nombre,@usuario,@password,@rol)",
    cn.AbrirConexion());

            cmd.Parameters.AddWithValue("@nombre", txtNombre.Text);
            cmd.Parameters.AddWithValue("@usuario", txtUsuario.Text);
            cmd.Parameters.AddWithValue("@password", txtPassword.Text);
            cmd.Parameters.AddWithValue("@rol", cbRol.SelectedValue);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Usuario guardado");

            cn.CerrarConexion();

            MostrarUsuarios();

            Limpiar();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand(
    @"UPDATE Usuarios SET
    Nombre=@nombre,
    Usuario=@usuario,
    Password=@password,
    IdRol=@rol
    WHERE IdUsuario=@id",
    cn.AbrirConexion());

            cmd.Parameters.AddWithValue("@nombre", txtNombre.Text);
            cmd.Parameters.AddWithValue("@usuario", txtUsuario.Text);
            cmd.Parameters.AddWithValue("@password", txtPassword.Text);
            cmd.Parameters.AddWithValue("@rol", cbRol.SelectedValue);
            cmd.Parameters.AddWithValue("@id", idUsuario);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Usuario actualizado");

            cn.CerrarConexion();

            MostrarUsuarios();

            Limpiar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand(
        "DELETE FROM Usuarios WHERE IdUsuario=@id",
        cn.AbrirConexion());

            cmd.Parameters.AddWithValue("@id", idUsuario);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Usuario eliminado");

            cn.CerrarConexion();

            MostrarUsuarios();

            Limpiar();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }
    }
}
