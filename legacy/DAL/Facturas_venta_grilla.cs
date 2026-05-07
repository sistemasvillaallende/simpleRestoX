using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class Facturas_venta_grilla : DALBase
    {
        public int ID_VENTA { get; set; }
        public DateTime FECHA_VENTA { get; set; }
        public string CAMARERO { get; set; }
        public string CLIENTE { get; set; }
        public int MESA { get; set; }
        public int COMANDA { get; set; }
        public decimal IMPORTE_TOTAL { get; set; }
        public int TIPO_COMPROBANTE { get; set; }
        public Int64 CAE { get; set; }
        public int PTO_VTA { get; set; }
        public Int64 NRO_COMP { get; set; }
        public Int64 CUIT_CLIENTE { get; set; }

        //ANULA
        public DateTime? FECHA_ANULA { get; set; }
        public int TIPO_COMPROBANTE_ANULA { get; set; }
        public Int64 CAE_ANULA { get; set; }
        public int PTO_VTA_ANULA { get; set; }
        public Int64 NRO_COMP_ANULA { get; set; }
        public int USUARIO_ANULA { get; set; }
        public int USUARIO_FACTURA { get; set; }

        public Facturas_venta_grilla()
        {
            ID_VENTA = 0;
            FECHA_VENTA = DateTime.Now;
            CAMARERO = string.Empty;
            CLIENTE = string.Empty;
            MESA = 0;
            COMANDA = 0;
            IMPORTE_TOTAL = 0;
            TIPO_COMPROBANTE = 0;
            CAE = 0;
            PTO_VTA = 0;
            NRO_COMP = 0;
            CUIT_CLIENTE = 0;
            //ANULA
            FECHA_ANULA = null;
            TIPO_COMPROBANTE_ANULA = 0;
            CAE_ANULA = 0;
            PTO_VTA_ANULA = 0;
            NRO_COMP_ANULA = 0;
            USUARIO_ANULA = 0;
            USUARIO_FACTURA = 0;
        }

        public static string readIva_ventasXml(DateTime fecha_desde, DateTime fecha_hasta)
        {
            string strXML = "";
            try
            {
                List<Facturas_venta_grilla> lst = new List<Facturas_venta_grilla>();
                Facturas_venta_grilla obj;
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("set dateformat dmy;");
                sql.AppendLine("SELECT");
                sql.AppendLine("a.ID_VENTA,");
                //sql.AppendLine("a.FECHA_VENTA as fecha_venta,");
                sql.AppendLine("convert(varchar, A.FECHA_VENTA, 103) + ' ' + convert(varchar, A.FECHA_VENTA, 108) as fecha_venta,");
                sql.AppendLine("a.FECHA_VENTA as fecha_venta,");
                sql.AppendLine("b.USUARIO AS camarero,");
                sql.AppendLine("c.APELLIDO + ', ' + c.NOMBRE AS cliente,");
                sql.AppendLine("d.NUMERO_MESA AS mesa,");
                sql.AppendLine("a.ID_COMANDA AS comanda,");
                sql.AppendLine("a.IMPORTE_TOTAL as importe_total,");
                //sql.AppendLine("a.TIPO_COMPROBANTE,");
                //sql.AppendLine("a.CAE, ");
                //sql.AppendLine("a.PTO_VTA,");
                //sql.AppendLine("a.NRO_COMP,");
                sql.AppendLine("isnull(RIGHT(REPLICATE('0', 4) + CAST(a.PTO_VTA AS varchar), 4)");
                sql.AppendLine("+ RIGHT(REPLICATE('0', 8) + CAST(a.NRO_COMP AS varchar), 8),0) AS nro_factura, ");
                sql.AppendLine("a.CUIT_CLIENTE as cuit_cliente,");
                sql.AppendLine("a.FECHA_ANULA as fecha_anula,");
                //sql.AppendLine("a.TIPO_COMPROBANTE_ANULA,");
                //sql.AppendLine("a.CAE_ANULA,");
                //sql.AppendLine("a.PTO_VTA_ANULA,");
                //sql.AppendLine("a.NRO_COMP_ANULA,");
                sql.AppendLine("isnull(RIGHT(REPLICATE('0', 4) + CAST(a.PTO_VTA_ANULA AS varchar), 4)");
                sql.AppendLine("+ RIGHT(REPLICATE('0', 8) + CAST(a.NRO_COMP_ANULA AS varchar), 8),0) AS nro_comp_anula, ");
                sql.AppendLine("a.USUARIO_ANULA,");
                sql.AppendLine("a.USUARIO_FACTURA");
                sql.AppendLine("FROM VENTAS a");
                sql.AppendLine("INNER JOIN USUARIOS b ON a.ID_CAMARERO = b.ID");
                sql.AppendLine("INNER JOIN CLIENTES c ON a.ID_CLIENTE = c.ID");
                sql.AppendLine("INNER JOIN MESAS d ON a.ID_MESA = d.ID_MESA");
                sql.AppendLine("WHERE PAGADO = 1 AND a.NRO_COMP is not null");
                sql.AppendLine("AND YEAR(a.FECHA_VENTA) = @anio AND MONTH(a.FECHA_VENTA) between @mes_desde and @mes_hasta ");
                sql.AppendLine("AND DAY(a.FECHA_VENTA) between @dia_desde and @dia_hasta ");
                //sql.AppendLine("AND a.FECHA_VENTA between @fecha_desde AND @fecha_hasta");
                sql.AppendLine("ORDER BY a.FECHA_VENTA DESC");

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@anio", fecha_desde.Year);
                    cmd.Parameters.AddWithValue("@mes_desde", fecha_desde.Month);
                    cmd.Parameters.AddWithValue("@mes_hasta", fecha_hasta.Month);
                    cmd.Parameters.AddWithValue("@dia_desde", fecha_desde.Day);
                    cmd.Parameters.AddWithValue("@dia_hasta", fecha_hasta.Day);
                    //cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                    //cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                    cmd.Connection.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        strXML = DAL.DBHelper.GetXML("Ventas", "Venta", dr, 0, 0);
                    }
                    else
                    {
                        strXML = "<Ventas/>";
                    }
                }
                return strXML;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static List<Facturas_venta_grilla> readIva_ventas(DateTime fecha_desde, DateTime fecha_hasta)
        {
            try
            {
                List<Facturas_venta_grilla> lst = new List<Facturas_venta_grilla>();
                Facturas_venta_grilla obj;
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("set dateformat dmy;");
                sql.AppendLine("SELECT");
                sql.AppendLine("a.ID_VENTA,");
                sql.AppendLine("a.FECHA_VENTA,");
                //sql.AppendLine("convert(varchar, A.FECHA_VENTA, 103) + ' ' + convert(varchar, A.FECHA_VENTA, 108) as FECHA_VENTA,");
                sql.AppendLine("b.USUARIO AS CAMARERO,");
                sql.AppendLine("c.APELLIDO + ', ' + c.NOMBRE AS CLIENTE,");
                sql.AppendLine("d.NUMERO_MESA AS MESA,");
                sql.AppendLine("a.ID_COMANDA AS COMANDA,");
                sql.AppendLine("a.IMPORTE_TOTAL,");
                //sql.AppendLine("a.TIPO_COMPROBANTE,");
                //sql.AppendLine("a.CAE, ");
                //sql.AppendLine("a.PTO_VTA,");
                //sql.AppendLine("a.NRO_COMP,");
                sql.AppendLine("isnull(RIGHT(REPLICATE('0', 4) + CAST(a.PTO_VTA AS varchar), 4)");
                sql.AppendLine("+ RIGHT(REPLICATE('0', 8) + CAST(a.NRO_COMP AS varchar), 8),0) AS NRO_COMP, ");
                sql.AppendLine("a.CUIT_CLIENTE,");
                sql.AppendLine("a.FECHA_ANULA,");
                //sql.AppendLine("a.TIPO_COMPROBANTE_ANULA,");
                //sql.AppendLine("a.CAE_ANULA,");
                //sql.AppendLine("a.PTO_VTA_ANULA,");
                //sql.AppendLine("a.NRO_COMP_ANULA,");
                sql.AppendLine("isnull(RIGHT(REPLICATE('0', 4) + CAST(a.PTO_VTA_ANULA AS varchar), 4)");
                sql.AppendLine("+ RIGHT(REPLICATE('0', 8) + CAST(a.NRO_COMP_ANULA AS varchar), 8),0) AS NRO_COMP_ANULA, ");
                sql.AppendLine("a.USUARIO_ANULA,");
                sql.AppendLine("a.USUARIO_FACTURA");
                sql.AppendLine("FROM VENTAS a");
                sql.AppendLine("INNER JOIN USUARIOS b ON a.ID_CAMARERO = b.ID");
                sql.AppendLine("INNER JOIN CLIENTES c ON a.ID_CLIENTE = c.ID");
                sql.AppendLine("INNER JOIN MESAS d ON a.ID_MESA = d.ID_MESA");
                sql.AppendLine("WHERE PAGADO = 1 AND a.NRO_COMP is not null");
                sql.AppendLine("AND YEAR(a.FECHA_VENTA) = @anio AND MONTH(a.FECHA_VENTA) between @mes_desde and @mes_hasta ");
                sql.AppendLine("AND DAY(a.FECHA_VENTA) between @dia_desde and @dia_hasta ");
                //sql.AppendLine("AND a.FECHA_VENTA between @fecha_desde AND @fecha_hasta");
                sql.AppendLine("ORDER BY a.FECHA_VENTA DESC");

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@anio", fecha_desde.Year);
                    cmd.Parameters.AddWithValue("@mes_desde", fecha_desde.Month);
                    cmd.Parameters.AddWithValue("@mes_hasta", fecha_hasta.Month);
                    cmd.Parameters.AddWithValue("@dia_desde", fecha_desde.Day);
                    cmd.Parameters.AddWithValue("@dia_hasta", fecha_hasta.Day);
                    //cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                    //cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                    cmd.Connection.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_VENTA = dr.GetOrdinal("ID_VENTA");
                        int FECHA_VENTA = dr.GetOrdinal("FECHA_VENTA");
                        int CAMARERO = dr.GetOrdinal("CAMARERO");
                        int CLIENTE = dr.GetOrdinal("CLIENTE");
                        int MESA = dr.GetOrdinal("MESA");
                        int COMANDA = dr.GetOrdinal("COMANDA");
                        int IMPORTE_TOTAL = dr.GetOrdinal("IMPORTE_TOTAL");
                        //int TIPO_COMPROBANTE = dr.GetOrdinal("TIPO_COMPROBANTE");

                        //int CAE = dr.GetOrdinal("CAE");
                        //int PTO_VTA = dr.GetOrdinal("PTO_VTA");
                        int NRO_COMP = dr.GetOrdinal("NRO_COMP");
                        int CUIT_CLIENTE = dr.GetOrdinal("CUIT_CLIENTE");

                        //ANULA
                        int FECHA_ANULA = dr.GetOrdinal("FECHA_ANULA");
                        //int TIPO_COMPROBANTE_ANULA = dr.GetOrdinal("TIPO_COMPROBANTE_ANULA");
                        //int CAE_ANULA = dr.GetOrdinal("CAE_ANULA");
                        //int PTO_VTA_ANULA = dr.GetOrdinal("PTO_VTA_ANULA");
                        int NRO_COMP_ANULA = dr.GetOrdinal("NRO_COMP_ANULA");
                        int USUARIO_ANULA = dr.GetOrdinal("USUARIO_ANULA");
                        int USUARIO_FACTURA = dr.GetOrdinal("USUARIO_FACTURA");

                        while (dr.Read())
                        {
                            obj = new Facturas_venta_grilla();
                            if (!dr.IsDBNull(ID_VENTA)) { obj.ID_VENTA = dr.GetInt32(ID_VENTA); }
                            if (!dr.IsDBNull(FECHA_VENTA)) { obj.FECHA_VENTA = dr.GetDateTime(FECHA_VENTA); }
                            if (!dr.IsDBNull(CAMARERO)) { obj.CAMARERO = dr.GetString(CAMARERO); }
                            if (!dr.IsDBNull(CLIENTE)) { obj.CLIENTE = dr.GetString(CLIENTE); }

                            if (!dr.IsDBNull(MESA)) { obj.MESA = dr.GetInt32(MESA); }
                            if (!dr.IsDBNull(COMANDA)) { obj.COMANDA = dr.GetInt32(COMANDA); }
                            if (!dr.IsDBNull(IMPORTE_TOTAL)) { obj.IMPORTE_TOTAL = dr.GetDecimal(IMPORTE_TOTAL); }
                            //if (!dr.IsDBNull(TIPO_COMPROBANTE)) { obj.TIPO_COMPROBANTE = dr.GetInt32(TIPO_COMPROBANTE); }
                            //if (!dr.IsDBNull(CAE)) { obj.CAE = dr.GetInt64(CAE); }
                            //if (!dr.IsDBNull(PTO_VTA)) { obj.PTO_VTA = dr.GetInt32(PTO_VTA); }

                            if (!dr.IsDBNull(NRO_COMP)) { obj.NRO_COMP = Convert.ToInt64(dr.GetString(NRO_COMP)); }
                            if (!dr.IsDBNull(CUIT_CLIENTE)) { obj.CUIT_CLIENTE = dr.GetInt64(CUIT_CLIENTE); }

                            //ANULA
                            if (!dr.IsDBNull(FECHA_ANULA)) { obj.FECHA_ANULA = dr.GetDateTime(FECHA_ANULA); }
                            //if (!dr.IsDBNull(TIPO_COMPROBANTE_ANULA)) { obj.TIPO_COMPROBANTE_ANULA = dr.GetInt32(TIPO_COMPROBANTE_ANULA); }
                            //if (!dr.IsDBNull(CAE_ANULA)) { obj.CAE_ANULA = dr.GetInt64(CAE_ANULA); }
                            //if (!dr.IsDBNull(PTO_VTA_ANULA)) { obj.PTO_VTA_ANULA = dr.GetInt32(PTO_VTA_ANULA); }
                            if (!dr.IsDBNull(NRO_COMP_ANULA)) { obj.NRO_COMP_ANULA = Convert.ToInt64(dr.GetString(NRO_COMP_ANULA)); }
                            if (!dr.IsDBNull(USUARIO_ANULA)) { obj.USUARIO_ANULA = dr.GetInt32(USUARIO_ANULA); }
                            if (!dr.IsDBNull(USUARIO_FACTURA)) { obj.USUARIO_FACTURA = dr.GetInt32(USUARIO_FACTURA); }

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

        public static List<Facturas_venta_grilla> read()
        {
            try
            {
                List<Facturas_venta_grilla> lst = new List<Facturas_venta_grilla>();
                Facturas_venta_grilla obj;
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("set dateformat dmy;");
                sql.AppendLine("SELECT");
                sql.AppendLine("a.ID_VENTA,");
                sql.AppendLine("a.FECHA_VENTA,");
                //sql.AppendLine("convert(varchar, A.FECHA_VENTA, 103) + ' ' + convert(varchar, A.FECHA_VENTA, 108) as FECHA_VENTA,");
                sql.AppendLine("b.USUARIO AS CAMARERO,");
                sql.AppendLine("c.APELLIDO + ', ' + c.NOMBRE AS CLIENTE,");
                sql.AppendLine("d.NUMERO_MESA AS MESA,");
                sql.AppendLine("a.ID_COMANDA AS COMANDA,");
                sql.AppendLine("a.IMPORTE_TOTAL,");
                sql.AppendLine("a.TIPO_COMPROBANTE,");
                sql.AppendLine("a.CAE, ");
                sql.AppendLine("a.PTO_VTA,");
                //sql.AppendLine("a.NRO_COMP,");
                sql.AppendLine("isnull(RIGHT(REPLICATE('0', 4) + CAST(a.PTO_VTA AS varchar), 4)");
                sql.AppendLine("+ RIGHT(REPLICATE('0', 8) + CAST(a.NRO_COMP AS varchar), 8),0) AS NRO_COMP, ");
                sql.AppendLine("a.CUIT_CLIENTE,");

                sql.AppendLine("a.FECHA_ANULA,");
                sql.AppendLine("a.TIPO_COMPROBANTE_ANULA,");
                sql.AppendLine("a.CAE_ANULA,");
                sql.AppendLine("a.PTO_VTA_ANULA,");
                sql.AppendLine("a.NRO_COMP_ANULA,");
                sql.AppendLine("a.USUARIO_ANULA,");
                sql.AppendLine("a.USUARIO_FACTURA");

                sql.AppendLine("FROM VENTAS a");
                sql.AppendLine("INNER JOIN USUARIOS b ON a.ID_CAMARERO = b.ID");
                sql.AppendLine("INNER JOIN CLIENTES c ON a.ID_CLIENTE = c.ID");
                sql.AppendLine("INNER JOIN MESAS d ON a.ID_MESA = d.ID_MESA");
                sql.AppendLine("WHERE PAGADO = 1");
                sql.AppendLine("ORDER BY FECHA_VENTA DESC");

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_VENTA = dr.GetOrdinal("ID_VENTA");
                        int FECHA_VENTA = dr.GetOrdinal("FECHA_VENTA");
                        int CAMARERO = dr.GetOrdinal("CAMARERO");
                        int CLIENTE = dr.GetOrdinal("CLIENTE");
                        int MESA = dr.GetOrdinal("MESA");
                        int COMANDA = dr.GetOrdinal("COMANDA");
                        int IMPORTE_TOTAL = dr.GetOrdinal("IMPORTE_TOTAL");
                        int TIPO_COMPROBANTE = dr.GetOrdinal("TIPO_COMPROBANTE");

                        int CAE = dr.GetOrdinal("CAE");
                        int PTO_VTA = dr.GetOrdinal("PTO_VTA");
                        int NRO_COMP = dr.GetOrdinal("NRO_COMP");
                        int CUIT_CLIENTE = dr.GetOrdinal("CUIT_CLIENTE");

                        //ANULA
                        int FECHA_ANULA = dr.GetOrdinal("FECHA_ANULA");
                        int TIPO_COMPROBANTE_ANULA = dr.GetOrdinal("TIPO_COMPROBANTE_ANULA");
                        int CAE_ANULA = dr.GetOrdinal("CAE_ANULA");
                        int PTO_VTA_ANULA = dr.GetOrdinal("PTO_VTA_ANULA");
                        int NRO_COMP_ANULA = dr.GetOrdinal("NRO_COMP_ANULA");
                        int USUARIO_ANULA = dr.GetOrdinal("USUARIO_ANULA");
                        int USUARIO_FACTURA = dr.GetOrdinal("USUARIO_FACTURA");

                        while (dr.Read())
                        {
                            obj = new Facturas_venta_grilla();
                            if (!dr.IsDBNull(ID_VENTA)) { obj.ID_VENTA = dr.GetInt32(ID_VENTA); }
                            if (!dr.IsDBNull(FECHA_VENTA)) { obj.FECHA_VENTA = dr.GetDateTime(FECHA_VENTA); }
                            if (!dr.IsDBNull(CAMARERO)) { obj.CAMARERO = dr.GetString(CAMARERO); }
                            if (!dr.IsDBNull(CLIENTE)) { obj.CLIENTE = dr.GetString(CLIENTE); }

                            if (!dr.IsDBNull(MESA)) { obj.MESA = dr.GetInt32(MESA); }
                            if (!dr.IsDBNull(COMANDA)) { obj.COMANDA = dr.GetInt32(COMANDA); }
                            if (!dr.IsDBNull(IMPORTE_TOTAL)) { obj.IMPORTE_TOTAL = dr.GetDecimal(IMPORTE_TOTAL); }
                            if (!dr.IsDBNull(TIPO_COMPROBANTE)) { obj.TIPO_COMPROBANTE = dr.GetInt32(TIPO_COMPROBANTE); }
                            if (!dr.IsDBNull(CAE)) { obj.CAE = dr.GetInt64(CAE); }
                            if (!dr.IsDBNull(PTO_VTA)) { obj.PTO_VTA = dr.GetInt32(PTO_VTA); }

                            if (!dr.IsDBNull(NRO_COMP)) { obj.NRO_COMP = Convert.ToInt64(dr.GetString(NRO_COMP)); }
                            if (!dr.IsDBNull(CUIT_CLIENTE)) { obj.CUIT_CLIENTE = dr.GetInt64(CUIT_CLIENTE); }

                            //ANULA
                            if (!dr.IsDBNull(FECHA_ANULA)) { obj.FECHA_ANULA = dr.GetDateTime(FECHA_ANULA); }
                            if (!dr.IsDBNull(TIPO_COMPROBANTE_ANULA)) { obj.TIPO_COMPROBANTE_ANULA = dr.GetInt32(TIPO_COMPROBANTE_ANULA); }
                            if (!dr.IsDBNull(CAE_ANULA)) { obj.CAE_ANULA = dr.GetInt64(CAE_ANULA); }
                            if (!dr.IsDBNull(PTO_VTA_ANULA)) { obj.PTO_VTA_ANULA = dr.GetInt32(PTO_VTA_ANULA); }
                            if (!dr.IsDBNull(NRO_COMP_ANULA)) { obj.NRO_COMP_ANULA = dr.GetInt64(NRO_COMP_ANULA); }
                            if (!dr.IsDBNull(USUARIO_ANULA)) { obj.USUARIO_ANULA = dr.GetInt32(USUARIO_ANULA); }
                            if (!dr.IsDBNull(USUARIO_FACTURA)) { obj.USUARIO_FACTURA = dr.GetInt32(USUARIO_FACTURA); }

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

        public static List<Facturas_venta_grilla> read(DateTime fecha_desde, DateTime fecha_hasta)
        {
            try
            {
                List<Facturas_venta_grilla> lst = new List<Facturas_venta_grilla>();
                Facturas_venta_grilla obj;
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("set dateformat dmy;");
                sql.AppendLine("SELECT");
                sql.AppendLine("a.ID_VENTA,");
                sql.AppendLine("a.FECHA_VENTA,");
                //sql.AppendLine("convert(varchar, A.FECHA_VENTA, 103) + ' ' + convert(varchar, A.FECHA_VENTA, 108) as FECHA_VENTA,");
                sql.AppendLine("b.USUARIO AS CAMARERO,");
                sql.AppendLine("c.APELLIDO + ', ' + c.NOMBRE AS CLIENTE,");
                sql.AppendLine("d.NUMERO_MESA AS MESA,");
                sql.AppendLine("a.ID_COMANDA AS COMANDA,");
                sql.AppendLine("a.IMPORTE_TOTAL,");
                sql.AppendLine("a.TIPO_COMPROBANTE,");
                sql.AppendLine("a.CAE, ");
                sql.AppendLine("a.PTO_VTA,");
                //sql.AppendLine("a.NRO_COMP,");
                sql.AppendLine("isnull(RIGHT(REPLICATE('0', 4) + CAST(a.PTO_VTA AS varchar), 4)");
                sql.AppendLine("+ RIGHT(REPLICATE('0', 8) + CAST(a.NRO_COMP AS varchar), 8),0) AS NRO_COMP, ");
                sql.AppendLine("a.CUIT_CLIENTE,");

                sql.AppendLine("a.FECHA_ANULA,");
                sql.AppendLine("a.TIPO_COMPROBANTE_ANULA,");
                sql.AppendLine("a.CAE_ANULA,");
                sql.AppendLine("a.PTO_VTA_ANULA,");
                sql.AppendLine("a.NRO_COMP_ANULA,");
                sql.AppendLine("a.USUARIO_ANULA,");
                sql.AppendLine("a.USUARIO_FACTURA");

                sql.AppendLine("FROM VENTAS a");
                sql.AppendLine("INNER JOIN USUARIOS b ON a.ID_CAMARERO = b.ID");
                sql.AppendLine("INNER JOIN CLIENTES c ON a.ID_CLIENTE = c.ID");
                sql.AppendLine("INNER JOIN MESAS d ON a.ID_MESA = d.ID_MESA");
                sql.AppendLine("WHERE PAGADO = 1");// AND a.NRO_COMP is not null");
                sql.AppendLine("AND YEAR(a.FECHA_VENTA) = @anio AND MONTH(a.FECHA_VENTA) between @mes_desde and @mes_hasta ");
                sql.AppendLine("AND DAY(a.FECHA_VENTA) between @dia_desde and @dia_hasta ");
                //sql.AppendLine("AND a.FECHA_VENTA between @fecha_desde AND @fecha_hasta");
                sql.AppendLine("ORDER BY a.FECHA_VENTA DESC");
         
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@anio", fecha_desde.Year);
                    cmd.Parameters.AddWithValue("@mes_desde", fecha_desde.Month);
                    cmd.Parameters.AddWithValue("@mes_hasta", fecha_hasta.Month);
                    cmd.Parameters.AddWithValue("@dia_desde", fecha_desde.Day);
                    cmd.Parameters.AddWithValue("@dia_hasta", fecha_hasta.Day);
                    //cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                    //cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_VENTA = dr.GetOrdinal("ID_VENTA");
                        int FECHA_VENTA = dr.GetOrdinal("FECHA_VENTA");
                        int CAMARERO = dr.GetOrdinal("CAMARERO");
                        int CLIENTE = dr.GetOrdinal("CLIENTE");
                        int MESA = dr.GetOrdinal("MESA");
                        int COMANDA = dr.GetOrdinal("COMANDA");
                        int IMPORTE_TOTAL = dr.GetOrdinal("IMPORTE_TOTAL");
                        int TIPO_COMPROBANTE = dr.GetOrdinal("TIPO_COMPROBANTE");

                        int CAE = dr.GetOrdinal("CAE");
                        int PTO_VTA = dr.GetOrdinal("PTO_VTA");
                        int NRO_COMP = dr.GetOrdinal("NRO_COMP");
                        int CUIT_CLIENTE = dr.GetOrdinal("CUIT_CLIENTE");

                        //ANULA
                        int FECHA_ANULA = dr.GetOrdinal("FECHA_ANULA");
                        int TIPO_COMPROBANTE_ANULA = dr.GetOrdinal("TIPO_COMPROBANTE_ANULA");
                        int CAE_ANULA = dr.GetOrdinal("CAE_ANULA");
                        int PTO_VTA_ANULA = dr.GetOrdinal("PTO_VTA_ANULA");
                        int NRO_COMP_ANULA = dr.GetOrdinal("NRO_COMP_ANULA");
                        int USUARIO_ANULA = dr.GetOrdinal("USUARIO_ANULA");
                        int USUARIO_FACTURA = dr.GetOrdinal("USUARIO_FACTURA");

                        while (dr.Read())
                        {
                            obj = new Facturas_venta_grilla();
                            if (!dr.IsDBNull(ID_VENTA)) { obj.ID_VENTA = dr.GetInt32(ID_VENTA); }
                            if (!dr.IsDBNull(FECHA_VENTA)) { obj.FECHA_VENTA = dr.GetDateTime(FECHA_VENTA); }
                            if (!dr.IsDBNull(CAMARERO)) { obj.CAMARERO = dr.GetString(CAMARERO); }
                            if (!dr.IsDBNull(CLIENTE)) { obj.CLIENTE = dr.GetString(CLIENTE); }

                            if (!dr.IsDBNull(MESA)) { obj.MESA = dr.GetInt32(MESA); }
                            if (!dr.IsDBNull(COMANDA)) { obj.COMANDA = dr.GetInt32(COMANDA); }
                            if (!dr.IsDBNull(IMPORTE_TOTAL)) { obj.IMPORTE_TOTAL = dr.GetDecimal(IMPORTE_TOTAL); }
                            if (!dr.IsDBNull(TIPO_COMPROBANTE)) { obj.TIPO_COMPROBANTE = dr.GetInt32(TIPO_COMPROBANTE); }
                            if (!dr.IsDBNull(CAE)) { obj.CAE = dr.GetInt64(CAE); }
                            if (!dr.IsDBNull(PTO_VTA)) { obj.PTO_VTA = dr.GetInt32(PTO_VTA); }

                            if (!dr.IsDBNull(NRO_COMP)) { obj.NRO_COMP = Convert.ToInt64(dr.GetString(NRO_COMP)); }
                            if (!dr.IsDBNull(CUIT_CLIENTE)) { obj.CUIT_CLIENTE = dr.GetInt64(CUIT_CLIENTE); }

                            //ANULA
                            if (!dr.IsDBNull(FECHA_ANULA)) { obj.FECHA_ANULA = dr.GetDateTime(FECHA_ANULA); }
                            if (!dr.IsDBNull(TIPO_COMPROBANTE_ANULA)) { obj.TIPO_COMPROBANTE_ANULA = dr.GetInt32(TIPO_COMPROBANTE_ANULA); }
                            if (!dr.IsDBNull(CAE_ANULA)) { obj.CAE_ANULA = dr.GetInt64(CAE_ANULA); }
                            if (!dr.IsDBNull(PTO_VTA_ANULA)) { obj.PTO_VTA_ANULA = dr.GetInt32(PTO_VTA_ANULA); }
                            if (!dr.IsDBNull(NRO_COMP_ANULA)) { obj.NRO_COMP_ANULA = dr.GetInt64(NRO_COMP_ANULA); }
                            if (!dr.IsDBNull(USUARIO_ANULA)) { obj.USUARIO_ANULA = dr.GetInt32(USUARIO_ANULA); }
                            if (!dr.IsDBNull(USUARIO_FACTURA)) { obj.USUARIO_FACTURA = dr.GetInt32(USUARIO_FACTURA); }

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

        public static List<Facturas_venta_grilla> read(int idPlanilla)
        {
            try
            {
                List<Facturas_venta_grilla> lst = new List<Facturas_venta_grilla>();
                Facturas_venta_grilla obj;
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("set dateformat dmy;");
                sql.AppendLine("SELECT");
                sql.AppendLine("a.ID_VENTA,");
                sql.AppendLine("a.FECHA_VENTA,");
                //sql.AppendLine("convert(varchar, A.FECHA_VENTA, 103) + ' ' + convert(varchar, A.FECHA_VENTA, 108) as FECHA_VENTA,");
                sql.AppendLine("b.USUARIO AS CAMARERO,");
                sql.AppendLine("c.APELLIDO + ', ' + c.NOMBRE AS CLIENTE,");
                sql.AppendLine("d.NUMERO_MESA AS MESA,");
                sql.AppendLine("a.ID_COMANDA AS COMANDA,");
                sql.AppendLine("a.IMPORTE_TOTAL,");
                sql.AppendLine("a.TIPO_COMPROBANTE,");
                sql.AppendLine("a.CAE, ");
                sql.AppendLine("a.PTO_VTA,");
                //sql.AppendLine("a.NRO_COMP,");
                sql.AppendLine("isnull(RIGHT(REPLICATE('0', 4) + CAST(a.PTO_VTA AS varchar), 4)");
                sql.AppendLine("+ RIGHT(REPLICATE('0', 8) + CAST(a.NRO_COMP AS varchar), 8),0) AS NRO_COMP, ");
                sql.AppendLine("a.CUIT_CLIENTE,");

                sql.AppendLine("a.FECHA_ANULA,");
                sql.AppendLine("a.TIPO_COMPROBANTE_ANULA,");
                sql.AppendLine("a.CAE_ANULA,");
                sql.AppendLine("a.PTO_VTA_ANULA,");
                sql.AppendLine("a.NRO_COMP_ANULA,");
                sql.AppendLine("a.USUARIO_ANULA,");
                sql.AppendLine("a.USUARIO_FACTURA");

                sql.AppendLine("FROM VENTAS a");
                sql.AppendLine("INNER JOIN USUARIOS b ON a.ID_CAMARERO = b.ID");
                sql.AppendLine("INNER JOIN CLIENTES c ON a.ID_CLIENTE = c.ID");
                sql.AppendLine("INNER JOIN MESAS d ON a.ID_MESA = d.ID_MESA");
                sql.AppendLine("WHERE PAGADO = 1");
                sql.AppendLine("AND ID_VENTA IN (");
                sql.AppendLine("SELECT DISTINCT ID_FACTURA FROM PAGOS_X_FACTURA");
                sql.AppendLine("WHERE ID_PLANILLA = @ID_PLANILLA)");
                sql.AppendLine("ORDER BY FECHA_VENTA DESC");

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@ID_PLANILLA", idPlanilla);
                    cmd.CommandText = sql.ToString();
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_VENTA = dr.GetOrdinal("ID_VENTA");
                        int FECHA_VENTA = dr.GetOrdinal("FECHA_VENTA");
                        int CAMARERO = dr.GetOrdinal("CAMARERO");
                        int CLIENTE = dr.GetOrdinal("CLIENTE");
                        int MESA = dr.GetOrdinal("MESA");
                        int COMANDA = dr.GetOrdinal("COMANDA");
                        int IMPORTE_TOTAL = dr.GetOrdinal("IMPORTE_TOTAL");
                        int TIPO_COMPROBANTE = dr.GetOrdinal("TIPO_COMPROBANTE");

                        int CAE = dr.GetOrdinal("CAE");
                        int PTO_VTA = dr.GetOrdinal("PTO_VTA");
                        int NRO_COMP = dr.GetOrdinal("NRO_COMP");
                        int CUIT_CLIENTE = dr.GetOrdinal("CUIT_CLIENTE");

                        //ANULA
                        int FECHA_ANULA = dr.GetOrdinal("FECHA_ANULA");
                        int TIPO_COMPROBANTE_ANULA = dr.GetOrdinal("TIPO_COMPROBANTE_ANULA");
                        int CAE_ANULA = dr.GetOrdinal("CAE_ANULA");
                        int PTO_VTA_ANULA = dr.GetOrdinal("PTO_VTA_ANULA");
                        int NRO_COMP_ANULA = dr.GetOrdinal("NRO_COMP_ANULA");
                        int USUARIO_ANULA = dr.GetOrdinal("USUARIO_ANULA");
                        int USUARIO_FACTURA = dr.GetOrdinal("USUARIO_FACTURA");

                        while (dr.Read())
                        {
                            obj = new Facturas_venta_grilla();
                            if (!dr.IsDBNull(ID_VENTA)) { obj.ID_VENTA = dr.GetInt32(ID_VENTA); }
                            if (!dr.IsDBNull(FECHA_VENTA)) { obj.FECHA_VENTA = dr.GetDateTime(FECHA_VENTA); }
                            if (!dr.IsDBNull(CAMARERO)) { obj.CAMARERO = dr.GetString(CAMARERO); }
                            if (!dr.IsDBNull(CLIENTE)) { obj.CLIENTE = dr.GetString(CLIENTE); }

                            if (!dr.IsDBNull(MESA)) { obj.MESA = dr.GetInt32(MESA); }
                            if (!dr.IsDBNull(COMANDA)) { obj.COMANDA = dr.GetInt32(COMANDA); }
                            if (!dr.IsDBNull(IMPORTE_TOTAL)) { obj.IMPORTE_TOTAL = dr.GetDecimal(IMPORTE_TOTAL); }
                            if (!dr.IsDBNull(TIPO_COMPROBANTE)) { obj.TIPO_COMPROBANTE = dr.GetInt32(TIPO_COMPROBANTE); }
                            if (!dr.IsDBNull(CAE)) { obj.CAE = dr.GetInt64(CAE); }
                            if (!dr.IsDBNull(PTO_VTA)) { obj.PTO_VTA = dr.GetInt32(PTO_VTA); }

                            if (!dr.IsDBNull(NRO_COMP)) { obj.NRO_COMP = Convert.ToInt64(dr.GetString(NRO_COMP)); }
                            if (!dr.IsDBNull(CUIT_CLIENTE)) { obj.CUIT_CLIENTE = dr.GetInt64(CUIT_CLIENTE); }

                            //ANULA
                            if (!dr.IsDBNull(FECHA_ANULA)) { obj.FECHA_ANULA = dr.GetDateTime(FECHA_ANULA); }
                            if (!dr.IsDBNull(TIPO_COMPROBANTE_ANULA)) { obj.TIPO_COMPROBANTE_ANULA = dr.GetInt32(TIPO_COMPROBANTE_ANULA); }
                            if (!dr.IsDBNull(CAE_ANULA)) { obj.CAE_ANULA = dr.GetInt64(CAE_ANULA); }
                            if (!dr.IsDBNull(PTO_VTA_ANULA)) { obj.PTO_VTA_ANULA = dr.GetInt32(PTO_VTA_ANULA); }
                            if (!dr.IsDBNull(NRO_COMP_ANULA)) { obj.NRO_COMP_ANULA = dr.GetInt64(NRO_COMP_ANULA); }
                            if (!dr.IsDBNull(USUARIO_ANULA)) { obj.USUARIO_ANULA = dr.GetInt32(USUARIO_ANULA); }
                            if (!dr.IsDBNull(USUARIO_FACTURA)) { obj.USUARIO_FACTURA = dr.GetInt32(USUARIO_FACTURA); }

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
