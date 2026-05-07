using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class TB_PAGOS_X_FACTURA:DALBase
    {
        public int ID { get; set; }
        public DateTime FECHA { get; set; }
        public string CLIENTE { get; set; }
        public decimal MONTO { get; set; }
        public decimal COBRADO { get; set; }
        public decimal PENDIENTE { get; set; }
        public bool PAGADO { get; set; }

        public TB_PAGOS_X_FACTURA()
        {
            ID = 0;
            FECHA = DateTime.Now;
            CLIENTE = string.Empty;
            MONTO = 0;
            COBRADO = 0;
            PENDIENTE = 0;
            PAGADO = false;
        }
        public static TB_PAGOS_X_FACTURA getByPk(int id)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT A.ID_VENTA, A.FECHA_VENTA, C.APELLIDO + ', ' + C.NOMBRE CLIENTE, A.IMPORTE_TOTAL,");
                sql.AppendLine("SUM(ISNULL(B.MONTO,0)) COBRADO,");
                sql.AppendLine("(A.IMPORTE_TOTAL - SUM(ISNULL(B.MONTO,0))) PENDIENTE, A.PAGADO");
                sql.AppendLine("FROM VENTAS A");
                sql.AppendLine("LEFT JOIN PAGOS_X_FACTURA B ON A.ID_VENTA = B.ID_FACTURA");
                sql.AppendLine("INNER JOIN CLIENTES C ON A.ID_CLIENTE = C.ID");
                sql.AppendLine("WHERE A.ID_VENTA = @ID");
                sql.AppendLine("GROUP BY A.ID_VENTA, A.FECHA_VENTA, C.APELLIDO + ', ' + C.NOMBRE, A.IMPORTE_TOTAL, A.PAGADO");

                TB_PAGOS_X_FACTURA obj = new TB_PAGOS_X_FACTURA();

                using (SqlConnection conn = GetConnection())
                {
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = System.Data.CommandType.Text;
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.CommandText = sql.ToString();

                    cmd.Connection.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        int ID = dr.GetOrdinal("ID_VENTA");
                        int FECHA = dr.GetOrdinal("FECHA_VENTA");
                        int CLIENTE = dr.GetOrdinal("CLIENTE");
                        int MONTO = dr.GetOrdinal("IMPORTE_TOTAL");
                        int COBRADO = dr.GetOrdinal("COBRADO");
                        int PENDIENTE = dr.GetOrdinal("PENDIENTE");
                        int PAGADO = dr.GetOrdinal("PAGADO");

                        while (dr.Read())
                        {
                            obj = new TB_PAGOS_X_FACTURA();
                            if (!dr.IsDBNull(ID)) obj.ID = dr.GetInt32(ID);
                            if (!dr.IsDBNull(FECHA)) obj.FECHA = dr.GetDateTime(FECHA);
                            if (!dr.IsDBNull(CLIENTE)) obj.CLIENTE = dr.GetString(CLIENTE);
                            if (!dr.IsDBNull(MONTO)) obj.MONTO = dr.GetDecimal(MONTO);
                            if (!dr.IsDBNull(COBRADO)) obj.COBRADO = dr.GetDecimal(COBRADO);
                            if (!dr.IsDBNull(PENDIENTE)) obj.PENDIENTE = dr.GetDecimal(PENDIENTE);
                            if (!dr.IsDBNull(PAGADO)) obj.PAGADO = dr.GetBoolean(PAGADO);
                        }
                    }
                    return obj;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static List<TB_PAGOS_X_FACTURA> read()
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT A.ID, A.FECHA, C.APELLIDO + ', ' + C.NOMBRE CLIENTE, A.MONTO,");
                sql.AppendLine("SUM(ISNULL(B.MONTO,0)) COBRADO,");
                sql.AppendLine("(A.MONTO - SUM(ISNULL(B.MONTO,0))) PENDIENTE, A.PAGADO");
                sql.AppendLine("FROM TB_FACTURA_VENTA A");
                sql.AppendLine("LEFT JOIN PAGOS_X_FACTURA B ON A.ID = B.ID_FACTURA");
                sql.AppendLine("INNER JOIN TBL_CLIENTES C ON A.ID_CLIENTE = C.ID");
                sql.AppendLine("GROUP BY A.ID, A.FECHA, C.APELLIDO + ', ' + C.NOMBRE, A.MONTO, A.PAGADO");

                TB_PAGOS_X_FACTURA obj = null;
                List<TB_PAGOS_X_FACTURA> lst = new List<TB_PAGOS_X_FACTURA>();
                using (SqlConnection conn = GetConnection())
                {
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = System.Data.CommandType.Text;
                    cmd.CommandText = sql.ToString();

                    cmd.Connection.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        int ID = dr.GetOrdinal("ID");
                        int FECHA = dr.GetOrdinal("FECHA");
                        int CLIENTE = dr.GetOrdinal("CLIENTE");
                        int MONTO = dr.GetOrdinal("MONTO");
                        int COBRADO = dr.GetOrdinal("COBRADO");
                        int PENDIENTE = dr.GetOrdinal("PENDIENTE");
                        int PAGADO = dr.GetOrdinal("PAGADO");

                        while (dr.Read())
                        {
                            obj = new TB_PAGOS_X_FACTURA();
                            if (!dr.IsDBNull(ID)) obj.ID = dr.GetInt32(ID);
                            if (!dr.IsDBNull(FECHA)) obj.FECHA = dr.GetDateTime(FECHA);
                            if (!dr.IsDBNull(CLIENTE)) obj.CLIENTE = dr.GetString(CLIENTE);
                            if (!dr.IsDBNull(MONTO)) obj.MONTO = dr.GetDecimal(MONTO);
                            if (!dr.IsDBNull(COBRADO)) obj.COBRADO = dr.GetDecimal(COBRADO);
                            if (!dr.IsDBNull(PENDIENTE)) obj.PENDIENTE = dr.GetDecimal(PENDIENTE);
                            if (!dr.IsDBNull(PAGADO)) obj.PAGADO = dr.GetBoolean(PAGADO);
                            lst.Add(obj);
                        }
                    }
                    return lst;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void insert(PAGOS_X_FACTURA obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("INSERT INTO PAGOS_X_FACTURA");
                sql.AppendLine("(FECHA,USUARIO,ID_FACTURA,ID_PLAN_PAGO,MONTO)");
                sql.AppendLine("VALUES");
                sql.AppendLine("(@FECHA,@USUARIO,@ID_FACTURA,@ID_PLAN_PAGO,@MONTO)");

                using (SqlConnection conn = GetConnection())
                {
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = System.Data.CommandType.Text;
                    cmd.Parameters.AddWithValue("@FECHA", obj.FECHA);
                    cmd.Parameters.AddWithValue("@USUARIO", obj.USUARIO);
                    cmd.Parameters.AddWithValue("@ID_FACTURA", obj.ID_FACTURA);
                    cmd.Parameters.AddWithValue("@ID_PLAN_PAGO", obj.ID_PLAN_PAGO);
                    cmd.Parameters.AddWithValue("@MONTO", obj.MONTO);
;
                    cmd.CommandText = sql.ToString();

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
