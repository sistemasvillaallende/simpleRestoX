using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
namespace DAL
{
    public class USUARIOS : DALBase
    {
        public int ID { get; set; }
        public string USUARIO { get; set; }
        public string PASS { get; set; }
        public string APELLIDO { get; set; }
        public string NOMBRE { get; set; }
        public string DOMICILIO { get; set; }
        public string CEL { get; set; }
        public string MAIL { get; set; }
        public int ROL { get; set; }
        public DateTime FECHA_ALTA { get; set; }
        public DateTime FECHA_BAJA { get; set; }
        public bool ACTIVO { get; set; }
        public string DES_ROL { get; set; }
        public string ESTADO { get; set; }
        public int ID_EMPRESA { get; set; }
        public int ID_SUCURSAL { get; set; }

        public USUARIOS()
        {
            ID = 0;
            APELLIDO = string.Empty;
            NOMBRE = string.Empty;
            DOMICILIO = string.Empty;
            CEL = string.Empty;
            MAIL = string.Empty;
            ROL = 0;
            FECHA_ALTA = DateTime.Now;
            FECHA_BAJA = DateTime.Now;
            ACTIVO = true;
            ESTADO = "";
            USUARIO = string.Empty;
            ID_EMPRESA = 0;
            ID_SUCURSAL = 0;
        }
        public static List<USUARIOS> read(int id_empresa, int id_sucursal)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT a.*, b.descripcion as des_rol,");
            sql.AppendLine("CASE WHEN ACTIVO = 1 THEN 'ACTIVO' WHEN ACTIVO = 0 THEN 'DESACTIVO' END as ESTADO ");
            sql.AppendLine("FROM USUARIOS a JOIN ROLES_USUARIOS b on a.rol=b.id_rol");
            sql.AppendLine("WHERE ID_SUCURSAL=@ID_SUCURSAL and id_empresa=@id_empresa");
            try
            {
                List<USUARIOS> lst = new List<USUARIOS>();
                USUARIOS obj;
                MD5Encryption md5Encryption = new MD5Encryption();
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID = dr.GetOrdinal("ID");
                        int APELLIDO = dr.GetOrdinal("APELLIDO");
                        int NOMBRE = dr.GetOrdinal("NOMBRE");
                        int DOMICILIO = dr.GetOrdinal("DOMICILIO");
                        int CEL = dr.GetOrdinal("CEL");
                        int MAIL = dr.GetOrdinal("MAIL");
                        int ROL = dr.GetOrdinal("ROL");
                        int FECHA_ALTA = dr.GetOrdinal("FECHA_ALTA");
                        int FECHA_BAJA = dr.GetOrdinal("FECHA_BAJA");
                        int ACTIVO = dr.GetOrdinal("ACTIVO");
                        int DES_ROL = dr.GetOrdinal("DES_ROL");
                        int ESTADO = dr.GetOrdinal("ESTADO");
                        int USUARIO = dr.GetOrdinal("USUARIO");
                        int ID_EMPRESA = dr.GetOrdinal("ID_EMPRESA");
                        int ID_SUCURSAL = dr.GetOrdinal("ID_SUCURSAL");

                        while (dr.Read())
                        {
                            obj = new USUARIOS();
                            if (!dr.IsDBNull(ID)) { obj.ID = dr.GetInt32(ID); }
                            if (!dr.IsDBNull(APELLIDO)) { obj.APELLIDO = dr.GetString(APELLIDO); }
                            if (!dr.IsDBNull(NOMBRE)) { obj.NOMBRE = dr.GetString(NOMBRE); }
                            if (!dr.IsDBNull(DOMICILIO)) { obj.DOMICILIO = dr.GetString(DOMICILIO); }
                            if (!dr.IsDBNull(CEL)) { obj.CEL = dr.GetString(CEL); }
                            if (!dr.IsDBNull(MAIL)) { obj.MAIL = dr.GetString(MAIL); }
                            if (!dr.IsDBNull(ROL)) { obj.ROL = dr.GetInt32(ROL); }
                            if (!dr.IsDBNull(FECHA_ALTA)) { obj.FECHA_ALTA = dr.GetDateTime(FECHA_ALTA); }
                            if (!dr.IsDBNull(FECHA_BAJA)) { obj.FECHA_BAJA = dr.GetDateTime(FECHA_BAJA); }
                            if (!dr.IsDBNull(ACTIVO)) { obj.ACTIVO = dr.GetBoolean(ACTIVO); }
                            if (!dr.IsDBNull(DES_ROL)) { obj.DES_ROL = dr.GetString(DES_ROL); }
                            if (!dr.IsDBNull(ESTADO)) { obj.ESTADO = dr.GetString(ESTADO); }
                            if (!dr.IsDBNull(USUARIO)) { obj.USUARIO = dr.GetString(USUARIO); }
                            if (!dr.IsDBNull(ID_EMPRESA)) { obj.ID_EMPRESA = dr.GetInt32(ID_EMPRESA); }
                            if (!dr.IsDBNull(ID_SUCURSAL)) { obj.ID_SUCURSAL = dr.GetInt32(ID_SUCURSAL); }
                            lst.Add(obj);
                        }
                    }
                }
                return lst;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static USUARIOS getByPk(int pk, int id_empresa, int id_sucursal)
        {
            try
            {
                USUARIOS obj = null;
                MD5Encryption md5Encryption = new MD5Encryption();
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT * FROM USUARIOS WHERE ID = @ID " +
                                      " AND ID_EMPRESA=@id_empresa AND ID_SUCURSAL=@id_sucursal";
                    cmd.Parameters.AddWithValue("@ID", pk);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);   
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID = dr.GetOrdinal("ID");
                        int USUARIO = dr.GetOrdinal("USUARIO");
                        int APELLIDO = dr.GetOrdinal("APELLIDO");
                        int NOMBRE = dr.GetOrdinal("NOMBRE");
                        int DOMICILIO = dr.GetOrdinal("DOMICILIO");
                        int CEL = dr.GetOrdinal("CEL");
                        int MAIL = dr.GetOrdinal("MAIL");
                        int ROL = dr.GetOrdinal("ROL");
                        int FECHA_ALTA = dr.GetOrdinal("FECHA_ALTA");
                        int FECHA_BAJA = dr.GetOrdinal("FECHA_BAJA");
                        int ACTIVO = dr.GetOrdinal("ACTIVO");
                        int ID_EMPRESA = dr.GetOrdinal("ID_EMPRESA");
                        int ID_SUCURSAL = dr.GetOrdinal("ID_SUCURSAL");
                        while (dr.Read())
                        {
                            obj = new USUARIOS();
                            if (!dr.IsDBNull(ID)) { obj.ID = dr.GetInt32(ID); }
                            if (!dr.IsDBNull(USUARIO)) { obj.USUARIO = dr.GetString(USUARIO); }
                            if (!dr.IsDBNull(APELLIDO)) { obj.APELLIDO = dr.GetString(APELLIDO); }
                            if (!dr.IsDBNull(NOMBRE)) { obj.NOMBRE = dr.GetString(NOMBRE); }
                            if (!dr.IsDBNull(DOMICILIO)) { obj.DOMICILIO = dr.GetString(DOMICILIO); }
                            if (!dr.IsDBNull(CEL)) { obj.CEL = dr.GetString(CEL); }
                            if (!dr.IsDBNull(MAIL)) { obj.MAIL = dr.GetString(MAIL); }
                            if (!dr.IsDBNull(ROL)) { obj.ROL = dr.GetInt32(ROL); }
                            if (!dr.IsDBNull(FECHA_ALTA)) { obj.FECHA_ALTA = dr.GetDateTime(FECHA_ALTA); }
                            if (!dr.IsDBNull(FECHA_BAJA)) { obj.FECHA_BAJA = dr.GetDateTime(FECHA_BAJA); }
                            if (!dr.IsDBNull(ACTIVO)) { obj.ACTIVO = dr.GetBoolean(ACTIVO); }
                            if (!dr.IsDBNull(ID_EMPRESA)) { obj.ID_EMPRESA = dr.GetInt32(ID_EMPRESA); }
                            if (!dr.IsDBNull(ID_SUCURSAL)) { obj.ID_SUCURSAL = dr.GetInt32(ID_SUCURSAL); }

                        }
                    }
                }
                return obj;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static USUARIOS valida(string usu, string pass, int id_empresa, int id_sucursal)
        {
            try
            {
                USUARIOS obj = null;
                string strSQL = @"SELECT *
                                 FROM USUARIOS
                                 WHERE USUARIO = @USU AND
                                       PASS = @PASS AND
                                       id_empresa = @id_empresa AND
                                       id_sucursal = id_sucursal";

                string _pass = MD5Encryption.EncryptMD5(pass);
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@USU", usu);
                    cmd.Parameters.AddWithValue("@PASS", _pass);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);

                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID = dr.GetOrdinal("ID");
                        int APELLIDO = dr.GetOrdinal("APELLIDO");
                        int NOMBRE = dr.GetOrdinal("NOMBRE");
                        int DOMICILIO = dr.GetOrdinal("DOMICILIO");
                        int CEL = dr.GetOrdinal("CEL");
                        int MAIL = dr.GetOrdinal("MAIL");
                        int ROL = dr.GetOrdinal("ROL");
                        int FECHA_ALTA = dr.GetOrdinal("FECHA_ALTA");
                        int FECHA_BAJA = dr.GetOrdinal("FECHA_BAJA");
                        int ACTIVO = dr.GetOrdinal("ACTIVO");
                        int USUARIO = dr.GetOrdinal("USUARIO");
                        int ID_EMPRESA = dr.GetOrdinal("ID_EMPRESA");
                        int ID_SUCURSAL = dr.GetOrdinal("ID_SUCURSAL");
                        while (dr.Read())
                        {
                            obj = new USUARIOS();
                            if (!dr.IsDBNull(ID)) { obj.ID = dr.GetInt32(ID); }
                            if (!dr.IsDBNull(APELLIDO)) { obj.APELLIDO = dr.GetString(APELLIDO); }
                            if (!dr.IsDBNull(NOMBRE)) { obj.NOMBRE = dr.GetString(NOMBRE); }
                            if (!dr.IsDBNull(DOMICILIO)) { obj.DOMICILIO = dr.GetString(DOMICILIO); }
                            if (!dr.IsDBNull(CEL)) { obj.CEL = dr.GetString(CEL); }
                            if (!dr.IsDBNull(MAIL)) { obj.MAIL = dr.GetString(MAIL); }
                            if (!dr.IsDBNull(ROL)) { obj.ROL = dr.GetInt32(ROL); }
                            if (!dr.IsDBNull(FECHA_ALTA)) { obj.FECHA_ALTA = dr.GetDateTime(FECHA_ALTA); }
                            if (!dr.IsDBNull(FECHA_BAJA)) { obj.FECHA_BAJA = dr.GetDateTime(FECHA_BAJA); }
                            if (!dr.IsDBNull(ACTIVO)) { obj.ACTIVO = dr.GetBoolean(ACTIVO); }
                            if (!dr.IsDBNull(USUARIO)) { obj.USUARIO = dr.GetString(USUARIO); }

                            if (!dr.IsDBNull(ID_EMPRESA)) { obj.ID_EMPRESA = dr.GetInt32(ID_EMPRESA); }
                            if (!dr.IsDBNull(ID_SUCURSAL)) { obj.ID_SUCURSAL = dr.GetInt32(ID_SUCURSAL); }

                        }
                    }
                }
                return obj;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void insert(USUARIOS obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("INSERT INTO USUARIOS");
                sql.AppendLine("(USUARIO,PASS,APELLIDO,NOMBRE,DOMICILIO,CEL,MAIL,ROL,FECHA_ALTA,ACTIVO,ID_EMPRESA,ID_SUCURSAL)");
                sql.AppendLine("VALUES");
                sql.AppendLine("(@USUARIO,@PASS,@APELLIDO,@NOMBRE,@DOMICILIO,@CEL,@MAIL,@ROL,@FECHA_ALTA,@ACTIVO,@ID_EMPRESA,@ID_SUCURSAL)");
                string _pass = MD5Encryption.EncryptMD5(obj.PASS);
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@USUARIO", obj.USUARIO);
                    cmd.Parameters.AddWithValue("@PASS", _pass);
                    cmd.Parameters.AddWithValue("@APELLIDO", obj.APELLIDO);
                    cmd.Parameters.AddWithValue("@NOMBRE", obj.NOMBRE);
                    cmd.Parameters.AddWithValue("@DOMICILIO", obj.DOMICILIO);
                    cmd.Parameters.AddWithValue("@CEL", obj.CEL);
                    cmd.Parameters.AddWithValue("@MAIL", obj.MAIL);
                    cmd.Parameters.AddWithValue("@ROL", obj.ROL);
                    cmd.Parameters.AddWithValue("@FECHA_ALTA", obj.FECHA_ALTA);
                    cmd.Parameters.AddWithValue("@ACTIVO", obj.ACTIVO);
                    cmd.Parameters.AddWithValue("@ID_EMPRESA", obj.ID_EMPRESA);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", obj.ID_SUCURSAL);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void update(USUARIOS obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE USUARIOS");
                sql.AppendLine("SET USUARIO=@USUARIO,APELLIDO=@APELLIDO,NOMBRE=@NOMBRE,DOMICILIO=@DOMICILIO,");
                sql.AppendLine("CEL=@CEL,MAIL=@MAIL,ROL=@ROL");
                sql.AppendLine("WHERE ID=@ID ");
                sql.AppendLine("AND ID_EMPRESA=@ID_EMPRESA AND ID_SUCURSAL=@ID_SUCURSAL");

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@USUARIO", obj.USUARIO);
                    cmd.Parameters.AddWithValue("@APELLIDO", obj.APELLIDO);
                    cmd.Parameters.AddWithValue("@NOMBRE", obj.NOMBRE);
                    cmd.Parameters.AddWithValue("@DOMICILIO", obj.DOMICILIO);
                    cmd.Parameters.AddWithValue("@CEL", obj.CEL);
                    cmd.Parameters.AddWithValue("@MAIL", obj.MAIL);
                    cmd.Parameters.AddWithValue("@ID", obj.ID);
                    cmd.Parameters.AddWithValue("@ROL", obj.ROL);
                    cmd.Parameters.AddWithValue("@ID_EMPRESA", obj.ID_EMPRESA);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", obj.ID_SUCURSAL);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void activaDesactiva(int id, bool activo, int id_empresa, int id_sucursal)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    if (!activo)
                    {
                        sql.AppendLine("UPDATE USUARIOS");
                        sql.AppendLine("SET ACTIVO=@ACTIVO, FECHA_BAJA=GETDATE()");
                        sql.AppendLine("WHERE ID=@ID");
                        sql.AppendLine("AND ID_EMPRESA=@ID_EMPRESA AND ID_SUCURSAL=@ID_SUCURSAL");
                        //cmd.Parameters.AddWithValue("@USUARIO_BAJA", usuario);
                    }
                    else
                    {
                        sql.AppendLine("UPDATE USUARIOS");
                        sql.AppendLine("SET ACTIVO=@ACTIVO, FECHA_BAJA=null");
                        sql.AppendLine("WHERE ID=@ID");
                        sql.AppendLine("AND ID_EMPRESA=@ID_EMPRESA AND ID_SUCURSAL=@ID_SUCURSAL");
                    }


                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ACTIVO", activo);
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@ID_EMPRESA", id_empresa);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", id_sucursal);

                    cmd.Connection.Open();

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void BlanqueoPass(int id, string pass, int id_empresa, int id_sucursal)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE USUARIOS");
                sql.AppendLine("SET PASS=@PASS");
                sql.AppendLine("WHERE ID=@ID");
                sql.AppendLine("AND ID_EMPRESA=@ID_EMPRESA AND ID_SUCURSAL=@ID_SUCURSAL");
                string _PASS = MD5Encryption.EncryptMD5(pass);
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@PASS", _PASS);
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@ID_EMPRESA", id_empresa);

                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static int cambioPass(string oldPass, string newPass, int ID, int id_empresa, int id_sucursal)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                string _oldPass = MD5Encryption.EncryptMD5(oldPass);
                string _newPass = MD5Encryption.EncryptMD5(newPass);

                sql.AppendLine("UPDATE USUARIOS");
                sql.AppendLine("SET PASS = @newPass");
                sql.AppendLine("WHERE ID = @ID AND PASS = @oldPass");
                sql.AppendLine("AND ID_EMPRESA=@ID_EMPRESA AND ID_SUCURSAL=@ID_SUCURSAL");

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID", ID);

                    cmd.Parameters.AddWithValue("@newPass", _newPass);
                    cmd.Parameters.AddWithValue("@oldPass", _oldPass);
                    cmd.Parameters.AddWithValue("@ID_EMPRESA", id_empresa);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", id_sucursal);
                    cmd.Connection.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static int NuevaPassword(string newPass, int ID, int id_empresa, int id_sucursal)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                string _newPass = MD5Encryption.EncryptMD5(newPass);

                sql.AppendLine("UPDATE USUARIOS");
                sql.AppendLine("SET PASS = @newPass");
                sql.AppendLine("WHERE ID = @ID");
                sql.AppendLine("AND ID_EMPRESA=@ID_EMPRESA AND ID_SUCURSAL=@ID_SUCURSAL");

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID", ID);
                    cmd.Parameters.AddWithValue("@newPass", _newPass);
                    cmd.Parameters.AddWithValue("@ID_EMPRESA", id_empresa);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", id_sucursal);
                    cmd.Connection.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void cambioRol(int id, int rol, int id_empresa, int id_sucursal)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE USUARIOS");
                sql.AppendLine("SET ROL=@ROL");
                sql.AppendLine("WHERE ID=@ID");
                sql.AppendLine("AND ID_EMPRESA=@ID_EMPRESA AND ID_SUCURSAL=@ID_SUCURSAL");

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ROL", rol);
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@ID_EMPRESA", id_empresa);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", id_sucursal);
                    cmd.Connection.Open();

                    cmd.ExecuteNonQuery();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static DataSet readRoles(int id)
        {
            string strSQL = "";
            DataSet ds;
            SqlDataAdapter adapter;
            strSQL = "select * ";
            strSQL += " from ROLES_USUARIOS ";
            if (id > 0)
                strSQL += " where id_rol=" + id;

            using (SqlConnection cn = GetConnection())
            {
                try
                {
                    ds = new DataSet();

                    SqlCommand cmd = cn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Connection.Open();
                    adapter = new SqlDataAdapter(cmd);
                    adapter.SelectCommand = cmd;
                    adapter.Fill(ds);

                    return ds;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    ds = null;
                }
            }
        }


    }

}