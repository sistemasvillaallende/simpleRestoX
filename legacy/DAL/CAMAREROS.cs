using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class CAMAREROS : DALBase
    {
        public int ID_CAMARERO { get; set; }
        public string NOMBRE { get; set; }
        public DateTime FECHA_ALTA { get; set; }
        public string DOMICILIO { get; set; }
        public string CELULAR { get; set; }
        public string EMAIL { get; set; }
        public string TEL_CONTACTO { get; set; }
        public bool ACTIVO { get; set; }
        public DateTime FECHA_BAJA { get; set; }



        public CAMAREROS()
        {
            ID_CAMARERO = 0;
            NOMBRE = string.Empty;
            FECHA_ALTA = DateTime.Now;
            DOMICILIO = string.Empty;
            CELULAR = string.Empty;
            EMAIL = string.Empty;
            TEL_CONTACTO = string.Empty;
            ACTIVO = true;
            FECHA_BAJA = DateTime.Now;
        }


        public static List<CAMAREROS> read()
        {
            try
            {
                List<CAMAREROS> lst = new List<CAMAREROS>();
                CAMAREROS obj;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT * FROM CAMAREROS";
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_CAMARERO = dr.GetOrdinal("ID_CAMARERO");
                        int NOMBRE = dr.GetOrdinal("NOMBRE");
                        int DOMICILIO = dr.GetOrdinal("DOMICILIO");
                        int FECHA_ALTA = dr.GetOrdinal("FECHA_ALTA");
                        int EMAIL = dr.GetOrdinal("EMAIL");
                        int TEL_CONTACTO = dr.GetOrdinal("TEL_CONTACTO");
                        int FECHA_BAJA = dr.GetOrdinal("FECHA_BAJA");
                        int ACTIVO = dr.GetOrdinal("ACTIVO");


                        while (dr.Read())
                        {
                            obj = new CAMAREROS();
                            if (!dr.IsDBNull(ID_CAMARERO)) { obj.ID_CAMARERO = dr.GetInt32(ID_CAMARERO); }
                            if (!dr.IsDBNull(NOMBRE)) { obj.NOMBRE = dr.GetString(NOMBRE); }
                            if (!dr.IsDBNull(FECHA_ALTA)) { obj.FECHA_ALTA = dr.GetDateTime(FECHA_ALTA); }
                            if (!dr.IsDBNull(DOMICILIO)) { obj.DOMICILIO = dr.GetString(DOMICILIO); }
                            if (!dr.IsDBNull(ACTIVO)) { obj.ACTIVO = dr.GetBoolean(ACTIVO); }
                            if (!dr.IsDBNull(EMAIL)) { obj.EMAIL = dr.GetString(EMAIL); }
                            if (!dr.IsDBNull(TEL_CONTACTO)) { obj.TEL_CONTACTO = dr.GetString(TEL_CONTACTO); }
                            if (!dr.IsDBNull(FECHA_BAJA)) { obj.FECHA_ALTA = dr.GetDateTime(FECHA_BAJA); }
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

        public static CAMAREROS getByPk(int pk)
        {
            try
            {

                CAMAREROS obj = null;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT *FROM CAMAREROS WHERE ID_CAMARERO=@ID";
                    cmd.Parameters.AddWithValue("@ID", pk);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_CAMARERO = dr.GetOrdinal("ID_CAMARERO");
                        int NOMBRE = dr.GetOrdinal("NOMBRE");
                        int DOMICILIO = dr.GetOrdinal("DOMICILIO");
                        int FECHA_ALTA = dr.GetOrdinal("FECHA_ALTA");
                        int EMAIL = dr.GetOrdinal("EMAIL");
                        int TEL_CONTACTO = dr.GetOrdinal("TEL_CONTACTO");
                        int FECHA_BAJA = dr.GetOrdinal("FECHA_BAJA");
                        int ACTIVO = dr.GetOrdinal("ACTIVO");


                        while (dr.Read())
                        {
                            obj = new CAMAREROS();
                            if (!dr.IsDBNull(ID_CAMARERO)) { obj.ID_CAMARERO = dr.GetInt32(ID_CAMARERO); }
                            if (!dr.IsDBNull(NOMBRE)) { obj.NOMBRE = dr.GetString(NOMBRE); }
                            if (!dr.IsDBNull(FECHA_ALTA)) { obj.FECHA_ALTA = dr.GetDateTime(FECHA_ALTA); }
                            if (!dr.IsDBNull(DOMICILIO)) { obj.DOMICILIO = dr.GetString(DOMICILIO); }
                            if (!dr.IsDBNull(ACTIVO)) { obj.ACTIVO = dr.GetBoolean(ACTIVO); }
                            if (!dr.IsDBNull(EMAIL)) { obj.EMAIL = dr.GetString(EMAIL); }
                            if (!dr.IsDBNull(TEL_CONTACTO)) { obj.TEL_CONTACTO = dr.GetString(TEL_CONTACTO); }
                            if (!dr.IsDBNull(FECHA_BAJA)) { obj.FECHA_ALTA = dr.GetDateTime(FECHA_BAJA); }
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

        public static void insert(CAMAREROS obj, SqlConnection cn, SqlTransaction trx)
        {
            StringBuilder strSQL = new StringBuilder();
            SqlCommand cmd = null;
            SqlCommand cmdMax = null;
            if (obj.ID_CAMARERO == 0)
            {
                string SQL = "SELECT isnull(max(ID_CAMARERO),0) FROM CAMAMEROS";
                cmdMax = new SqlCommand();
                cmdMax.Connection = cn;
                cmdMax.CommandType = CommandType.Text;
                cmdMax.Transaction = trx;
                cmdMax.CommandText = SQL;
                obj.ID_CAMARERO = Convert.ToInt32(cmdMax.ExecuteScalar()) + 1;
            }

            strSQL.AppendLine("insert into CAMAREROS");
            strSQL.AppendLine("(id_camarero, nombre, fecha_alta, domicilio, celular, email,");
            strSQL.AppendLine("tel_contacto, activo)");
            strSQL.AppendLine("VALUES");
            strSQL.AppendLine("(@id_camarero, @nombre, @fecha_alta, @domicilio, @celular, @email,");
            strSQL.AppendLine("@tel_contacto, @activo)");
            try
            {
                cmd = cn.CreateCommand();
                cmd.Transaction = trx;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = strSQL.ToString();
                cmd.Parameters.AddWithValue("@id_camarero", obj.ID_CAMARERO);
                cmd.Parameters.AddWithValue("@nombre", obj.NOMBRE);
                cmd.Parameters.AddWithValue("@fecha_alta", obj.FECHA_ALTA);
                cmd.Parameters.AddWithValue("@domicilio", obj.DOMICILIO);
                cmd.Parameters.AddWithValue("@celular", obj.CELULAR);
                cmd.Parameters.AddWithValue("@email", obj.EMAIL);
                cmd.Parameters.AddWithValue("@tel_contacto", obj.TEL_CONTACTO);
                cmd.Parameters.AddWithValue("@activo", obj.ACTIVO);
                //cmd.Parameters.AddWithValue("@fecha_baja",obj.FECHA_BAJA);
                cmd.Connection.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                cmdMax = null;
                cmd = null;
            }
        }

        public static void update(CAMAREROS obj)
        {
            StringBuilder strSQL = new StringBuilder();

            strSQL.AppendLine("update CAMAREROS set");
            strSQL.AppendLine("nombre=@nombre, domicilio=@domicilio,");
            strSQL.AppendLine("celular=@celular, email=@email,");
            strSQL.AppendLine("tel_contacto=@tel_contacto");
            strSQL.AppendLine("where id_cate_producto=@id");

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@nombre", obj.NOMBRE);
                    cmd.Parameters.AddWithValue("@domicilio", obj.DOMICILIO);
                    cmd.Parameters.AddWithValue("@celular", obj.CELULAR);
                    cmd.Parameters.AddWithValue("@email", obj.EMAIL);
                    cmd.Parameters.AddWithValue("@tel_contacto", obj.TEL_CONTACTO);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void bajaCamarero(CAMAREROS obj)
        {
            StringBuilder strSQL = new StringBuilder();

            strSQL.AppendLine("update CAMAREROS set");
            strSQL.AppendLine("activo@activo, fecha_baja=@fecha_baja");
            strSQL.AppendLine("where id_camarero=@id");

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@activo", obj.ACTIVO);
                    cmd.Parameters.AddWithValue("@fecha_baja", obj.FECHA_BAJA);
                    cmd.Parameters.AddWithValue("@id", obj.ID_CAMARERO);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void activarCamarero(CAMAREROS obj)
        {
            StringBuilder strSQL = new StringBuilder();

            strSQL.AppendLine("update CAMAREROS set");
            strSQL.AppendLine("activo=@activo, fecha_baja=null");
            strSQL.AppendLine("where id_camarero=@id");

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@activo", obj.ACTIVO);
                    cmd.Parameters.AddWithValue("@id", obj.ID_CAMARERO);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void deleteCamarero(int id)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "DELETE CAMAREROS WHERE ID_CAMARERO = @ID";
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }




    }
}
