using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class PAIS:DALBase
    {
        public int id { get; set; }
        public int code { get; set; }
        public string iso3166a1 { get; set; }
        public string iso3166a2 { get; set; }
        public string nombre { get; set; }

        public PAIS()
        {
            id = 0; code = 0;
            code = 0;
            iso3166a1 = string.Empty;
            iso3166a2 = string.Empty;
            nombre = string.Empty;
        }
        public static List<PAIS> read()
        {
            try
            {
                List<PAIS> lst = new List<PAIS>();
                PAIS obj;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT *FROM paises";

                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int id = dr.GetOrdinal("id");
                        int code = dr.GetOrdinal("code");
                        int iso3166a1 = dr.GetOrdinal("iso3166a1");
                        int iso3166a2 = dr.GetOrdinal("iso3166a2");
                        int nombre = dr.GetOrdinal("nombre");

                        while (dr.Read())
                        {
                            obj = new PAIS();
                            if (!dr.IsDBNull(id)) { obj.id = dr.GetInt32(id); }
                            if (!dr.IsDBNull(code)) { obj.code = dr.GetInt16(code); }
                            if (!dr.IsDBNull(iso3166a1)) { obj.iso3166a1 = dr.GetString(iso3166a1); }
                            if (!dr.IsDBNull(iso3166a2)) { obj.iso3166a2 = dr.GetString(iso3166a2); }
                            if (!dr.IsDBNull(nombre)) { obj.nombre = dr.GetString(nombre); }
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
