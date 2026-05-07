using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DAL.WSPrint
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
                    lst.Add(obj);
                }
            }
            return lst;
        }

        public static LOTE getByPk(
        int ID)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT *FROM LOTE WHERE");
                sql.AppendLine("ID = @ID");
                LOTE obj = null;
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID", ID);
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
        public static void updateEstado(LOTE obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE  LOTE SET");
                sql.AppendLine(" USUARIO_IMPRIME=1");
                sql.AppendLine(", FECHA_IMPRIME=GETDATE()");
                sql.AppendLine(", ESTADO=@ESTADO");
                sql.AppendLine("WHERE");
                sql.AppendLine("ID=@ID");
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@USUARIO_IMPRIME", obj.USUARIO_IMPRIME);
                    cmd.Parameters.AddWithValue("@ESTADO", obj.ESTADO);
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
