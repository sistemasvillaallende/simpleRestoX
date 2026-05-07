using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class PAGOS_X_FACTURA : DALBase
    {
        public int ID { get; set; }
        public DateTime FECHA { get; set; }
        public int USUARIO { get; set; }
        public int ID_FACTURA { get; set; }
        public int ID_PLAN_PAGO { get; set; }
        public Decimal MONTO { get; set; }

        public string MEDIO_PAGO { get; set; }
        public string PLAN_PAGO { get; set; }
        public int ID_TIPO_PAGO { get; set; }

        public int ID_PLANILLA { get; set; }
        public string NOMBRE { get; set; }
        public string DESCRIPCION { get; set; }

        public int CANT_CUOTAS { get; set; }
        public int ID_EMPRESA { get; set; }
        public int ID_SUCURSAL { get; set; }

        public PAGOS_X_FACTURA()
        {
            ID = 0;
            FECHA = DateTime.Now;
            USUARIO = 1;
            ID_FACTURA = 0;
            ID_PLAN_PAGO = 0;
            MONTO = 0;
            ID_EMPRESA = 0;
            ID_SUCURSAL = 0;
        }
        public static void insert(PAGOS_X_FACTURA obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("INSERT INTO PAGOS_X_FACTURA");
                sql.AppendLine("(FECHA,USUARIO,ID_FACTURA,ID_PLAN_PAGO,MONTO,ID_EMPRESA, ID_SUCURSAL)");
                sql.AppendLine("VALUES");
                sql.AppendLine("(@FECHA,@USUARIO,@ID_FACTURA,@ID_PLAN_PAGO,@MONTO, @ID_EMPRESA, @ID_SUCURSAL)");

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Connection.Open();
                    cmd.Parameters.AddWithValue("@FECHA", obj.FECHA);
                    cmd.Parameters.AddWithValue("@USUARIO", obj.USUARIO);
                    cmd.Parameters.AddWithValue("@ID_FACTURA", obj.ID_FACTURA);
                    cmd.Parameters.AddWithValue("@ID_PLAN_PAGO", obj.ID_PLAN_PAGO);
                    cmd.Parameters.AddWithValue("@MONTO", obj.MONTO);
                    cmd.Parameters.AddWithValue("@ID_EMPRESA", obj.ID_EMPRESA);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", obj.ID_SUCURSAL);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void LimpiarID_Planilla(PLANILLA_CAJA oPC, SqlConnection cn, SqlTransaction trx)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE PAGOS_X_FACTURA");
                sql.AppendLine("set ID_PLANILLA=0");
                sql.AppendLine("WHERE");
                sql.AppendLine("ID_PLANILLA=@id AND ID_EMPRESA=@ID_EMPRESA AND ID_SUCURSAL=@ID_SUCURSAL");

                //using (SqlConnection con = GetConnection())
                //{
                SqlCommand cmd = cn.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = sql.ToString();
                //cmd.Connection.Open();
                cmd.Transaction = trx;
                cmd.Parameters.AddWithValue("@id", oPC.ID_PLANILLA);
                cmd.Parameters.AddWithValue("@ID_EMPRESA", oPC.ID_EMPRESA);
                cmd.Parameters.AddWithValue("@ID_SUCURSAL", oPC.ID_SUCURSAL);
                cmd.ExecuteNonQuery();
                //}
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public static void LimpiarID_PlanillaScope(PLANILLA_CAJA oPC)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE PAGOS_X_FACTURA");
                sql.AppendLine("set ID_PLANILLA=0");
                sql.AppendLine("WHERE");
                sql.AppendLine("ID_PLANILLA=@id AND ID_EMPRESA=@ID_EMPRESA AND ID_SUCURSAL=@ID_SUCURSAL");

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Connection.Open();
                    cmd.Parameters.AddWithValue("@id", oPC.ID_PLANILLA);
                    cmd.Parameters.AddWithValue("@ID_EMPRESA", oPC.ID_EMPRESA);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", oPC.ID_SUCURSAL);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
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
                    if (!dr.IsDBNull(11)) { obj.ID_EMPRESA = dr.GetInt32(11); }
                    if (!dr.IsDBNull(11)) { obj.ID_SUCURSAL = dr.GetInt32(12); }
                    lst.Add(obj);
                }
            }
            return lst;
        }

        public static List<PAGOS_X_FACTURA> read(int idFactura, int id_empresa, int id_sucursal)
        {
            try
            {
                string sql = @"SELECT A.*, C.NOMBRE, B.DESCRIPCION, 
                                    C.ID_TIPO_PAGO, B.CANT_CUOTAS
                                FROM PAGOS_X_FACTURA A
                                INNER JOIN TB_PLANES_PAGO B ON A.ID_PLAN_PAGO=B.ID
                                INNER JOIN TB_MEDIOS_PAGO C ON C.ID=B.ID_TARJETA
                                WHERE ID_FACTURA=@ID_FACTURA AND
                                    a.id_empresa=@id_empresa AND
                                    a.id_sucursal=@id_sucursal";
                List<PAGOS_X_FACTURA> lst = new List<PAGOS_X_FACTURA>();
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID_FACTURA", idFactura);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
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

        //
    }
}
