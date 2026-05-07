using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class PLANILLA_CAJA : DALBase
    {
        public int ID_PLANILLA { get; set; }
        public int ID_CAJA { get; set; }
        public DateTime FECHA_PLANILLA { get; set; }
        public TimeSpan HORA_APERTURA { get; set; }
        public DateTime FECHA_CIERRE { get; set; }
        public TimeSpan HORA_CIERRE { get; set; }
        public int ID_USUARIO { get; set; }
        public string USUARIO { get; set; }
        public string COMENTARIO { get; set; }
        public decimal MONTO_FIJO { get; set; }
        public decimal INGRESOS { get; set; }
        public decimal EGRESOS { get; set; }
        public decimal EFECTIVO { get; set; }
        public decimal BANCO { get; set; }
        public decimal DEBITOS { get; set; }
        public decimal CREDITOS { get; set; }
        public decimal IMPORTE { get; set; }
        public bool CONCILIADA { get; set; }
        public short ESTADO { get; set; }
        public short ID_TURNO { get; set; }
        public string TURNO { get; set; }
        public int ID_EMPRESA { get; set; }
        public int ID_SUCURSAL { get; set; }

        public PLANILLA_CAJA()
        {
            ID_PLANILLA = 0;
            ID_CAJA = 0;
            FECHA_PLANILLA = DateTime.Now;
            HORA_APERTURA = new TimeSpan();
            FECHA_CIERRE = DateTime.Now;
            HORA_CIERRE = new TimeSpan(); ;
            ID_USUARIO = 0;
            USUARIO = "";
            COMENTARIO = "";
            MONTO_FIJO = 0;
            INGRESOS = 0;
            EGRESOS = 0;
            EFECTIVO = 0;
            BANCO = 0;
            DEBITOS = 0;
            CREDITOS = 0;
            IMPORTE = 0;
            CONCILIADA = false;
            ESTADO = 1;
            ID_TURNO = 0;
            TURNO = "";
            ID_EMPRESA = 0;
            ID_SUCURSAL = 0;
        }

        public static List<PLANILLA_CAJA> read(int id_empresa, int id_sucursal)
        {
            try
            {
                List<PLANILLA_CAJA> lst = new List<PLANILLA_CAJA>();
                PLANILLA_CAJA obj;
                string strSQL = @"SELECT p.*, t.descripcion, u.usuario 
                        FROM PLANILLA_CAJA p
                        left JOIN TURNOS t on t.id_turno=p.id_turno 
                        left JOIN USUARIOS u on p.id_usuario=u.id AND
                            u.id_empresa=p.id_empresa AND
                            u.id_sucursal=p.id_sucursal
                        WHERE p.id_empresa=@id_empresa AND
                             p.id_sucursal=@id_sucursal 
                        ORDER BY p.ID_PLANILLA desc";
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Connection.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        int ID_PLANILLA = dr.GetOrdinal("ID_PLANILLA");
                        int ID_CAJA = dr.GetOrdinal("ID_CAJA");
                        int FECHA_PLANILLA = dr.GetOrdinal("FECHA_PLANILLA");
                        int HORA_APERTURA = dr.GetOrdinal("HORA_APERTURA");
                        int FECHA_CIERRE = dr.GetOrdinal("FECHA_CIERRE");
                        int HORA_CIERRE = dr.GetOrdinal("HORA_CIERRE");
                        int ID_USUARIO = dr.GetOrdinal("ID_USUARIO");
                        int USUARIO = dr.GetOrdinal("USUARIO");
                        int COMENTARIO = dr.GetOrdinal("COMENTARIO");
                        int MONTO_FIJO = dr.GetOrdinal("MONTO_FIJO");
                        int INGRESOS = dr.GetOrdinal("INGRESOS");
                        int EGRESOS = dr.GetOrdinal("EGRESOS");
                        int EFECTIVO = dr.GetOrdinal("EFECTIVO");
                        int BANCO = dr.GetOrdinal("BANCO");
                        int DEBITOS = dr.GetOrdinal("DEBITOS");
                        int CREDITOS = dr.GetOrdinal("CREDITOS");
                        int IMPORTE = dr.GetOrdinal("IMPORTE");
                        int CONCILIADA = dr.GetOrdinal("CONCILIADA");
                        int ESTADO = dr.GetOrdinal("ESTADO");
                        int ID_TURNO = dr.GetOrdinal("ID_TURNO");
                        int TURNO = dr.GetOrdinal("descripcion");
                        int ID_EMPRESA = dr.GetOrdinal("id_empresa");
                        int ID_SUCURSAL = dr.GetOrdinal("id_sucursal");

                        while (dr.Read())
                        {
                            obj = new PLANILLA_CAJA();
                            if (!dr.IsDBNull(ID_PLANILLA)) { obj.ID_PLANILLA = dr.GetInt32(ID_PLANILLA); }
                            if (!dr.IsDBNull(ID_CAJA)) { obj.ID_CAJA = dr.GetInt32(ID_CAJA); }
                            if (!dr.IsDBNull(FECHA_PLANILLA)) { obj.FECHA_PLANILLA = dr.GetDateTime(FECHA_PLANILLA); }
                            if (!dr.IsDBNull(HORA_APERTURA)) { obj.HORA_APERTURA = dr.GetTimeSpan(HORA_APERTURA); }
                            if (!dr.IsDBNull(FECHA_CIERRE)) { obj.FECHA_CIERRE = dr.GetDateTime(FECHA_CIERRE); }
                            if (!dr.IsDBNull(HORA_CIERRE)) { obj.HORA_CIERRE = dr.GetTimeSpan(HORA_CIERRE); }
                            if (!dr.IsDBNull(ID_USUARIO)) { obj.ID_USUARIO = dr.GetInt32(ID_USUARIO); }
                            if (!dr.IsDBNull(USUARIO)) { obj.USUARIO = dr.GetString(USUARIO); }
                            if (!dr.IsDBNull(COMENTARIO)) { obj.COMENTARIO = dr.GetString(COMENTARIO); }
                            if (!dr.IsDBNull(MONTO_FIJO)) { obj.MONTO_FIJO = dr.GetDecimal(MONTO_FIJO); }
                            if (!dr.IsDBNull(INGRESOS)) { obj.INGRESOS = dr.GetDecimal(INGRESOS); }
                            if (!dr.IsDBNull(EGRESOS)) { obj.EGRESOS = dr.GetDecimal(EGRESOS); }
                            if (!dr.IsDBNull(EFECTIVO)) { obj.EFECTIVO = dr.GetDecimal(EFECTIVO); }
                            if (!dr.IsDBNull(BANCO)) { obj.BANCO = dr.GetDecimal(BANCO); }
                            if (!dr.IsDBNull(DEBITOS)) { obj.DEBITOS = dr.GetDecimal(DEBITOS); }
                            if (!dr.IsDBNull(CREDITOS)) { obj.CREDITOS = dr.GetDecimal(CREDITOS); }
                            if (!dr.IsDBNull(IMPORTE)) { obj.IMPORTE = dr.GetDecimal(IMPORTE); }
                            if (!dr.IsDBNull(CONCILIADA)) { obj.CONCILIADA = dr.GetBoolean(CONCILIADA); }
                            if (!dr.IsDBNull(ESTADO)) { obj.ESTADO = dr.GetInt16(ESTADO); }
                            if (!dr.IsDBNull(ID_TURNO)) { obj.ID_TURNO = dr.GetInt16(ID_TURNO); }
                            if (!dr.IsDBNull(TURNO)) { obj.TURNO = dr.GetString(TURNO); }
                            if (!dr.IsDBNull(ID_EMPRESA)) { obj.ID_EMPRESA = dr.GetInt32(ID_EMPRESA); }
                            if (!dr.IsDBNull(ID_SUCURSAL)) { obj.ID_SUCURSAL = dr.GetInt32(ID_SUCURSAL); }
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

        public static DataSet ListTurnos(int id)
        {
            DataSet ds;
            SqlDataAdapter adapter;

            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    string strSQL = @"SELECT distinct id_turno, descripcion 
                                        FROM TURNOS WHERE id_turno=@id
                                     ";
                    ds = new DataSet();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    if (id > 0)
                    {
                        cmd.CommandText = strSQL.ToString();
                        cmd.Parameters.AddWithValue("@id", id);
                    }
                    else
                        cmd.CommandText = "SELECT * FROM TURNOS";
                    cmd.Connection.Open();
                    adapter = new SqlDataAdapter(cmd);
                    adapter.SelectCommand = cmd;
                    adapter.Fill(ds);

                    return ds;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public static bool Valida_Existe_Caja_Abierta(int id_empresa, int id_sucursal)
        {
            try
            {
                int cantidad = 0;
                string strSQL = @"SELECT count(*) as cantidad 
                                    FROM PLANILLA_CAJA 
                                    WHERE ESTADO = 1 AND id_empresa=@id_empresa AND 
                                       id_sucursal=@id_sucursal";
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            if (!dr.IsDBNull(dr.GetOrdinal("cantidad")))
                            { cantidad = dr.GetInt32(cantidad); }
                        }
                    }
                }
                if (cantidad >= 1)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static PLANILLA_CAJA getByPk(int idPlanilla, int id_empresa, int id_sucursal)
        {
            try
            {
                PLANILLA_CAJA obj = null;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT p.*, t.descripcion FROM PLANILLA_CAJA p full " +
                        "JOIN TURNOS t on t.id_turno=p.id_turno " +
                        "WHERE ID_PLANILLA=@pk AND ID_EMPRESA=@ID_EMPRESA AND ID_SUCURSAL=@ID_SUCURSAL";

                    cmd.Parameters.AddWithValue("@pk", idPlanilla);
                    cmd.Parameters.AddWithValue("id_empresa", id_empresa);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_PLANILLA = dr.GetOrdinal("ID_PLANILLA");
                        int ID_CAJA = dr.GetOrdinal("ID_CAJA");
                        int FECHA_PLANILLA = dr.GetOrdinal("FECHA_PLANILLA");
                        int HORA_APERTURA = dr.GetOrdinal("HORA_APERTURA");
                        int FECHA_CIERRE = dr.GetOrdinal("FECHA_CIERRE");
                        int HORA_CIERRE = dr.GetOrdinal("HORA_CIERRE");
                        int ID_USUARIO = dr.GetOrdinal("ID_USUARIO");
                        int COMENTARIO = dr.GetOrdinal("COMENTARIO");
                        int MONTO_FIJO = dr.GetOrdinal("MONTO_FIJO");
                        int INGRESOS = dr.GetOrdinal("INGRESOS");
                        int EGRESOS = dr.GetOrdinal("EGRESOS");
                        int EFECTIVO = dr.GetOrdinal("EFECTIVO");
                        int BANCO = dr.GetOrdinal("BANCO");
                        int DEBITOS = dr.GetOrdinal("DEBITOS");
                        int CREDITOS = dr.GetOrdinal("CREDITOS");
                        int IMPORTE = dr.GetOrdinal("IMPORTE");
                        int CONCILIADA = dr.GetOrdinal("CONCILIADA");
                        int ESTADO = dr.GetOrdinal("ESTADO");
                        int ID_TURNO = dr.GetOrdinal("ID_TURNO");
                        int TURNO = dr.GetOrdinal("descripcion");
                        int ID_EMPRESA = dr.GetOrdinal("id_empresa");
                        int ID_SUCURSAL = dr.GetOrdinal("id_sucursal");
                        while (dr.Read())
                        {
                            obj = new PLANILLA_CAJA();
                            if (!dr.IsDBNull(ID_PLANILLA)) { obj.ID_PLANILLA = dr.GetInt32(ID_PLANILLA); }
                            if (!dr.IsDBNull(ID_CAJA)) { obj.ID_CAJA = dr.GetInt32(ID_CAJA); }
                            if (!dr.IsDBNull(FECHA_PLANILLA)) { obj.FECHA_PLANILLA = dr.GetDateTime(FECHA_PLANILLA); }
                            if (!dr.IsDBNull(HORA_APERTURA)) { obj.HORA_APERTURA = dr.GetTimeSpan(HORA_APERTURA); }
                            if (!dr.IsDBNull(FECHA_CIERRE)) { obj.FECHA_CIERRE = dr.GetDateTime(FECHA_CIERRE); }
                            if (!dr.IsDBNull(HORA_CIERRE)) { obj.HORA_CIERRE = dr.GetTimeSpan(HORA_CIERRE); }
                            if (!dr.IsDBNull(ID_USUARIO)) { obj.ID_USUARIO = dr.GetInt32(ID_USUARIO); }
                            if (!dr.IsDBNull(COMENTARIO)) { obj.COMENTARIO = dr.GetString(COMENTARIO); }
                            if (!dr.IsDBNull(MONTO_FIJO)) { obj.MONTO_FIJO = dr.GetDecimal(MONTO_FIJO); }
                            if (!dr.IsDBNull(INGRESOS)) { obj.INGRESOS = dr.GetDecimal(INGRESOS); }
                            if (!dr.IsDBNull(EGRESOS)) { obj.EGRESOS = dr.GetDecimal(EGRESOS); }
                            if (!dr.IsDBNull(EFECTIVO)) { obj.EFECTIVO = dr.GetDecimal(EFECTIVO); }
                            if (!dr.IsDBNull(DEBITOS)) { obj.DEBITOS = dr.GetDecimal(DEBITOS); }
                            if (!dr.IsDBNull(CREDITOS)) { obj.CREDITOS = dr.GetDecimal(CREDITOS); }
                            if (!dr.IsDBNull(IMPORTE)) { obj.IMPORTE = dr.GetDecimal(IMPORTE); }
                            if (!dr.IsDBNull(CONCILIADA)) { obj.CONCILIADA = dr.GetBoolean(CONCILIADA); }
                            if (!dr.IsDBNull(ESTADO)) { obj.ESTADO = dr.GetInt16(ESTADO); }
                            if (!dr.IsDBNull(ID_TURNO)) { obj.ID_TURNO = dr.GetInt16(ID_TURNO); }
                            if (!dr.IsDBNull(TURNO)) { obj.TURNO = dr.GetString(TURNO); }
                            if (!dr.IsDBNull(ID_EMPRESA)) { obj.ID_EMPRESA = dr.GetInt32(ID_EMPRESA); }
                            if (!dr.IsDBNull(ID_SUCURSAL)) { obj.ID_SUCURSAL = dr.GetInt32(ID_SUCURSAL); }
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
        private static int getIdPlanilla(int id_empresa, int id_sucursal)
        {
            try
            {
                SqlCommand cmd1 = null;
                using (SqlConnection con = GetConnection())
                {
                    StringBuilder SQL = new StringBuilder();
                    SQL.AppendLine("SELECT isnull(max(ID_PLANILLA),0) FROM PLANILLA_CAJA WHERE id_empresa=@id_empresa AND ID_SUCURSAL=@ID_SUCURSAL");
                    cmd1 = con.CreateCommand();
                    cmd1.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd1.Parameters.AddWithValue("@ID_SUCURSAL", id_sucursal);
                    cmd1.Connection.Open();
                    cmd1.CommandType = CommandType.Text;
                    cmd1.CommandText = SQL.ToString();
                    return Convert.ToInt32(cmd1.ExecuteScalar()) + 1;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void Apertura_caja(PLANILLA_CAJA obj)
        {
            StringBuilder strSQL = new StringBuilder();
            SqlCommand cmd = null;

            strSQL.AppendLine("insert into PLANILLA_CAJA");
            strSQL.AppendLine("(id_planilla, id_caja, fecha_planilla, hora_apertura, id_usuario, ");
            strSQL.AppendLine("comentario, monto_fijo, ingresos, egresos, efectivo, banco, debitos, creditos, importe, conciliada, estado, id_turno, ID_EMPRESA, ID_SUCURSAL)");
            strSQL.AppendLine("VALUES");
            strSQL.AppendLine("(@id_planilla, @id_caja, @fecha_planilla, @hora_apertura, @id_usuario, ");
            strSQL.AppendLine("@comentario, @monto_fijo, @ingresos, @egresos, @efectivo, @banco, @debitos, @creditos, @importe, @conciliada, @estado, @id_turno, @ID_EMPRESA, @ID_SUCURSAL)");

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    if (obj.ID_PLANILLA == 0)
                    {
                        obj.ID_PLANILLA = getIdPlanilla(obj.ID_EMPRESA, obj.ID_SUCURSAL);
                    }

                    cmd = con.CreateCommand();
                    cmd.Connection.Open();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@id_planilla", obj.ID_PLANILLA);
                    cmd.Parameters.AddWithValue("@id_caja", obj.ID_CAJA);
                    cmd.Parameters.AddWithValue("@fecha_planilla", obj.FECHA_PLANILLA);
                    cmd.Parameters.AddWithValue("@hora_apertura", obj.HORA_APERTURA);
                    //cmd.Parameters.AddWithValue("@hora_cierre", obj.HORA_CIERRE);
                    cmd.Parameters.AddWithValue("@id_usuario", obj.ID_USUARIO);
                    cmd.Parameters.AddWithValue("@comentario", obj.COMENTARIO);
                    cmd.Parameters.AddWithValue("@monto_fijo", obj.MONTO_FIJO);
                    cmd.Parameters.AddWithValue("@ingresos", obj.INGRESOS);
                    cmd.Parameters.AddWithValue("@egresos", obj.EGRESOS);
                    cmd.Parameters.AddWithValue("@efectivo", obj.EFECTIVO);
                    cmd.Parameters.AddWithValue("@banco", obj.BANCO);
                    cmd.Parameters.AddWithValue("@debitos", obj.DEBITOS);
                    cmd.Parameters.AddWithValue("@creditos", obj.CREDITOS);
                    cmd.Parameters.AddWithValue("@importe", obj.IMPORTE);
                    cmd.Parameters.AddWithValue("@conciliada", obj.CONCILIADA);
                    cmd.Parameters.AddWithValue("@estado", obj.ESTADO);
                    cmd.Parameters.AddWithValue("@id_turno", obj.ID_TURNO);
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
        public static void Cierre_caja(DateTime desde, DateTime hasta, DAL.PLANILLA_CAJA oPC, SqlConnection cn, SqlTransaction trx)
        {
            try
            {
                MOVIMIENTOS_CUENTAS.InsertPagosToMovCta(desde, hasta, ref oPC, cn, trx, oPC.ID_SUCURSAL);
            }
            catch (Exception e)
            {
                throw new ApplicationException("InsertPagosToMovCta", e);
            }
            try
            {
                Calcular_Movimientos_Cuentas(desde, hasta, ref oPC, cn, trx);
            }
            catch (Exception e)
            {
                throw new ApplicationException("Calcular_Movimientos_Cuentas", e);
            }
            try
            {
                UpdatePlanilla_Caja(ref oPC, cn, trx);
            }
            catch (Exception e)
            {

                throw new ApplicationException("UpdatePlanilla_Caja", e);
            }
        }
        public static void Cierre_cajaScope(DateTime desde, DateTime hasta, DAL.PLANILLA_CAJA oPC)
        {
            //MOVIMIENTOS_CUENTAS oMov = new MOVIMIENTOS_CUENTAS();
            try
            {
                MOVIMIENTOS_CUENTAS.InsertPagosToMovCtaScope(desde, hasta, ref oPC);
            }
            catch (Exception e)
            {
                throw new ApplicationException("InsertPagosToMovCtaScope", e);
            }
            try
            {
                Calcular_Movimientos_CuentasScope(desde, hasta, ref oPC);
            }
            catch (Exception e)
            {
                throw new ApplicationException("Calcular_Movimientos_CuentasScope", e);
            }
            try
            {
                UpdatePlanilla_CajaScope(ref oPC);
            }
            catch (Exception e)
            {

                throw new ApplicationException("UpdatePlanilla_CajaScope", e);
            }
        }
        public static void UpdatePlanilla_Caja(ref PLANILLA_CAJA obj, SqlConnection cn, SqlTransaction trx)
        {
            StringBuilder strSQL = new StringBuilder();

            strSQL.AppendLine("UPDATE PLANILLA_CAJA set");
            strSQL.AppendLine("fecha_cierre=@fecha_cierre,hora_cierre=@hora_cierre, id_usuario=@id_usuario, id_caja=@id_caja, ");
            strSQL.AppendLine("comentario=@comentario, monto_fijo=@monto_fijo, ingresos=@ingresos, egresos=@egresos, efectivo=@efectivo,  banco=@banco,");
            strSQL.AppendLine("debitos=@debitos, creditos=@creditos, importe=@importe, conciliada=@conciliada, estado=@estado, id_turno=@id_turno");
            strSQL.AppendLine("where id_planilla=@id");
            try
            {
                //using (SqlConnection con = GetConnection())
                //{
                SqlCommand cmd = cn.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = strSQL.ToString();
                cmd.Parameters.AddWithValue("@fecha_cierre", obj.FECHA_CIERRE);
                //cmd.Parameters.AddWithValue("@hora_apertura", obj.HORA_APERTURA);
                cmd.Parameters.AddWithValue("@hora_cierre", obj.HORA_CIERRE);
                cmd.Parameters.AddWithValue("@id_usuario", obj.ID_USUARIO);
                cmd.Parameters.AddWithValue("@id_caja", obj.ID_CAJA);
                cmd.Parameters.AddWithValue("@id_turno", obj.ID_TURNO);
                cmd.Parameters.AddWithValue("@comentario", obj.COMENTARIO);
                cmd.Parameters.AddWithValue("@monto_fijo", obj.MONTO_FIJO);
                cmd.Parameters.AddWithValue("@ingresos", obj.INGRESOS);
                cmd.Parameters.AddWithValue("@egresos", obj.EGRESOS);
                cmd.Parameters.AddWithValue("@efectivo", obj.EFECTIVO);
                cmd.Parameters.AddWithValue("@banco", obj.BANCO);
                cmd.Parameters.AddWithValue("@debitos", obj.DEBITOS);
                cmd.Parameters.AddWithValue("@creditos", obj.CREDITOS);
                cmd.Parameters.AddWithValue("@importe", obj.IMPORTE);
                cmd.Parameters.AddWithValue("@conciliada", obj.CONCILIADA);
                cmd.Parameters.AddWithValue("@estado", obj.ESTADO);
                cmd.Parameters.AddWithValue("@id", obj.ID_PLANILLA);
                //cmd.Connection.Open();
                cmd.Transaction = trx;
                cmd.ExecuteNonQuery();
                //}
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void UpdatePlanilla_CajaScope(ref PLANILLA_CAJA obj)
        {
            StringBuilder strSQL = new StringBuilder();

            strSQL.AppendLine("UPDATE PLANILLA_CAJA set");
            strSQL.AppendLine("fecha_cierre=@fecha_cierre,hora_cierre=@hora_cierre, id_usuario=@id_usuario, id_caja=@id_caja, ");
            strSQL.AppendLine("comentario=@comentario, monto_fijo=@monto_fijo, ingresos=@ingresos, egresos=@egresos, efectivo=@efectivo,  banco=@banco,");
            strSQL.AppendLine("debitos=@debitos, creditos=@creditos, importe=@importe, conciliada=@conciliada, estado=@estado, id_turno=@id_turno");
            strSQL.AppendLine("where id_planilla=@id");
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@fecha_cierre", obj.FECHA_CIERRE);
                    //cmd.Parameters.AddWithValue("@hora_apertura", obj.HORA_APERTURA);
                    cmd.Parameters.AddWithValue("@hora_cierre", obj.HORA_CIERRE);
                    cmd.Parameters.AddWithValue("@id_usuario", obj.ID_USUARIO);
                    cmd.Parameters.AddWithValue("@id_caja", obj.ID_CAJA);
                    cmd.Parameters.AddWithValue("@id_turno", obj.ID_TURNO);
                    cmd.Parameters.AddWithValue("@comentario", obj.COMENTARIO);
                    cmd.Parameters.AddWithValue("@monto_fijo", obj.MONTO_FIJO);
                    cmd.Parameters.AddWithValue("@ingresos", obj.INGRESOS);
                    cmd.Parameters.AddWithValue("@egresos", obj.EGRESOS);
                    cmd.Parameters.AddWithValue("@efectivo", obj.EFECTIVO);
                    cmd.Parameters.AddWithValue("@banco", obj.BANCO);
                    cmd.Parameters.AddWithValue("@debitos", obj.DEBITOS);
                    cmd.Parameters.AddWithValue("@creditos", obj.CREDITOS);
                    cmd.Parameters.AddWithValue("@importe", obj.IMPORTE);
                    cmd.Parameters.AddWithValue("@conciliada", obj.CONCILIADA);
                    cmd.Parameters.AddWithValue("@estado", obj.ESTADO);
                    cmd.Parameters.AddWithValue("@id", obj.ID_PLANILLA);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void Calcular_Movimientos_Cuentas(DateTime desde, DateTime hasta,
            ref PLANILLA_CAJA obj, SqlConnection cn, SqlTransaction trx)
        {
            List<DAL.MOVIMIENTOS_CUENTAS> lstMovimientos = new List<MOVIMIENTOS_CUENTAS>();
            lstMovimientos = DAL.MOVIMIENTOS_CUENTAS.GetLstMovimientos(desde, hasta, cn, trx,
                obj.ID_SUCURSAL);
            int nro_planilla = obj.ID_PLANILLA;

            decimal monto_total = 0;
            decimal total_ingreso = 0;
            decimal total_egreso = 0;
            decimal total_banco = 0;

            try
            {
                foreach (var item in lstMovimientos)
                {
                    item.ID_PLANILLA = obj.ID_PLANILLA;
                    item.CONCILIADO = true;
                    item.PENDIENTE = false;
                    item.ID_SUCURSAL = obj.ID_SUCURSAL;
                    if (item.INGRESO)
                    {
                        monto_total = monto_total + item.IMPORTE;
                        total_ingreso = total_ingreso + item.IMPORTE;
                        if (item.BANCARIO)
                            total_banco = total_banco + item.IMPORTE;
                    }
                    else
                    {
                        monto_total = monto_total - item.IMPORTE;
                        total_egreso = total_egreso + item.IMPORTE;
                        if (item.BANCARIO)
                            total_banco = total_banco - item.IMPORTE;
                    }
                    //
                }
                //
                obj.BANCO = obj.BANCO + total_banco;
                obj.INGRESOS = obj.INGRESOS + total_ingreso;
                obj.EGRESOS = obj.EGRESOS + total_egreso;
                obj.IMPORTE = obj.INGRESOS + obj.MONTO_FIJO - obj.EGRESOS;

                DAL.MOVIMIENTOS_CUENTAS.Actualiza_Id_planilla(lstMovimientos, cn,
                    trx, obj.ID_SUCURSAL);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void Calcular_Movimientos_CuentasScope(DateTime desde, DateTime hasta, ref PLANILLA_CAJA obj)
        {
            List<DAL.MOVIMIENTOS_CUENTAS> lstMovimientos = new List<MOVIMIENTOS_CUENTAS>();
            lstMovimientos = DAL.MOVIMIENTOS_CUENTAS.GetLstMovimientosScope(desde, hasta, obj.ID_SUCURSAL);
            int nro_planilla = obj.ID_PLANILLA;

            decimal monto_total = 0;
            decimal total_ingreso = 0;
            decimal total_egreso = 0;
            decimal total_banco = 0;

            try
            {
                foreach (var item in lstMovimientos)
                {
                    item.ID_PLANILLA = obj.ID_PLANILLA;
                    item.CONCILIADO = true;
                    item.PENDIENTE = false;
                    if (item.INGRESO)
                    {
                        monto_total = monto_total + item.IMPORTE;
                        total_ingreso = total_ingreso + item.IMPORTE;
                        if (item.BANCARIO)
                            total_banco = total_banco + item.IMPORTE;
                    }
                    else
                    {
                        monto_total = monto_total - item.IMPORTE;
                        total_egreso = total_egreso + item.IMPORTE;
                        if (item.BANCARIO)
                            total_banco = total_banco - item.IMPORTE;
                    }
                    //
                }
                //
                obj.BANCO = obj.BANCO + total_banco;
                obj.INGRESOS = obj.INGRESOS + total_ingreso;
                obj.EGRESOS = obj.EGRESOS + total_egreso;
                obj.IMPORTE = obj.INGRESOS + obj.MONTO_FIJO - obj.EGRESOS;

                DAL.MOVIMIENTOS_CUENTAS.Actualiza_Id_planillaScope(lstMovimientos, obj.ID_SUCURSAL);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////
        public static void Elimina_caja(DateTime desde, DateTime hasta, PLANILLA_CAJA oPC, SqlConnection cn, SqlTransaction trx)
        {
            try
            {
                DAL.MOVIMIENTOS_CUENTAS.Delete_Movimiento_Cuentas(desde, hasta, oPC, cn, trx);
                DAL.MOVIMIENTOS_CUENTAS.Update_Movimiento_Cuentas(desde, hasta, oPC, cn, trx);
                DAL.PAGOS_X_FACTURA.LimpiarID_Planilla(oPC, cn, trx);
                Limpia_Planilla_Caja(oPC, cn, trx);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //
        public static void Elimina_cajaScope(DateTime desde, DateTime hasta, PLANILLA_CAJA oPC)
        {
            try
            {
                DAL.MOVIMIENTOS_CUENTAS.Delete_Movimiento_CuentasScope(desde, hasta, oPC);
                DAL.MOVIMIENTOS_CUENTAS.Update_Movimiento_CuentasScope(desde, hasta, oPC);
                DAL.PAGOS_X_FACTURA.LimpiarID_PlanillaScope(oPC);
                Limpia_Planilla_CajaScope(oPC);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //
        public static void Limpia_Planilla_Caja(PLANILLA_CAJA oPC, SqlConnection cn, SqlTransaction trx)
        {
            StringBuilder strSQL = new StringBuilder();

            strSQL.AppendLine("UPDATE PLANILLA_CAJA set");
            strSQL.AppendLine("fecha_cierre=null,hora_cierre=null, ");
            strSQL.AppendLine("comentario=null, ingresos=0, egresos=0, efectivo=0,  banco=0,");
            strSQL.AppendLine("debitos=0, creditos=0, importe=0, conciliada=0, estado=1");
            strSQL.AppendLine("where id_planilla=@id AND ID_SUCURSAL=@ID_SUCURSAL");

            try
            {
                //using (SqlConnection con = GetConnection())
                //{
                SqlCommand cmd = cn.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = strSQL.ToString();
                cmd.Parameters.AddWithValue("@id", oPC.ID_PLANILLA);
                cmd.Parameters.AddWithValue("@ID_SUCURSAL", oPC.ID_SUCURSAL);
                //cmd.Connection.Open();
                cmd.Transaction = trx;
                cmd.ExecuteNonQuery();
                //}
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public static void Limpia_Planilla_CajaScope(PLANILLA_CAJA oPC)
        {
            StringBuilder strSQL = new StringBuilder();

            strSQL.AppendLine("UPDATE PLANILLA_CAJA set");
            strSQL.AppendLine("fecha_cierre=null,hora_cierre=null, ");
            strSQL.AppendLine("comentario=null, ingresos=0, egresos=0, efectivo=0,  banco=0,");
            strSQL.AppendLine("debitos=0, creditos=0, importe=0, conciliada=0, estado=1");
            strSQL.AppendLine("where id_planilla=@id");

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@id", oPC.ID_PLANILLA);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public static bool Valida_Existe_Cajas_Cerradas(int id_planilla, int id_empresa, int id_sucursal)
        {
            try
            {
                int cantidad = 0;

                using (SqlConnection con = GetConnection())

                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT count(*) as cantidad FROM PLANILLA_CAJA WHERE ESTADO = 0 AND " +
                        "id_planilla>=@id_planilla AND ID_EMPRESA=@ID_EMPRESA AND ID_SUCURSAL=@ID_SUCURSAL";
                    cmd.Parameters.AddWithValue("@id_planilla", id_planilla);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa); 
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", id_sucursal);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            if (!dr.IsDBNull(dr.GetOrdinal("cantidad")))
                            { cantidad = dr.GetInt32(cantidad); }
                        }
                    }
                }
                if (cantidad <= 1)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static List<Entity.TipoMovimientoPago> MovimientosCaja(DateTime fecha_desde, DateTime fecha_hasta)
        {
            StringBuilder strSQL = new StringBuilder();
            List<Entity.TipoMovimientoPago> lst = new List<Entity.TipoMovimientoPago>();
            Entity.TipoMovimientoPago obj;
            try
            {
                //
                strSQL.AppendLine("SELECT ");
                strSQL.AppendLine("c.id_tipo_pago, c.nombre as tipo_movimiento_pago,");
                strSQL.AppendLine("count(*) as cantidad, sum(a.MONTO) as monto ");
                strSQL.AppendLine("FROM PAGOS_X_FACTURA a ");
                strSQL.AppendLine("join TB_PLANES_PAGO b on ");
                strSQL.AppendLine("a.ID_PLAN_PAGO = b.ID ");
                strSQL.AppendLine("join TB_MEDIOS_PAGO c on ");
                strSQL.AppendLine("a.ID_PLAN_PAGO = c.ID ");
                strSQL.AppendLine("WHERE ");
                strSQL.AppendLine("(a.id_planilla is null or a.id_planilla = 0) ");
                strSQL.AppendLine("AND (a.FECHA between @desde AND @hasta)");
                //strSQL.AppendLine("GROUP BY a.ID_PLAN_PAGO, c.id_tipo_pago ");
                strSQL.AppendLine("GROUP BY c.id_tipo_pago, c.nombre ");
                //
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.Parameters.AddWithValue("@desde", fecha_desde);
                    cmd.Parameters.AddWithValue("@hasta", fecha_hasta);
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Connection.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.HasRows)
                    {
                        int id_tipo_pago = dr.GetOrdinal("id_tipo_pago");
                        int tipo_movimiento_pago = dr.GetOrdinal("tipo_movimiento_pago");
                        int cantidad = dr.GetOrdinal("cantidad");
                        int monto = dr.GetOrdinal("monto");
                        while (dr.Read())
                        {
                            obj = new Entity.TipoMovimientoPago();
                            if (!dr.IsDBNull(id_tipo_pago)) { obj.id_tipo_pago = dr.GetInt32(id_tipo_pago); }
                            obj.tipo_movimiento_pago = dr.GetString(tipo_movimiento_pago);
                            obj.cantidad = dr.GetDecimal(cantidad);
                            if (!dr.IsDBNull(monto)) { obj.monto = dr.GetDecimal(monto); }
                            lst.Add(obj);
                        }
                    }
                    dr.Close();
                    return lst;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public static string MovimientosTarjetas(int id_planilla)
        {
            StringBuilder strSQL = new StringBuilder();
            //List<Entity.TipoMovimientoPago> lst = new List<Entity.TipoMovimientoPago>();
            //Entity.TipoMovimientoPago obj;
            string strXML = "";
            try
            {
                //
                strSQL.AppendLine("SELECT ");
                strSQL.AppendLine("c.id_tipo_pago, c.nombre as tipo_movimiento_pago,");
                strSQL.AppendLine("count(*) as cantidad, convert(decimal,sum(a.MONTO)) as monto ");
                strSQL.AppendLine("FROM PAGOS_X_FACTURA a ");
                strSQL.AppendLine("join TB_PLANES_PAGO b on ");
                strSQL.AppendLine("a.ID_PLAN_PAGO = b.ID ");
                strSQL.AppendLine("join TB_MEDIOS_PAGO c on ");
                strSQL.AppendLine("a.ID_PLAN_PAGO = c.ID ");
                strSQL.AppendLine("WHERE ");
                strSQL.AppendLine("a.id_planilla=@id_planilla");
                strSQL.AppendLine("GROUP BY c.id_tipo_pago, c.nombre ");
                strSQL.AppendLine("ORDER By c.id_tipo_pago");
                //
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.Parameters.AddWithValue("@id_planilla", id_planilla);
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Connection.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        strXML = DAL.DBHelper.GetXML("Movimientos", "Movimiento", reader, 0, 0);
                    }
                    else
                    {
                        strXML = "<Movimientos/>";
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return strXML;
        }
    }
}