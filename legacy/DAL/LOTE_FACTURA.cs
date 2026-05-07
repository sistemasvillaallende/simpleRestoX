using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DAL
{
    public class LOTE_FACTURA : DALBase
    {
        public int ID { get; set; }
        public int ID_FACTURA { get; set; }
        public int USUARIO_ENVIA { get; set; }
        public DateTime FECHA_ENVIA { get; set; }
        public int USUARIO_IMPRIME { get; set; }
        public DateTime FECHA_IMPRIME { get; set; }
        public int ESTADO { get; set; }
        public bool PAGO { get; set; }
        public int id_empresa { get; set; }
        public int id_sucursal { get; set; }

        public LOTE_FACTURA()
        {
            ID = 0;
            ID_FACTURA = 0;
            USUARIO_ENVIA = 0;
            FECHA_ENVIA = DateTime.Now;
            USUARIO_IMPRIME = 0;
            FECHA_IMPRIME = DateTime.Now;
            ESTADO = 0;
            PAGO = false;
            id_empresa = 0;
            id_sucursal = 0;
        }

        private static List<LOTE_FACTURA> mapeo(SqlDataReader dr)
        {
            List<LOTE_FACTURA> lst = new List<LOTE_FACTURA>();
            LOTE_FACTURA obj;
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    obj = new LOTE_FACTURA();
                    if (!dr.IsDBNull(0)) { obj.ID = dr.GetInt32(0); }
                    if (!dr.IsDBNull(1)) { obj.ID_FACTURA = dr.GetInt32(1); }
                    if (!dr.IsDBNull(2)) { obj.USUARIO_ENVIA = dr.GetInt32(2); }
                    if (!dr.IsDBNull(3)) { obj.FECHA_ENVIA = dr.GetDateTime(3); }
                    if (!dr.IsDBNull(4)) { obj.USUARIO_IMPRIME = dr.GetInt32(4); }
                    if (!dr.IsDBNull(5)) { obj.FECHA_IMPRIME = dr.GetDateTime(5); }
                    if (!dr.IsDBNull(6)) { obj.ESTADO = dr.GetInt32(6); }
                    if (!dr.IsDBNull(7)) { obj.PAGO = dr.GetBoolean(7); }
                    if (!dr.IsDBNull(8)) { obj.id_empresa = dr.GetInt32(8); }
                    if (!dr.IsDBNull(9)) { obj.id_sucursal = dr.GetInt32(9); }

                    lst.Add(obj);
                }
            }
            return lst;
        }

        public static List<LOTE_FACTURA> read()
        {
            try
            {
                List<LOTE_FACTURA> lst = new List<LOTE_FACTURA>();
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT *FROM LOTE_FACTURA";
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

        public static LOTE_FACTURA getByPk(int ID, int id_empresa, int id_sucursal)
        {
            try
            {
                string sql = @"SELECT *
                                FROM LOTE_FACTURA
                               WHERE
                                ID = @ID AND
                                id_empresa=@id_empresa AND
                                id_sucursal=@id_sucursal";
                LOTE_FACTURA obj = null;
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID", ID);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Connection.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    List<LOTE_FACTURA> lst = mapeo(dr);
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

        public static int insert(LOTE_FACTURA obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("INSERT INTO LOTE_FACTURA(");
                sql.AppendLine("ID_FACTURA");
                sql.AppendLine(", USUARIO_ENVIA");
                sql.AppendLine(", FECHA_ENVIA");
                sql.AppendLine(", USUARIO_IMPRIME");
                sql.AppendLine(", FECHA_IMPRIME");
                sql.AppendLine(", ESTADO");
                sql.AppendLine(", PAGO");
                sql.AppendLine(", id_empresa");
                sql.AppendLine(", id_sucursal");
                sql.AppendLine(")");
                sql.AppendLine("VALUES");
                sql.AppendLine("(");
                sql.AppendLine("@ID_FACTURA");
                sql.AppendLine(", @USUARIO_ENVIA");
                sql.AppendLine(", @FECHA_ENVIA");
                sql.AppendLine(", @USUARIO_IMPRIME");
                sql.AppendLine(", @FECHA_IMPRIME");
                sql.AppendLine(", @ESTADO");
                sql.AppendLine(", @PAGO");
                sql.AppendLine(", @id_empresa");
                sql.AppendLine(", @id_sucursal");
                sql.AppendLine(")");
                sql.AppendLine("SELECT SCOPE_IDENTITY()");
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID_FACTURA", obj.ID_FACTURA);
                    cmd.Parameters.AddWithValue("@USUARIO_ENVIA", obj.USUARIO_ENVIA);
                    cmd.Parameters.AddWithValue("@FECHA_ENVIA", obj.FECHA_ENVIA);
                    cmd.Parameters.AddWithValue("@USUARIO_IMPRIME", obj.USUARIO_IMPRIME);
                    cmd.Parameters.AddWithValue("@FECHA_IMPRIME", obj.FECHA_IMPRIME);
                    cmd.Parameters.AddWithValue("@ESTADO", obj.ESTADO);
                    cmd.Parameters.AddWithValue("@PAGO", obj.PAGO);
                    cmd.Parameters.AddWithValue("@id_empresa", obj.id_empresa);
                    cmd.Parameters.AddWithValue("@id_sucursal", obj.id_sucursal);

                    cmd.Connection.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void update(LOTE_FACTURA obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE LOTE_FACTURA SET");
                sql.AppendLine("USUARIO_IMPRIME=@USUARIO_IMPRIME");
                sql.AppendLine(", FECHA_IMPRIME=@FECHA_IMPRIME");
                sql.AppendLine(", ESTADO=@ESTADO");
                sql.AppendLine("WHERE");
                sql.AppendLine("ID=@ID");
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID", obj.ID);
                    cmd.Parameters.AddWithValue("@USUARIO_IMPRIME", obj.USUARIO_IMPRIME);
                    cmd.Parameters.AddWithValue("@FECHA_IMPRIME", obj.FECHA_IMPRIME);
                    cmd.Parameters.AddWithValue("@ESTADO", obj.ESTADO);

                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void delete(LOTE_FACTURA obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("DELETE  LOTE_FACTURA ");
                sql.AppendLine("WHERE");
                sql.AppendLine("ID=@ID");
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID", obj.ID);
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

