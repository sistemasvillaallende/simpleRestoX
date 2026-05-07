using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DAL.WSPrint
{
    public class PAGOS_X_FACTURA : DALBase
    {
        public int ID { get; set; }
        public DateTime FECHA { get; set; }
        public int USUARIO { get; set; }
        public int ID_FACTURA { get; set; }
        public int ID_PLAN_PAGO { get; set; }
        public Decimal MONTO { get; set; }
        public int ID_PLANILLA { get; set; }
        public string NOMBRE { get; set; }
        public string DESCRIPCION { get; set; }
        public int ID_TIPO_PAGO { get; set; }
        public int CANT_CUOTAS { get; set; }

        public PAGOS_X_FACTURA()
        {
            ID = 0;
            FECHA = DateTime.Now;
            USUARIO = 1;
            ID_FACTURA = 0;
            ID_PLAN_PAGO = 0;
            MONTO = 0;
            CANT_CUOTAS = 0;
        }

        private static List<PAGOS_X_FACTURA> mapeo(SqlDataReader dr)
        {
            List<PAGOS_X_FACTURA> lst = new List<PAGOS_X_FACTURA>();
            PAGOS_X_FACTURA obj;
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    obj = new PAGOS_X_FACTURA();
                    if (!dr.IsDBNull(0)) { obj.ID = dr.GetInt32(0); }
                    if (!dr.IsDBNull(1)) { obj.FECHA = dr.GetDateTime(1); }
                    if (!dr.IsDBNull(2)) { obj.USUARIO = dr.GetInt32(2); }
                    if (!dr.IsDBNull(3)) { obj.ID_FACTURA = dr.GetInt32(3); }
                    if (!dr.IsDBNull(4)) { obj.ID_PLAN_PAGO = dr.GetInt32(4); }
                    if (!dr.IsDBNull(5)) { obj.MONTO = dr.GetDecimal(5); }
                    if (!dr.IsDBNull(6)) { obj.ID_PLANILLA = dr.GetInt32(6); }
                    if (!dr.IsDBNull(7)) { obj.NOMBRE = dr.GetString(7); }
                    if (!dr.IsDBNull(8)) { obj.DESCRIPCION = dr.GetString(8); }
                    if (!dr.IsDBNull(9)) { obj.ID_TIPO_PAGO = dr.GetInt32(9); }
                    if (!dr.IsDBNull(10)) { obj.CANT_CUOTAS = dr.GetInt32(10); }
                    lst.Add(obj);
                }
            }
            return lst;
        }
        public static List<PAGOS_X_FACTURA> read(int idFactura)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT A.*, C.NOMBRE, B.DESCRIPCION, C.ID_TIPO_PAGO, B.CANT_CUOTAS");
                sql.AppendLine("FROM PAGOS_X_FACTURA A");
                sql.AppendLine("INNER JOIN TB_PLANES_PAGO B ON A.ID_PLAN_PAGO=B.ID");
                sql.AppendLine("INNER JOIN TB_MEDIOS_PAGO C ON C.ID=B.ID_TARJETA");
                sql.AppendLine("WHERE ID_FACTURA=@ID_FACTURA");

                List<PAGOS_X_FACTURA> lst = new List<PAGOS_X_FACTURA>();
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID_FACTURA", idFactura);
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
    }
}
