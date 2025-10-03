using Microsoft.AspNetCore.Mvc;
using SistemaWebEscolar.DAL;
using SistemaWebEscolar.Models;
using Microsoft.Data.SqlClient;

namespace SistemaWebEscolar.Controllers
{
    public class LoginController : Controller
    {
        Conexión cn = new Conexión();

        [HttpGet]
        public IActionResult Index(string usuario, string contraseña)
        {
            UsuarioModelo user = null;

            using (SqlConnection conn = cn.GetConnection())
            {
                string query = @"SELECT U.IdUsuario, U.NombreUsuario, U.UsuarioLogin, U.ContraLogin, U.IdRol, R.NombreRol
                                 FROM Usuarios U 
                                 INNER JOIN Roles R ON U.IdRol = R.IdRol
                                 WHERE U.UsuarioLogin = @usuario AND U.ContraLogin = @contra";
                
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@contra", contraseña);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    user = new UsuarioModelo()
                    {
                        IdUsuario = (int)dr["IdUsuario"],
                        NombreUsuario = dr["NombreUsuario"].ToString(),
                        UsuarioLogin = dr["UsuarioLogin"].ToString(),
                        IdRol = (int)dr["IdRol"],
                        RolNombre = dr["NombreRol"].ToString()
                    };
                }
            }
                return View();
        }
    }
}
