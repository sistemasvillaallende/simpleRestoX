using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class TB_MEDIOS_PAGO : DALBase
    {
        public int ID { get; set; }
        public string NOMBRE { get; set; }
        public int DIAS_ACREDITACION { get; set; }
        public bool ACTIVA { get; set; }
        public string IMAGEN { get; set; }
        public bool POR_DEFECTO { get; set; }
        public bool CUPON { get; set; }
        public int ID_TIPO_PAGO { get; set; }
        public DateTime? FECHA_ALTA { get; set; }
        public DateTime? FECHA_BAJA { get; set; }

        public TB_MEDIOS_PAGO()
        {
            ID = 0;
            NOMBRE = string.Empty;
            DIAS_ACREDITACION = 0;
            ACTIVA = true;
            IMAGEN = string.Empty;
            POR_DEFECTO = false;
            CUPON = true;
            ID_TIPO_PAGO = 0;
            FECHA_ALTA = null;
            FECHA_BAJA = null;
        }

        private static List<TB_MEDIOS_PAGO> mapeo(SqlDataReader dr)
        {
            List<TB_MEDIOS_PAGO> lst = new List<TB_MEDIOS_PAGO>();
            TB_MEDIOS_PAGO obj;
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    obj = new TB_MEDIOS_PAGO();
                    if (!dr.IsDBNull(0)) { obj.ID = dr.GetInt32(0); }
                    if (!dr.IsDBNull(1)) { obj.NOMBRE = dr.GetString(1); }
                    if (!dr.IsDBNull(2)) { obj.DIAS_ACREDITACION = dr.GetInt32(2); }
                    if (!dr.IsDBNull(3)) { obj.ACTIVA = dr.GetBoolean(3); }
                    if (!dr.IsDBNull(4)) { obj.IMAGEN = dr.GetString(4); }
                    if (!dr.IsDBNull(5)) { obj.POR_DEFECTO = dr.GetBoolean(5); }
                    if (!dr.IsDBNull(6)) { obj.CUPON = dr.GetBoolean(6); }
                    if (!dr.IsDBNull(7)) { obj.ID_TIPO_PAGO = dr.GetInt32(7); }
                    if (!dr.IsDBNull(8)) { obj.FECHA_ALTA = dr.GetDateTime(8); }
                    lst.Add(obj);
                }
            }
            return lst;
        }
        public static List<TB_MEDIOS_PAGO> read()
        {
            try
            {
                List<TB_MEDIOS_PAGO> lst = new List<TB_MEDIOS_PAGO>();
                TB_MEDIOS_PAGO obj;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText =
                        "SELECT * FROM TB_MEDIOS_PAGO ORDER BY 1";
                    cmd.Connection.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    lst = mapeo(dr);
                }
                return lst;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public static void activaDesactiva(int id, bool activa)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    if (!activa)
                    {
                        sql.AppendLine("UPDATE TB_MEDIOS_PAGO");
                        sql.AppendLine("SET ACTIVA=@ACTIVA");
                        //, FECHA_ACTIVA=GETDATE()");
                        sql.AppendLine("WHERE ID=@ID");
                        //cmd.Parameters.AddWithValue("@USUARIO_BAJA", usuario);
                    }
                    else
                    {
                        sql.AppendLine("UPDATE TB_MEDIOS_PAGO");
                        sql.AppendLine("SET ACTIVA=@ACTIVA");
                        //, FECHA_DESACTIVA=GETDATE()");
                        sql.AppendLine("WHERE ID=@ID");
                    }


                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ACTIVA", activa);
                    cmd.Parameters.AddWithValue("@ID", id);

                    cmd.Connection.Open();

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void activapordefecto(int id, bool por_defecto)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    if (!por_defecto)
                    {
                        sql.AppendLine("UPDATE TB_MEDIOS_PAGO");
                        sql.AppendLine("SET por_defecto=@por_defecto");
                        //, FECHA_POR_DEFECTO=GETDATE()");
                        sql.AppendLine("WHERE ID=@ID");
                        //cmd.Parameters.AddWithValue("@USUARIO_BAJA", usuario);
                    }
                    else
                    {
                        sql.AppendLine("UPDATE TB_MEDIOS_PAGO");
                        sql.AppendLine("SET por_defecto=@por_defecto");
                        sql.AppendLine("WHERE ID=@ID");
                    }


                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@por_defecto", por_defecto);
                    cmd.Parameters.AddWithValue("@ID", id);

                    cmd.Connection.Open();

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static TB_MEDIOS_PAGO getByPk(int pk)
        {
            try
            {
                TB_MEDIOS_PAGO obj = null;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT *FROM TB_MEDIOS_PAGO WHERE ID = @ID";
                    cmd.Parameters.AddWithValue("@ID", pk);
                    cmd.Connection.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    List<TB_MEDIOS_PAGO> lst = mapeo(dr);
                    if (lst.Count != 0)
                        obj = lst[0];
                    //if (dr.HasRows)
                    //{
                    //    int ID = dr.GetOrdinal("ID");
                    //    int NOMBRE = dr.GetOrdinal("NOMBRE");
                    //    int DIAS_ACREDITACION = dr.GetOrdinal("DIAS_ACREDITACION");
                    //    int ACTIVA = dr.GetOrdinal("ACTIVA");
                    //    int IMAGEN = dr.GetOrdinal("IMAGEN");
                    //    int POR_DEFECTO = dr.GetOrdinal("POR_DEFECTO");
                    //    int CUPON = dr.GetOrdinal("CUPON");
                    //    while (dr.Read())
                    //    {
                    //        obj = new TB_MEDIOS_PAGO();
                    //        if (!dr.IsDBNull(ID)) { obj.ID = dr.GetInt32(ID); }
                    //        if (!dr.IsDBNull(NOMBRE)) { obj.NOMBRE = dr.GetString(NOMBRE); }
                    //        if (!dr.IsDBNull(DIAS_ACREDITACION)) { obj.DIAS_ACREDITACION = dr.GetInt32(DIAS_ACREDITACION); }
                    //        if (!dr.IsDBNull(ACTIVA)) { obj.ACTIVA = dr.GetBoolean(ACTIVA); }
                    //        if (!dr.IsDBNull(IMAGEN)) { obj.IMAGEN = dr.GetString(IMAGEN); }
                    //        if (!dr.IsDBNull(POR_DEFECTO)) { obj.POR_DEFECTO = dr.GetBoolean(POR_DEFECTO); }
                    //        if (!dr.IsDBNull(CUPON)) { obj.CUPON = dr.GetBoolean(CUPON); }
                    //        if (!dr.IsDBNull(7)) { obj.ID_TIPO_PAGO = dr.GetInt32(7); }
                    //    }
                    //}
                }
                return obj;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static int insert(TB_MEDIOS_PAGO obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("INSERT INTO TB_MEDIOS_PAGO(");
                sql.AppendLine("NOMBRE");
                sql.AppendLine(", DIAS_ACREDITACION");
                sql.AppendLine(", ACTIVA");
                sql.AppendLine(", IMAGEN");
                sql.AppendLine(", POR_DEFECTO");
                sql.AppendLine(", CUPON");
                sql.AppendLine(", ID_TIPO_PAGO");
                sql.AppendLine(", FECHA_ALTA)");
                sql.AppendLine("VALUES");
                sql.AppendLine("(");
                sql.AppendLine("@NOMBRE");
                sql.AppendLine(", @DIAS_ACREDITACION");
                sql.AppendLine(", @ACTIVA");
                sql.AppendLine(", @IMAGEN");
                sql.AppendLine(", @POR_DEFECTO");
                sql.AppendLine(", @CUPON");
                sql.AppendLine(", @ID_TIPO_PAGO");
                sql.AppendLine(", @FECHA_ALTA)");
                sql.AppendLine("SELECT SCOPE_IDENTITY()");
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@NOMBRE", obj.NOMBRE);
                    cmd.Parameters.AddWithValue("@DIAS_ACREDITACION", obj.DIAS_ACREDITACION);
                    cmd.Parameters.AddWithValue("@ACTIVA", obj.ACTIVA);
                    cmd.Parameters.AddWithValue("@IMAGEN", obj.IMAGEN);
                    cmd.Parameters.AddWithValue("@POR_DEFECTO", obj.POR_DEFECTO);
                    cmd.Parameters.AddWithValue("@CUPON", obj.CUPON);
                    cmd.Parameters.AddWithValue("@ID_TIPO_PAGO", obj.ID_TIPO_PAGO);
                    cmd.Parameters.AddWithValue("@FECHA_ALTA", obj.FECHA_ALTA);
                    cmd.Connection.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void update(TB_MEDIOS_PAGO obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE  TB_MEDIOS_PAGO SET");
                sql.AppendLine("NOMBRE=@NOMBRE");
                sql.AppendLine(", DIAS_ACREDITACION=@DIAS_ACREDITACION");
                sql.AppendLine(", ACTIVA=@ACTIVA");
                sql.AppendLine(", IMAGEN=@IMAGEN");
                sql.AppendLine(", POR_DEFECTO=@POR_DEFECTO");
                sql.AppendLine(", CUPON=@CUPON");
                sql.AppendLine(", ID_TIPO_PAGO=@ID_TIPO_PAGO");
                sql.AppendLine("WHERE");
                sql.AppendLine("ID=@ID");
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@NOMBRE", obj.NOMBRE);
                    cmd.Parameters.AddWithValue("@DIAS_ACREDITACION", obj.DIAS_ACREDITACION);
                    cmd.Parameters.AddWithValue("@ACTIVA", obj.ACTIVA);
                    cmd.Parameters.AddWithValue("@IMAGEN", obj.IMAGEN);
                    cmd.Parameters.AddWithValue("@POR_DEFECTO", obj.POR_DEFECTO);
                    cmd.Parameters.AddWithValue("@CUPON", obj.CUPON);
                    cmd.Parameters.AddWithValue("@ID_TIPO_PAGO", obj.ID_TIPO_PAGO);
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

        public static void delete(TB_MEDIOS_PAGO obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("DELETE  TB_MEDIOS_PAGO ");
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
