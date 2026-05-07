using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class Informes : DALBase
    {
        private static List<Entity.InformeVenta> mapeo(SqlDataReader reader)
        {
            List<Entity.InformeVenta> lst = new List<Entity.InformeVenta>();
            Entity.InformeVenta obj;
            if (reader.HasRows)
            {
                int fecha = reader.GetOrdinal("fecha");
                int turno = reader.GetOrdinal("turno");
                int cajero = reader.GetOrdinal("cajero");
                int camarero = reader.GetOrdinal("camarero");
                int numero_mesa = reader.GetOrdinal("numero_mesa");
                int id_venta = reader.GetOrdinal("id_venta");
                int nro_factura = reader.GetOrdinal("nro_factura");
                int importe_total = reader.GetOrdinal("importe_total");
                while (reader.Read())
                {
                    obj = new Entity.InformeVenta();
                    if (!reader.IsDBNull(fecha)) obj.fecha = reader.GetString(fecha);
                    if (!reader.IsDBNull(turno)) obj.turno = reader.GetString(turno);
                    if (!reader.IsDBNull(cajero)) obj.cajero = reader.GetString(cajero);
                    if (!reader.IsDBNull(camarero)) obj.camarero = reader.GetString(camarero);
                    if (!reader.IsDBNull(numero_mesa)) obj.numero_mesa = Convert.ToString(reader.GetInt32(numero_mesa));
                    if (!reader.IsDBNull(id_venta)) obj.id_venta = reader.GetInt32(id_venta);
                    if (!reader.IsDBNull(nro_factura)) obj.nro_factura = reader.GetString(nro_factura);
                    if (!reader.IsDBNull(importe_total)) obj.importe_total = reader.GetDecimal(importe_total);
                    lst.Add(obj);
                }
                reader.Close();
            }
            return lst;
        }
        private static List<Entity.InformeVenta> mapeo2(SqlDataReader reader)
        {
            List<Entity.InformeVenta> lst = new List<Entity.InformeVenta>();
            Entity.InformeVenta obj;
            if (reader.HasRows)
            {
                int fecha = reader.GetOrdinal("fecha");
                int turno = reader.GetOrdinal("turno");
                int cajero = reader.GetOrdinal("cajero");
                int camarero = reader.GetOrdinal("camarero");
                int numero_mesa = reader.GetOrdinal("numero_mesa");
                int id_venta = reader.GetOrdinal("id_venta");
                int nro_factura = reader.GetOrdinal("nro_factura");
                int importe_total = reader.GetOrdinal("importe_total");
                int mediodepago = reader.GetOrdinal("mediodepago");
                while (reader.Read())
                {
                    obj = new Entity.InformeVenta();
                    if (!reader.IsDBNull(fecha)) obj.fecha = reader.GetString(fecha);
                    if (!reader.IsDBNull(turno)) obj.turno = reader.GetString(turno);
                    if (!reader.IsDBNull(cajero)) obj.cajero = reader.GetString(cajero);
                    if (!reader.IsDBNull(camarero)) obj.camarero = reader.GetString(camarero);
                    if (!reader.IsDBNull(numero_mesa)) obj.numero_mesa = Convert.ToString(reader.GetInt32(numero_mesa));
                    if (!reader.IsDBNull(id_venta)) obj.id_venta = reader.GetInt32(id_venta);
                    if (!reader.IsDBNull(nro_factura)) obj.nro_factura = reader.GetString(nro_factura);
                    if (!reader.IsDBNull(importe_total)) obj.importe_total = reader.GetDecimal(importe_total);
                    if (!reader.IsDBNull(mediodepago)) obj.mediosdepago = reader.GetString(mediodepago);

                    lst.Add(obj);
                }
                reader.Close();
            }
            return lst;
        }
        private static List<Entity.InformeProducto> mapeoInformeProducto(SqlDataReader reader)
        {
            List<Entity.InformeProducto> lst = new List<Entity.InformeProducto>();
            Entity.InformeProducto obj;
            if (reader.HasRows)
            {
                int id_producto = reader.GetOrdinal("id_producto");
                int fecha_venta = reader.GetOrdinal("fecha_venta");
                int id_venta = reader.GetOrdinal("id_venta");
                int camarero = reader.GetOrdinal("camarero");
                int categoria = reader.GetOrdinal("categoria");
                int producto = reader.GetOrdinal("producto");
                int importe = reader.GetOrdinal("importe");
                int cantidad = reader.GetOrdinal("cantidad");
                int total = reader.GetOrdinal("total");
                while (reader.Read())
                {
                    obj = new Entity.InformeProducto();
                    if (!reader.IsDBNull(id_producto)) obj.id_producto = reader.GetInt32(id_producto);
                    if (!reader.IsDBNull(fecha_venta)) obj.fecha_venta = reader.GetString(fecha_venta);
                    if (!reader.IsDBNull(id_venta)) obj.id_venta = reader.GetInt32(id_venta);
                    if (!reader.IsDBNull(camarero)) obj.camarero = reader.GetString(camarero);
                    if (!reader.IsDBNull(categoria)) obj.categoria = reader.GetString(categoria);
                    if (!reader.IsDBNull(producto)) obj.producto = reader.GetString(producto);
                    if (!reader.IsDBNull(importe)) obj.importe = reader.GetDecimal(importe);
                    if (!reader.IsDBNull(cantidad)) obj.cantidad = reader.GetInt32(cantidad);
                    if (!reader.IsDBNull(total)) obj.importe_total = reader.GetDecimal(total);
                    lst.Add(obj);
                }
                reader.Close();
            }
            return lst;
        }
        public static string Movimientos(string fecha_desde, string fecha_hasta,
            int id_empresa, int id_sucursal)
        {
            List<VENTAS> lst = new List<VENTAS>();
            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            string strXML = "";
            strSQL.AppendLine("set dateformat dmy;");
            strSQL.AppendLine("select a.id_venta,");
            strSQL.AppendLine("convert(varchar, A.fecha_venta,103) + ' ' + convert(varchar, A.fecha_venta,108) as fecha,");
            strSQL.AppendLine("b.DESCRIPCION as tipo_vta, u.usuario as camarero,");
            strSQL.AppendLine("m.numero_mesa, a.cant_persona, a.importe_total");
            strSQL.AppendLine("from ventas a");
            strSQL.AppendLine("join TIPO_VENTA b on a.ID_TIPO_VTA = b.ID_TIPO_VTA");
            strSQL.AppendLine("join USUARIOS u on u.id = a.id_camarero");
            strSQL.AppendLine("join mesas m on m.id_mesa = a.id_mesa ");
            strSQL.AppendLine("where a.pagado=1 and a.fecha_venta between @fecha_desde AND dateadd(day,1,@fecha_hasta)");
            strSQL.AppendLine("AND a.id_sucursal=@id_sucursal AND a.id_empresa=@id_empresa");
            using (SqlConnection cn = GetConnection())
            {

                cmd = new SqlCommand();
                try
                {
                    SqlDataReader reader = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                    cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                        strXML = DAL.DBHelper.GetXML("Ventas", "Venta", reader, 0, 0);
                    else
                        strXML = "<Ventas/>";
                    reader.Close();
                    //o.TotalRows = oLibDB.TotalRows;
                    return strXML;
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error in query!" + e.ToString());
                    throw e;
                }
                finally
                { cmd = null; }

            }
        }
        //******************VENTAS*****************************************************************//
        public static string InformeVentas(DateTime fecha_desde, DateTime fecha_hasta,
            int id_tipo_ticket, int id_empresa, int id_sucursal)
        {
            List<VENTAS> lst = new List<VENTAS>();
            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            string strXML = "";
            List<Entity.InformeVenta> lstInforme = new List<Entity.InformeVenta>();
            strSQL.AppendLine("set dateformat dmy;");
            strSQL.AppendLine("SELECT DISTINCT");
            strSQL.AppendLine("convert(varchar,d.fecha_venta,103) + ' ' + convert(varchar,d.fecha_venta,108) as fecha,");
            strSQL.AppendLine("C.DESCRIPCION AS turno, ");
            strSQL.AppendLine("U.usuario as cajero, ");
            strSQL.AppendLine("u2.USUARIO AS camarero,");
            strSQL.AppendLine("m.NUMERO_MESA as numero_mesa,");
            strSQL.AppendLine("D.id_venta, ");
            strSQL.AppendLine("isnull(RIGHT(REPLICATE('0', 4) + CAST(D.PTO_VTA AS varchar), 4)");
            strSQL.AppendLine("+ '-' + RIGHT(REPLICATE('0', 8) + CAST(D.NRO_COMP AS varchar), 8),0) AS nro_factura, ");
            strSQL.AppendLine("D.tiene_descuento,");
            strSQL.AppendLine("D.importe_total-isnull(D.monto_descuento,0) as importe_total");
            strSQL.AppendLine("FROM PAGOS_X_FACTURA A");
            strSQL.AppendLine("INNER JOIN PLANILLA_CAJA B ON A.ID_PLANILLA = B.ID_PLANILLA");
            strSQL.AppendLine("FULL JOIN TURNOS C ON B.ID_TURNO = C.ID_TURNO");
            strSQL.AppendLine("INNER JOIN VENTAS D ON A.ID_FACTURA = D.ID_VENTA and D.pagado=1");
            strSQL.AppendLine("FULL join USUARIOS u on a.usuario = u.ID");
            strSQL.AppendLine("FULL join USUARIOS u2 on D.id_camarero = u2.ID");
            strSQL.AppendLine("FULL join MESAS m on d.id_mesa=m.id_mesa");
            strSQL.AppendLine("WHERE A.ID_PLANILLA IN(SELECT ID_PLANILLA FROM PLANILLA_CAJA");
            strSQL.AppendLine("  WHERE B.FECHA_PLANILLA between @fecha_desde + ' 00:00' AND @fecha_hasta + ' 23:59' ) ");
            switch (id_tipo_ticket)
            {
                case 1:
                    //Ticket Electronico
                    strSQL.AppendLine("AND D.NRO_COMP is not NULL ");
                    break;
                case 2:
                    //Ticket Manual
                    strSQL.AppendLine("AND D.NRO_COMP is NULL ");
                    break;
                default:
                    break;
            }
            strSQL.AppendLine("AND A.id_sucursal=@id_sucursal");
            strSQL.AppendLine("AND A.id_empresa=@id_empresa");

            strSQL.AppendLine("ORDER By fecha");

            //total = 0;
            //cantidad = 0;
            using (SqlConnection cn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    SqlDataReader reader = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    //cmd.Parameters.AddWithValue("@anio", fecha_desde.Year);
                    //cmd.Parameters.AddWithValue("@mes_desde", fecha_desde.Month);
                    //cmd.Parameters.AddWithValue("@mes_hasta", fecha_hasta.Month);
                    //cmd.Parameters.AddWithValue("@dia_desde", fecha_desde.Day);
                    //cmd.Parameters.AddWithValue("@dia_hasta", fecha_hasta.Day);
                    cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                    cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@id_tipo_ticket", id_tipo_ticket);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        strXML = DAL.DBHelper.GetXML("Ventas", "Venta", reader, 0, 0);
                    }
                    else
                    {
                        strXML = "<Ventas/>";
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
            return strXML;
        }
        public static string InformeVentasCamarero(DateTime fecha_desde, DateTime fecha_hasta,
            int id_camarero, int id_empresa, int id_sucursal)
        {
            List<VENTAS> lst = new List<VENTAS>();
            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            string strXML = "";
            List<Entity.InformeVenta> lstInforme = new List<Entity.InformeVenta>();
            strSQL.AppendLine("set dateformat dmy;");
            strSQL.AppendLine("SELECT DISTINCT");
            strSQL.AppendLine("convert(varchar,d.fecha_venta,103) + ' ' + convert(varchar,d.fecha_venta,108) as fecha,");
            strSQL.AppendLine("C.DESCRIPCION AS turno, ");
            strSQL.AppendLine("U.usuario as cajero, ");
            strSQL.AppendLine("u2.USUARIO AS camarero,");
            strSQL.AppendLine("m.NUMERO_MESA as numero_mesa,");
            strSQL.AppendLine("D.id_venta, ");
            strSQL.AppendLine("isnull(RIGHT(REPLICATE('0', 4) + CAST(PTO_VTA AS varchar), 4)");
            strSQL.AppendLine("+ '-' + RIGHT(REPLICATE('0', 8) + CAST(NRO_COMP AS varchar), 8),0) AS nro_factura, ");
            strSQL.AppendLine("D.tiene_descuento,");
            strSQL.AppendLine("D.importe_total-isnull(D.monto_descuento,0) as importe_total");
            strSQL.AppendLine("FROM PAGOS_X_FACTURA A");
            strSQL.AppendLine("INNER JOIN PLANILLA_CAJA B ON A.ID_PLANILLA = B.ID_PLANILLA");
            strSQL.AppendLine("INNER JOIN TURNOS C ON B.ID_TURNO = C.ID_TURNO");
            strSQL.AppendLine("INNER JOIN VENTAS D ON A.ID_FACTURA = D.ID_VENTA AND D.pagado=1");
            strSQL.AppendLine("FULL join USUARIOS u on a.usuario = u.ID");
            strSQL.AppendLine("FULL join USUARIOS u2 on D.id_camarero = u2.ID");
            strSQL.AppendLine("FULL join MESAS m on d.id_mesa=m.id_mesa");
            strSQL.AppendLine("WHERE A.ID_PLANILLA IN(SELECT ID_PLANILLA FROM PLANILLA_CAJA");
            strSQL.AppendLine("  WHERE B.FECHA_PLANILLA between @fecha_desde + ' 00:00' AND @fecha_hasta + ' 23:59' ) AND ");
            strSQL.AppendLine(" u2.id=@id_camarero AND A.id_sucursal=@id_sucursal AND A.id_empresa=@id_empresa");
            strSQL.AppendLine("ORDER By fecha");

            //total = 0;
            //cantidad = 0;
            using (SqlConnection cn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    SqlDataReader reader = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    //cmd.Parameters.AddWithValue("@anio", fecha_desde.Year);
                    //cmd.Parameters.AddWithValue("@mes_desde", fecha_desde.Month);
                    //cmd.Parameters.AddWithValue("@mes_hasta", fecha_hasta.Month);
                    //cmd.Parameters.AddWithValue("@dia_desde", fecha_desde.Day);
                    //cmd.Parameters.AddWithValue("@dia_hasta", fecha_hasta.Day);
                    cmd.Parameters.AddWithValue("@id_camarero", id_camarero);
                    cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                    cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        strXML = DAL.DBHelper.GetXML("Ventas", "Venta", reader, 0, 0);
                    }
                    else
                    {
                        strXML = "<Ventas/>";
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
            return strXML;
        }
        public static string InformeVentasTurno(DateTime fecha_desde, DateTime fecha_hasta,
            int id_tipo_ticket, int id_turno, int id_empresa, int id_sucursal)
        {
            List<VENTAS> lst = new List<VENTAS>();
            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            string strXML = "";
            List<Entity.InformeVenta> lstInforme = new List<Entity.InformeVenta>();
            strSQL.AppendLine("set dateformat dmy;");
            strSQL.AppendLine("SELECT DISTINCT");
            //strSQL.AppendLine("convert(varchar, A.fecha, 22) as fecha, ");
            strSQL.AppendLine("convert(varchar,d.fecha_venta,103) + ' ' + convert(varchar,d.fecha_venta,108) as fecha,");
            strSQL.AppendLine("C.DESCRIPCION AS turno, ");
            strSQL.AppendLine("U.usuario as cajero, ");
            strSQL.AppendLine("u2.USUARIO AS camarero,");
            strSQL.AppendLine("m.NUMERO_MESA as numero_mesa,");
            strSQL.AppendLine("D.id_venta, ");
            strSQL.AppendLine("isnull(RIGHT(REPLICATE('0', 4) + CAST(PTO_VTA AS varchar), 4)");
            strSQL.AppendLine("+ '-' + RIGHT(REPLICATE('0', 8) + CAST(NRO_COMP AS varchar), 8),0) AS nro_factura, ");
            strSQL.AppendLine("D.tiene_descuento,");
            strSQL.AppendLine("D.importe_total-isnull(D.monto_descuento,0) as importe_total");
            strSQL.AppendLine("FROM PAGOS_X_FACTURA A");
            strSQL.AppendLine("INNER JOIN PLANILLA_CAJA B ON A.ID_PLANILLA = B.ID_PLANILLA");
            strSQL.AppendLine("INNER JOIN TURNOS C ON B.ID_TURNO = C.ID_TURNO");
            strSQL.AppendLine("INNER JOIN VENTAS D ON A.ID_FACTURA = D.ID_VENTA AND D.pagado=1");
            strSQL.AppendLine("FULL join USUARIOS u on a.usuario = u.ID");
            strSQL.AppendLine("FULL join USUARIOS u2 on D.id_camarero = u2.ID");
            strSQL.AppendLine("FULL join MESAS m on d.id_mesa=m.id_mesa");
            strSQL.AppendLine("WHERE A.ID_PLANILLA IN(SELECT ID_PLANILLA FROM PLANILLA_CAJA");
            strSQL.AppendLine("  WHERE B.FECHA_PLANILLA between @fecha_desde + ' 00:00' AND @fecha_hasta + ' 23:59' ) AND ");
            strSQL.AppendLine(" b.id_turno=@id_turno ");
            switch (id_tipo_ticket)
            {
                case 1:
                    //Ticket Fiscal
                    strSQL.AppendLine("AND D.NRO_COMP is not NULL ");
                    break;
                case 2:
                    //Ticket No Fiscal
                    strSQL.AppendLine("AND D.NRO_COMP is NULL ");
                    break;
                default:
                    break;
            }
            strSQL.AppendLine("AND A.id_sucursal=@id_sucursal");
            strSQL.AppendLine("AND A.id_empresa=@id_empresa");

            strSQL.AppendLine("ORDER By fecha");

            //total = 0;
            //cantidad = 0;
            using (SqlConnection cn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    SqlDataReader reader = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    //cmd.Parameters.AddWithValue("@anio", fecha_desde.Year);
                    //cmd.Parameters.AddWithValue("@mes_desde", fecha_desde.Month);
                    //cmd.Parameters.AddWithValue("@mes_hasta", fecha_hasta.Month);
                    //cmd.Parameters.AddWithValue("@dia_desde", fecha_desde.Day);
                    //cmd.Parameters.AddWithValue("@dia_hasta", fecha_hasta.Day);
                    cmd.Parameters.AddWithValue("@id_turno", id_turno);
                    cmd.Parameters.AddWithValue("@id_tipo_ticket", id_tipo_ticket);
                    cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                    cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        strXML = DAL.DBHelper.GetXML("Ventas", "Venta", reader, 0, 0);
                    }
                    else
                    {
                        strXML = "<Ventas/>";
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
            return strXML;
        }
        public static string InformeVentasTurnoCamarero(DateTime fecha_desde,
            DateTime fecha_hasta, int id_turno, int id_camarero,
           int id_empresa, int id_sucursal)
        {
            List<VENTAS> lst = new List<VENTAS>();
            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            string strXML = "";
            List<Entity.InformeVenta> lstInforme = new List<Entity.InformeVenta>();
            strSQL.AppendLine("SELECT DISTINCT");
            strSQL.AppendLine("convert(varchar,d.fecha_venta,103) + ' ' + convert(varchar,d.fecha_venta,108) as fecha,");
            strSQL.AppendLine("C.DESCRIPCION AS turno, ");
            strSQL.AppendLine("U.usuario as cajero, ");
            strSQL.AppendLine("u2.USUARIO AS camarero,");
            strSQL.AppendLine("m.NUMERO_MESA as numero_mesa,");
            strSQL.AppendLine("D.id_venta, ");
            strSQL.AppendLine("isnull(RIGHT(REPLICATE('0', 4) + CAST(PTO_VTA AS varchar), 4)");
            strSQL.AppendLine("+ '-' + RIGHT(REPLICATE('0', 8) + CAST(NRO_COMP AS varchar), 8),0) AS nro_factura, ");
            strSQL.AppendLine("D.importe_total");
            strSQL.AppendLine("FROM PAGOS_X_FACTURA A");
            strSQL.AppendLine("INNER JOIN PLANILLA_CAJA B ON A.ID_PLANILLA = B.ID_PLANILLA");
            strSQL.AppendLine("INNER JOIN TURNOS C ON B.ID_TURNO = C.ID_TURNO");
            strSQL.AppendLine("INNER JOIN VENTAS D ON A.ID_FACTURA = D.ID_VENTA AND D.pagado=1");
            strSQL.AppendLine("FULL join USUARIOS u on a.usuario = u.ID");
            strSQL.AppendLine("FULL join USUARIOS u2 on D.id_camarero = u2.ID");
            strSQL.AppendLine("FULL join MESAS m on d.id_mesa=m.id_mesa");
            strSQL.AppendLine("WHERE A.ID_PLANILLA IN(SELECT ID_PLANILLA FROM PLANILLA_CAJA");
            strSQL.AppendLine("  WHERE B.FECHA_PLANILLA between @fecha_desde + ' 00:00' AND @fecha_hasta + ' 23:59' ) AND");
            strSQL.AppendLine(" b.id_turno=@id_turno AND u2.id=@id_camarero AND A.id_sucursal=@id_sucursal AND A.id_empresa=@id_empresa");

            strSQL.AppendLine("ORDER By fecha");

            //total = 0;
            //cantidad = 0;
            using (SqlConnection cn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    SqlDataReader reader = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    //cmd.Parameters.AddWithValue("@anio", fecha_desde.Year);
                    //cmd.Parameters.AddWithValue("@mes_desde", fecha_desde.Month);
                    //cmd.Parameters.AddWithValue("@mes_hasta", fecha_hasta.Month);
                    //cmd.Parameters.AddWithValue("@dia_desde", fecha_desde.Day);
                    //cmd.Parameters.AddWithValue("@dia_hasta", fecha_hasta.Day);
                    cmd.Parameters.AddWithValue("@id_turno", id_turno);
                    cmd.Parameters.AddWithValue("@id_camarero", id_camarero);
                    cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                    cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        strXML = DAL.DBHelper.GetXML("Ventas", "Venta", reader, 0, 0);
                    }
                    else
                    {
                        strXML = "<Ventas/>";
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
            return strXML;
        }
        //******************PRODUCTOS*****************************************************************//
        public static string InformeCamarero(DateTime fecha_desde, DateTime fecha_hasta,
            int id_camarero, int id_empresa, int id_sucursal)
        {
            List<VENTAS> lst = new List<VENTAS>();
            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            string strXML = "";
            List<Entity.InformeVenta> lstInforme = new List<Entity.InformeVenta>();
            strSQL.AppendLine("select V.ID_VENTA as id_venta,");
            strSQL.AppendLine("p.id as id_producto,");
            strSQL.AppendLine("convert(varchar,V.FECHA_VENTA,103) + ' ' + convert(varchar,V.FECHA_VENTA,108) as fecha_venta,");
            strSQL.AppendLine("u.USUARIO AS camarero,");
            strSQL.AppendLine("rtrim(ltrim(cp.descripcion)) as categoria,");
            strSQL.AppendLine("substring(rtrim(ltrim(p.nombre)),0,25) as producto,");
            strSQL.AppendLine("dv.importe,");
            strSQL.AppendLine("dv.cantidad, dv.importe*dv.cantidad as total");
            strSQL.AppendLine("from DETALLE_VTAS dv");
            strSQL.AppendLine("INNER JOIN VENTAS V ON V.ID_VENTA = dv.ID_VENTA AND V.pagado=1");
            strSQL.AppendLine("join productos p on p.id = dv.id_producto");
            strSQL.AppendLine("join CATEGORIA_PRODUCTOS cp on cp.id_cate_producto = p.id_cate_producto");
            strSQL.AppendLine("join USUARIOS u on V.id_camarero = u.ID");
            strSQL.AppendLine("FULL JOIN TURNOS T ON T.ID_TURNO = V.ID_TURNO");
            strSQL.AppendLine("WHERE v.fecha_venta>= @fecha_desde + ' 00:00' AND v.fecha_venta<=@fecha_hasta + ' 23:59' ");
            strSQL.AppendLine("AND u.id=@id_camarero AND V.id_sucursal=@id_sucursal AND V.id_empresa=@id_empresa");
            strSQL.AppendLine("ORDER By v.fecha_venta");

            //total = 0;
            //cantidad = 0;
            using (SqlConnection cn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    SqlDataReader reader = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    //cmd.Parameters.AddWithValue("@anio", fecha_desde.Year);
                    //cmd.Parameters.AddWithValue("@mes_desde", fecha_desde.Month);
                    //cmd.Parameters.AddWithValue("@mes_hasta", fecha_hasta.Month);
                    //cmd.Parameters.AddWithValue("@dia_desde", fecha_desde.Day);
                    //cmd.Parameters.AddWithValue("@dia_hasta", fecha_hasta.Day);
                    //cmd.Parameters.AddWithValue("@id_turno", id_turno);
                    cmd.Parameters.AddWithValue("@id_camarero", id_camarero);
                    cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                    cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        strXML = DAL.DBHelper.GetXML("Productos", "Producto", reader, 0, 0);
                    }
                    else
                    {
                        strXML = "<Productos/>";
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
            return strXML;
        }
        public static string InformeCategoria(DateTime fecha_desde, DateTime fecha_hasta,
            int id_cate_producto, int id_empresa, int id_sucursal)
        {
            List<VENTAS> lst = new List<VENTAS>();
            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            string strXML = "";
            List<Entity.InformeVenta> lstInforme = new List<Entity.InformeVenta>();
            strSQL.AppendLine("select V.ID_VENTA as id_venta,");
            strSQL.AppendLine("p.id as id_producto,");
            strSQL.AppendLine("convert(varchar,V.FECHA_VENTA,103) + ' ' + convert(varchar,V.FECHA_VENTA,108) as fecha_venta,");
            strSQL.AppendLine("u.USUARIO AS camarero,");
            strSQL.AppendLine("rtrim(ltrim(cp.descripcion)) as categoria,");
            strSQL.AppendLine("substring(rtrim(ltrim(p.nombre)),0,25) as producto,");
            strSQL.AppendLine("dv.importe,");
            strSQL.AppendLine("dv.cantidad, dv.importe*dv.cantidad as total");
            strSQL.AppendLine("from DETALLE_VTAS dv");
            strSQL.AppendLine("INNER JOIN VENTAS V ON V.ID_VENTA = dv.ID_VENTA AND V.pagado=1");
            strSQL.AppendLine("join productos p on p.id = dv.id_producto");
            strSQL.AppendLine("join CATEGORIA_PRODUCTOS cp on cp.id_cate_producto = p.id_cate_producto");
            strSQL.AppendLine("join USUARIOS u on V.id_camarero = u.ID");
            strSQL.AppendLine("WHERE v.fecha_venta>= @fecha_desde + ' 00:00' AND v.fecha_venta<=@fecha_hasta + ' 23:59'  ");
            strSQL.AppendLine("AND p.id_cate_producto=@id_cate_producto AND V.id_sucursal=@id_sucursal AND V.id_empresa=@id_empresa");
            strSQL.AppendLine("ORDER By fecha_venta");

            //total = 0;
            //cantidad = 0;
            using (SqlConnection cn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    SqlDataReader reader = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    //cmd.Parameters.AddWithValue("@anio", fecha_desde.Year);
                    //cmd.Parameters.AddWithValue("@mes_desde", fecha_desde.Month);
                    //cmd.Parameters.AddWithValue("@mes_hasta", fecha_hasta.Month);
                    //cmd.Parameters.AddWithValue("@dia_desde", fecha_desde.Day);
                    //cmd.Parameters.AddWithValue("@dia_hasta", fecha_hasta.Day);
                    //cmd.Parameters.AddWithValue("@id_turno", id_turno);
                    cmd.Parameters.AddWithValue("@id_cate_producto", id_cate_producto);
                    cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                    cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        strXML = DAL.DBHelper.GetXML("Productos", "Producto", reader, 0, 0);
                    }
                    else
                    {
                        strXML = "<Productos/>";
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
            return strXML;
        }
        public static string InformeProducto(DateTime fecha_desde, DateTime fecha_hasta,
            int id_empresa, int id_sucursal)
        {
            List<VENTAS> lst = new List<VENTAS>();
            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            string strXML = "";
            List<Entity.InformeVenta> lstInforme = new List<Entity.InformeVenta>();
            strSQL.AppendLine("set dateformat dmy;");
            strSQL.AppendLine("select V.ID_VENTA as id_venta,");
            strSQL.AppendLine("p.id as id_producto,");
            strSQL.AppendLine("convert(varchar,V.FECHA_VENTA,103) + ' ' + convert(varchar,V.FECHA_VENTA,108) as fecha_venta,");
            strSQL.AppendLine("u.USUARIO AS camarero,");
            strSQL.AppendLine("rtrim(ltrim(cp.descripcion)) as categoria,");
            strSQL.AppendLine("substring(rtrim(ltrim(p.nombre)),0,25) as producto,");
            strSQL.AppendLine("dv.importe,");
            strSQL.AppendLine("dv.cantidad, dv.importe*dv.cantidad as total");
            strSQL.AppendLine("from DETALLE_VTAS dv");
            strSQL.AppendLine("INNER JOIN VENTAS V ON V.ID_VENTA = dv.ID_VENTA AND V.pagado=1");
            strSQL.AppendLine("join productos p on p.id = dv.id_producto");
            strSQL.AppendLine("join CATEGORIA_PRODUCTOS cp on cp.id_cate_producto = p.id_cate_producto");
            strSQL.AppendLine("join USUARIOS u on V.id_camarero = u.ID");
            strSQL.AppendLine("WHERE v.fecha_venta between @fecha_desde + ' 00:00' AND @fecha_hasta + ' 23:59' ");
            strSQL.AppendLine("AND V.id_sucursal=@id_sucursal AND V.id_empresa=@id_empresa");
            strSQL.AppendLine("ORDER By v.fecha_venta");

            //total = 0;
            //cantidad = 0;
            using (SqlConnection cn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    SqlDataReader reader = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                    cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        strXML = DAL.DBHelper.GetXML("Productos", "Producto", reader, 0, 0);
                    }
                    else
                    {
                        strXML = "<Productos/>";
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
            return strXML;
        }
        public static string InformeCategoriaYProducto(DateTime fecha_desde,
            DateTime fecha_hasta, int id_cate_producto, int id_producto,
            int id_empresa, int id_sucursal)
        {
            List<VENTAS> lst = new List<VENTAS>();
            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            string strXML = "";
            List<Entity.InformeVenta> lstInforme = new List<Entity.InformeVenta>();
            strSQL.AppendLine("set dateformat dmy;");
            strSQL.AppendLine("select V.ID_VENTA as id_venta,");
            strSQL.AppendLine("p.id as id_producto,");
            strSQL.AppendLine("convert(varchar,V.FECHA_VENTA,103) + ' ' + convert(varchar,V.FECHA_VENTA,108) as fecha_venta,");
            strSQL.AppendLine("u.USUARIO AS camarero,");
            strSQL.AppendLine("rtrim(ltrim(cp.descripcion)) as categoria,");
            strSQL.AppendLine("substring(rtrim(ltrim(p.nombre)),0,25) as producto,");
            strSQL.AppendLine("dv.importe,");
            strSQL.AppendLine("dv.cantidad, dv.importe*dv.cantidad as total");
            strSQL.AppendLine("from DETALLE_VTAS dv");
            strSQL.AppendLine("INNER JOIN VENTAS V ON V.ID_VENTA = dv.ID_VENTA AND V.pagado=1");
            strSQL.AppendLine("join productos p on p.id = dv.id_producto");
            strSQL.AppendLine("join CATEGORIA_PRODUCTOS cp on cp.id_cate_producto = p.id_cate_producto");
            strSQL.AppendLine("join USUARIOS u on V.id_camarero = u.ID");
            strSQL.AppendLine("WHERE v.fecha_venta>= @fecha_desde + ' 00:00' AND v.fecha_venta<=@fecha_hasta + ' 23:59'  ");
            strSQL.AppendLine("AND p.id_cate_producto=@id_cate_producto");
            strSQL.AppendLine("AND p.id=@id_producto AND V.id_sucursal=@id_sucursal AND V.id_empresa=@id_empresa");
            strSQL.AppendLine("ORDER By v.fecha_venta");

            //total = 0;
            //cantidad = 0;
            using (SqlConnection cn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    SqlDataReader reader = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    //cmd.Parameters.AddWithValue("@anio", fecha_desde.Year);
                    //cmd.Parameters.AddWithValue("@mes_desde", fecha_desde.Month);
                    //cmd.Parameters.AddWithValue("@mes_hasta", fecha_hasta.Month);
                    //cmd.Parameters.AddWithValue("@dia_desde", fecha_desde.Day);
                    //cmd.Parameters.AddWithValue("@dia_hasta", fecha_hasta.Day);
                    cmd.Parameters.AddWithValue("@id_cate_producto", id_cate_producto);
                    cmd.Parameters.AddWithValue("@id_producto", id_producto);
                    cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                    cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        strXML = DAL.DBHelper.GetXML("Productos", "Producto", reader, 0, 0);
                    }
                    else
                    {
                        strXML = "<Productos/>";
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
            return strXML;
        }
        //*******************VENTAS Resumen********************************************************//
        public static List<Entity.Producto> GetProductosMasVendidos(DateTime fecha_desde,
            DateTime fecha_hasta, int id_empresa, int id_sucursal)
        {
            try
            {
                List<Entity.Producto> lst = new List<Entity.Producto>();
                SqlCommand cmd;
                StringBuilder strSQL = new StringBuilder();

                strSQL.AppendLine("set dateformat dmy;");
                strSQL.AppendLine("select ");
                strSQL.AppendLine("substring(rtrim(ltrim(p.nombre)), 0, 25) as producto, ");
                strSQL.AppendLine("sum(dv.cantidad) as cantidad,");
                strSQL.AppendLine("sum(dv.importe * dv.cantidad) as total");
                strSQL.AppendLine("from DETALLE_VTAS dv");
                strSQL.AppendLine("INNER JOIN VENTAS V ON V.ID_VENTA = dv.ID_VENTA AND V.pagado = 1");
                strSQL.AppendLine("join productos p on p.id = dv.id_producto");
                strSQL.AppendLine("WHERE v.fecha_venta between @fecha_desde + ' 00:00' AND @fecha_hasta + ' 23:59' ");
                strSQL.AppendLine("AND V.id_sucursal=@id_sucursal AND V.id_empresa=@id_empresa");
                strSQL.AppendLine("GROUP BY p.nombre");
                strSQL.AppendLine("ORDER By cantidad desc");
                using (SqlConnection cn = GetConnection())
                {
                    cmd = new SqlCommand();
                    try
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = strSQL.ToString();
                        cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                        cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                        cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                        cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                        cmd.Connection = cn;
                        cmd.Connection.Open();
                        SqlDataReader reader = null;
                        reader = cmd.ExecuteReader();
                        lst = PRODUCTOS.mapeoProducto(reader);
                        //return lst;
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Error in query!" + e.ToString());
                        throw e;
                    }
                    finally
                    { cmd = null; }
                }
                return lst;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("ProductosMasVendidos", ex);
            }
        }
        //*****************************************************************************************//
        //******************VENTAS*****************************************************************//
        public static List<Entity.InformeVenta> InformeVentas(DateTime fecha_desde,
            DateTime fecha_hasta, int id_empresa, int id_sucursal)
        {
            List<Entity.InformeVenta> lst = new List<Entity.InformeVenta>();
            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            strSQL.AppendLine("set dateformat dmy;");
            strSQL.AppendLine("SELECT DISTINCT");
            strSQL.AppendLine("convert(varchar,d.fecha_venta,103) + ' ' + convert(varchar,d.fecha_venta,108) as fecha,");
            strSQL.AppendLine("C.DESCRIPCION AS turno, ");
            strSQL.AppendLine("U.usuario as cajero, ");
            strSQL.AppendLine("u2.USUARIO AS camarero,");
            strSQL.AppendLine("m.NUMERO_MESA as numero_mesa,");
            strSQL.AppendLine("D.id_venta, ");
            strSQL.AppendLine("isnull(RIGHT(REPLICATE('0', 4) + CAST(PTO_VTA AS varchar), 4)");
            strSQL.AppendLine("+ '-' + RIGHT(REPLICATE('0', 8) + CAST(NRO_COMP AS varchar), 8),0) AS nro_factura, ");
            strSQL.AppendLine("D.tiene_descuento,");
            strSQL.AppendLine("D.importe_total-isnull(D.monto_descuento,0) as importe_total");
            strSQL.AppendLine("FROM PAGOS_X_FACTURA A");
            strSQL.AppendLine("INNER JOIN PLANILLA_CAJA B ON A.ID_PLANILLA = B.ID_PLANILLA");
            strSQL.AppendLine("INNER JOIN TURNOS C ON B.ID_TURNO = C.ID_TURNO");
            strSQL.AppendLine("INNER JOIN VENTAS D ON A.ID_FACTURA = D.ID_VENTA AND D.pagado=1");
            strSQL.AppendLine("FULL join USUARIOS u on a.usuario = u.ID");
            strSQL.AppendLine("FULL join USUARIOS u2 on D.id_camarero = u2.ID");
            strSQL.AppendLine("FULL join MESAS m on d.id_mesa=m.id_mesa");
            strSQL.AppendLine("WHERE A.ID_PLANILLA IN(SELECT ID_PLANILLA FROM PLANILLA_CAJA");
            strSQL.AppendLine("      WHERE B.FECHA_PLANILLA between @fecha_desde + ' 00:00' AND @fecha_hasta + ' 23:59' )  ");
            strSQL.AppendLine("AND A.id_sucursal=@id_sucursal AND A.id_empresa=@id_empresa");
            strSQL.AppendLine("ORDER By a.fecha");

            using (SqlConnection cn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    SqlDataReader reader = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    //cmd.Parameters.AddWithValue("@anio", fecha_desde.Year);
                    //cmd.Parameters.AddWithValue("@mes_desde", fecha_desde.Month);
                    //cmd.Parameters.AddWithValue("@mes_hasta", fecha_hasta.Month);
                    //cmd.Parameters.AddWithValue("@dia_desde", fecha_desde.Day);
                    //cmd.Parameters.AddWithValue("@dia_hasta", fecha_hasta.Day);
                    cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                    cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();
                    return mapeo(reader);
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error in query!" + e.ToString());
                    throw e;
                }
                finally
                { cmd = null; }
            }
        }
        public static List<Entity.InformeVenta> InformeVentasTurnoExcel(DateTime fecha_desde,
            DateTime fecha_hasta, int id_tipo_ticket, int id_turno, int id_empresa, int id_sucursal)
        {
            List<VENTAS> lst = new List<VENTAS>();
            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            string strXML = "";
            List<Entity.InformeVenta> lstInforme = new List<Entity.InformeVenta>();
            strSQL.AppendLine("set dateformat dmy;");
            strSQL.AppendLine("SELECT DISTINCT");
            strSQL.AppendLine("convert(varchar,d.fecha_venta,103) + ' ' + convert(varchar,d.fecha_venta,108) as fecha,");
            strSQL.AppendLine("C.DESCRIPCION AS turno, ");
            strSQL.AppendLine("U.usuario as cajero, ");
            strSQL.AppendLine("u2.USUARIO AS camarero,");
            strSQL.AppendLine("m.NUMERO_MESA as numero_mesa,");
            strSQL.AppendLine("D.id_venta, ");
            strSQL.AppendLine("isnull(RIGHT(REPLICATE('0', 4) + CAST(PTO_VTA AS varchar), 4)");
            strSQL.AppendLine("+ '-' + RIGHT(REPLICATE('0', 8) + CAST(NRO_COMP AS varchar), 8),0) AS nro_factura, ");
            strSQL.AppendLine("D.tiene_descuento,");
            strSQL.AppendLine("D.importe_total-isnull(D.monto_descuento,0) as importe_total");
            strSQL.AppendLine("FROM PAGOS_X_FACTURA A");
            strSQL.AppendLine("INNER JOIN PLANILLA_CAJA B ON A.ID_PLANILLA = B.ID_PLANILLA");
            strSQL.AppendLine("INNER JOIN TURNOS C ON B.ID_TURNO = C.ID_TURNO");
            strSQL.AppendLine("INNER JOIN VENTAS D ON A.ID_FACTURA = D.ID_VENTA AND D.pagado=1");
            strSQL.AppendLine("FULL join USUARIOS u on a.usuario = u.ID");
            strSQL.AppendLine("FULL join USUARIOS u2 on D.id_camarero = u2.ID");
            strSQL.AppendLine("FULL join MESAS m on d.id_mesa=m.id_mesa");
            strSQL.AppendLine("WHERE A.ID_PLANILLA IN(SELECT ID_PLANILLA FROM PLANILLA_CAJA");
            strSQL.AppendLine("      WHERE B.FECHA_PLANILLA between @fecha_desde + ' 00:00' AND @fecha_hasta + ' 23:59' )  AND ");
            strSQL.AppendLine(" b.id_turno=@id_turno AND A.id_sucursal=@id_sucursal AND A.id_empresa=@id_empresa");
            switch (id_tipo_ticket)
            {
                case 1:
                    //Ticket Fiscal
                    strSQL.AppendLine("AND D.NRO_COMP is not NULL ");
                    break;
                case 2:
                    //Ticket No Fiscal
                    strSQL.AppendLine("AND D.NRO_COMP is NULL ");
                    break;
                default:
                    break;
            }
            strSQL.AppendLine("ORDER By fecha");

            //total = 0;
            //cantidad = 0;
            using (SqlConnection cn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    SqlDataReader reader = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    //cmd.Parameters.AddWithValue("@anio", fecha_desde.Year);
                    //cmd.Parameters.AddWithValue("@mes_desde", fecha_desde.Month);
                    //cmd.Parameters.AddWithValue("@mes_hasta", fecha_hasta.Month);
                    //cmd.Parameters.AddWithValue("@dia_desde", fecha_desde.Day);
                    //cmd.Parameters.AddWithValue("@dia_hasta", fecha_hasta.Day);
                    cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                    cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@id_turno", id_turno);
                    cmd.Parameters.AddWithValue("@id_tipo_ticket", id_tipo_ticket);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();
                    return mapeo(reader);
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error in query!" + e.ToString());
                    throw e;
                }
                finally
                { cmd = null; }
            }
            //return strXML;
        }
        public static List<Entity.InformeVenta> InformeVentasTiposTicketExcel(
            DateTime fecha_desde, DateTime fecha_hasta, int id_tipo_ticket, int id_empresa, int id_sucursal)
        {
            List<VENTAS> lst = new List<VENTAS>();
            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            string strXML = "";
            List<Entity.InformeVenta> lstInforme = new List<Entity.InformeVenta>();
            strSQL.AppendLine("set dateformat dmy;");
            strSQL.AppendLine("SELECT DISTINCT");
            strSQL.AppendLine("convert(varchar, d.fecha_venta, 103) + ' ' + convert(varchar, d.fecha_venta, 108) as fecha,");
            strSQL.AppendLine("C.DESCRIPCION AS turno, ");
            strSQL.AppendLine("U.usuario as cajero, ");
            strSQL.AppendLine("u2.USUARIO AS camarero,");
            strSQL.AppendLine("m.NUMERO_MESA as numero_mesa,");
            strSQL.AppendLine("D.id_venta, ");
            strSQL.AppendLine("isnull(RIGHT(REPLICATE('0', 4) + CAST(D.PTO_VTA AS varchar), 4)");
            strSQL.AppendLine("+ '-' + RIGHT(REPLICATE('0', 8) + CAST(D.NRO_COMP AS varchar), 8),0) AS nro_factura, ");
            strSQL.AppendLine("D.tiene_descuento,");
            strSQL.AppendLine("D.importe_total-isnull(D.monto_descuento,0) as importe_total");
            strSQL.AppendLine("FROM PAGOS_X_FACTURA A");
            strSQL.AppendLine("INNER JOIN PLANILLA_CAJA B ON A.ID_PLANILLA = B.ID_PLANILLA");
            strSQL.AppendLine("INNER JOIN TURNOS C ON B.ID_TURNO = C.ID_TURNO");
            strSQL.AppendLine("INNER JOIN VENTAS D ON A.ID_FACTURA = D.ID_VENTA AND D.pagado=1");
            strSQL.AppendLine("FULL join USUARIOS u on a.usuario = u.ID");
            strSQL.AppendLine("FULL join USUARIOS u2 on D.id_camarero = u2.ID");
            strSQL.AppendLine("FULL join MESAS m on d.id_mesa=m.id_mesa");
            strSQL.AppendLine("WHERE A.ID_PLANILLA IN(SELECT ID_PLANILLA FROM PLANILLA_CAJA");
            strSQL.AppendLine("  WHERE B.FECHA_PLANILLA between @fecha_desde + ' 00:00' AND @fecha_hasta + ' 23:59'  ) ");
            strSQL.AppendLine("AND A.id_sucursal=@id_sucursal AND A.id_empresa=@id_empresa");
            switch (id_tipo_ticket)
            {
                case 1:
                    //Ticket Electronico
                    strSQL.AppendLine("AND D.NRO_COMP is not NULL ");
                    break;
                case 2:
                    //Ticket Manual
                    strSQL.AppendLine("AND D.NRO_COMP is NULL ");
                    break;
                default:
                    break;
            }
            strSQL.AppendLine("ORDER By fecha");
            //total = 0;
            //cantidad = 0;
            using (SqlConnection cn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    SqlDataReader reader = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    //cmd.Parameters.AddWithValue("@anio", fecha_desde.Year);
                    //cmd.Parameters.AddWithValue("@mes_desde", fecha_desde.Month);
                    //cmd.Parameters.AddWithValue("@mes_hasta", fecha_hasta.Month);
                    //cmd.Parameters.AddWithValue("@dia_desde", fecha_desde.Day);
                    //cmd.Parameters.AddWithValue("@dia_hasta", fecha_hasta.Day);
                    cmd.Parameters.AddWithValue("@id_tipo_ticket", id_tipo_ticket);
                    cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                    cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();
                    return mapeo(reader);
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error in query!" + e.ToString());
                    throw e;
                }
                finally
                { cmd = null; }
            }
        }
        //*****************************//
        public static List<Entity.InformeProducto> InformeCategoriaYProductoExcel(
            DateTime fecha_desde, DateTime fecha_hasta, int id_cate_producto,
            int id_producto, int id_empresa, int id_sucursal)
        {
            List<VENTAS> lst = new List<VENTAS>();
            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            string strXML = "";
            List<Entity.InformeVenta> lstInforme = new List<Entity.InformeVenta>();
            strSQL.AppendLine("set dateformat dmy;");
            strSQL.AppendLine("select");
            strSQL.AppendLine("p.id as id_producto,");
            strSQL.AppendLine("convert(varchar,V.FECHA_VENTA,103) + ' ' + convert(varchar,V.FECHA_VENTA,108) as fecha_venta,");
            strSQL.AppendLine("v.id_venta, ");
            strSQL.AppendLine("u.USUARIO AS camarero,");
            strSQL.AppendLine("rtrim(ltrim(cp.descripcion)) as categoria,");
            strSQL.AppendLine("substring(rtrim(ltrim(p.nombre)),0,25) as producto,");
            strSQL.AppendLine("dv.importe,");
            strSQL.AppendLine("dv.cantidad, dv.importe*dv.cantidad as total");
            strSQL.AppendLine("from DETALLE_VTAS dv");
            strSQL.AppendLine("INNER JOIN VENTAS V ON V.ID_VENTA = dv.ID_VENTA AND V.pagado=1");
            strSQL.AppendLine("join productos p on p.id = dv.id_producto");
            strSQL.AppendLine("join CATEGORIA_PRODUCTOS cp on cp.id_cate_producto = p.id_cate_producto");
            strSQL.AppendLine("join USUARIOS u on V.id_camarero = u.ID");
            strSQL.AppendLine("WHERE v.fecha_venta>=@fecha_desde + ' 00:00' AND v.fecha_venta<=@fecha_hasta + ' 23:59'  ");
            strSQL.AppendLine("AND p.id_cate_producto=@id_cate_producto");
            strSQL.AppendLine("AND p.id=@id_producto AND V.ID_SUCURSAL=@id_sucursal AND V.id_empresa=@id_empresa");
            strSQL.AppendLine("ORDER By v.fecha_venta");

            //total = 0;
            //cantidad = 0;
            using (SqlConnection cn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    SqlDataReader reader = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    ////cmd.Parameters.AddWithValue("@anio", fecha_desde.Year);
                    ////cmd.Parameters.AddWithValue("@mes_desde", fecha_desde.Month);
                    ////cmd.Parameters.AddWithValue("@mes_hasta", fecha_hasta.Month);
                    ////cmd.Parameters.AddWithValue("@dia_desde", fecha_desde.Day);
                    ////cmd.Parameters.AddWithValue("@dia_hasta", fecha_hasta.Day);
                    cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                    cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@id_cate_producto", id_cate_producto);
                    cmd.Parameters.AddWithValue("@id_producto", id_producto);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();
                    return mapeoInformeProducto(reader);
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error in query!" + e.ToString());
                    throw e;
                }
                finally
                { cmd = null; }
            }
        }
        public static List<Entity.InformeProducto> InformeProductoExcel(DateTime fecha_desde,
            DateTime fecha_hasta, int id_empresa, int id_sucursal)
        {
            List<VENTAS> lst = new List<VENTAS>();
            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            string strXML = "";
            List<Entity.InformeVenta> lstInforme = new List<Entity.InformeVenta>();
            strSQL.AppendLine("set dateformat dmy;");
            strSQL.AppendLine("select");
            strSQL.AppendLine("p.id as id_producto,");
            strSQL.AppendLine("convert(varchar,V.FECHA_VENTA,103) + ' ' + convert(varchar,V.FECHA_VENTA,108) as fecha_venta,");
            strSQL.AppendLine("v.id_venta, ");
            strSQL.AppendLine("u.USUARIO AS camarero,");
            strSQL.AppendLine("rtrim(ltrim(cp.descripcion)) as categoria,");
            strSQL.AppendLine("substring(rtrim(ltrim(p.nombre)),0,25) as producto,");
            strSQL.AppendLine("dv.importe,");
            strSQL.AppendLine("dv.cantidad, dv.importe*dv.cantidad as total");
            strSQL.AppendLine("from DETALLE_VTAS dv");
            strSQL.AppendLine("INNER JOIN VENTAS V ON V.ID_VENTA = dv.ID_VENTA AND V.pagado=1");
            strSQL.AppendLine("join productos p on p.id = dv.id_producto");
            strSQL.AppendLine("join CATEGORIA_PRODUCTOS cp on cp.id_cate_producto = p.id_cate_producto");
            strSQL.AppendLine("join USUARIOS u on V.id_camarero = u.ID");
            strSQL.AppendLine("WHERE v.fecha_venta>=@fecha_desde + ' 00:00' AND v.fecha_venta<=@fecha_hasta + ' 23:59')  ");
            strSQL.AppendLine("AND V.ID_SUCURSAL=@id_sucursal AND V.id_empresa=@id_empresa");
            strSQL.AppendLine("ORDER By v.fecha_venta");

            //total = 0;
            //cantidad = 0;
            using (SqlConnection cn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    SqlDataReader reader = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    //cmd.Parameters.AddWithValue("@anio", fecha_desde.Year);
                    //cmd.Parameters.AddWithValue("@mes_desde", fecha_desde.Month);
                    //cmd.Parameters.AddWithValue("@mes_hasta", fecha_hasta.Month);
                    //cmd.Parameters.AddWithValue("@dia_desde", fecha_desde.Day);
                    //cmd.Parameters.AddWithValue("@dia_hasta", fecha_hasta.Day);
                    //cmd.Parameters.AddWithValue("@id_turno", id_turno);
                    //cmd.Parameters.AddWithValue("@id_camarero", id_camarero);
                    cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                    cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();
                    return mapeoInformeProducto(reader);
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error in query!" + e.ToString());
                    throw e;
                }
                finally
                { cmd = null; }
            }
        }
        //
        //******************VENTAS*****************************************************************//
        public static string InformeVentas_reducido(DateTime fecha_desde, DateTime fecha_hasta,
            int id_tipo_ticket, int id_empresa, int id_sucursal)
        {
            List<VENTAS> lst = new List<VENTAS>();
            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            string strXML = "";
            List<Entity.InformeVenta> lstInforme = new List<Entity.InformeVenta>();
            strSQL.AppendLine("set dateformat dmy;");
            strSQL.AppendLine("SELECT DISTINCT");
            strSQL.AppendLine("convert(varchar,d.fecha_venta,103) + ' ' + convert(varchar,d.fecha_venta,108) as fecha,");
            strSQL.AppendLine("C.DESCRIPCION AS turno, ");
            strSQL.AppendLine("U.usuario as cajero, ");
            strSQL.AppendLine("u2.USUARIO AS camarero,");
            strSQL.AppendLine("m.NUMERO_MESA as numero_mesa,");
            strSQL.AppendLine("D.id_venta, ");
            strSQL.AppendLine("isnull(RIGHT(REPLICATE('0', 4) + CAST(D.PTO_VTA AS varchar), 4)");
            strSQL.AppendLine("+ '-' + RIGHT(REPLICATE('0', 8) + CAST(D.NRO_COMP AS varchar), 8),0) AS nro_factura, ");
            strSQL.AppendLine("D.tiene_descuento,");
            strSQL.AppendLine("D.importe_total-isnull(D.monto_descuento,0) as importe_total,");
            strSQL.AppendLine("dbo.MediosDePagos(d.ID_VENTA) as mediodepago");
            strSQL.AppendLine("FROM PAGOS_X_FACTURA A");
            strSQL.AppendLine("INNER JOIN PLANILLA_CAJA B ON A.ID_PLANILLA = B.ID_PLANILLA");
            strSQL.AppendLine("INNER JOIN TURNOS C ON B.ID_TURNO = C.ID_TURNO");
            strSQL.AppendLine("INNER JOIN VENTAS D ON A.ID_FACTURA = D.ID_VENTA AND D.pagado=1");
            strSQL.AppendLine("FULL join USUARIOS u on a.usuario = u.ID");
            strSQL.AppendLine("FULL join USUARIOS u2 on D.id_camarero = u2.ID");
            strSQL.AppendLine("FULL join MESAS m on d.id_mesa=m.id_mesa");
            strSQL.AppendLine("WHERE A.ID_PLANILLA IN(SELECT ID_PLANILLA FROM PLANILLA_CAJA");
            strSQL.AppendLine("  WHERE B.FECHA_PLANILLA between @fecha_desde + ' 00:00' AND @fecha_hasta + ' 23:59') ");
            switch (id_tipo_ticket)
            {
                case 1:
                    //Ticket Electronico
                    strSQL.AppendLine("AND D.NRO_COMP is not NULL ");
                    break;
                case 2:
                    //Ticket Manual
                    strSQL.AppendLine("AND D.NRO_COMP is NULL ");
                    break;
                default:
                    break;
            }
            strSQL.AppendLine("AND id_empresa=@id_empresa AND id_sucursal=@id_sucursal");
            strSQL.AppendLine("ORDER By fecha");

            //total = 0;
            //cantidad = 0;
            using (SqlConnection cn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    SqlDataReader reader = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    //cmd.Parameters.AddWithValue("@anio", fecha_desde.Year);
                    //cmd.Parameters.AddWithValue("@mes_desde", fecha_desde.Month);
                    //cmd.Parameters.AddWithValue("@mes_hasta", fecha_hasta.Month);
                    //cmd.Parameters.AddWithValue("@dia_desde", fecha_desde.Day);
                    //cmd.Parameters.AddWithValue("@dia_hasta", fecha_hasta.Day);
                    cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                    cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@id_tipo_ticket", id_tipo_ticket);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        strXML = DAL.DBHelper.GetXML("Ventas", "Venta", reader, 0, 0);
                    }
                    else
                    {
                        strXML = "<Ventas/>";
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
            return strXML;
        }
        public static string InformeVentasCamarero_reducido(DateTime fecha_desde,
            DateTime fecha_hasta, int id_camarero, int id_empresa, int id_sucursal)
        {
            List<VENTAS> lst = new List<VENTAS>();
            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            string strXML = "";
            List<Entity.InformeVenta> lstInforme = new List<Entity.InformeVenta>();
            strSQL.AppendLine("set dateformat dmy;");
            strSQL.AppendLine("SELECT DISTINCT");
            strSQL.AppendLine("convert(varchar,d.fecha_venta,103) + ' ' + convert(varchar,d.fecha_venta,108) as fecha,");
            strSQL.AppendLine("C.DESCRIPCION AS turno, ");
            strSQL.AppendLine("U.usuario as cajero, ");
            strSQL.AppendLine("u2.USUARIO AS camarero,");
            strSQL.AppendLine("m.NUMERO_MESA as numero_mesa,");
            strSQL.AppendLine("D.id_venta, ");
            strSQL.AppendLine("isnull(RIGHT(REPLICATE('0', 4) + CAST(PTO_VTA AS varchar), 4)");
            strSQL.AppendLine("+ '-' + RIGHT(REPLICATE('0', 8) + CAST(NRO_COMP AS varchar), 8),0) AS nro_factura, ");
            strSQL.AppendLine("D.tiene_descuento,");
            strSQL.AppendLine("D.importe_total-isnull(D.monto_descuento,0) as importe_total,");
            strSQL.AppendLine("dbo.MediosDePagos(d.ID_VENTA) as mediodepago");
            strSQL.AppendLine("FROM PAGOS_X_FACTURA A");
            strSQL.AppendLine("INNER JOIN PLANILLA_CAJA B ON A.ID_PLANILLA = B.ID_PLANILLA");
            strSQL.AppendLine("INNER JOIN TURNOS C ON B.ID_TURNO = C.ID_TURNO");
            strSQL.AppendLine("INNER JOIN VENTAS D ON A.ID_FACTURA = D.ID_VENTA AND D.pagado=1");
            strSQL.AppendLine("FULL join USUARIOS u on a.usuario = u.ID");
            strSQL.AppendLine("FULL join USUARIOS u2 on D.id_camarero = u2.ID");
            strSQL.AppendLine("FULL join MESAS m on d.id_mesa=m.id_mesa");
            strSQL.AppendLine("WHERE A.ID_PLANILLA IN(SELECT ID_PLANILLA FROM PLANILLA_CAJA");
            strSQL.AppendLine("      WHERE B.FECHA_PLANILLA between @fecha_desde + ' 00:00' AND  @fecha_hasta + ' 23:59') AND ");
            strSQL.AppendLine("u2.id=@id_camarero AND A.id_sucursal=@id_sucursal AND A.id_empresa=@id_empresa");
            strSQL.AppendLine("ORDER By fecha");

            //total = 0;
            //cantidad = 0;
            using (SqlConnection cn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    SqlDataReader reader = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    //cmd.Parameters.AddWithValue("@anio", fecha_desde.Year);
                    //cmd.Parameters.AddWithValue("@mes_desde", fecha_desde.Month);
                    //cmd.Parameters.AddWithValue("@mes_hasta", fecha_hasta.Month);
                    //cmd.Parameters.AddWithValue("@dia_desde", fecha_desde.Day);
                    //cmd.Parameters.AddWithValue("@dia_hasta", fecha_hasta.Day);
                    cmd.Parameters.AddWithValue("@id_camarero", id_camarero);
                    cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                    cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        strXML = DAL.DBHelper.GetXML("Ventas", "Venta", reader, 0, 0);
                    }
                    else
                    {
                        strXML = "<Ventas/>";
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
            return strXML;
        }
        public static string InformeVentasTurno_reducido(DateTime fecha_desde,
            DateTime fecha_hasta, int id_tipo_ticket, int id_turno, int id_empresa, int id_sucursal)
        {
            List<VENTAS> lst = new List<VENTAS>();
            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            string strXML = "";
            List<Entity.InformeVenta> lstInforme = new List<Entity.InformeVenta>();
            strSQL.AppendLine("set dateformat dmy;");
            strSQL.AppendLine("SELECT DISTINCT");
            //strSQL.AppendLine("convert(varchar, A.fecha, 22) as fecha, ");
            strSQL.AppendLine("convert(varchar,d.fecha_venta,103) + ' ' + convert(varchar,d.fecha_venta,108) as fecha,");
            strSQL.AppendLine("C.DESCRIPCION AS turno, ");
            strSQL.AppendLine("U.usuario as cajero, ");
            strSQL.AppendLine("u2.USUARIO AS camarero,");
            strSQL.AppendLine("m.NUMERO_MESA as numero_mesa,");
            strSQL.AppendLine("D.id_venta, ");
            strSQL.AppendLine("isnull(RIGHT(REPLICATE('0', 4) + CAST(PTO_VTA AS varchar), 4)");
            strSQL.AppendLine("+ '-' + RIGHT(REPLICATE('0', 8) + CAST(NRO_COMP AS varchar), 8),0) AS nro_factura, ");
            strSQL.AppendLine("D.tiene_descuento,");
            strSQL.AppendLine("D.importe_total-isnull(D.monto_descuento,0) as importe_total,");
            strSQL.AppendLine("dbo.MediosDePagos(d.ID_VENTA) as mediodepago");
            strSQL.AppendLine("FROM PAGOS_X_FACTURA A");
            strSQL.AppendLine("INNER JOIN PLANILLA_CAJA B ON A.ID_PLANILLA = B.ID_PLANILLA");
            strSQL.AppendLine("INNER JOIN TURNOS C ON B.ID_TURNO = C.ID_TURNO");
            strSQL.AppendLine("INNER JOIN VENTAS D ON A.ID_FACTURA = D.ID_VENTA AND D.pagado=1");
            strSQL.AppendLine("FULL join USUARIOS u on a.usuario = u.ID");
            strSQL.AppendLine("FULL join USUARIOS u2 on D.id_camarero = u2.ID");
            strSQL.AppendLine("FULL join MESAS m on d.id_mesa=m.id_mesa");
            strSQL.AppendLine("WHERE A.ID_PLANILLA IN(SELECT ID_PLANILLA FROM PLANILLA_CAJA");
            //strSQL.AppendLine("    WHERE YEAR(FECHA_PLANILLA) = @anio AND MONTH(FECHA_PLANILLA) between @mes_desde and @mes_hasta ");
            //strSQL.AppendLine("    AND DAY(FECHA_PLANILLA) between @dia_desde and @dia_hasta) AND ");
            strSQL.AppendLine("      WHERE B.FECHA_PLANILLA between @fecha_desde + ' 00:00' AND @fecha_hasta + ' 23:59') AND ");
            strSQL.AppendLine(" b.id_turno=@id_turno ");
            switch (id_tipo_ticket)
            {
                case 1:
                    //Ticket Fiscal
                    strSQL.AppendLine("AND D.NRO_COMP is not NULL ");
                    break;
                case 2:
                    //Ticket No Fiscal
                    strSQL.AppendLine("AND D.NRO_COMP is NULL ");
                    break;
                default:
                    break;
            }
            strSQL.AppendLine("AND A.id_sucursal=@id_sucursal");
            strSQL.AppendLine("AND A.id_empresa=@id_empresa");

            strSQL.AppendLine("ORDER By fecha");

            //total = 0;
            //cantidad = 0;
            using (SqlConnection cn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    SqlDataReader reader = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    //cmd.Parameters.AddWithValue("@anio", fecha_desde.Year);
                    //cmd.Parameters.AddWithValue("@mes_desde", fecha_desde.Month);
                    //cmd.Parameters.AddWithValue("@mes_hasta", fecha_hasta.Month);
                    //cmd.Parameters.AddWithValue("@dia_desde", fecha_desde.Day);
                    //cmd.Parameters.AddWithValue("@dia_hasta", fecha_hasta.Day);
                    cmd.Parameters.AddWithValue("@id_turno", id_turno);
                    cmd.Parameters.AddWithValue("@id_tipo_ticket", id_tipo_ticket);
                    cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                    cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        strXML = DAL.DBHelper.GetXML("Ventas", "Venta", reader, 0, 0);
                    }
                    else
                    {
                        strXML = "<Ventas/>";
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
            return strXML;
        }
        public static string InformeVentasTurnoCamarero_reducido(DateTime fecha_desde,
            DateTime fecha_hasta, int id_turno, int id_camarero, int id_empresa, int id_sucursal)
        {
            List<VENTAS> lst = new List<VENTAS>();
            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            string strXML = "";
            List<Entity.InformeVenta> lstInforme = new List<Entity.InformeVenta>();
            strSQL.AppendLine("SELECT DISTINCT");
            //strSQL.AppendLine("convert(varchar, A.fecha, 22) as fecha, ");
            strSQL.AppendLine("convert(varchar,d.fecha_venta,103) + ' ' + convert(varchar,d.fecha_venta,108) as fecha,");
            strSQL.AppendLine("C.DESCRIPCION AS turno, ");
            strSQL.AppendLine("U.usuario as cajero, ");
            strSQL.AppendLine("u2.USUARIO AS camarero,");
            strSQL.AppendLine("m.NUMERO_MESA as numero_mesa,");
            strSQL.AppendLine("D.id_venta, ");
            strSQL.AppendLine("isnull(RIGHT(REPLICATE('0', 4) + CAST(PTO_VTA AS varchar), 4)");
            strSQL.AppendLine("+ '-' + RIGHT(REPLICATE('0', 8) + CAST(NRO_COMP AS varchar), 8),0) AS nro_factura, ");
            strSQL.AppendLine("D.tiene_descuento,");
            strSQL.AppendLine("D.importe_total-isnull(D.monto_descuento,0) as importe_total,");
            strSQL.AppendLine("dbo.MediosDePagos(d.ID_VENTA) as mediodepago");
            strSQL.AppendLine("FROM PAGOS_X_FACTURA A");
            strSQL.AppendLine("INNER JOIN PLANILLA_CAJA B ON A.ID_PLANILLA = B.ID_PLANILLA");
            strSQL.AppendLine("INNER JOIN TURNOS C ON B.ID_TURNO = C.ID_TURNO");
            strSQL.AppendLine("INNER JOIN VENTAS D ON A.ID_FACTURA = D.ID_VENTA AND D.pagado=1");
            strSQL.AppendLine("FULL join USUARIOS u on a.usuario = u.ID");
            strSQL.AppendLine("FULL join USUARIOS u2 on D.id_camarero = u2.ID");
            strSQL.AppendLine("FULL join MESAS m on d.id_mesa=m.id_mesa");
            strSQL.AppendLine("WHERE A.ID_PLANILLA IN(SELECT ID_PLANILLA FROM PLANILLA_CAJA");
            //strSQL.AppendLine("    WHERE YEAR(FECHA_PLANILLA) = @anio AND MONTH(FECHA_PLANILLA) between @mes_desde and @mes_hasta ");
            //strSQL.AppendLine("    AND DAY(FECHA_PLANILLA) between @dia_desde and @dia_hasta) AND ");
            strSQL.AppendLine("      WHERE B.FECHA_PLANILLA between @fecha_desde + ' 00:00' AND @fecha_hasta + ' 23:59') AND ");
            strSQL.AppendLine(" b.id_turno=@id_turno AND u2.id=@id_camarero");
            strSQL.AppendLine("AND A.id_sucursal=@id_sucursal");
            strSQL.AppendLine("AND A.id_empresa=@id_empresa");

            strSQL.AppendLine("ORDER By fecha");

            //total = 0;
            //cantidad = 0;
            using (SqlConnection cn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    SqlDataReader reader = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    //cmd.Parameters.AddWithValue("@anio", fecha_desde.Year);
                    //cmd.Parameters.AddWithValue("@mes_desde", fecha_desde.Month);
                    //cmd.Parameters.AddWithValue("@mes_hasta", fecha_hasta.Month);
                    //cmd.Parameters.AddWithValue("@dia_desde", fecha_desde.Day);
                    //cmd.Parameters.AddWithValue("@dia_hasta", fecha_hasta.Day);
                    cmd.Parameters.AddWithValue("@id_turno", id_turno);
                    cmd.Parameters.AddWithValue("@id_camarero", id_camarero);
                    cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                    cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        strXML = DAL.DBHelper.GetXML("Ventas", "Venta", reader, 0, 0);
                    }
                    else
                    {
                        strXML = "<Ventas/>";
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
            return strXML;
        }
        //
        public static List<Entity.InformeVenta> InformeVentasTurnoExcel_reducido(
            DateTime fecha_desde, DateTime fecha_hasta,
            int id_tipo_ticket, int id_turno, int id_empresa, int id_sucursal)
        {
            List<VENTAS> lst = new List<VENTAS>();
            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            string strXML = "";
            List<Entity.InformeVenta> lstInforme = new List<Entity.InformeVenta>();
            strSQL.AppendLine("set dateformat dmy;");
            strSQL.AppendLine("SELECT DISTINCT");
            //strSQL.AppendLine("convert(varchar, A.fecha, 22) as fecha, ");
            //strSQL.AppendLine("A.fecha, ");
            strSQL.AppendLine("convert(varchar,d.fecha_venta,103) + ' ' + convert(varchar,d.fecha_venta,108) as fecha,");
            strSQL.AppendLine("C.DESCRIPCION AS turno, ");
            strSQL.AppendLine("U.usuario as cajero, ");
            strSQL.AppendLine("u2.USUARIO AS camarero,");
            strSQL.AppendLine("m.NUMERO_MESA as numero_mesa,");
            strSQL.AppendLine("D.id_venta, ");
            strSQL.AppendLine("isnull(RIGHT(REPLICATE('0', 4) + CAST(PTO_VTA AS varchar), 4)");
            strSQL.AppendLine("+ '-' + RIGHT(REPLICATE('0', 8) + CAST(NRO_COMP AS varchar), 8),0) AS nro_factura, ");
            strSQL.AppendLine("D.tiene_descuento,");
            strSQL.AppendLine("D.importe_total-isnull(D.monto_descuento,0) as importe_total,");
            strSQL.AppendLine("dbo.MediosDePagos(d.ID_VENTA) as mediodepago");
            strSQL.AppendLine("FROM PAGOS_X_FACTURA A");
            strSQL.AppendLine("INNER JOIN PLANILLA_CAJA B ON A.ID_PLANILLA = B.ID_PLANILLA");
            strSQL.AppendLine("INNER JOIN TURNOS C ON B.ID_TURNO = C.ID_TURNO");
            strSQL.AppendLine("INNER JOIN VENTAS D ON A.ID_FACTURA = D.ID_VENTA AND D.pagado=1");
            strSQL.AppendLine("FULL join USUARIOS u on a.usuario = u.ID");
            strSQL.AppendLine("FULL join USUARIOS u2 on D.id_camarero = u2.ID");
            strSQL.AppendLine("FULL join MESAS m on d.id_mesa=m.id_mesa");
            strSQL.AppendLine("WHERE A.ID_PLANILLA IN(SELECT ID_PLANILLA FROM PLANILLA_CAJA");
            //strSQL.AppendLine("    WHERE YEAR(FECHA_PLANILLA) = @anio AND MONTH(FECHA_PLANILLA) between @mes_desde and @mes_hasta ");
            //strSQL.AppendLine("    AND DAY(FECHA_PLANILLA) between @dia_desde and @dia_hasta) AND ");
            strSQL.AppendLine("      WHERE B.FECHA_PLANILLA between @fecha_desde + ' 00:00' AND @fecha_hasta + ' 23:59') AND ");
            strSQL.AppendLine(" b.id_turno=@id_turno ");
            strSQL.AppendLine(" order by a.fecha");
            switch (id_tipo_ticket)
            {
                case 1:
                    //Ticket Fiscal
                    strSQL.AppendLine("AND D.NRO_COMP is not NULL ");
                    break;
                case 2:
                    //Ticket No Fiscal
                    strSQL.AppendLine("AND D.NRO_COMP is NULL ");
                    break;
                default:
                    break;
            }
            strSQL.AppendLine("AND A.id_sucursal=@id_sucursal");
            strSQL.AppendLine("AND A.id_empresa=@id_empresa");

            strSQL.AppendLine("ORDER By fecha");

            //total = 0;
            //cantidad = 0;
            using (SqlConnection cn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    SqlDataReader reader = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    //cmd.Parameters.AddWithValue("@anio", fecha_desde.Year);
                    //cmd.Parameters.AddWithValue("@mes_desde", fecha_desde.Month);
                    //cmd.Parameters.AddWithValue("@mes_hasta", fecha_hasta.Month);
                    //cmd.Parameters.AddWithValue("@dia_desde", fecha_desde.Day);
                    //cmd.Parameters.AddWithValue("@dia_hasta", fecha_hasta.Day);
                    cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                    cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@id_turno", id_turno);
                    cmd.Parameters.AddWithValue("@id_tipo_ticket", id_tipo_ticket);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();
                    return mapeo2(reader);
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error in query!" + e.ToString());
                    throw e;
                }
                finally
                { cmd = null; }
            }
            //return strXML;
        }
        public static List<Entity.InformeVenta> InformeVentasTiposTicketExcel_reducido(
            DateTime fecha_desde, DateTime fecha_hasta, 
            int id_tipo_ticket, int id_empresa, int id_sucursal)
        {
            List<VENTAS> lst = new List<VENTAS>();
            SqlCommand cmd;
            StringBuilder strSQL = new StringBuilder();
            string strXML = "";
            List<Entity.InformeVenta> lstInforme = new List<Entity.InformeVenta>();
            strSQL.AppendLine("set dateformat dmy;");
            strSQL.AppendLine("SELECT DISTINCT");
            //strSQL.AppendLine("convert(varchar, A.fecha, 22) as fecha, ");
            //strSQL.AppendLine("A.fecha, ");
            strSQL.AppendLine("convert(varchar, d.fecha_venta, 103) + ' ' + convert(varchar, d.fecha_venta, 108) as fecha,");
            strSQL.AppendLine("C.DESCRIPCION AS turno, ");
            strSQL.AppendLine("U.usuario as cajero, ");
            strSQL.AppendLine("u2.USUARIO AS camarero,");
            strSQL.AppendLine("m.NUMERO_MESA as numero_mesa,");
            strSQL.AppendLine("D.id_venta, ");
            strSQL.AppendLine("isnull(RIGHT(REPLICATE('0', 4) + CAST(D.PTO_VTA AS varchar), 4)");
            strSQL.AppendLine("+ '-' + RIGHT(REPLICATE('0', 8) + CAST(D.NRO_COMP AS varchar), 8),0) AS nro_factura, ");
            strSQL.AppendLine("D.tiene_descuento,");
            strSQL.AppendLine("D.importe_total-isnull(D.monto_descuento,0) as importe_total,");
            strSQL.AppendLine("dbo.MediosDePagos(d.ID_VENTA) as mediodepago");
            strSQL.AppendLine("FROM PAGOS_X_FACTURA A");
            strSQL.AppendLine("INNER JOIN PLANILLA_CAJA B ON A.ID_PLANILLA = B.ID_PLANILLA");
            strSQL.AppendLine("INNER JOIN TURNOS C ON B.ID_TURNO = C.ID_TURNO");
            strSQL.AppendLine("INNER JOIN VENTAS D ON A.ID_FACTURA = D.ID_VENTA AND D.pagado=1");
            strSQL.AppendLine("FULL join USUARIOS u on a.usuario = u.ID");
            strSQL.AppendLine("FULL join USUARIOS u2 on D.id_camarero = u2.ID");
            strSQL.AppendLine("FULL join MESAS m on d.id_mesa=m.id_mesa");
            strSQL.AppendLine("WHERE A.ID_PLANILLA IN(SELECT ID_PLANILLA FROM PLANILLA_CAJA");
            //strSQL.AppendLine("WHERE YEAR(FECHA_PLANILLA) = @anio AND MONTH(FECHA_PLANILLA) between @mes_desde and @mes_hasta ");
            //strSQL.AppendLine("AND DAY(FECHA_PLANILLA) between @dia_desde and @dia_hasta) ");
            strSQL.AppendLine("  WHERE  B.FECHA_PLANILLA between @fecha_desde + ' 00:00' AND @fecha_hasta + ' 23:59') ");

            switch (id_tipo_ticket)
            {
                case 1:
                    //Ticket Electronico
                    strSQL.AppendLine("AND D.NRO_COMP is not NULL ");
                    break;
                case 2:
                    //Ticket Manual
                    strSQL.AppendLine("AND D.NRO_COMP is NULL ");
                    break;
                default:
                    break;
            }
            strSQL.AppendLine("AND A.id_sucursal=@id_sucursal");
            strSQL.AppendLine("AND A.id_empresa=@id_empresa");

            strSQL.AppendLine("ORDER By fecha");
            //total = 0;
            //cantidad = 0;
            using (SqlConnection cn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    SqlDataReader reader = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    //cmd.Parameters.AddWithValue("@anio", fecha_desde.Year);
                    //cmd.Parameters.AddWithValue("@mes_desde", fecha_desde.Month);
                    //cmd.Parameters.AddWithValue("@mes_hasta", fecha_hasta.Month);
                    //cmd.Parameters.AddWithValue("@dia_desde", fecha_desde.Day);
                    //cmd.Parameters.AddWithValue("@dia_hasta", fecha_hasta.Day);
                    cmd.Parameters.AddWithValue("@id_tipo_ticket", id_tipo_ticket);
                    cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                    cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();
                    return mapeo2(reader);
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error in query!" + e.ToString());
                    throw e;
                }
                finally
                { cmd = null; }
            }
        }

    }
}
