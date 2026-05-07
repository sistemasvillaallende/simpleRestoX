using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace DAL
{
    public class LOTE : DALBase
    {
        public int ID { get; set; }
        public int ID_COMANDA { get; set; }
        public int USUARIO_ENVIA { get; set; }
        public DateTime FECHA_ENVIA { get; set; }
        public int USUARIO_IMPRIME { get; set; }
        public DateTime FECHA_IMPRIME { get; set; }
        public int ESTADO { get; set; }

        public int NRO_MESA { get; set; }
        public string NOMBRE_SALON { get; set; }
        public string NOMBRE_USUARIO_ENVIA { get; set; }
        //
        public int ID_SUCURSAL { get; set; }
        public int ID_EMPRESA { get; set; }


        public LOTE()
        {
            ID = 0;
            ID_COMANDA = 0;
            USUARIO_ENVIA = 0;
            FECHA_ENVIA = DateTime.Now;
            USUARIO_IMPRIME = 0;
            FECHA_IMPRIME = DateTime.Now;
            ESTADO = 0;
            NRO_MESA = 0;
            NOMBRE_SALON = string.Empty;
            NOMBRE_USUARIO_ENVIA = string.Empty;
            ID_EMPRESA = 0;
            ID_SUCURSAL = 0;
        }

        private static List<LOTE> mapeo(SqlDataReader dr)
        {
            List<LOTE> lst = new List<LOTE>();
            LOTE obj;
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    obj = new LOTE();
                    if (!dr.IsDBNull(0)) { obj.ID = dr.GetInt32(0); }
                    if (!dr.IsDBNull(1)) { obj.ID_COMANDA = dr.GetInt32(1); }
                    if (!dr.IsDBNull(2)) { obj.USUARIO_ENVIA = dr.GetInt32(2); }
                    if (!dr.IsDBNull(3)) { obj.FECHA_ENVIA = dr.GetDateTime(3); }
                    if (!dr.IsDBNull(4)) { obj.USUARIO_IMPRIME = dr.GetInt32(4); }
                    if (!dr.IsDBNull(5)) { obj.FECHA_IMPRIME = dr.GetDateTime(5); }
                    if (!dr.IsDBNull(6)) { obj.ESTADO = dr.GetInt32(6); }
                    if (!dr.IsDBNull(7)) { obj.NRO_MESA = dr.GetInt32(7); }
                    if (!dr.IsDBNull(8)) { obj.NOMBRE_SALON = dr.GetString(8); }
                    if (!dr.IsDBNull(9)) { obj.NOMBRE_USUARIO_ENVIA = dr.GetString(9); }
                    if (!dr.IsDBNull(10)) { obj.ID_EMPRESA = dr.GetInt32(10); }
                    if (!dr.IsDBNull(11)) { obj.ID_SUCURSAL = dr.GetInt32(11); }
                    lst.Add(obj);
                }
            }
            return lst;
        }

        public static List<LOTE> read(int id_empresa, int id_sucursal)
        {
            try
            {
                List<LOTE> lst = new List<LOTE>();
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT * FROM LOTE WHERE id_empresa=@id_empresa AND id_sucursal=@id_sucursal";
                    cmd.Parameters.AddWithValue("@ID_EMPRESA", id_empresa);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", id_sucursal);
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

        public static LOTE getByPk(int ID, int id_empresa, int id_sucursal)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT * FROM LOTE ");
                sql.AppendLine("WHERE ID = @ID");
                sql.AppendLine("AND ID_EMPRESA = @ID_EMPRESA");
                sql.AppendLine("AND ID_SUCURSAL = @ID_SUCURSAL");
                LOTE obj = null;
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID", ID);
                    cmd.Parameters.AddWithValue("@ID_EMPRESA", id_empresa);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", id_sucursal);
                    cmd.Connection.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    List<LOTE> lst = mapeo(dr);
                    if (lst.Count != 0)
                        obj = lst[0];
                }
                return obj;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static int insert(LOTE obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("INSERT INTO LOTE(");
                sql.AppendLine("ID_COMANDA");
                sql.AppendLine(", USUARIO_ENVIA");
                sql.AppendLine(", FECHA_ENVIA");
                sql.AppendLine(", USUARIO_IMPRIME");
                sql.AppendLine(", FECHA_IMPRIME");
                sql.AppendLine(", ESTADO");
                sql.AppendLine(", NRO_MESA");
                sql.AppendLine(", NOMBRE_SALON");
                sql.AppendLine(", NOMBRE_USUARIO_ENVIA");
                sql.AppendLine(", ID_EMPRESA");
                sql.AppendLine(", ID_SUCURSAL");
                sql.AppendLine(")");
                sql.AppendLine("VALUES");
                sql.AppendLine("(");
                sql.AppendLine("@ID_COMANDA");
                sql.AppendLine(", @USUARIO_ENVIA");
                sql.AppendLine(", @FECHA_ENVIA");
                sql.AppendLine(", @USUARIO_IMPRIME");
                sql.AppendLine(", @FECHA_IMPRIME");
                sql.AppendLine(", @ESTADO");
                sql.AppendLine(", @NRO_MESA");
                sql.AppendLine(", @NOMBRE_SALON");
                sql.AppendLine(", @NOMBRE_USUARIO_ENVIA");
                sql.AppendLine(", @ID_EMPRESA");
                sql.AppendLine(", @ID_SUCURSAL");
                sql.AppendLine(")");
                sql.AppendLine("SELECT SCOPE_IDENTITY()");
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID_COMANDA", obj.ID_COMANDA);
                    cmd.Parameters.AddWithValue("@USUARIO_ENVIA", obj.USUARIO_ENVIA);
                    cmd.Parameters.AddWithValue("@FECHA_ENVIA", obj.FECHA_ENVIA);
                    cmd.Parameters.AddWithValue("@USUARIO_IMPRIME", obj.USUARIO_IMPRIME);
                    cmd.Parameters.AddWithValue("@FECHA_IMPRIME", obj.FECHA_IMPRIME);
                    cmd.Parameters.AddWithValue("@ESTADO", obj.ESTADO);

                    cmd.Parameters.AddWithValue("@NRO_MESA", obj.NRO_MESA);
                    cmd.Parameters.AddWithValue("@NOMBRE_SALON", obj.NOMBRE_SALON);
                    cmd.Parameters.AddWithValue("@NOMBRE_USUARIO_ENVIA", obj.NOMBRE_USUARIO_ENVIA);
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

        public static void update(LOTE obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE  LOTE SET");
                sql.AppendLine("ID_COMANDA=@ID_COMANDA");
                sql.AppendLine(", USUARIO_ENVIA=@USUARIO_ENVIA");
                sql.AppendLine(", FECHA_ENVIA=@FECHA_ENVIA");
                sql.AppendLine(", USUARIO_IMPRIME=@USUARIO_IMPRIME");
                sql.AppendLine(", FECHA_IMPRIME=@FECHA_IMPRIME");
                sql.AppendLine(", ESTADO=@ESTADO");
                sql.AppendLine("WHERE");
                sql.AppendLine("ID=@ID");
                sql.AppendLine("AND ID_EMPRESA=@ID_EMPRESA");
                sql.AppendLine("AND ID_SUCURSAL=@ID_SUCURSAL");
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID_COMANDA", obj.ID_COMANDA);
                    cmd.Parameters.AddWithValue("@USUARIO_ENVIA", obj.USUARIO_ENVIA);
                    cmd.Parameters.AddWithValue("@FECHA_ENVIA", obj.FECHA_ENVIA);
                    cmd.Parameters.AddWithValue("@USUARIO_IMPRIME", obj.USUARIO_IMPRIME);
                    cmd.Parameters.AddWithValue("@FECHA_IMPRIME", obj.FECHA_IMPRIME);
                    cmd.Parameters.AddWithValue("@ESTADO", obj.ESTADO);
                    cmd.Parameters.AddWithValue("@ID_EMPRESA", obj.ID_EMPRESA);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", obj.ID_SUCURSAL);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void delete(LOTE obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("DELETE  LOTE ");
                sql.AppendLine("WHERE");
                sql.AppendLine("ID=@ID");
                sql.AppendLine("AND ID_EMPRESA=@ID_EMPRESA");
                sql.AppendLine("AND ID_SUCURSAL=@ID_SUCURSAL");
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID", obj.ID);
                    cmd.Parameters.AddWithValue("@ID_EMPRESA", obj.ID_EMPRESA);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", obj.ID_SUCURSAL);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void updateEstado(LOTE obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE  LOTE SET");
                sql.AppendLine(" USUARIO_IMPRIME=@USUARIO_IMPRIME");
                sql.AppendLine(", FECHA_IMPRIME=@FECHA_IMPRIME");
                sql.AppendLine(", ESTADO=@ESTADO");
                sql.AppendLine("WHERE");
                sql.AppendLine("ID=@ID");
                sql.AppendLine("AND ID_EMPRESA=@ID_EMPRESA");
                sql.AppendLine("AND ID_SUCURSAL=@ID_SUCURSAL");
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@USUARIO_IMPRIME", obj.USUARIO_IMPRIME);
                    cmd.Parameters.AddWithValue("@FECHA_IMPRIME", obj.FECHA_IMPRIME);
                    cmd.Parameters.AddWithValue("@ESTADO", obj.ESTADO);
                    cmd.Parameters.AddWithValue("@ID", obj.ID);
                    cmd.Parameters.AddWithValue("@ID_EMPRESA", obj.ID_EMPRESA);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", obj.ID_SUCURSAL);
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

