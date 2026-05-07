using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class PROVINCIAS:DALBase
    {
        public int id_provincia { get; set; }
        public string provincia { get; set; }
        public int id_pais { get; set; }

        public static List<PROVINCIAS> read(int idPais)
        {
            try
            {
                List<PROVINCIAS> lst = new List<PROVINCIAS>();
                PROVINCIAS obj;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT *FROM provincias WHERE id_pais = @id_pais";
                    cmd.Parameters.AddWithValue("@id_pais", idPais);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int id_provincia = dr.GetOrdinal("id_provincia");
                        int provincia = dr.GetOrdinal("provincia");
                        int id_pais = dr.GetOrdinal("id_pais");

                        while (dr.Read())
                        {
                            obj = new PROVINCIAS();
                            if (!dr.IsDBNull(id_provincia)) { obj.id_provincia = dr.GetInt32(id_provincia); }
                            if (!dr.IsDBNull(provincia)) { obj.provincia = dr.GetString(provincia); }
                            if (!dr.IsDBNull(id_pais)) { obj.id_pais = dr.GetInt32(id_pais); }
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
