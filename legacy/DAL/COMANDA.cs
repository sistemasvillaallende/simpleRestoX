using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity;

namespace DAL
{
    public class COMANDA : DALBase
    {
        public int ID { get; set; }
        public DateTime FECHA_APERTURA { get; set; }
        public int USUARIO_APERTURA { get; set; }
        public int ID_MESA { get; set; }
        public int ID_CLIENTE { get; set; }
        public DateTime FECHA_CIERRE { get; set; }
        public int USUARIO_CIERRE { get; set; }
        public int ESTADO { get; set; }
        public int CANT_PERSONAS { get; set; }
        public string OBS { get; set; }
        public int ID_EMPRESA { get; set; }
        public int ID_SUCURSAL { get; set; }

        public COMANDA()
        {
            ID = 0;
            FECHA_APERTURA = DateTime.Now;
            USUARIO_APERTURA = 0;
            ID_MESA = 0;
            ID_CLIENTE = 0;
            FECHA_CIERRE = DateTime.Now;
            USUARIO_CIERRE = 0;
            ESTADO = 0;
            CANT_PERSONAS = 0;
            OBS = string.Empty;
            ID_EMPRESA = 0;
            ID_SUCURSAL = 0;
        }
        public static int insert(COMANDA obj)
        {

            try
            {
                StringBuilder SQL = new StringBuilder();
                SQL.AppendLine("INSERT INTO COMANDA");
                SQL.AppendLine("(FECHA_APERTURA,USUARIO_APERTURA,ID_MESA,ID_CLIENTE,ESTADO,CANT_PERSONAS,OBS,ID_EMPRESA, ID_SUCURSAL)");
                SQL.AppendLine("VALUES");
                SQL.AppendLine("(@FECHA_APERTURA,@USUARIO_APERTURA,@ID_MESA,@ID_CLIENTE,1,@CANT_PERSONAS,@OBS,@ID_EMPRESA, @ID_SUCURSAL)");
                SQL.AppendLine(";SELECT SCOPE_IDENTITY();");

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = SQL.ToString();
                    cmd.Parameters.AddWithValue("@FECHA_APERTURA", obj.FECHA_APERTURA);
                    cmd.Parameters.AddWithValue("@USUARIO_APERTURA", obj.USUARIO_APERTURA);
                    cmd.Parameters.AddWithValue("@ID_MESA", obj.ID_MESA);
                    cmd.Parameters.AddWithValue("@ID_CLIENTE", obj.ID_CLIENTE);
                    cmd.Parameters.AddWithValue("@CANT_PERSONAS", obj.CANT_PERSONAS);
                    cmd.Parameters.AddWithValue("@OBS", obj.OBS);
                    cmd.Parameters.AddWithValue("@ID_EMPRESA", obj.ID_EMPRESA);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", obj.ID_SUCURSAL);

                    cmd.Connection.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static int delete(int id, int id_mesa, int id_empresa, int id_sucursal)
        {
            try
            {
                StringBuilder SQL = new StringBuilder();
                SQL.AppendLine("DELETE COMANDA WHERE ID = @ID AND id_mesa=@id_mesa AND id_empresa=@id_empresa AND id_sucursal=@id_sucursal");

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = SQL.ToString();

                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@ID_EMPRESA", id_empresa);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", id_sucursal);
                    cmd.Connection.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static COMANDA getByPk(int id, int id_empresa, int id_sucursal)
        {
            try
            {
                COMANDA obj = new COMANDA();

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT * FROM COMANDA WHERE ID=@ID AND id_empresa=@id_empresa AND id_sucursal=@id_sucursal";
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@ID_EMPRESA", id_empresa);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", id_sucursal);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID = dr.GetOrdinal("ID");
                        int FECHA_APERTURA = dr.GetOrdinal("FECHA_APERTURA");
                        int USUARIO_APERTURA = dr.GetOrdinal("USUARIO_APERTURA");
                        int ID_MESA = dr.GetOrdinal("ID_MESA");
                        int ID_CLIENTE = dr.GetOrdinal("ID_CLIENTE");
                        int FECHA_CIERRE = dr.GetOrdinal("FECHA_CIERRE");
                        int USUARIO_CIERRE = dr.GetOrdinal("USUARIO_CIERRE");
                        int ESTADO = dr.GetOrdinal("ESTADO");
                        int CANT_PERSONAS = dr.GetOrdinal("CANT_PERSONAS");
                        int OBS = dr.GetOrdinal("OBS");
                        int ID_EMPRESA = dr.GetOrdinal("ID_EMPRESA");
                        int ID_SUCURSAL = dr.GetOrdinal("ID_SUCURSAL");

                        while (dr.Read())
                        {
                            obj = new COMANDA();
                            if (!dr.IsDBNull(ID)) { obj.ID = dr.GetInt32(ID); }
                            if (!dr.IsDBNull(FECHA_APERTURA)) { obj.FECHA_APERTURA = dr.GetDateTime(FECHA_APERTURA); }
                            if (!dr.IsDBNull(USUARIO_APERTURA)) { obj.USUARIO_APERTURA = dr.GetInt32(USUARIO_APERTURA); }
                            if (!dr.IsDBNull(ID_MESA)) { obj.ID_MESA = dr.GetInt32(ID_MESA); }
                            if (!dr.IsDBNull(ID_CLIENTE)) { obj.ID_CLIENTE = dr.GetInt32(ID_CLIENTE); }
                            if (!dr.IsDBNull(FECHA_CIERRE)) { obj.FECHA_CIERRE = dr.GetDateTime(FECHA_CIERRE); }
                            if (!dr.IsDBNull(USUARIO_CIERRE)) { obj.USUARIO_CIERRE = dr.GetInt32(USUARIO_CIERRE); }
                            if (!dr.IsDBNull(ESTADO)) { obj.ESTADO = dr.GetInt32(ESTADO); }
                            if (!dr.IsDBNull(CANT_PERSONAS)) { obj.CANT_PERSONAS = dr.GetInt32(CANT_PERSONAS); }
                            if (!dr.IsDBNull(OBS))
                            {
                                obj.OBS = dr.GetString(OBS);
                            }
                            if (!dr.IsDBNull(ID_EMPRESA)) { obj.ID_EMPRESA = dr.GetInt32(ID_EMPRESA); }
                            if (!dr.IsDBNull(ID_SUCURSAL)) { obj.ID_SUCURSAL = dr.GetInt32(ID_SUCURSAL); }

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
        public static int updateEstado(int id, int usuario, int estado, int id_empresa, int id_sucursal)
        {

            try
            {
                StringBuilder SQL = new StringBuilder();
                SQL.AppendLine("UPDATE COMANDA");
                SQL.AppendLine("SET FECHA_CIERRE=GETDATE(), USUARIO_CIERRE=@USUARIO_CIERRE, ESTADO=@ESTADO");
                SQL.AppendLine("WHERE ID=@ID AND id_empresa=@id_empresa AND id_sucursal=@id_sucursal");

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = SQL.ToString();
                    cmd.Parameters.AddWithValue("@USUARIO_CIERRE", usuario);
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@ESTADO", estado);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Connection.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static int updateEstado(int id, int estado)
        {

            try
            {
                StringBuilder SQL = new StringBuilder();
                SQL.AppendLine("UPDATE COMANDA");
                SQL.AppendLine("SET ESTADO=@ESTADO");
                SQL.AppendLine("WHERE ID=@ID");

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = SQL.ToString();
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@ESTADO", estado);
                    cmd.Connection.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static string InformeComandasXmlDateTime(DateTime fecha_desde,
            DateTime fecha_hasta, out Resultado oResultado, int idSucursal)
        {
            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            string strXML = "";
            List<Entity.InformeVenta> lstInforme = new List<Entity.InformeVenta>();
            strSQL.AppendLine("set dateformat dmy;");
            strSQL.AppendLine("select");
            strSQL.AppendLine("c.id as comanda, ");
            strSQL.AppendLine("d.id_venta,");
            strSQL.AppendLine("convert(varchar,c.fecha_apertura,103) + ' ' + convert(varchar,c.fecha_apertura,108) as fecha_apertura,");
            strSQL.AppendLine("u.USUARIO as usuario_apertura,");
            strSQL.AppendLine("s.NOMBRE as salon,");
            strSQL.AppendLine("m.numero_mesa,");
            strSQL.AppendLine("convert(varchar,c.fecha_cierre,103) + ' ' + convert(varchar,c.fecha_cierre,108) as fecha_cierre,");
            strSQL.AppendLine("uu.USUARIO as usuario_cierre,");
            strSQL.AppendLine("c.estado,");
            //strSQL.AppendLine("(select sum(d.precio)");
            //strSQL.AppendLine("from DETALLE_COMANDA d");
            //strSQL.AppendLine("where d.ID_COMANDA = c.ID) as importe_total");
            strSQL.AppendLine("convert(decimal, d.IMPORTE_TOTAL) as importe_total");
            strSQL.AppendLine("from COMANDA c");
            strSQL.AppendLine("join USUARIOS u on");
            strSQL.AppendLine("c.USUARIO_APERTURA = u.ID");
            strSQL.AppendLine("join MESAS m on");
            strSQL.AppendLine("c.ID_MESA = m.ID_MESA");
            strSQL.AppendLine("join SALONES s on");
            strSQL.AppendLine("m.ID_SALON = s.ID");
            strSQL.AppendLine("join USUARIOS uu on");
            strSQL.AppendLine("c.USUARIO_CIERRE = uu.ID");
            strSQL.AppendLine("join VENTAS d on");
            strSQL.AppendLine("d.ID_COMANDA = c.ID and");
            strSQL.AppendLine("d.PAGADO is not null");
            strSQL.AppendLine("WHERE");
            //strSQL.AppendLine("WHERE(SELECT DISTINCT ID_PLANILLA FROM PAGOS_X_FACTURA X WHERE d.ID_VENTA = X.ID_FACTURA) = @idPlanilla");
            strSQL.AppendLine(" (c.fecha_apertura between @desde AND Dateadd(day, 1, @hasta) AND s.ID_SUCURSAL=@ID_SUCURSAL)");
            strSQL.AppendLine("ORDER By c.id desc");

            using (SqlConnection cn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    SqlDataReader reader = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@desde", fecha_desde);
                    cmd.Parameters.AddWithValue("@hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", idSucursal);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        strXML = DAL.DBHelper.GetXML("Comandas", "Comanda", reader, 0, 0);
                    }
                    else
                    {
                        strXML = "<Comandas/>";
                    }
                    reader.Close();
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error in query!" + e.ToString());
                    throw e;
                }
                finally
                { cmd = null; }
            }
            oResultado = TotalesComandaDatetime(fecha_desde, fecha_hasta, idSucursal);
            return strXML;

        }
        public static string InformeComandasXmlByIdPlanilla(string id_planilla,
            out Resultado oResultado, int idSucursal)
        {
            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            string strXML = "";
            List<Entity.InformeVenta> lstInforme = new List<Entity.InformeVenta>();
            strSQL.AppendLine("set dateformat dmy;");
            strSQL.AppendLine("select");
            strSQL.AppendLine("c.id as comanda, ");
            strSQL.AppendLine("d.id_venta,");
            strSQL.AppendLine("convert(varchar,c.fecha_apertura,103) + ' ' + convert(varchar,c.fecha_apertura,108) as fecha_apertura,");
            strSQL.AppendLine("u.USUARIO as usuario_apertura,");
            strSQL.AppendLine("s.NOMBRE as salon,");
            strSQL.AppendLine("m.numero_mesa,");
            strSQL.AppendLine("convert(varchar,c.fecha_cierre,103) + ' ' + convert(varchar,c.fecha_cierre,108) as fecha_cierre,");
            strSQL.AppendLine("uu.USUARIO as usuario_cierre,");
            strSQL.AppendLine("c.estado,");
            //strSQL.AppendLine("(select sum(d.precio)");
            //strSQL.AppendLine("from DETALLE_COMANDA d");
            //strSQL.AppendLine("where d.ID_COMANDA = c.ID) as importe_total");
            strSQL.AppendLine("convert(decimal, d.IMPORTE_TOTAL) as importe_total");
            strSQL.AppendLine("from COMANDA c");
            strSQL.AppendLine("join USUARIOS u on");
            strSQL.AppendLine("c.USUARIO_APERTURA = u.ID");
            strSQL.AppendLine("join MESAS m on");
            strSQL.AppendLine("c.ID_MESA = m.ID_MESA");
            strSQL.AppendLine("join SALONES s on");
            strSQL.AppendLine("m.ID_SALON = s.ID");
            strSQL.AppendLine("join USUARIOS uu on");
            strSQL.AppendLine("c.USUARIO_CIERRE = uu.ID");
            strSQL.AppendLine("join VENTAS d on");
            strSQL.AppendLine("d.ID_COMANDA = c.ID and");
            strSQL.AppendLine("d.PAGADO is not null");
            //strSQL.AppendLine("WHERE");
            strSQL.AppendLine("WHERE (SELECT DISTINCT ID_PLANILLA FROM PAGOS_X_FACTURA X WHERE d.ID_VENTA = X.ID_FACTURA) = @idPlanilla");
            strSQL.AppendLine("AND s.ID_SUCURSAL=@ID_SUCURSAL");
            strSQL.AppendLine("ORDER By c.id desc");

            using (SqlConnection cn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    SqlDataReader reader = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    //cmd.Parameters.AddWithValue("@desde", fecha_desde);
                    //cmd.Parameters.AddWithValue("@hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@idPlanilla", id_planilla);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", idSucursal);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        strXML = DAL.DBHelper.GetXML("Comandas", "Comanda", reader, 0, 0);
                    }
                    else
                    {
                        strXML = "<Comandas/>";
                    }
                    reader.Close();
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error in query!" + e.ToString());
                    throw e;
                }
                finally
                { cmd = null; }
            }
            oResultado = TotalesComandaByIdPlanilla(id_planilla, idSucursal);
            return strXML;

        }
        public static string getComandasByPlanilla(int idPlanilla, int idSucursal)
        {
            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            string strXML = "";
            List<Entity.InformeVenta> lstInforme = new List<Entity.InformeVenta>();
            strSQL.AppendLine("set dateformat dmy;");
            strSQL.AppendLine("select");
            strSQL.AppendLine("c.id as comanda, ");
            strSQL.AppendLine("d.id_venta,");
            strSQL.AppendLine("convert(varchar,c.fecha_apertura,103) + ' ' + convert(varchar,c.fecha_apertura,108) as fecha_apertura,");
            strSQL.AppendLine("u.USUARIO as usuario_apertura,");
            strSQL.AppendLine("s.NOMBRE as salon,");
            strSQL.AppendLine("m.numero_mesa,");
            strSQL.AppendLine("convert(varchar,c.fecha_cierre,103) + ' ' + convert(varchar,c.fecha_cierre,108) as fecha_cierre,");
            strSQL.AppendLine("uu.USUARIO as usuario_cierre,");
            strSQL.AppendLine("c.estado,");
            //strSQL.AppendLine("(select sum(d.precio)");
            //strSQL.AppendLine("from DETALLE_COMANDA d");
            //strSQL.AppendLine("where d.ID_COMANDA = c.ID) as importe_total");
            strSQL.AppendLine("convert(decimal, d.IMPORTE_TOTAL) as importe_total");
            strSQL.AppendLine("from COMANDA c");
            strSQL.AppendLine("join USUARIOS u on");
            strSQL.AppendLine("c.USUARIO_APERTURA = u.ID");
            strSQL.AppendLine("join MESAS m on");
            strSQL.AppendLine("c.ID_MESA = m.ID_MESA");
            strSQL.AppendLine("join SALONES s on");
            strSQL.AppendLine("m.ID_SALON = s.ID");
            strSQL.AppendLine("join USUARIOS uu on");
            strSQL.AppendLine("c.USUARIO_CIERRE = uu.ID");
            strSQL.AppendLine("join VENTAS d on");
            strSQL.AppendLine("d.ID_COMANDA = c.ID and");
            strSQL.AppendLine("d.PAGADO is not null");
            //strSQL.AppendLine("WHERE");
            strSQL.AppendLine("WHERE(SELECT DISTINCT ID_PLANILLA FROM PAGOS_X_FACTURA X WHERE d.ID_VENTA = X.ID_FACTURA) = @idPlanilla");
            //strSQL.AppendLine(" (c.fecha_apertura between @desde AND @hasta)");
            strSQL.AppendLine("AND s.ID_SUCURSAL=@ID_SUCURSAL");
            strSQL.AppendLine("ORDER By c.id desc");

            using (SqlConnection cn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    SqlDataReader reader = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@idPlanilla", idPlanilla);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", idSucursal);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        strXML = DAL.DBHelper.GetXML("Comandas", "Comanda", reader, 0, 0);
                    }
                    else
                    {
                        strXML = "<Comandas/>";
                    }
                    reader.Close();
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error in query!" + e.ToString());
                    throw e;
                }
                finally
                { cmd = null; }
            }
            //oResultado = TotalesComandaDatetime(fecha_desde, fecha_hasta);
            return strXML;

        }
        public static string InformeComandasXml(DateTime fecha_desde, DateTime fecha_hasta,
            out Entity.Resultado oResultado, int idSucursal)
        {

            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            string strXML = "";
            List<Entity.InformeVenta> lstInforme = new List<Entity.InformeVenta>();
            strSQL.AppendLine("set dateformat dmy;");
            strSQL.AppendLine("select");
            strSQL.AppendLine("c.id as comanda, ");
            strSQL.AppendLine("d.id_venta,");
            strSQL.AppendLine("convert(varchar,c.fecha_apertura,103) + ' ' + convert(varchar,c.fecha_apertura,108) as fecha_apertura,");
            strSQL.AppendLine("u.USUARIO as usuario_apertura,");
            strSQL.AppendLine("s.NOMBRE as salon,");
            strSQL.AppendLine("m.numero_mesa,");
            strSQL.AppendLine("convert(varchar,c.fecha_cierre,103) + ' ' + convert(varchar,c.fecha_cierre,108) as fecha_cierre,");
            strSQL.AppendLine("uu.USUARIO as usuario_cierre,");
            strSQL.AppendLine("c.estado,");
            //strSQL.AppendLine("(select sum(d.precio)");
            //strSQL.AppendLine("from DETALLE_COMANDA d");
            //strSQL.AppendLine("where d.ID_COMANDA = c.ID) as importe_total");
            strSQL.AppendLine("convert(decimal, d.IMPORTE_TOTAL) as importe_total");
            strSQL.AppendLine("from COMANDA c");
            strSQL.AppendLine("join USUARIOS u on");
            strSQL.AppendLine("c.USUARIO_APERTURA = u.ID");
            strSQL.AppendLine("join MESAS m on");
            strSQL.AppendLine("c.ID_MESA = m.ID_MESA");
            strSQL.AppendLine("join SALONES s on");
            strSQL.AppendLine("m.ID_SALON = s.ID");
            strSQL.AppendLine("join USUARIOS uu on");
            strSQL.AppendLine("c.USUARIO_CIERRE = uu.ID");
            strSQL.AppendLine("join VENTAS d on");
            strSQL.AppendLine("d.ID_COMANDA = c.ID and");
            strSQL.AppendLine("d.PAGADO is not null");
            strSQL.AppendLine("WHERE YEAR(c.fecha_apertura) = @anio AND MONTH(c.fecha_apertura) between @mes_desde and @mes_hasta");
            strSQL.AppendLine("AND DAY(c.fecha_apertura) between @dia_desde and @dia_hasta AND s.ID_SUCURSAL=@ID_SUCURSAL");
            strSQL.AppendLine("ORDER By c.id desc");

            using (SqlConnection cn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    SqlDataReader reader = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@anio", fecha_desde.Year);
                    cmd.Parameters.AddWithValue("@mes_desde", fecha_desde.Month);
                    cmd.Parameters.AddWithValue("@mes_hasta", fecha_hasta.Month);
                    cmd.Parameters.AddWithValue("@dia_desde", fecha_desde.Day);
                    cmd.Parameters.AddWithValue("@dia_hasta", fecha_hasta.Day);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", idSucursal);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        strXML = DAL.DBHelper.GetXML("Comandas", "Comanda", reader, 0, 0);
                    }
                    else
                    {
                        strXML = "<Comandas/>";
                    }
                    reader.Close();
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error in query!" + e.ToString());
                    throw e;
                }
                finally
                { cmd = null; }
            }
            oResultado = TotalesComanda(fecha_desde, fecha_hasta, idSucursal);
            return strXML;
        }
        public static Entity.Resultado TotalesComanda(DateTime fecha_desde,
            DateTime fecha_hasta, int idSucursal)
        {
            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            Entity.Resultado oResultado = new Entity.Resultado();
            strSQL.AppendLine("set dateformat dmy;");
            strSQL.AppendLine("select");
            strSQL.AppendLine("cast(isnull(count(*),0) as decimal) as cantidad, ");
            strSQL.AppendLine("isnull(sum(d.IMPORTE_TOTAL),0) as importe");
            strSQL.AppendLine("from COMANDA c");
            strSQL.AppendLine("join USUARIOS u on");
            strSQL.AppendLine("c.USUARIO_APERTURA = u.ID");
            strSQL.AppendLine("join MESAS m on");
            strSQL.AppendLine("c.ID_MESA = m.ID_MESA");
            strSQL.AppendLine("join SALONES s on");
            strSQL.AppendLine("m.ID_SALON = s.ID");
            strSQL.AppendLine("join USUARIOS uu on");
            strSQL.AppendLine("c.USUARIO_CIERRE = uu.ID");
            //strSQL.AppendLine("join DETALLE_COMANDA dc on");
            //strSQL.AppendLine("dc.ID_COMANDA=c.ID");
            strSQL.AppendLine("join VENTAS d on");
            strSQL.AppendLine("d.ID_COMANDA = c.ID and");
            strSQL.AppendLine("d.PAGADO is not null");
            strSQL.AppendLine("WHERE YEAR(c.fecha_apertura) = @anio AND MONTH(c.fecha_apertura) between @mes_desde and @mes_hasta");
            strSQL.AppendLine("AND DAY(c.fecha_apertura) between @dia_desde and @dia_hasta  AND s.ID_SUCURSAL=@ID_SUCURSAL");

            using (SqlConnection cn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    SqlDataReader dr = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@anio", fecha_desde.Year);
                    cmd.Parameters.AddWithValue("@mes_desde", fecha_desde.Month);
                    cmd.Parameters.AddWithValue("@mes_hasta", fecha_hasta.Month);
                    cmd.Parameters.AddWithValue("@dia_desde", fecha_desde.Day);
                    cmd.Parameters.AddWithValue("@dia_hasta", fecha_hasta.Day);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", idSucursal);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    dr = cmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            if (!dr.IsDBNull(0)) { oResultado.cantidad = dr.GetDecimal(0); }
                            if (!dr.IsDBNull(1)) { oResultado.importe = dr.GetDecimal(1); }
                        }
                    }
                    dr.Close();
                }
                catch (SqlException e)
                {
                    Console.WriteLine("Error in query!" + e.ToString());
                    throw e;
                }
                finally
                { cmd = null; }
            }
            return oResultado;
        }
        public static Entity.Resultado TotalesComandaDatetime(DateTime fecha_desde,
            DateTime fecha_hasta, int idSucursal)
        {

            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            Entity.Resultado oResultado = new Entity.Resultado();
            strSQL.AppendLine("set dateformat dmy;");
            strSQL.AppendLine("select");
            strSQL.AppendLine("cast(isnull(count(*),0) as decimal) as cantidad, ");
            strSQL.AppendLine("isnull(sum(d.IMPORTE_TOTAL),0) as importe");
            strSQL.AppendLine("from COMANDA c");
            strSQL.AppendLine("join USUARIOS u on");
            strSQL.AppendLine("c.USUARIO_APERTURA = u.ID");
            strSQL.AppendLine("join MESAS m on");
            strSQL.AppendLine("c.ID_MESA = m.ID_MESA");
            strSQL.AppendLine("join SALONES s on");
            strSQL.AppendLine("m.ID_SALON = s.ID");
            strSQL.AppendLine("join USUARIOS uu on");
            strSQL.AppendLine("c.USUARIO_CIERRE = uu.ID");
            strSQL.AppendLine("join VENTAS d on");
            strSQL.AppendLine("d.ID_COMANDA = c.ID and");
            strSQL.AppendLine("d.PAGADO is not null");
            strSQL.AppendLine("WHERE ");
            strSQL.AppendLine(" (c.fecha_apertura between @desde AND Dateadd(day, 1, @hasta))");
            strSQL.AppendLine("AND s.ID_SUCURSAL=@ID_SUCURSAL");

            using (SqlConnection cn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    SqlDataReader dr = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@desde", fecha_desde);
                    cmd.Parameters.AddWithValue("@hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", idSucursal);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    dr = cmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            if (!dr.IsDBNull(0)) { oResultado.cantidad = dr.GetDecimal(0); }
                            if (!dr.IsDBNull(1)) { oResultado.importe = dr.GetDecimal(1); }
                        }
                    }
                    dr.Close();
                }
                catch (SqlException e)
                {
                    Console.WriteLine("Error in query!" + e.ToString());
                    throw e;
                }
                finally
                { cmd = null; }
            }
            return oResultado;
        }
        public static Entity.Resultado TotalesComandaByIdPlanilla(string id_planilla,
            int idSucursal)
        {

            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            Entity.Resultado oResultado = new Entity.Resultado();
            strSQL.AppendLine("set dateformat dmy;");
            strSQL.AppendLine("select");
            strSQL.AppendLine("cast(isnull(count(*),0) as decimal) as cantidad, ");
            strSQL.AppendLine("isnull(sum(d.IMPORTE_TOTAL),0) as importe");
            strSQL.AppendLine("from COMANDA c");
            strSQL.AppendLine("join USUARIOS u on");
            strSQL.AppendLine("c.USUARIO_APERTURA = u.ID");
            strSQL.AppendLine("join MESAS m on");
            strSQL.AppendLine("c.ID_MESA = m.ID_MESA");
            strSQL.AppendLine("join SALONES s on");
            strSQL.AppendLine("m.ID_SALON = s.ID");
            strSQL.AppendLine("join USUARIOS uu on");
            strSQL.AppendLine("c.USUARIO_CIERRE = uu.ID");
            strSQL.AppendLine("join VENTAS d on");
            strSQL.AppendLine("d.ID_COMANDA = c.ID and");
            strSQL.AppendLine("d.PAGADO is not null");
            strSQL.AppendLine("WHERE (SELECT DISTINCT ID_PLANILLA FROM PAGOS_X_FACTURA X WHERE d.ID_VENTA = X.ID_FACTURA) = @idPlanilla");
            strSQL.AppendLine("AND s.ID_SUCURSAL=@ID_SUCURSAL");

            using (SqlConnection cn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    SqlDataReader dr = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    //cmd.Parameters.AddWithValue("@desde", fecha_desde);
                    //cmd.Parameters.AddWithValue("@hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@idPlanilla", id_planilla);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", idSucursal);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    dr = cmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            if (!dr.IsDBNull(0)) { oResultado.cantidad = dr.GetDecimal(0); }
                            if (!dr.IsDBNull(1)) { oResultado.importe = dr.GetDecimal(1); }
                        }
                    }
                    dr.Close();
                }
                catch (SqlException e)
                {
                    Console.WriteLine("Error in query!" + e.ToString());
                    throw e;
                }
                finally
                { cmd = null; }
            }
            return oResultado;
        }
    }
}
