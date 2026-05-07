using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DAL.WSPrint
{
    public class COCINAS:DALBase
    {
        public int ID_COCINA { get; set; }
        public string DESCRIPCION { get; set; }
        public string COMANDERA { get; set; }
        public bool ACTIVA { get; set; }

        public COCINAS()
        {
            ID_COCINA = 0;
            DESCRIPCION = string.Empty;
            COMANDERA = string.Empty;
            ACTIVA = true;
        }

        public static List<COCINAS> read()
        {
            try
            {
                List<COCINAS> lst = new List<COCINAS>();
                COCINAS obj;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT *FROM COCINAS";
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_COCINA = dr.GetOrdinal("ID_COCINA");
                        int DESCRIPCION = dr.GetOrdinal("DESCRIPCION");
                        int COMANDERA = dr.GetOrdinal("COMANDERA");
                        int ACTIVA = dr.GetOrdinal("ACTIVA");

                        while (dr.Read())
                        {
                            obj = new COCINAS();
                            if (!dr.IsDBNull(ID_COCINA)) { obj.ID_COCINA = dr.GetInt32(ID_COCINA); }
                            if (!dr.IsDBNull(DESCRIPCION)) { obj.DESCRIPCION = dr.GetString(DESCRIPCION); }
                            if (!dr.IsDBNull(COMANDERA)) { obj.COMANDERA = dr.GetString(COMANDERA); }
                            if (!dr.IsDBNull(ACTIVA)) { obj.ACTIVA = dr.GetBoolean(ACTIVA); }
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
