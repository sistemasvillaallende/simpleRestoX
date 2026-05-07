using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class TAGS_X_COMANDA : DALBase
    {
        public int ID_DETALLE_COMANDA { get; set; }
        public int ID_TAG { get; set; }

        public string TAGS { get; set; }
        public int ID_EMPRESA { get; set; }
        public int ID_SUCURSAL { get; set; }

        public static List<TAGS_X_COMANDA> read(int idDetalleComanda, int id_empresa, int id_sucursal)
        {
            try
            {
                List<TAGS_X_COMANDA> lst = new List<TAGS_X_COMANDA>();
                TAGS_X_COMANDA obj;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT A.*, B.TAG FROM TAGS_X_COMANDA A " +
                        "INNER JOIN TAGS_PRODUCTOS B ON A.ID_TAG = B.ID " +
                        "WHERE ID_DETALLE_COMANDA = @ID_DETALLE_COMANDA " +
                        "AND B.ID_EMPRESA=@ID_EMPRESA AND B.ID_SUCURSAL=@ID_SUCURSAL";
                    cmd.Parameters.AddWithValue("@ID_DETALLE_COMANDA", idDetalleComanda);
                    cmd.Parameters.AddWithValue("@ID_EMPRESA", id_empresa);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", id_sucursal);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_DETALLE_COMANDA = dr.GetOrdinal("ID_DETALLE_COMANDA");
                        int ID_TAG = dr.GetOrdinal("ID_TAG");
                        int TAG = dr.GetOrdinal("TAG");

                        while (dr.Read())
                        {
                            obj = new TAGS_X_COMANDA();
                            if (!dr.IsDBNull(ID_DETALLE_COMANDA)) { obj.ID_DETALLE_COMANDA = dr.GetInt32(ID_DETALLE_COMANDA); }
                            if (!dr.IsDBNull(ID_TAG)) { obj.ID_TAG = dr.GetInt32(ID_TAG); }
                            if (!dr.IsDBNull(TAG)) { obj.TAGS = dr.GetString(TAG); }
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


        public static void insert(TAGS_X_COMANDA obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("INSERT INTO TAGS_X_COMANDA");
                sql.AppendLine("(ID_DETALLE_COMANDA,ID_TAG, ID_EMPRESA, ID_SUCURSAL)");
                sql.AppendLine("VALUES");
                sql.AppendLine("(@ID_DETALLE_COMANDA,@ID_TAG, @ID_EMPRESA, @ID_SUCURSAL)");

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID_DETALLE_COMANDA", obj.ID_DETALLE_COMANDA);
                    cmd.Parameters.AddWithValue("@ID_TAG", obj.ID_TAG);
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
        public static void delete(TAGS_X_COMANDA obj, int id_empresa, int id_sucursal)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("DELETE TAGS_X_COMANDA");
                sql.AppendLine("WHERE ID_DETALLE_COMANDA = @ID_DETALLE_COMANDA");
                sql.AppendLine("AND ID_TAG = @ID_TAG");
                sql.AppendLine("AND ID_EMPRESA=@ID_EMPRESA AND ID_SUCURSAL=@ID_SUCURSAL");

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID_DETALLE_COMANDA", obj.ID_DETALLE_COMANDA);
                    cmd.Parameters.AddWithValue("@ID_TAG", obj.ID_TAG);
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
        public static void delete(int idDetalleComanda, int id_empresa, int id_sucursal)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("DELETE TAGS_X_COMANDA");
                sql.AppendLine("WHERE ID_DETALLE_COMANDA = @ID_DETALLE_COMANDA");
                sql.AppendLine("AND ID_EMPRESA=@ID_EMPRESA AND ID_SUCURSAL=@ID_SUCURSAL");

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID_DETALLE_COMANDA", idDetalleComanda);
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
    }
}
