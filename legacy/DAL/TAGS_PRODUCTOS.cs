using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class TAGS_PRODUCTOS:DALBase
    {
        public int ID { get; set; }
        public int ID_PRODUCTO { get; set; }
        public string TAG { get; set; }
        public bool ACTIVO { get; set; }
        public int USADO { get; set; }

        public TAGS_PRODUCTOS()
        {
            ID = 0;
            ID_PRODUCTO = 0;
            TAG = string.Empty;
            ACTIVO = true;
            USADO = 0;
        }

        public static List<TAGS_PRODUCTOS> read()
        {
            try
            {
                List<TAGS_PRODUCTOS> lst = new List<TAGS_PRODUCTOS>();
                TAGS_PRODUCTOS obj;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT *FROM TAGS_PRODUCTOS";
                    //cmd.Parameters.AddWithValue("@parametro", 0);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID = dr.GetOrdinal("ID");
                        int ID_PRODUCTO = dr.GetOrdinal("ID_PRODUCTO");
                        int TAG = dr.GetOrdinal("TAG");
                        int ACTIVO = dr.GetOrdinal("ACTIVO");
                        int USADO = dr.GetOrdinal("USADO");
                        while (dr.Read())
                        {
                            obj = new TAGS_PRODUCTOS();
                            if (!dr.IsDBNull(ID)){ obj.ID = dr.GetInt32(ID); }
                            if (!dr.IsDBNull(ID_PRODUCTO)) { obj.ID_PRODUCTO = dr.GetInt32(ID_PRODUCTO); }
                            if (!dr.IsDBNull(TAG)) { obj.TAG = dr.GetString(TAG); }
                            if (!dr.IsDBNull(ACTIVO)) { obj.ACTIVO = dr.GetBoolean(ACTIVO); }
                            if (!dr.IsDBNull(USADO)) { obj.USADO = dr.GetInt32(USADO); }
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
        public static List<TAGS_PRODUCTOS> getByProducto(int prod)
        {
            try
            {
                List<TAGS_PRODUCTOS> lst = new List<TAGS_PRODUCTOS>();
                TAGS_PRODUCTOS obj;
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT *, CASE ");
                sql.AppendLine("WHEN ID IN (SELECT ID_TAG FROM TAGS_X_COMANDA WHERE ID_TAG = ID) THEN 1");
                sql.AppendLine("ELSE 0 END AS USADO");
                sql.AppendLine("FROM TAGS_PRODUCTOS WHERE ID_PRODUCTO = @ID");
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID",prod);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID = dr.GetOrdinal("ID");
                        int ID_PRODUCTO = dr.GetOrdinal("ID_PRODUCTO");
                        int TAG = dr.GetOrdinal("TAG");
                        int ACTIVO = dr.GetOrdinal("ACTIVO");
                        int USADO = dr.GetOrdinal("USADO");
                        while (dr.Read())
                        {
                            obj = new TAGS_PRODUCTOS();
                            if (!dr.IsDBNull(ID)) { obj.ID = dr.GetInt32(ID); }
                            if (!dr.IsDBNull(ID_PRODUCTO)) { obj.ID_PRODUCTO = dr.GetInt32(ID_PRODUCTO); }
                            if (!dr.IsDBNull(TAG)) { obj.TAG = dr.GetString(TAG); }
                            if (!dr.IsDBNull(ACTIVO)) { obj.ACTIVO = dr.GetBoolean(ACTIVO); }
                            if (!dr.IsDBNull(USADO)) { obj.USADO = dr.GetInt32(USADO); }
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
        public static TAGS_PRODUCTOS getByPk(int pk)
        {
            try
            {
                TAGS_PRODUCTOS obj = null;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT *FROM TAGS_PRODUCTOS WHERE ID = @PK";
                    cmd.Parameters.AddWithValue("@PK", pk);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID = dr.GetOrdinal("ID");
                        int ID_PRODUCTO = dr.GetOrdinal("ID_PRODUCTO");
                        int TAG = dr.GetOrdinal("TAG");
                        int ACTIVO = dr.GetOrdinal("ACTIVO");

                        while (dr.Read())
                        {
                            obj = new TAGS_PRODUCTOS();
                            if (!dr.IsDBNull(ID)) { obj.ID = dr.GetInt32(ID); }
                            if (!dr.IsDBNull(ID_PRODUCTO)) { obj.ID_PRODUCTO = dr.GetInt32(ID_PRODUCTO); }
                            if (!dr.IsDBNull(TAG)) { obj.TAG = dr.GetString(TAG); }
                            if (!dr.IsDBNull(ACTIVO)) { obj.ACTIVO = dr.GetBoolean(ACTIVO); }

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
        public static void insert(TAGS_PRODUCTOS obj)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "INSERT INTO TAGS_PRODUCTOS (ID_PRODUCTO, TAG) VALUES (@ID_PRODUCTO, @TAG)";
                    cmd.Parameters.AddWithValue("@ID_PRODUCTO", obj.ID_PRODUCTO);
                    cmd.Parameters.AddWithValue("@TAG", obj.TAG);
                    cmd.Connection.Open();

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void delete(int pk)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "DELETE TAGS_PRODUCTOS WHERE ID = @ID";
                    cmd.Parameters.AddWithValue("@ID", pk);

                    cmd.Connection.Open();

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void updateEstado(int pk, int estado)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "UPDATE TAGS_PRODUCTOS SET ACTIVO = @ACTIVO WHERE ID = @ID";
                    cmd.Parameters.AddWithValue("@ID", pk);
                    cmd.Parameters.AddWithValue("@ACTIVO", estado);

                    cmd.Connection.Open();

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void update(TAGS_PRODUCTOS obj)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "UPDATE TAGS_PRODUCTOS SET TAG = @TAG WHERE ID = @ID";
                    cmd.Parameters.AddWithValue("@ID", obj.ID);
                    cmd.Parameters.AddWithValue("@TAG", obj.TAG);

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
