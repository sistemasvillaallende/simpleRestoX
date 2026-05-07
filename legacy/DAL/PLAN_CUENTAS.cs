using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class PLAN_CUENTAS : DALBase
    {
        public int ID_TIPO_CUENTA { get; set; }
        public string TIPO_CUENTA { get; set; }
        public int ID_GRUPO_CUENTA { get; set; }
        public string GRUPO_CUENTA { get; set; }
        public int ID_CUENTA { get; set; }
        public string CUENTA { get; set; }
        public int ANIO { get; set; }
        public int NRO_CTA { get; set; }
        public string DESCRIPCION { get; set; }
        public short ACTIVO { get; set; }
        public DateTime FECHA_ALTA { get; set; }
        public int ID_SUCURSAL { get; set; }

        public PLAN_CUENTAS()
        {
            ID_TIPO_CUENTA = 0;
            TIPO_CUENTA = string.Empty;
            ID_GRUPO_CUENTA = 0;
            GRUPO_CUENTA = string.Empty;
            ID_CUENTA = 0;
            CUENTA = string.Empty;
            ANIO = 0;
            NRO_CTA = 0;
            DESCRIPCION = string.Empty;
            ACTIVO = 0;
            FECHA_ALTA = DateTime.Today;
            ID_SUCURSAL = 0;
        }

        //public static List<DAL.PLAN_CUENTAS> readGrupo_cuenta(int id)
        //{

        //  try
        //  {
        //    //List<GRUPO_CUENTAS> lst = new List<GRUPO_CUENTAS>();

        //    using (SqlConnection con = GetConnection())
        //    {
        //      SqlCommand cmd = con.CreateCommand();
        //      cmd.CommandType = CommandType.Text;
        //      if (id > 0)
        //      {
        //        cmd.CommandText = "SELECT b.id_grupo_cuenta, b.descripcion FROM PLAN_CUENTAS a join GRUPO_CUENTAS b on a.id_grupo=b.id_grupo_cuenta WHERE a.ID_TIPO_CUENTA=@id";
        //        cmd.Parameters.AddWithValue("@id", id);
        //      }
        //      else
        //        cmd.CommandText = "SELECT * FROM PLAN_CUENTAS";
        //      cmd.Connection.Open();
        //      SqlDataReader dr = cmd.ExecuteReader();
        //      return mapeoGrupo_cuenta(dr);
        //    }

        //  }
        //  catch (Exception ex)
        //  {
        //    throw ex;
        //  }
        //}

        //private static List<PLAN_CUENTAS> mapeoGrupo_cuenta(SqlDataReader dr)
        //{
        //  List<PLAN_CUENTAS> lst = new List<PLAN_CUENTAS>();
        //  PLAN_CUENTAS obj;
        //  if (dr.HasRows)
        //  {
        //    int ID_GRUPO_CUENTA = dr.GetOrdinal("ID_GRUPO_CUENTA");
        //    int GRUPO_CUENTA = dr.GetOrdinal("DESCRIPCION");

        //    while (dr.Read())
        //    {
        //      obj = new PLAN_CUENTAS();
        //      if (!dr.IsDBNull(ID_GRUPO_CUENTA)) { obj.ID_GRUPO_CUENTA = dr.GetInt32(ID_GRUPO_CUENTA); }
        //      if (!dr.IsDBNull(GRUPO_CUENTA)) { obj.GRUPO_CUENTA = dr.GetString(GRUPO_CUENTA); }
        //      lst.Add(obj);
        //    }
        //  }
        //  return lst;
        //}

        public static DataSet ListGrupo_cuenta(int id, int idSucursal)
        {
            DataSet ds;
            SqlDataAdapter adapter;

            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    ds = new DataSet();

                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    if (id > 0)
                    {
                        cmd.CommandText = "SELECT distinct b.id_grupo_cuenta, b.descripcion FROM PLAN_CUENTAS a " +
                          "join GRUPO_CUENTAS b on a.id_grupo_cuenta=b.id_grupo_cuenta WHERE a.ID_TIPO_CUENTA=@id AND a.ID_SUCURSAL=@ID_SUCURSAL";
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@ID_SUCURSAL", idSucursal);
                    }
                    else
                        cmd.CommandText = "SELECT * FROM GRUPO_CUENTAS";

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


        public static DataSet ListPlan_cuenta(int id_tipo_cuenta, int id_grupo_cuenta,
            int idSucursal)
        {
            DataSet ds;
            SqlDataAdapter adapter;

            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    ds = new DataSet();
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine("SELECT distinct a.id_cuenta, a.descripcion");
                    sql.AppendLine("FROM PLAN_CUENTAS a");
                    sql.AppendLine("INNER JOIN GRUPO_CUENTAS b on ");
                    sql.AppendLine("a.id_grupo_cuenta=b.id_grupo_cuenta");
                    sql.AppendLine("WHERE a.activo=1 AND");
                    sql.AppendLine("a.ID_TIPO_CUENTA=@id_tipo_cuenta");
                    sql.AppendLine("AND a.ID_GRUPO_CUENTA=@id_grupo_cuenta");
                    sql.AppendLine("AND A.ID_SUCURSAL=@ID_SUCURSAL");
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    if (id_tipo_cuenta > 0 && id_grupo_cuenta > 0)
                    {
                        cmd.CommandText = sql.ToString();
                        cmd.Parameters.AddWithValue("@id_tipo_cuenta", id_tipo_cuenta);
                        cmd.Parameters.AddWithValue("@id_grupo_cuenta", id_grupo_cuenta);
                        cmd.Parameters.AddWithValue("@ID_SUCURSAL", idSucursal);
                    }
                    else
                    {
                        cmd.CommandText = "SELECT *FROM PLAN_CUENTAS WHERE ID_SUCURSAL=@ID_SUCURSAL";
                        cmd.Parameters.AddWithValue("@ID_SUCURSAL", idSucursal);
                    }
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

        public static DataSet ListTipos_mov_cta(int id)
        {
            DataSet ds;
            SqlDataAdapter adapter;

            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    ds = new DataSet();

                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    if (id > 0)
                    {
                        cmd.CommandText = "SELECT a.id_tipo_movimiento, a.des_tipo_movimiento FROM TIPOS_MOVIMIENTOS_CUENTAS a " +
                          " WHERE a.id_tipo_movimiento=@id";
                        cmd.Parameters.AddWithValue("@id", id);
                    }
                    else
                        cmd.CommandText = "SELECT a.id_tipo_movimiento, a.des_tipo_movimiento FROM TIPOS_MOVIMIENTOS_CUENTAS a";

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

        public static DataSet ListTipos_cuenta(int id)
        {
            DataSet ds;
            SqlDataAdapter adapter;

            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    ds = new DataSet();

                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    if (id > 0)
                    {
                        cmd.CommandText = "SELECT a.id_tipo_cuenta, a.descripcion FROM TIPO_CUENTA a " +
                          " WHERE a.id_tipo_cuenta=@id";
                        cmd.Parameters.AddWithValue("@id", id);
                    }
                    else
                        cmd.CommandText = "SELECT a.id_tipo_cuenta, a.descripcion FROM TIPO_CUENTA a";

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

        public static void insertPlan_Cuentas(DAL.PLAN_CUENTAS obj, SqlConnection cn, 
            SqlTransaction trx, int idSucursal)
        {
            //SqlConnection cn = DALBase.GetConnection();
            SqlCommand cmd;
            SqlCommand cmd1 = null;
            StringBuilder strSQL = new StringBuilder();

            try
            {

                if (obj.ID_CUENTA == 0)
                {
                    StringBuilder SQL = new StringBuilder();


                    SQL.AppendLine("SELECT isnull(max(a.id_cuenta),0) ");
                    SQL.AppendLine("FROM PLAN_CUENTAS a");
                    SQL.AppendLine("WHERE a.id_tipo_cuenta=@id_tipo_cuenta AND ");
                    SQL.AppendLine("a.id_grupo_cuenta=@id_grupo_cuenta AND ");
                    //SQL.AppendLine("a.id_cuenta=@id_cuenta AND ");
                    SQL.AppendLine("a.anio=@anio ");
                    SQL.AppendLine("AND ID_SUCURSAL=@ID_SUCURSAL");
                    cmd1 = new SqlCommand();
                    cmd1.Parameters.AddWithValue("@id_tipo_cuenta", obj.ID_TIPO_CUENTA);
                    cmd1.Parameters.AddWithValue("@id_grupo_cuenta", obj.ID_GRUPO_CUENTA);
                    cmd1.Parameters.AddWithValue("@id_cuenta", obj.ID_CUENTA);
                    cmd1.Parameters.AddWithValue("@anio", obj.ANIO);
                    cmd1.Parameters.AddWithValue("@ID_SUCURSAL", idSucursal);
                    cmd1.Connection = cn;
                    cmd1.CommandType = CommandType.Text;
                    cmd1.Transaction = trx;
                    cmd1.CommandText = SQL.ToString();
                    obj.ID_CUENTA = Convert.ToInt32(cmd1.ExecuteScalar()) + 1;
                }

                strSQL.AppendLine("insert into Plan_Cuentas");
                strSQL.AppendLine("(id_tipo_cuenta,");
                strSQL.AppendLine("id_grupo_cuenta,");
                strSQL.AppendLine("id_cuenta,");
                strSQL.AppendLine("anio,");
                strSQL.AppendLine("nro_cta,");
                strSQL.AppendLine("descripcion,");
                strSQL.AppendLine("activo,");
                strSQL.AppendLine("ID_SUCURSAL,");
                strSQL.AppendLine("fecha_alta)");
                strSQL.AppendLine("values");
                strSQL.AppendLine("(@id_tipo_cuenta,");
                strSQL.AppendLine("@id_grupo_cuenta,");
                strSQL.AppendLine("@id_cuenta,");
                strSQL.AppendLine("@anio,");
                strSQL.AppendLine("@nro_cta,");
                strSQL.AppendLine("@descripcion,");
                strSQL.AppendLine("@activo,");
                strSQL.AppendLine("@ID_SUCURSAL,");
                strSQL.AppendLine("@fecha_alta)");

                cmd = new SqlCommand();
                cmd.Connection = cn;
                cmd.Transaction = trx;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = strSQL.ToString();

                cmd.Parameters.Add(new SqlParameter("@id_tipo_cuenta", obj.ID_TIPO_CUENTA));
                cmd.Parameters.Add(new SqlParameter("@id_grupo_cuenta", obj.ID_GRUPO_CUENTA));
                cmd.Parameters.Add(new SqlParameter("@id_cuenta", obj.ID_CUENTA));
                cmd.Parameters.Add(new SqlParameter("@anio", obj.ANIO));
                cmd.Parameters.Add(new SqlParameter("@nro_cta", obj.NRO_CTA));
                cmd.Parameters.Add(new SqlParameter("@descripcion", obj.DESCRIPCION));
                cmd.Parameters.Add(new SqlParameter("@activo", obj.ACTIVO));
                cmd.Parameters.Add(new SqlParameter("@ID_SUCURSAL", obj.ID_SUCURSAL));
                cmd.Parameters.Add(new SqlParameter("@fecha_alta", obj.FECHA_ALTA));
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                cmd = null;
                strSQL = null;
            }
        }

        public static List<PLAN_CUENTAS> read(int anio, int idSucursal)
        {
            StringBuilder strSQL = new StringBuilder();
            try
            {
                strSQL.AppendLine("SELECT a.id_tipo_cuenta, a.id_grupo_cuenta, a.id_cuenta,");
                strSQL.AppendLine("b.DESCRIPCION as tipo_cuenta,");
                strSQL.AppendLine("c.DESCRIPCION as grupo_cuenta,");
                strSQL.AppendLine("a.DESCRIPCION as cuenta, ");
                strSQL.AppendLine("a.anio, ");
                //strSQL.AppendLine("a.descripcion,");
                strSQL.AppendLine("a.nro_cta,");
                strSQL.AppendLine("a.ACTIVO,");
                strSQL.AppendLine("a.FECHA_ALTA");
                strSQL.AppendLine("FROM PLAN_CUENTAS a");
                strSQL.AppendLine("join TIPO_CUENTA b on");
                strSQL.AppendLine("a.id_tipo_cuenta = b.ID_TIPO_CUENTA");
                strSQL.AppendLine("join GRUPO_CUENTAS c on");
                strSQL.AppendLine("a.id_grupo_cuenta = c.ID_GRUPO_CUENTA");
                strSQL.AppendLine("WHERE a.ID_SUCURSAL=@ID_SUCURSAL");
                if (anio != 0)
                    strSQL.AppendLine("AND a.anio = @anio");

                strSQL.AppendLine(" order By a.anio desc, a.id_tipo_cuenta");
                using (SqlConnection cn = GetConnection())
                {
                    SqlCommand cmd = cn.CreateCommand();
                    cmd.CommandType = System.Data.CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    if (anio != 0)
                        cmd.Parameters.Add(new SqlParameter("@anio", anio));

                    cmd.Parameters.Add(new SqlParameter("@ID_SUCURSAL", idSucursal));
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    return mapeo(dr);
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private static List<PLAN_CUENTAS> mapeo(SqlDataReader dr)
        {
            List<PLAN_CUENTAS> lst = new List<PLAN_CUENTAS>();
            PLAN_CUENTAS obj;
            if (dr.HasRows)
            {
                int ID_TIPO_CUENTA = dr.GetOrdinal("ID_TIPO_CUENTA");
                int TIPO_CUENTA = dr.GetOrdinal("TIPO_CUENTA");
                int ID_GRUPO_CUENTA = dr.GetOrdinal("ID_GRUPO_CUENTA");
                int GRUPO_CUENTA = dr.GetOrdinal("GRUPO_CUENTA");
                int ID_CUENTA = dr.GetOrdinal("ID_CUENTA");
                int CUENTA = dr.GetOrdinal("CUENTA");
                int ANIO = dr.GetOrdinal("ANIO");
                //int DESCRIPCION = dr.GetOrdinal("DESCRIPCION");
                int NRO_CTA = dr.GetOrdinal("NRO_CTA");
                int ACTIVO = dr.GetOrdinal("ACTIVO");
                int FECHA_ALTA = dr.GetOrdinal("FECHA_ALTA");
                int ID_SUCURSAL = dr.GetOrdinal("ID_SUCURSAL");

                while (dr.Read())
                {
                    obj = new PLAN_CUENTAS();

                    if (!dr.IsDBNull(ID_TIPO_CUENTA)) { obj.ID_TIPO_CUENTA = dr.GetInt32(ID_TIPO_CUENTA); }
                    if (!dr.IsDBNull(TIPO_CUENTA)) { obj.TIPO_CUENTA = dr.GetString(TIPO_CUENTA); }
                    if (!dr.IsDBNull(ID_GRUPO_CUENTA)) { obj.ID_GRUPO_CUENTA = dr.GetInt32(ID_GRUPO_CUENTA); }
                    if (!dr.IsDBNull(GRUPO_CUENTA)) { obj.GRUPO_CUENTA = dr.GetString(GRUPO_CUENTA); }
                    if (!dr.IsDBNull(ID_CUENTA)) { obj.ID_CUENTA = dr.GetInt32(ID_CUENTA); }
                    if (!dr.IsDBNull(CUENTA)) { obj.CUENTA = dr.GetString(CUENTA); }
                    if (!dr.IsDBNull(ANIO)) { obj.ANIO = dr.GetInt16(ANIO); }
                    //if (!dr.IsDBNull(DESCRIPCION)) { obj.DESCRIPCION = dr.GetString(DESCRIPCION); }
                    if (!dr.IsDBNull(NRO_CTA)) { obj.NRO_CTA = dr.GetInt32(NRO_CTA); }
                    if (!dr.IsDBNull(ACTIVO)) { obj.ACTIVO = dr.GetInt16(ACTIVO); }
                    if (!dr.IsDBNull(FECHA_ALTA)) { obj.FECHA_ALTA = dr.GetDateTime(FECHA_ALTA); }
                    if (!dr.IsDBNull(ID_SUCURSAL)) { obj.ID_SUCURSAL = dr.GetInt32(ID_SUCURSAL); }
                    lst.Add(obj);
                }
            }
            return lst;
        }

        public static PLAN_CUENTAS getByPk(int id_tipo_cuenta, int id_grupo_cuenta, 
            int id_cuenta, int anio, int idSucursal)
        {
            try
            {
                PLAN_CUENTAS obj = null;

                StringBuilder strSQL = new StringBuilder();

                strSQL.AppendLine("SELECT a.id_tipo_cuenta, a.id_grupo_cuenta, a.id_cuenta,");
                strSQL.AppendLine("b.DESCRIPCION as tipo_cuenta,");
                strSQL.AppendLine("c.DESCRIPCION as grupo_cuenta,");
                strSQL.AppendLine("a.DESCRIPCION as cuenta, ");
                strSQL.AppendLine("a.anio, ");
                strSQL.AppendLine("a.ACTIVO,");
                strSQL.AppendLine("a.FECHA_ALTA");
                strSQL.AppendLine("FROM PLAN_CUENTAS a");
                strSQL.AppendLine("join TIPO_CUENTA b on");
                strSQL.AppendLine("a.id_tipo_cuenta = b.ID_TIPO_CUENTA");
                strSQL.AppendLine("join GRUPO_CUENTAS c on");
                strSQL.AppendLine("a.id_grupo_cuenta = c.ID_GRUPO_CUENTA");
                strSQL.AppendLine("WHERE a.id_tipo_cuenta=@id_tipo_cuenta AND ");
                strSQL.AppendLine("a.id_grupo_cuenta=@id_grupo_cuenta AND ");
                strSQL.AppendLine("a.id_cuenta=@id_cuenta AND ");
                strSQL.AppendLine("a.anio=@anio AND a.ID_SUCURSAL=@ID_SUCURSAL");


                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.Parameters.AddWithValue("@id_tipo_cuenta", id_tipo_cuenta);
                    cmd.Parameters.AddWithValue("@id_grupo_cuenta", id_grupo_cuenta);
                    cmd.Parameters.AddWithValue("@id_cuenta", id_cuenta);
                    cmd.Parameters.AddWithValue("@anio", anio);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", idSucursal);
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();


                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_TIPO_CUENTA = dr.GetOrdinal("ID_TIPO_CUENTA");
                        int TIPO_CUENTA = dr.GetOrdinal("TIPO_CUENTA");
                        int ID_GRUPO_CUENTA = dr.GetOrdinal("ID_GRUPO_CUENTA");
                        int GRUPO_CUENTA = dr.GetOrdinal("GRUPO_CUENTA");
                        int ID_CUENTA = dr.GetOrdinal("ID_CUENTA");
                        int CUENTA = dr.GetOrdinal("CUENTA");
                        int ANIO = dr.GetOrdinal("ANIO");
                        int ACTIVO = dr.GetOrdinal("ACTIVO");
                        int FECHA_ALTA = dr.GetOrdinal("FECHA_ALTA");
                        int ID_SUCURSAL = dr.GetOrdinal("ID_SUCURSAL");

                        while (dr.Read())
                        {
                            obj = new PLAN_CUENTAS();

                            if (!dr.IsDBNull(ID_TIPO_CUENTA)) { obj.ID_TIPO_CUENTA = dr.GetInt32(ID_TIPO_CUENTA); }
                            if (!dr.IsDBNull(TIPO_CUENTA)) { obj.TIPO_CUENTA = dr.GetString(TIPO_CUENTA); }
                            if (!dr.IsDBNull(ID_GRUPO_CUENTA)) { obj.ID_GRUPO_CUENTA = dr.GetInt32(ID_GRUPO_CUENTA); }
                            if (!dr.IsDBNull(GRUPO_CUENTA)) { obj.GRUPO_CUENTA = dr.GetString(GRUPO_CUENTA); }
                            if (!dr.IsDBNull(ID_CUENTA)) { obj.ID_CUENTA = dr.GetInt32(ID_CUENTA); }
                            if (!dr.IsDBNull(CUENTA)) { obj.CUENTA = dr.GetString(CUENTA); }
                            if (!dr.IsDBNull(ANIO)) { obj.ANIO = dr.GetInt16(ANIO); }
                            if (!dr.IsDBNull(ACTIVO)) { obj.ACTIVO = dr.GetInt16(ACTIVO); }
                            if (!dr.IsDBNull(FECHA_ALTA)) { obj.FECHA_ALTA = dr.GetDateTime(FECHA_ALTA); }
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

        public static void deletePlan(int id_tipo_cuenta, int id_grupo_cuenta, 
            int id_cuenta, int anio, int idSucursal)
        {
            try
            {
                StringBuilder strSQL = new StringBuilder();

                strSQL.AppendLine("DELETE FROM PLAN_CUENTAS");
                strSQL.AppendLine("WHERE id_tipo_cuenta=@id_tipo_cuenta");
                strSQL.AppendLine("and id_grupo_cuenta=@id_grupo_cuenta");
                strSQL.AppendLine("and id_cuenta=@id_cuenta");
                strSQL.AppendLine("and anio=@anio");
                strSQL.AppendLine("and ID_SUCURSAL=@ID_SUCURSAL");

                using (SqlConnection con = DAL.DALBase.GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@id_tipo_cuenta", id_tipo_cuenta);
                    cmd.Parameters.AddWithValue("@id_grupo_cuenta", id_grupo_cuenta);
                    cmd.Parameters.AddWithValue("@id_cuenta", id_cuenta);
                    cmd.Parameters.AddWithValue("@anio", anio);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", idSucursal);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static int ValidaDescripcion(PLAN_CUENTAS obj)
        {
            int verifica = 0;
            StringBuilder SQL = new StringBuilder();
            try
            {
                SQL.AppendLine("SELECT count(*) FROM PLAN_CUENTAS");
                SQL.AppendLine("WHERE id_tipo_cuenta=@id_tipo_cuenta");
                SQL.AppendLine("and id_grupo_cuenta=@id_grupo_cuenta");
                SQL.AppendLine("and id_cuenta=@id_cuenta");
                SQL.AppendLine("and anio=@anio");
                SQL.AppendLine("and descripcion=@descripcion");
                SQL.AppendLine("and ID_SUCURSAL=@ID_SUCURSAL");
                using (SqlConnection con = DAL.DALBase.GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = SQL.ToString();
                    cmd.Parameters.AddWithValue("@descripcion", obj.DESCRIPCION);
                    cmd.Parameters.AddWithValue("@id_tipo_cuenta", obj.ID_TIPO_CUENTA);
                    cmd.Parameters.AddWithValue("@id_grupo_cuenta", obj.ID_GRUPO_CUENTA);
                    cmd.Parameters.AddWithValue("@id_cuenta", obj.ID_CUENTA);
                    cmd.Parameters.AddWithValue("@anio", obj.ANIO);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", obj.ID_SUCURSAL);
                    cmd.Connection.Open();
                    verifica = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return verifica;
        }

        public static void updateDescripcion(PLAN_CUENTAS obj, int id_tipo_cuenta,
            int id_grupo_cuenta, int id_cuenta, int anio, int idSucursal)
        {
            try
            {
                List<PLAN_CUENTAS> lst = new List<PLAN_CUENTAS>();
                StringBuilder SQL = new StringBuilder();
                SQL.AppendLine("UPDATE PLAN_CUENTAS");
                //SQL.AppendLine("SET id_tipo_cuenta = @id_tipo_cuenta, id_grupo_cuenta = @id_grupo_cuenta");
                //SQL.AppendLine(",id_operacion = @id_operacion,");
                SQL.AppendLine(" SET descripcion = @descripcion");
                //SQL.AppendLine(",fecha_alta = @fecha_alta");
                SQL.AppendLine("WHERE id_tipo_cuenta=@id_tipo_cuenta");
                SQL.AppendLine("and id_grupo_cuenta=@id_grupo_cuenta");
                SQL.AppendLine("and id_cuenta=@id_cuenta");
                SQL.AppendLine("and anio=@anio");
                SQL.AppendLine("and ID_SUCURSAL=@ID_SUCURSAL");

                using (SqlConnection con = DAL.DALBase.GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = SQL.ToString();
                    cmd.Parameters.AddWithValue("@descripcion", obj.DESCRIPCION);
                    cmd.Parameters.AddWithValue("@id_tipo_cuenta", id_tipo_cuenta);
                    cmd.Parameters.AddWithValue("@id_grupo_cuenta", id_grupo_cuenta);
                    cmd.Parameters.AddWithValue("@id_cuenta", id_cuenta);
                    cmd.Parameters.AddWithValue("@anio", anio);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", idSucursal);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void nuevoPlanCta(int anio_anterior, int anio, int idSucursal)
        {
            StringBuilder strSQL = new StringBuilder();
            List<PLAN_CUENTAS> lstPC = new List<PLAN_CUENTAS>();

            try
            {
                lstPC = read(anio_anterior, idSucursal);
                strSQL.AppendLine("insert into PLAN_CUENTAS");
                strSQL.AppendLine("(id_tipo_cuenta, id_grupo_cuenta, id_cuenta, descripcion ,anio, nro_cta, activo, fecha_alta, ID_SUCURSAL)");
                strSQL.AppendLine("values(@id_tipo_cuenta, @id_grupo_cuenta, @id_cuenta, @descripcion, @anio, @nro_cta, @activo, @fecha_alta, @ID_SUCURSAL)");
                //strSQL.AppendLine("WHERE anio=@anio_nuevo");

                using (SqlConnection cn = DAL.DALBase.GetConnection())
                {
                    SqlCommand cmd = cn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();

                    cmd.Parameters.Add(new SqlParameter("@id_tipo_cuenta", 0));
                    cmd.Parameters.Add(new SqlParameter("@id_grupo_cuenta", 0));
                    cmd.Parameters.Add(new SqlParameter("@id_cuenta", 0));
                    cmd.Parameters.Add(new SqlParameter("@descripcion", ""));
                    cmd.Parameters.Add(new SqlParameter("@anio", 0));
                    cmd.Parameters.Add(new SqlParameter("@activo", 0));
                    cmd.Parameters.Add(new SqlParameter("@fecha_alta", DateTime.Now));
                    cmd.Parameters.Add(new SqlParameter("@nro_cta", ""));
                    cmd.Parameters.Add(new SqlParameter("@ID_SUCURSAL", idSucursal));
                    cmd.Connection.Open();

                    foreach (var item in lstPC)
                    {
                        cmd.Parameters["@id_tipo_cuenta"].Value = item.ID_TIPO_CUENTA;
                        cmd.Parameters["@id_grupo_cuenta"].Value = item.ID_GRUPO_CUENTA;
                        cmd.Parameters["@id_cuenta"].Value = item.ID_CUENTA;
                        cmd.Parameters["@descripcion"].Value = item.CUENTA;
                        cmd.Parameters["@anio"].Value = anio;
                        cmd.Parameters["@activo"].Value = 1;
                        cmd.Parameters["@fecha_alta"].Value = DateTime.Now;
                        cmd.Parameters["@nro_cta"].Value = item.NRO_CTA;
                        cmd.Parameters["@ID_SUCURSAL"].Value = idSucursal;
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void ActivarPlan(int anio, short activar, int idSucursal)
        {
            StringBuilder strSQL = new StringBuilder();
            try
            {
                strSQL.AppendLine("update PLAN_CUENTAS");
                strSQL.AppendLine("set activo=@activar");
                strSQL.AppendLine("where anio=@anio");
                strSQL.AppendLine("AND ID_SUCURSAL=@ID_SUCURSAL");

                using (SqlConnection cn = DAL.DALBase.GetConnection())
                {
                    SqlCommand cmd = cn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@activar", activar);
                    cmd.Parameters.AddWithValue("@anio", anio);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", idSucursal);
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
