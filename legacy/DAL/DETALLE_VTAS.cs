using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DETALLE_VTAS : DALBase
    {
        public int ID_VENTA { get; set; }
        public int ID_PRODUCTO { get; set; }
        public int CANTIDAD { get; set; }
        public string COMENTARIO { get; set; }
        public decimal IMPORTE { get; set; }
        public int id_empresa { get; set; }
        public int id_sucursal { get; set; }

        public string NOMBRE_PRODUCTO { get; set; }

        public DETALLE_VTAS()
        {
            ID_VENTA = 0;
            ID_PRODUCTO = 0;
            CANTIDAD = 0;
            COMENTARIO = string.Empty;
            IMPORTE = 0;
            NOMBRE_PRODUCTO = string.Empty;
            id_empresa = 0;
            id_sucursal = 0;
        }
        public static void insertDetalle_vtas(DETALLE_VTAS obj)
        {
            StringBuilder strSQL = new StringBuilder();

            strSQL.AppendLine("INSERT INTO DETALLE_VTAS ");
            strSQL.AppendLine("(id_venta,id_producto,cantidad,comentario,importe, id_empresa, id_sucursal)");
            strSQL.AppendLine("VALUES");
            strSQL.AppendLine("(@id_venta,@id_producto,@cantidad,@comentario,@importe,@id_empresa, @id_sucursal)");
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@id_venta", obj.ID_VENTA);
                    cmd.Parameters.AddWithValue("@id_producto", obj.ID_PRODUCTO);
                    cmd.Parameters.AddWithValue("@cantidad", obj.CANTIDAD);
                    cmd.Parameters.AddWithValue("@comentario", obj.COMENTARIO);
                    cmd.Parameters.AddWithValue("@importe", obj.IMPORTE);
                    cmd.Parameters.AddWithValue("@id_empresa", obj.id_empresa);
                    cmd.Parameters.AddWithValue("@id_sucursal", obj.id_sucursal);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public static void insertDetalle_vtas(List<DETALLE_VTAS> lstDetalle_vta, SqlConnection cn, SqlTransaction trx, int idVta)
        {
            StringBuilder strSQL = new StringBuilder();
            SqlCommand cmd = new SqlCommand();
            strSQL.AppendLine("INSERT INTO DETALLE_VTAS ");
            strSQL.AppendLine("(id_venta,id_producto,cantidad,comentario,importe, id_empresa, id_sucursal)");
            strSQL.AppendLine("VALUES");
            strSQL.AppendLine("(@id_venta,@id_producto,@cantidad,@comentario,@importe, @id_empresa, @id_sucursal)");
            try
            {
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = strSQL.ToString();
                cmd.Parameters.AddWithValue("@id_venta", 0);
                cmd.Parameters.AddWithValue("@id_producto", 0);
                cmd.Parameters.AddWithValue("@cantidad", 0);
                cmd.Parameters.AddWithValue("@comentario", string.Empty);
                cmd.Parameters.AddWithValue("@importe", 0);
                cmd.Parameters.AddWithValue("@id_empresa", 0);
                cmd.Parameters.AddWithValue("@id_sucursal", 0);

                cmd.Connection = cn;
                cmd.Transaction = trx;
                foreach (var item in lstDetalle_vta)
                {
                    cmd.Parameters["@id_venta"].Value = idVta;
                    cmd.Parameters["@id_producto"].Value = item.ID_PRODUCTO;
                    cmd.Parameters["@cantidad"].Value = item.CANTIDAD;
                    cmd.Parameters["@comentario"].Value = item.COMENTARIO;
                    cmd.Parameters["@importe"].Value = item.IMPORTE;
                    cmd.Parameters["@id_empresa"].Value = item.id_empresa;
                    cmd.Parameters["@id_sucursal"].Value = item.id_sucursal;
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                cmd = null;
            }

        }
        public static DataSet GetData(int idVenta, int id_empresa, int id_sucursal)
        {
            string strSQL = @"SELECT A.*, B.NOMBRE 
                            FROM DETALLE_VTAS A 
                            INNER JOIN PRODUCTOS B ON A.ID_PRODUCTO = B.ID AND
                                a.id_empresa=b.id_empresa AND
                                a.id_sucursal=b.id_sucural
                            WHERE a.ID_VENTA = @ID AND
                            a.id_empresa=@nro_empresa AND
                            a.id_sucursal=@nro_sucursal";
            using (SqlConnection con = GetConnection())
            {
                using (SqlDataAdapter sda = new SqlDataAdapter())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@ID", idVenta);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);

                    cmd.CommandTimeout = 90000;
                    cmd.Connection.Open();
                    sda.SelectCommand = cmd;
                    using (DataSet ds = new DataSet())
                    {
                        sda.Fill(ds);
                        return ds;
                    }
                }
            }
        }
        public static List<DETALLE_VTAS> getByVta(int idVenta, int id_empresa, int id_sucursal)
        {
            try
            {
                List<DETALLE_VTAS> lst = new List<DETALLE_VTAS>();
                DETALLE_VTAS obj;
                string strSQL = @"SELECT A.*, B.NOMBRE 
                                  FROM DETALLE_VTAS A INNER 
                                  JOIN PRODUCTOS B ON A.ID_PRODUCTO = B.ID AND
                                    a.id_empresa=b.id_empresa AND
                                    a.id_sucursal=b.id_sucursal
                                  WHERE ID_VENTA = @ID AND
                                    a.id_empresa=@id_empresa AND
                                    a.id_sucursal=@id_sucursal";
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@ID", idVenta);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.CommandTimeout = 90000;
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_VENTA = dr.GetOrdinal("ID_VENTA");
                        int ID_PRODUCTO = dr.GetOrdinal("ID_PRODUCTO");
                        int CANTIDAD = dr.GetOrdinal("CANTIDAD");
                        int COMENTARIO = dr.GetOrdinal("COMENTARIO");
                        int IMPORTE = dr.GetOrdinal("IMPORTE");
                        int NOMBRE_PRODUCTO = dr.GetOrdinal("NOMBRE");


                        while (dr.Read())
                        {
                            obj = new DETALLE_VTAS();
                            if (!dr.IsDBNull(ID_VENTA)) { obj.ID_VENTA = dr.GetInt32(ID_VENTA); }
                            if (!dr.IsDBNull(ID_PRODUCTO)) { obj.ID_PRODUCTO = dr.GetInt32(ID_PRODUCTO); }
                            if (!dr.IsDBNull(CANTIDAD)) { obj.CANTIDAD = dr.GetInt32(CANTIDAD); }
                            if (!dr.IsDBNull(COMENTARIO)) { obj.COMENTARIO = dr.GetString(COMENTARIO); }
                            if (!dr.IsDBNull(IMPORTE)) { obj.IMPORTE = dr.GetDecimal(IMPORTE); }
                            if (!dr.IsDBNull(NOMBRE_PRODUCTO)) { obj.NOMBRE_PRODUCTO = dr.GetString(NOMBRE_PRODUCTO); }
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



    }
}
