using SistemaPapeleria;
using System.Data.SqlClient;
namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        Conexion cn = new Conexion();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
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
    "SELECT * FROM Usuarios WHERE Usuario=@usuario AND Password=@password",
    cn.AbrirConexion());

            cmd.Parameters.AddWithValue("@usuario", txtUsuario.Text.Trim());
            cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim());

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                MessageBox.Show("Bienvenido");

                FrmMenu menu = new FrmMenu();
                menu.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos");
            }

            cn.CerrarConexion();
        }
    }
}
