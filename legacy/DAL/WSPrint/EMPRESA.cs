using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DAL.WSPrint
{
    public class EMPRESA : DALBase
    {
        public int ID { get; set; }
        public string RAZON_SOCIAL { get; set; }
        public string NOMBRE_FANTASIA { get; set; }
        public string CUIT { get; set; }
        public string ING_BRUTOS { get; set; }
        public DateTime INICIO_ACTIVIDADES { get; set; }
        public string CONDICION_IVA { get; set; }
        public string IMPRESORA { get; set; }

        public EMPRESA()
        {
            ID = 0;
            RAZON_SOCIAL = string.Empty;
            NOMBRE_FANTASIA = string.Empty;
            CUIT = string.Empty;
            ING_BRUTOS = string.Empty;
            INICIO_ACTIVIDADES = DateTime.Now;
            CONDICION_IVA = string.Empty;
            IMPRESORA = string.Empty;
        }

        private static List<EMPRESA> mapeo(SqlDataReader dr)
        {
            List<EMPRESA> lst = new List<EMPRESA>();
            EMPRESA obj;
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    obj = new EMPRESA();
                    if (!dr.IsDBNull(0)) { obj.ID = dr.GetInt32(0); }
                    if (!dr.IsDBNull(1)) { obj.RAZON_SOCIAL = dr.GetString(1); }
                    if (!dr.IsDBNull(2)) { obj.NOMBRE_FANTASIA = dr.GetString(2); }
                    if (!dr.IsDBNull(3)) { obj.CUIT = dr.GetString(3); }
                    if (!dr.IsDBNull(4)) { obj.ING_BRUTOS = dr.GetString(4); }
                    if (!dr.IsDBNull(5)) { obj.INICIO_ACTIVIDADES = dr.GetDateTime(5); }
                    if (!dr.IsDBNull(6)) { obj.CONDICION_IVA = dr.GetString(6); }
                    if (!dr.IsDBNull(7)) { obj.IMPRESORA = dr.GetString(7); }
                    lst.Add(obj);
                }
            }
            return lst;
        }

        public static EMPRESA getByPk(int ID)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT *FROM EMPRESA WHERE");
                sql.AppendLine("ID = @ID");
                EMPRESA obj = null;
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID", ID);
                    cmd.Connection.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    List<EMPRESA> lst = mapeo(dr);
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
    }
}
