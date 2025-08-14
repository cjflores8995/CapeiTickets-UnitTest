//using CT.UI.windows.DTO;

//using System;
//using System.Configuration;
//using System.Data;
//using System.Data.SqlClient;
//using System.Security.Cryptography;
//using System.Text;

//namespace CT.UI.windows.Servicios
//{
//    public sealed class SqlAuthService : IAuthService
//    {
//        private readonly string _connectionString;

//        public SqlAuthService(string connectionString = null)
//        {
//            _connectionString = connectionString
//                ?? ConfigurationManager.ConnectionStrings["CapeiTicketsEntities"].ConnectionString;
//        }

//        public AuthResult TryLogin(string nickUsuario, string contrasenaEnClaro)
//        {
//            var result = new AuthResult();
//            try
//            {
//                using (var con = new SqlConnection(_connectionString))
//                {
//                    con.Open();

//                    byte[] contrasenaHash = ComputeSha256Hash(contrasenaEnClaro);

//                    using (var cmd = new SqlCommand(
//                        "SELECT UsuarioID, Nombres, RolID " +
//                        "FROM USUARIO " +
//                        "WHERE NickUsuario = @usuario AND ContraseñaHash = @contrasena", con))
//                    {
//                        cmd.Parameters.AddWithValue("@usuario", nickUsuario);
//                        cmd.Parameters.Add("@contrasena", SqlDbType.VarBinary, 8000).Value = contrasenaHash;

//                        using (var rdr = cmd.ExecuteReader())
//                        {
//                            if (rdr.Read())
//                            {
//                                result.Success = true;
//                                result.UsuarioID = rdr.GetInt32(0);
//                                result.Nombres = rdr.GetString(1);
//                                result.RolID = rdr.GetInt32(2);
//                            }
//                            else
//                            {
//                                result.Success = false;
//                                result.Error = "Usuario y/o contraseña incorrecta.";
//                            }
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                result.Success = false;
//                result.Error = ex.Message;
//            }
//            return result;
//        }

//        private static byte[] ComputeSha256Hash(string raw)
//        {
//            using (var sha256 = SHA256.Create())
//                return sha256.ComputeHash(Encoding.UTF8.GetBytes(raw));
//        }
//    }
//}
