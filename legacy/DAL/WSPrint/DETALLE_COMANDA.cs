using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.WSPrint
{
    public class DETALLE_COMANDA : DALBase
    {
        public int ID { get; set; }
        public int ID_COMANDA { get; set; }
        public int ID_PRODUCTO { get; set; }
        public DateTime FECHA_AGREGA { get; set; }
        public int USUARIO_AGREGA { get; set; }

        public string NOMBRE_PRODUCTO { get; set; }
        public decimal PRECIO { get; set; }
        public string OBS { get; set; }
        public int ID_COCINA { get; set; }
        public int ESTADO { get; set; }
        public int USUARIO_ESTADO { get; set; }
        public int LOTE { get; set; }
        public bool ANULADO { get; set; }

        public DETALLE_COMANDA()
        {
            ID = 0;
            ID_COMANDA = 0;
            ID_PRODUCTO = 0;
            FECHA_AGREGA = DateTime.Now;
            USUARIO_AGREGA = 0;
            LOTE = 0;
            NOMBRE_PRODUCTO = string.Empty;
            PRECIO = 0;
            OBS = string.Empty;
            ID_COCINA = 0;
            ESTADO = 0;
            USUARIO_ESTADO = 0;
            ANULADO = false;
        }
        public static List<DETALLE_COMANDA> getByLote(int idLote)
        {
            try
            {
                List<DETALLE_COMANDA> lst = new List<DETALLE_COMANDA>();
                DETALLE_COMANDA obj;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT A.*, B.NOMBRE, B.PRECIO, B.ID_COCINA FROM DETALLE_COMANDA A INNER JOIN PRODUCTOS B ON A.ID_PRODUCTO = B.ID WHERE LOTE = @id";
                    cmd.Parameters.AddWithValue("@id", idLote);
                    cmd.CommandTimeout = 90000;
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID = dr.GetOrdinal("ID");
                        int ID_COMANDA = dr.GetOrdinal("ID_COMANDA");
                        int ID_PRODUCTO = dr.GetOrdinal("ID_PRODUCTO");
                        int FECHA_AGREGA = dr.GetOrdinal("FECHA_AGREGA");
                        int USUARIO_AGREGA = dr.GetOrdinal("USUARIO_AGREGA");

                        int NOMBRE = dr.GetOrdinal("NOMBRE");
                        int PRECIO = dr.GetOrdinal("PRECIO");
                        int OBS = dr.GetOrdinal("OBS");
                        int ID_COCINA = dr.GetOrdinal("ID_COCINA");
                        int ESTADO = dr.GetOrdinal("ESTADO");
                        int USUARIO_ESTADO = dr.GetOrdinal("USUARIO_ESTADO");
                        int LOTE = dr.GetOrdinal("LOTE");
                        int ANULADO = dr.GetOrdinal("ANULADO");

                        while (dr.Read())
                        {
                            obj = new DETALLE_COMANDA();
                            if (!dr.IsDBNull(ID)) { obj.ID = dr.GetInt32(ID); }
                            if (!dr.IsDBNull(ID_COMANDA)) { obj.ID_COMANDA = dr.GetInt32(ID_COMANDA); }
                            if (!dr.IsDBNull(ID_PRODUCTO)) { obj.ID_PRODUCTO = dr.GetInt32(ID_PRODUCTO); }
                            if (!dr.IsDBNull(FECHA_AGREGA)) { obj.FECHA_AGREGA = dr.GetDateTime(FECHA_AGREGA); }
                            if (!dr.IsDBNull(USUARIO_AGREGA)) { obj.USUARIO_AGREGA = dr.GetInt32(USUARIO_AGREGA); }
                            if (!dr.IsDBNull(NOMBRE)) { obj.NOMBRE_PRODUCTO = dr.GetString(NOMBRE); }
                            if (!dr.IsDBNull(PRECIO)) { obj.PRECIO = dr.GetDecimal(PRECIO); }
                            if (!dr.IsDBNull(OBS)) { obj.OBS = dr.GetString(OBS); }
                            if (!dr.IsDBNull(ID_COCINA)) { obj.ID_COCINA = dr.GetInt32(ID_COCINA); }
                            if (!dr.IsDBNull(ESTADO)) { obj.ESTADO = dr.GetInt32(ESTADO); }
                            if (!dr.IsDBNull(USUARIO_ESTADO)) { obj.USUARIO_ESTADO = dr.GetInt32(USUARIO_ESTADO); }
                            if (!dr.IsDBNull(LOTE)) { obj.LOTE = dr.GetInt32(LOTE); }
                            if (!dr.IsDBNull(ANULADO)) { obj.ANULADO = dr.GetBoolean(ANULADO); }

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

        public static void updateEstado(int id, int estado)
        {

            try
            {
                StringBuilder SQL = new StringBuilder();
                SQL.AppendLine("UPDATE DETALLE_COMANDA SET ESTADO=@ESTADO");
                SQL.AppendLine("WHERE ID = @ID");

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = SQL.ToString();
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@ESTADO", estado);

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
