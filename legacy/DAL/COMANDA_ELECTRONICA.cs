using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class COMANDA_ELECTRONICA : DALBase
    {
        public int ID_DETALLE_COMANDA { get; set; }
        public int ID_COMANDA { get; set; }
        public int ID_PRODUCTO { get; set; }
        public DateTime FECHA_AGREGA { get; set; }
        public string SALON { get; set; }
        public int NUMERO_MESA { get; set; }
        public string IMAGEN { get; set; }
        public string PRODUCTO { get; set; }
        public string OBS { get; set; }
        public int ID_COCINA { get; set; }
        public int LOTE { get; set; }
        public int ESTADO_ITEM { get; set; }
        public int ESTADO_LOTE { get; set; }

        public COMANDA_ELECTRONICA()
        {
            ID_DETALLE_COMANDA = 0;
            ID_COMANDA = 0;
            ID_PRODUCTO = 0;
            SALON = string.Empty;
            NUMERO_MESA = 0;
            IMAGEN = string.Empty;
            PRODUCTO = string.Empty;
            OBS = string.Empty;
            ID_COCINA = 0;
            LOTE = 0;
            ESTADO_ITEM = 0;
            ESTADO_LOTE = 0;
        }

        public static List<COMANDA_ELECTRONICA> read(int idCocina, int estado)
        {
            try
            {
                List<COMANDA_ELECTRONICA> lst = new List<COMANDA_ELECTRONICA>();
                COMANDA_ELECTRONICA obj;
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT A.ID AS ID_DETALLE_COMANDA, A.ID_COMANDA,");
                sql.AppendLine("A.ID_PRODUCTO, A.FECHA_AGREGA, E.NOMBRE AS SALON,");
                sql.AppendLine("D.NUMERO_MESA, C.IMAGEN, C.NOMBRE AS PRODUCTO, A.OBS,");
                sql.AppendLine("C.ID_COCINA, F.ID AS LOTE, A.ESTADO AS ESTADO_ITEM,");
                sql.AppendLine("F.ESTADO AS ESTADO_LOTE");
                sql.AppendLine("FROM DETALLE_COMANDA A");
                sql.AppendLine("INNER JOIN COMANDA B ON A.ID_COMANDA=B.ID");
                sql.AppendLine("INNER JOIN PRODUCTOS C ON A.ID_PRODUCTO=C.ID");
                sql.AppendLine("INNER JOIN MESAS D ON B.ID_MESA=D.ID_MESA");
                sql.AppendLine("INNER JOIN SALONES E ON D.ID_SALON=E.ID");
                sql.AppendLine("INNER JOIN LOTE F ON A.LOTE=F.ID");
                sql.AppendLine("WHERE F.ESTADO = @ESTADO AND ID_COCINA = @ID_COCINA");
                sql.AppendLine("");
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID_COCINA", idCocina);
                    cmd.Parameters.AddWithValue("@ESTADO", estado);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_DETALLE_COMANDA = dr.GetOrdinal("ID_DETALLE_COMANDA");
                        int ID_COMANDA = dr.GetOrdinal("ID_COMANDA");
                        int ID_PRODUCTO = dr.GetOrdinal("ID_PRODUCTO");
                        int FECHA_AGREGA = dr.GetOrdinal("FECHA_AGREGA");
                        int SALON = dr.GetOrdinal("SALON");
                        int NUMERO_MESA = dr.GetOrdinal("NUMERO_MESA");
                        int IMAGEN = dr.GetOrdinal("IMAGEN");
                        int PRODUCTO = dr.GetOrdinal("PRODUCTO");
                        int OBS = dr.GetOrdinal("OBS");
                        int ID_COCINA = dr.GetOrdinal("ID_COCINA");
                        int LOTE = dr.GetOrdinal("LOTE");
                        int ESTADO_ITEM = dr.GetOrdinal("ESTADO_ITEM");
                        int ESTADO_LOTE = dr.GetOrdinal("ESTADO_LOTE");
                        while (dr.Read())
                        {
                            obj = new COMANDA_ELECTRONICA();
                            if (!dr.IsDBNull(ID_DETALLE_COMANDA)) { obj.ID_DETALLE_COMANDA = dr.GetInt32(ID_DETALLE_COMANDA); }
                            if (!dr.IsDBNull(ID_COMANDA)) { obj.ID_COMANDA = dr.GetInt32(ID_COMANDA); }
                            if (!dr.IsDBNull(ID_PRODUCTO)) { obj.ID_PRODUCTO = dr.GetInt32(ID_PRODUCTO); }
                            if (!dr.IsDBNull(FECHA_AGREGA)) { obj.FECHA_AGREGA = dr.GetDateTime(FECHA_AGREGA); }
                            if (!dr.IsDBNull(SALON)) { obj.SALON = dr.GetString(SALON); }
                            if (!dr.IsDBNull(NUMERO_MESA)) { obj.NUMERO_MESA = dr.GetInt32(NUMERO_MESA); }
                            if (!dr.IsDBNull(IMAGEN)) { obj.IMAGEN = dr.GetString(IMAGEN); }
                            if (!dr.IsDBNull(PRODUCTO)) { obj.PRODUCTO = dr.GetString(PRODUCTO); }
                            if (!dr.IsDBNull(OBS)) { obj.OBS = dr.GetString(OBS); }
                            if (!dr.IsDBNull(ID_COCINA)) { obj.ID_COCINA = dr.GetInt32(ID_COCINA); }
                            if (!dr.IsDBNull(LOTE)) { obj.LOTE = dr.GetInt32(LOTE); }
                            if (!dr.IsDBNull(ESTADO_ITEM)) { obj.ESTADO_ITEM = dr.GetInt32(ESTADO_ITEM); }
                            if (!dr.IsDBNull(ESTADO_LOTE)) { obj.ESTADO_LOTE = dr.GetInt32(ESTADO_LOTE); }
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
