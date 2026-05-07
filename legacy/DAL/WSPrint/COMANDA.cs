using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DAL.WSPrint
{
    public class COMANDA:DALBase
    {
        public int ID { get; set; }
        public DateTime FECHA_APERTURA { get; set; }
        public int USUARIO_APERTURA { get; set; }
        public int ID_MESA { get; set; }
        public int ID_CLIENTE { get; set; }
        public DateTime FECHA_CIERRE { get; set; }
        public int USUARIO_CIERRE { get; set; }
        public int ESTADO { get; set; }
        public int CANT_PERSONAS { get; set; }
        public string OBS { get; set; }

        public COMANDA()
        {
            ID = 0;
            FECHA_APERTURA = DateTime.Now;
            USUARIO_APERTURA = 0;
            ID_MESA = 0;
            ID_CLIENTE = 0;
            FECHA_CIERRE = DateTime.Now;
            USUARIO_CIERRE = 0;
            ESTADO = 0;
            CANT_PERSONAS = 0;
            OBS = string.Empty;
        }
        public static COMANDA getByPk(int id)
        {
            try
            {
                COMANDA obj = new COMANDA();

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT *FROM COMANDA WHERE ID=@ID";
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID = dr.GetOrdinal("ID");
                        int FECHA_APERTURA = dr.GetOrdinal("FECHA_APERTURA");
                        int USUARIO_APERTURA = dr.GetOrdinal("USUARIO_APERTURA");
                        int ID_MESA = dr.GetOrdinal("ID_MESA");
                        int ID_CLIENTE = dr.GetOrdinal("ID_CLIENTE");
                        int FECHA_CIERRE = dr.GetOrdinal("FECHA_CIERRE");
                        int USUARIO_CIERRE = dr.GetOrdinal("USUARIO_CIERRE");
                        int ESTADO = dr.GetOrdinal("ESTADO");
                        int CANT_PERSONAS = dr.GetOrdinal("CANT_PERSONAS");
                        int OBS = dr.GetOrdinal("OBS");

                        while (dr.Read())
                        {
                            obj = new COMANDA();
                            if (!dr.IsDBNull(ID)) { obj.ID = dr.GetInt32(ID); }
                            if (!dr.IsDBNull(FECHA_APERTURA)) { obj.FECHA_APERTURA = dr.GetDateTime(FECHA_APERTURA); }
                            if (!dr.IsDBNull(USUARIO_APERTURA)) { obj.USUARIO_APERTURA = dr.GetInt32(USUARIO_APERTURA); }
                            if (!dr.IsDBNull(ID_MESA)) { obj.ID_MESA = dr.GetInt32(ID_MESA); }
                            if (!dr.IsDBNull(ID_CLIENTE)) { obj.ID_CLIENTE = dr.GetInt32(ID_CLIENTE); }
                            if (!dr.IsDBNull(FECHA_CIERRE)) { obj.FECHA_CIERRE = dr.GetDateTime(FECHA_CIERRE); }
                            if (!dr.IsDBNull(USUARIO_CIERRE)) { obj.USUARIO_CIERRE = dr.GetInt32(USUARIO_CIERRE); }
                            if (!dr.IsDBNull(ESTADO)) { obj.ESTADO = dr.GetInt32(ESTADO); }
                            if (!dr.IsDBNull(CANT_PERSONAS)) { obj.CANT_PERSONAS = dr.GetInt32(CANT_PERSONAS); }
                            if (!dr.IsDBNull(OBS))
                            {
                                obj.OBS = dr.GetString(OBS);
                            }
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
    }
}
