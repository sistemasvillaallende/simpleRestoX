using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class VENTAS : DALBase
    {
        public int ID_VENTA { get; set; }
        public DateTime FECHA_VENTA { get; set; }

        public int ID_CAMARERO { get; set; }
        public string CAMARERO { get; set; }
        public int ID_CLIENTE { get; set; }
        public string CLIENTE { get; set; }
        public int ID_MESA { get; set; }
        public string MESA { get; set; }
        public int ID_ESTADO_MESA { get; set; }
        public string ESTADO_MESA { get; set; }
        public string COMENTARIO { get; set; }
        public int CANT_PERSONA { get; set; }
        public decimal IMPORTE_TOTAL { get; set; }
        public int ID_TURNO { get; set; }
        public string TURNO { get; set; }
        public int ID_TIPO_VTA { get; set; }
        public string TIPO_VTA { get; set; }
        public int NUMERO_MESA { get; set; }
        public int ID_COMANDA { get; set; }

        public bool PAGADO { get; set; }

        public Int64 CAE { get; set; }
        public int PTO_VTA { get; set; }
        public Int64 NRO_COMP { get; set; }
        public DateTime FECHA_FACTURA_AFIP { get; set; }
        public Int64 CUIT_CLIENTE { get; set; }
        public int TIPO_COMPROBANTE { get; set; }

        //ANULA
        public DateTime FECHA_ANULA { get; set; }
        public int TIPO_COMPROBANTE_ANULA { get; set; }
        public Int64 CAE_ANULA { get; set; }
        public int PTO_VTA_ANULA { get; set; }
        public Int64 NRO_COMP_ANULA { get; set; }
        public int USUARIO_ANULA { get; set; }
        public int USUARIO_FACTURA { get; set; }
        //
        public int ID_SUCURSAL { get; set; }
        public int ID_EMPRESA { get; set; }

        public VENTAS()
        {
            ID_VENTA = 0;
            FECHA_VENTA = DateTime.Now;
            ID_CAMARERO = 0;
            ID_CLIENTE = 0;
            ID_MESA = 0;
            ID_ESTADO_MESA = 0;
            COMENTARIO = string.Empty;
            CANT_PERSONA = 0;
            IMPORTE_TOTAL = 0;
            NUMERO_MESA = 0;
            ID_COMANDA = 0;

            PAGADO = false;
            CAE = 0;
            PTO_VTA = 0;
            NRO_COMP = 0;
            FECHA_FACTURA_AFIP = DateTime.Now;
            CUIT_CLIENTE = 0;
            TIPO_COMPROBANTE = 0;

            //ANULA
            FECHA_ANULA = DateTime.Now;
            TIPO_COMPROBANTE_ANULA = 0;
            CAE_ANULA = 0;
            PTO_VTA_ANULA = 0;
            NRO_COMP_ANULA = 0;
            USUARIO_ANULA = 0;
            USUARIO_FACTURA = 0;
            ID_SUCURSAL = 0;
            ID_EMPRESA = 0;
        }
        public static List<VENTAS> read(int idSucursal)
        {
            try
            {
                List<VENTAS> lst = new List<VENTAS>();
                VENTAS obj;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT *FROM VENTAS WHERE ID_SUCURSAL=@ID_SUCURSAL";
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", idSucursal);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_VENTA = dr.GetOrdinal("ID_VENTA");
                        int FECHA_VENTA = dr.GetOrdinal("FECHA_VENTA");
                        int ID_TIPO_VTA = dr.GetOrdinal("ID_TIPO_VTA");
                        int ID_CAMARERO = dr.GetOrdinal("ID_CAMARERO");
                        int ID_CLIENTE = dr.GetOrdinal("ID_CLIENTE");
                        int ID_TURNO = dr.GetOrdinal("ID_TURNO");
                        int COMENTARIO = dr.GetOrdinal("COMENTARIO");
                        int IMPORTE_TOTAL = dr.GetOrdinal("IMPORTE_TOTAL");
                        int ID_COMANDA = dr.GetOrdinal("ID_COMANDA");
                        int ID_MESA = dr.GetOrdinal("ID_MESA");

                        int PAGADO = dr.GetOrdinal("PAGADO");
                        int CAE = dr.GetOrdinal("CAE");
                        int PTO_VTA = dr.GetOrdinal("PTO_VTA");
                        int NRO_COMP = dr.GetOrdinal("NRO_COMP");
                        int FECHA_FACTURA_AFIP = dr.GetOrdinal("FECHA_FACTURA_AFIP");
                        int CUIT_CLIENTE = dr.GetOrdinal("CUIT_CLIENTE");
                        int TIPO_COMPROBANTE = dr.GetOrdinal("TIPO_COMPROBANTE");

                        //ANULA
                        int FECHA_ANULA = dr.GetOrdinal("FECHA_ANULA");
                        int TIPO_COMPROBANTE_ANULA = dr.GetOrdinal("TIPO_COMPROBANTE_ANULA");
                        int CAE_ANULA = dr.GetOrdinal("CAE_ANULA");
                        int PTO_VTA_ANULA = dr.GetOrdinal("PTO_VTA_ANULA");
                        int NRO_COMP_ANULA = dr.GetOrdinal("NRO_COMP_ANULA");
                        int USUARIO_ANULA = dr.GetOrdinal("USUARIO_ANULA");
                        int USUARIO_FACTURA = dr.GetOrdinal("USUARIO_FACTURA");
                        int ID_SUCURSAL = dr.GetOrdinal("ID_SUCURSAL");
                        int ID_EMPRESA = dr.GetOrdinal("ID_EMPRESA");
                        while (dr.Read())
                        {
                            obj = new VENTAS();
                            if (!dr.IsDBNull(ID_VENTA)) { obj.ID_VENTA = dr.GetInt32(ID_VENTA); }
                            if (!dr.IsDBNull(FECHA_VENTA)) { obj.FECHA_VENTA = dr.GetDateTime(FECHA_VENTA); }
                            if (!dr.IsDBNull(ID_TIPO_VTA)) { obj.ID_TIPO_VTA = dr.GetInt32(ID_TIPO_VTA); }
                            if (!dr.IsDBNull(ID_CAMARERO)) { obj.ID_CAMARERO = dr.GetInt32(ID_CAMARERO); }
                            if (!dr.IsDBNull(ID_CLIENTE)) { obj.ID_CLIENTE = dr.GetInt32(ID_CLIENTE); }
                            if (!dr.IsDBNull(ID_TURNO)) { obj.ID_TURNO = dr.GetInt32(ID_TURNO); }
                            if (!dr.IsDBNull(COMENTARIO)) { obj.COMENTARIO = dr.GetString(COMENTARIO); }
                            if (!dr.IsDBNull(IMPORTE_TOTAL)) { obj.IMPORTE_TOTAL = dr.GetDecimal(IMPORTE_TOTAL); }
                            if (!dr.IsDBNull(ID_COMANDA)) { obj.ID_COMANDA = dr.GetInt32(ID_COMANDA); }
                            if (!dr.IsDBNull(ID_MESA)) { obj.ID_MESA = dr.GetInt32(ID_MESA); }

                            if (!dr.IsDBNull(PAGADO)) { obj.PAGADO = dr.GetBoolean(PAGADO); }
                            if (!dr.IsDBNull(CAE)) { obj.CAE = dr.GetInt64(CAE); }
                            if (!dr.IsDBNull(PTO_VTA)) { obj.PTO_VTA = dr.GetInt32(PTO_VTA); }
                            if (!dr.IsDBNull(NRO_COMP)) { obj.NRO_COMP = dr.GetInt32(NRO_COMP); }
                            if (!dr.IsDBNull(FECHA_FACTURA_AFIP)) { obj.FECHA_FACTURA_AFIP = dr.GetDateTime(FECHA_FACTURA_AFIP); }
                            if (!dr.IsDBNull(CUIT_CLIENTE)) { obj.CUIT_CLIENTE = dr.GetInt32(CUIT_CLIENTE); }
                            if (!dr.IsDBNull(TIPO_COMPROBANTE)) { obj.TIPO_COMPROBANTE = dr.GetInt32(TIPO_COMPROBANTE); }

                            //ANULA
                            if (!dr.IsDBNull(FECHA_ANULA)) { obj.FECHA_ANULA = dr.GetDateTime(FECHA_ANULA); }
                            if (!dr.IsDBNull(TIPO_COMPROBANTE_ANULA)) { obj.TIPO_COMPROBANTE_ANULA = dr.GetInt32(TIPO_COMPROBANTE_ANULA); }
                            if (!dr.IsDBNull(CAE_ANULA)) { obj.CAE_ANULA = dr.GetInt64(CAE_ANULA); }
                            if (!dr.IsDBNull(PTO_VTA_ANULA)) { obj.PTO_VTA_ANULA = dr.GetInt32(PTO_VTA_ANULA); }
                            if (!dr.IsDBNull(NRO_COMP_ANULA)) { obj.NRO_COMP_ANULA = dr.GetInt64(NRO_COMP_ANULA); }
                            if (!dr.IsDBNull(USUARIO_ANULA)) { obj.USUARIO_ANULA = dr.GetInt32(USUARIO_ANULA); }
                            if (!dr.IsDBNull(USUARIO_FACTURA)) { obj.USUARIO_FACTURA = dr.GetInt32(USUARIO_FACTURA); }

                            if (!dr.IsDBNull(ID_SUCURSAL)) { obj.ID_SUCURSAL = dr.GetInt32(ID_SUCURSAL); }
                            if (!dr.IsDBNull(ID_EMPRESA)) { obj.ID_EMPRESA = dr.GetInt32(ID_EMPRESA); }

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
        public static VENTAS getByPk(int pk, int id_empresa, int id_sucursal)
        {
            try
            {

                VENTAS obj = null; ;
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT A.*, B.NUMERO_MESA FROM VENTAS A");
                sql.AppendLine("INNER JOIN MESAS B ON A.ID_MESA = B.ID_MESA");
                sql.AppendLine("WHERE ID_VENTA = @ID_VENTA");
                sql.AppendLine("AND id_empresa = @id_empresa");
                sql.AppendLine("AND id_sucursal = @id_sucursal");

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID_VENTA", pk);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_VENTA = dr.GetOrdinal("ID_VENTA");
                        int FECHA_VENTA = dr.GetOrdinal("FECHA_VENTA");
                        int ID_TIPO_VTA = dr.GetOrdinal("ID_TIPO_VTA");
                        int ID_CAMARERO = dr.GetOrdinal("ID_CAMARERO");
                        int ID_CLIENTE = dr.GetOrdinal("ID_CLIENTE");
                        int ID_TURNO = dr.GetOrdinal("ID_TURNO");
                        int COMENTARIO = dr.GetOrdinal("COMENTARIO");
                        int IMPORTE_TOTAL = dr.GetOrdinal("IMPORTE_TOTAL");
                        int ID_COMANDA = dr.GetOrdinal("ID_COMANDA");
                        int ID_MESA = dr.GetOrdinal("ID_MESA");

                        int PAGADO = dr.GetOrdinal("PAGADO");
                        int CAE = dr.GetOrdinal("CAE");
                        int PTO_VTA = dr.GetOrdinal("PTO_VTA");
                        int NRO_COMP = dr.GetOrdinal("NRO_COMP");
                        int FECHA_FACTURA_AFIP = dr.GetOrdinal("FECHA_FACTURA_AFIP");
                        int CUIT_CLIENTE = dr.GetOrdinal("CUIT_CLIENTE");
                        int TIPO_COMPROBANTE = dr.GetOrdinal("TIPO_COMPROBANTE");

                        //ANULA
                        int FECHA_ANULA = dr.GetOrdinal("FECHA_ANULA");
                        int TIPO_COMPROBANTE_ANULA = dr.GetOrdinal("TIPO_COMPROBANTE_ANULA");
                        int CAE_ANULA = dr.GetOrdinal("CAE_ANULA");
                        int PTO_VTA_ANULA = dr.GetOrdinal("PTO_VTA_ANULA");
                        int NRO_COMP_ANULA = dr.GetOrdinal("NRO_COMP_ANULA");
                        int USUARIO_ANULA = dr.GetOrdinal("USUARIO_ANULA");
                        int USUARIO_FACTURA = dr.GetOrdinal("USUARIO_FACTURA");

                        int NUMERO_MESA = dr.GetOrdinal("NUMERO_MESA");
                        int ID_SUCURSAL = dr.GetOrdinal("ID_SUCURSAL");
                        int ID_EMPRESA = dr.GetOrdinal("ID_EMPRESA");

                        while (dr.Read())
                        {
                            obj = new VENTAS();
                            if (!dr.IsDBNull(ID_VENTA)) { obj.ID_VENTA = dr.GetInt32(ID_VENTA); }
                            if (!dr.IsDBNull(FECHA_VENTA)) { obj.FECHA_VENTA = dr.GetDateTime(FECHA_VENTA); }
                            if (!dr.IsDBNull(ID_TIPO_VTA)) { obj.ID_TIPO_VTA = dr.GetInt32(ID_TIPO_VTA); }
                            if (!dr.IsDBNull(ID_CAMARERO)) { obj.ID_CAMARERO = dr.GetInt32(ID_CAMARERO); }
                            if (!dr.IsDBNull(ID_CLIENTE)) { obj.ID_CLIENTE = dr.GetInt32(ID_CLIENTE); }
                            if (!dr.IsDBNull(ID_TURNO)) { obj.ID_TURNO = dr.GetInt32(ID_TURNO); }
                            if (!dr.IsDBNull(COMENTARIO)) { obj.COMENTARIO = dr.GetString(COMENTARIO); }
                            if (!dr.IsDBNull(IMPORTE_TOTAL)) { obj.IMPORTE_TOTAL = dr.GetDecimal(IMPORTE_TOTAL); }
                            if (!dr.IsDBNull(ID_COMANDA)) { obj.ID_COMANDA = dr.GetInt32(ID_COMANDA); }
                            if (!dr.IsDBNull(ID_MESA)) { obj.ID_MESA = dr.GetInt32(ID_MESA); }

                            if (!dr.IsDBNull(PAGADO)) { obj.PAGADO = dr.GetBoolean(PAGADO); }
                            if (!dr.IsDBNull(CAE)) { obj.CAE = dr.GetInt64(CAE); }
                            if (!dr.IsDBNull(PTO_VTA)) { obj.PTO_VTA = dr.GetInt32(PTO_VTA); }
                            if (!dr.IsDBNull(NRO_COMP)) { obj.NRO_COMP = dr.GetInt64(NRO_COMP); }
                            if (!dr.IsDBNull(FECHA_FACTURA_AFIP)) { obj.FECHA_FACTURA_AFIP = dr.GetDateTime(FECHA_FACTURA_AFIP); }
                            if (!dr.IsDBNull(CUIT_CLIENTE)) { obj.CUIT_CLIENTE = dr.GetInt64(CUIT_CLIENTE); }
                            if (!dr.IsDBNull(TIPO_COMPROBANTE)) { obj.TIPO_COMPROBANTE = dr.GetInt32(TIPO_COMPROBANTE); }

                            //ANULA
                            if (!dr.IsDBNull(FECHA_ANULA)) { obj.FECHA_ANULA = dr.GetDateTime(FECHA_ANULA); }
                            if (!dr.IsDBNull(TIPO_COMPROBANTE_ANULA)) { obj.TIPO_COMPROBANTE_ANULA = dr.GetInt32(TIPO_COMPROBANTE_ANULA); }
                            if (!dr.IsDBNull(CAE_ANULA)) { obj.CAE_ANULA = dr.GetInt64(CAE_ANULA); }
                            if (!dr.IsDBNull(PTO_VTA_ANULA)) { obj.PTO_VTA_ANULA = dr.GetInt32(PTO_VTA_ANULA); }
                            if (!dr.IsDBNull(NRO_COMP_ANULA)) { obj.NRO_COMP_ANULA = dr.GetInt64(NRO_COMP_ANULA); }
                            if (!dr.IsDBNull(USUARIO_ANULA)) { obj.USUARIO_ANULA = dr.GetInt32(USUARIO_ANULA); }
                            if (!dr.IsDBNull(USUARIO_FACTURA)) { obj.USUARIO_FACTURA = dr.GetInt32(USUARIO_FACTURA); }

                            if (!dr.IsDBNull(NUMERO_MESA)) { obj.NUMERO_MESA = dr.GetInt32(NUMERO_MESA); }
                            if (!dr.IsDBNull(ID_SUCURSAL)) { obj.ID_SUCURSAL = dr.GetInt32(ID_SUCURSAL); }
                            if (!dr.IsDBNull(ID_EMPRESA)) { obj.ID_EMPRESA = dr.GetInt32(ID_EMPRESA); }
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
        public static int nuevaVenta(DAL.VENTAS obj, List<DAL.DETALLE_VTAS> lst,
            SqlConnection cn, SqlTransaction trx, int id_empresa, int id_sucursal)
        {
            StringBuilder strSQL = new StringBuilder();
            SqlCommand cmd = new SqlCommand();
            SqlCommand cmdMax = null;
            int id = 0;
            if (obj.ID_VENTA == 0)
            {
                string SQL = "SELECT isnull(max(ID_VENTA),0) FROM VENTAS WHERE id_empresa=@id_empresa AND id_sucursal=@id_sucursal";
                cmdMax = new SqlCommand();
                cmdMax.Connection = cn;
                cmdMax.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                cmdMax.Transaction = trx;
                cmdMax.CommandText = SQL;
                obj.ID_VENTA = Convert.ToInt32(cmdMax.ExecuteScalar()) + 1;
            }
            strSQL.AppendLine("INSERT INTO VENTAS ");
            strSQL.AppendLine("(id_venta,fecha_venta,id_camarero,id_cliente,id_estado_mesa,comentario,cant_persona, ");
            strSQL.AppendLine("importe_total, id_tipo_vta, id_turno,id_comanda,ID_MESA, id_empresa, id_sucursal)");
            strSQL.AppendLine("VALUES");
            strSQL.AppendLine("(@id_venta,@fecha_venta,@id_camarero,@id_cliente,@id_estado_mesa,@comentario,@cant_persona,");
            strSQL.AppendLine("@importe_total,@id_tipo_vta,@id_turno,@id_comanda,@ID_MESA, @id_empresa, @id_sucursal)");
            
            try
            {
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = strSQL.ToString();
                cmd.Parameters.AddWithValue("@id_venta", obj.ID_VENTA);
                cmd.Parameters.AddWithValue("@fecha_venta", DateTime.Now);
                cmd.Parameters.AddWithValue("@id_camarero", obj.ID_CAMARERO);
                cmd.Parameters.AddWithValue("@id_cliente", obj.ID_CLIENTE);
                cmd.Parameters.AddWithValue("@id_estado_mesa", obj.ID_ESTADO_MESA);
                cmd.Parameters.AddWithValue("@comentario", obj.COMENTARIO);
                cmd.Parameters.AddWithValue("@cant_persona", obj.CANT_PERSONA);
                cmd.Parameters.AddWithValue("@importe_total", obj.IMPORTE_TOTAL);
                cmd.Parameters.AddWithValue("@id_tipo_vta", obj.ID_TIPO_VTA);
                cmd.Parameters.AddWithValue("@id_turno", obj.ID_TURNO);
                cmd.Parameters.AddWithValue("@id_comanda", obj.ID_COMANDA);
                cmd.Parameters.AddWithValue("@ID_MESA", obj.ID_MESA);
                cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                cmd.Connection = cn;
                cmd.Transaction = trx;
                cmd.ExecuteNonQuery();

                DAL.DETALLE_VTAS.insertDetalle_vtas(lst, cn, trx, obj.ID_VENTA);

                return obj.ID_VENTA;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                cmd = null;
                cmdMax = null;
            }
        }
        public static List<VENTAS> getLstMovimientos(SqlConnection cn)
        {
            VENTAS oVta = null;
            List<VENTAS> lst = new List<VENTAS>();

            SqlCommand cmd;
            SqlDataReader dr;
            StringBuilder strSQL = new StringBuilder();

            strSQL.AppendLine("select a.ID_VENTA, a.FECHA_VENTA, b.DESCRIPCION as TIPO_VTA, u.usuario as camarero,");
            strSQL.AppendLine("e.DESCRIPCION as estado_mesa, t.DESCRIPCION as turno, m.NUMERO_MESA, a.CANT_PERSONA, a.IMPORTE_TOTAL");
            strSQL.AppendLine("from ventas a join TIPO_VENTA b on a.ID_TIPO_VTA = b.ID_TIPO_VTA join USUARIOS u on u.id = a.id_camarero");
            strSQL.AppendLine("join mesas m on m.id_mesa = a.id_mesa join ESTADO_MESAS e on e.ID_ESTADO = a.ID_ESTADO_MESA ");
            strSQL.AppendLine("join TURNOS t on t.ID_TURNO = a.id_turno");

            cmd = new SqlCommand();

            try
            {
                cmd.Connection = cn;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = strSQL.ToString();
                //cmd.Connection.Open();

                dr = cmd.ExecuteReader();


                if (dr.HasRows)
                {
                    int id_venta = dr.GetOrdinal("id_venta");
                    int fecha_venta = dr.GetOrdinal("fecha_venta");
                    int tipo_vta = dr.GetOrdinal("tipo_vta");
                    int camarero = dr.GetOrdinal("camarero");
                    int estado_mesa = dr.GetOrdinal("estado_mesa");
                    int turno = dr.GetOrdinal("turno");
                    int numero_mesa = dr.GetOrdinal("numero_mesa");
                    int cant_persona = dr.GetOrdinal("cant_persona");
                    int importe_total = dr.GetOrdinal("importe_total");

                    while (dr.Read())
                    {
                        oVta = new VENTAS();

                        if (!dr.IsDBNull(id_venta)) oVta.ID_VENTA = dr.GetInt32(id_venta);
                        if (!dr.IsDBNull(fecha_venta)) oVta.FECHA_VENTA = dr.GetDateTime(fecha_venta);
                        if (!dr.IsDBNull(tipo_vta)) oVta.TIPO_VTA = dr.GetString(tipo_vta);
                        if (!dr.IsDBNull(camarero)) oVta.CAMARERO = dr.GetString(camarero);
                        if (!dr.IsDBNull(estado_mesa)) oVta.ESTADO_MESA = dr.GetString(estado_mesa);
                        if (!dr.IsDBNull(turno)) oVta.TURNO = dr.GetString(turno);
                        if (!dr.IsDBNull(numero_mesa)) oVta.NUMERO_MESA = dr.GetInt32(numero_mesa);
                        if (!dr.IsDBNull(cant_persona)) oVta.CANT_PERSONA = dr.GetInt32(cant_persona);
                        if (!dr.IsDBNull(importe_total)) oVta.IMPORTE_TOTAL = dr.GetDecimal(importe_total);

                        lst.Add(oVta);
                    }
                }
                dr.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Error in query!" + e.ToString());
                throw e;
            }
            finally
            { cmd = null; }
            return lst;
        }
        public static List<DAL.VENTAS> MovimientosTurnosCamarero(string fecha_desde,
            string fecha_hasta, string turno, string camarero)
        {
            VENTAS oVta = null;
            List<VENTAS> lst = new List<VENTAS>();

            SqlCommand cmd;
            SqlDataReader dr;
            StringBuilder strSQL = new StringBuilder();

            strSQL.AppendLine("select a.ID_VENTA, a.FECHA_VENTA, b.DESCRIPCION as TIPO_VTA, u.usuario as camarero,");
            strSQL.AppendLine("e.DESCRIPCION as estado_mesa, t.DESCRIPCION as turno, m.NUMERO_MESA, a.CANT_PERSONA, a.IMPORTE_TOTAL");
            strSQL.AppendLine("from ventas a join TIPO_VENTA b on a.ID_TIPO_VTA = b.ID_TIPO_VTA join USUARIOS u on u.id = a.id_camarero");
            strSQL.AppendLine("join mesas m on m.id_mesa = a.id_mesa join ESTADO_MESAS e on e.ID_ESTADO = a.ID_ESTADO_MESA ");
            strSQL.AppendLine("join TURNOS t on t.ID_TURNO = a.id_turno");
            strSQL.AppendLine("where a.fecha_venta between @fecha_desde AND @fecha_hasta AND" +
                " a.id_turno=@turno AND a.id_camarero=@camarero");

            using (SqlConnection conn = GetConnection())
            {
                cmd = new SqlCommand();
                try
                {
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                    cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@id_turno", turno);
                    cmd.Parameters.AddWithValue("@id_camarero", camarero);
                    cmd.Connection.Open();

                    dr = cmd.ExecuteReader();


                    if (dr.HasRows)
                    {
                        int id_venta = dr.GetOrdinal("id_venta");
                        int fecha_venta = dr.GetOrdinal("fecha_venta");
                        int tipo_vta = dr.GetOrdinal("tipo_vta");
                        int camarero1 = dr.GetOrdinal("camarero");
                        int estado_mesa = dr.GetOrdinal("estado_mesa");
                        int turno1 = dr.GetOrdinal("turno");
                        int numero_mesa = dr.GetOrdinal("numero_mesa");
                        int cant_persona = dr.GetOrdinal("cant_persona");
                        int importe_total = dr.GetOrdinal("importe_total");

                        while (dr.Read())
                        {
                            oVta = new VENTAS();

                            if (!dr.IsDBNull(id_venta)) oVta.ID_VENTA = dr.GetInt32(id_venta);
                            if (!dr.IsDBNull(fecha_venta)) oVta.FECHA_VENTA = dr.GetDateTime(fecha_venta);
                            if (!dr.IsDBNull(tipo_vta)) oVta.TIPO_VTA = dr.GetString(tipo_vta);
                            if (!dr.IsDBNull(camarero1)) oVta.CAMARERO = dr.GetString(camarero1);
                            if (!dr.IsDBNull(estado_mesa)) oVta.ESTADO_MESA = dr.GetString(estado_mesa);
                            if (!dr.IsDBNull(turno1)) oVta.TURNO = dr.GetString(turno1);
                            if (!dr.IsDBNull(numero_mesa)) oVta.NUMERO_MESA = dr.GetInt32(numero_mesa);
                            if (!dr.IsDBNull(cant_persona)) oVta.CANT_PERSONA = dr.GetInt32(cant_persona);
                            if (!dr.IsDBNull(importe_total)) oVta.IMPORTE_TOTAL = dr.GetDecimal(importe_total);

                            lst.Add(oVta);
                        }
                    }
                    dr.Close();
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error in query!" + e.ToString());
                    throw e;
                }
                finally
                { cmd = null; }
                return lst;
            }
        }

        public static void update(int id, int usuario, int id_empresa, int id_sucursal)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "UPDATE VENTAS SET PAGADO=1, USUARIO_FACTURA=@USUARIO_FACTURA WHERE ID_VENTA=@ID_VENTA";
                    cmd.Parameters.AddWithValue("@ID_VENTA", id);
                    cmd.Parameters.AddWithValue("@USUARIO_FACTURA", usuario);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void update_con_descuento(int id, int usuario, decimal descuento)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "UPDATE VENTAS SET PAGADO=1, tiene_descuento=1, " +
                        " USUARIO_FACTURA=@USUARIO_FACTURA, monto_descuento=@descuento WHERE ID_VENTA=@ID_VENTA";
                    cmd.Parameters.AddWithValue("@ID_VENTA", id);
                    cmd.Parameters.AddWithValue("@USUARIO_FACTURA", usuario);
                    cmd.Parameters.AddWithValue("@descuento", descuento);
                    cmd.Connection.Open();

                    cmd.ExecuteNonQuery();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void setAfip(int id, int tipoComp, Int64 cae, int ptoVta, Int64 nroComp, DateTime fec_fact,
            Int64 cuit, int usuario)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine("UPDATE VENTAS SET TIPO_COMPROBANTE=@TIPO_COMPROBANTE,");
                    sql.AppendLine("CAE=@CAE, PTO_VTA=@PTO_VTA, NRO_COMP=@NRO_COMP,");
                    sql.AppendLine("FECHA_FACTURA_AFIP=@FECHA_FACTURA_AFIP, CUIT_CLIENTE=@CUIT_CLIENTE,");
                    sql.AppendLine("USUARIO_FACTURA=@USUARIO_FACTURA WHERE ID_VENTA=@ID_VENTA");

                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID_VENTA", id);
                    cmd.Parameters.AddWithValue("@TIPO_COMPROBANTE", tipoComp);
                    cmd.Parameters.AddWithValue("@CAE", cae);
                    cmd.Parameters.AddWithValue("@PTO_VTA", ptoVta);
                    cmd.Parameters.AddWithValue("@NRO_COMP", nroComp);
                    cmd.Parameters.AddWithValue("@FECHA_FACTURA_AFIP", fec_fact);
                    cmd.Parameters.AddWithValue("@CUIT_CLIENTE", cuit);
                    cmd.Parameters.AddWithValue("@USUARIO_FACTURA", usuario);
                    cmd.Connection.Open();

                    cmd.ExecuteNonQuery();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void setAnulaAfip(int id, int tipoComp, Int64 cae, int ptoVta, Int64 nroComp, DateTime fec_fact,
            int usuario)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine("UPDATE VENTAS SET FECHA_ANULA=@FECHA_ANULA,");
                    sql.AppendLine("TIPO_COMPROBANTE_ANULA=@TIPO_COMPROBANTE_ANULA, CAE_ANULA=@CAE_ANULA, PTO_VTA_ANULA=@PTO_VTA_ANULA,");
                    sql.AppendLine("NRO_COMP_ANULA=@NRO_COMP_ANULA, USUARIO_ANULA=@USUARIO_ANULA");
                    sql.AppendLine("WHERE ID_VENTA=@ID_VENTA");

                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID_VENTA", id);
                    cmd.Parameters.AddWithValue("@FECHA_ANULA", fec_fact);
                    cmd.Parameters.AddWithValue("@TIPO_COMPROBANTE_ANULA", tipoComp);
                    cmd.Parameters.AddWithValue("@CAE_ANULA", cae);
                    cmd.Parameters.AddWithValue("@PTO_VTA_ANULA", ptoVta);
                    cmd.Parameters.AddWithValue("@NRO_COMP_ANULA", nroComp);
                    cmd.Parameters.AddWithValue("@USUARIO_ANULA", usuario);
                    cmd.Connection.Open();

                    cmd.ExecuteNonQuery();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void setCliente(int id, int idCliente)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "UPDATE VENTAS SET ID_CLIENTE=@ID_CLIENTE WHERE ID_VENTA=@ID_VENTA";
                    cmd.Parameters.AddWithValue("@ID_CLIENTE", idCliente);
                    cmd.Parameters.AddWithValue("@ID_VENTA", id);
                    cmd.Connection.Open();

                    cmd.ExecuteNonQuery();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static Entity.Resultado MontosCalculados(string fecha_desde, string fecha_hasta,
            int idSucursal)
        {
            StringBuilder strSQL = new StringBuilder();
            strSQL.AppendLine("select count(*) as TotalRows, ISNULL(sum(a.importe_total), 0) as Total");
            strSQL.AppendLine("from ventas a");
            strSQL.AppendLine("where a.fecha_venta between @fecha_desde AND @fecha_hasta");
            strSQL.AppendLine("AND ID_SUCURSAL = @ID_SUCURSAL");

            Entity.Resultado eResultado = new Entity.Resultado();
            using (SqlConnection cn = GetConnection())
            {
                SqlCommand cmd = new SqlCommand();
                try
                {
                    SqlDataReader reader = null;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                    cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", idSucursal);
                    cmd.Connection = cn;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        reader.Read();
                        eResultado.cantidad = reader.GetDecimal(0);
                        eResultado.importe = reader.GetDecimal(1);
                    }
                    else
                    {
                        eResultado.cantidad = 0;
                        eResultado.importe = 0;
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return eResultado;
        }


    }
}





