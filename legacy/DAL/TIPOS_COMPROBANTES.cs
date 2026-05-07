using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DAL
{
    public class TIPOS_COMPROBANTES : DALBase
    {
        public int COD { get; set; }
        public string DESCRIPCION { get; set; }

        public TIPOS_COMPROBANTES()
        {
            COD = 0;
            DESCRIPCION = string.Empty;
        }

        private static List<TIPOS_COMPROBANTES> mapeo(SqlDataReader dr)
        {
            List<TIPOS_COMPROBANTES> lst = new List<TIPOS_COMPROBANTES>();
            TIPOS_COMPROBANTES obj;
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    obj = new TIPOS_COMPROBANTES();
                    if (!dr.IsDBNull(0)) { obj.COD = dr.GetInt32(0); }
                    if (!dr.IsDBNull(1)) { obj.DESCRIPCION = dr.GetString(1); }
                    lst.Add(obj);
                }
            }
            return lst;
        }

        public static List<TIPOS_COMPROBANTES> read()
        {
            try
            {
                List<TIPOS_COMPROBANTES> lst = new List<TIPOS_COMPROBANTES>();
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT *FROM TIPOS_COMPROBANTES";
                    cmd.Connection.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    lst = mapeo(dr);
                    return lst;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static TIPOS_COMPROBANTES getByPk(
        int COD)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT *FROM TIPOS_COMPROBANTES WHERE");
                sql.AppendLine("COD = @COD");
                TIPOS_COMPROBANTES obj = null;
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@COD", COD);
                    cmd.Connection.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    List<TIPOS_COMPROBANTES> lst = mapeo(dr);
                    if (lst.Count != 0)
                        obj = lst[0];
                }
                return obj;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static int insert(TIPOS_COMPROBANTES obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("INSERT INTO TIPOS_COMPROBANTES(");
                sql.AppendLine("COD");
                sql.AppendLine(", DESCRIPCION");
                sql.AppendLine(")");
                sql.AppendLine("VALUES");
                sql.AppendLine("(");
                sql.AppendLine("@COD");
                sql.AppendLine(", @DESCRIPCION");
                sql.AppendLine(")");
                sql.AppendLine("SELECT SCOPE_IDENTITY()");
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@COD", obj.COD);
                    cmd.Parameters.AddWithValue("@DESCRIPCION", obj.DESCRIPCION);
                    cmd.Connection.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void update(TIPOS_COMPROBANTES obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE  TIPOS_COMPROBANTES SET");
                sql.AppendLine("DESCRIPCION=@DESCRIPCION");
                sql.AppendLine("WHERE");
                sql.AppendLine("COD=@COD");
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@COD", obj.COD);
                    cmd.Parameters.AddWithValue("@DESCRIPCION", obj.DESCRIPCION);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void delete(TIPOS_COMPROBANTES obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("DELETE  TIPOS_COMPROBANTES ");
                sql.AppendLine("WHERE");
                sql.AppendLine("COD=@COD");
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@COD", obj.COD);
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

