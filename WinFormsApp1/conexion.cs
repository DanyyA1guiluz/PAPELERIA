using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;

namespace SistemaPapeleria
{
    internal class Conexion
    {
        SqlConnection cn = new SqlConnection(
            @"Server=(localdb)\MSSQLLocalDB;
            Database=PapeleriaDB19798864;
            Integrated Security=true");

        public SqlConnection AbrirConexion()
        {
            if (cn.State == System.Data.ConnectionState.Closed)
                cn.Open();

            return cn;
        }

        public SqlConnection CerrarConexion()
        {
            if (cn.State == System.Data.ConnectionState.Open)
                cn.Close();

            return cn;
        }
    }
}

