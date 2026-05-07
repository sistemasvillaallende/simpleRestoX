using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DAL.WSPrint
{
    public class TAGS_X_COMANDA : DALBase
    {
        public int ID_DETALLE_COMANDA { get; set; }
        public int ID_TAG { get; set; }

        public string TAGS { get; set; }

        public static List<TAGS_X_COMANDA> read(int idDetalleComanda)
        {
            try
            {
                List<TAGS_X_COMANDA> lst = new List<TAGS_X_COMANDA>();
                TAGS_X_COMANDA obj;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT A.*, B.TAG FROM TAGS_X_COMANDA A INNER JOIN TAGS_PRODUCTOS B ON A.ID_TAG = B.ID WHERE ID_DETALLE_COMANDA = @ID_DETALLE_COMANDA";
                    cmd.Parameters.AddWithValue("@ID_DETALLE_COMANDA", idDetalleComanda);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_DETALLE_COMANDA = dr.GetOrdinal("ID_DETALLE_COMANDA");
                        int ID_TAG = dr.GetOrdinal("ID_TAG");
                        int TAG = dr.GetOrdinal("TAG");

                        while (dr.Read())
                        {
                            obj = new TAGS_X_COMANDA();
                            if (!dr.IsDBNull(ID_DETALLE_COMANDA)) { obj.ID_DETALLE_COMANDA = dr.GetInt32(ID_DETALLE_COMANDA); }
                            if (!dr.IsDBNull(ID_TAG)) { obj.ID_TAG = dr.GetInt32(ID_TAG); }
                            if (!dr.IsDBNull(TAG)) { obj.TAGS = dr.GetString(TAG); }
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
