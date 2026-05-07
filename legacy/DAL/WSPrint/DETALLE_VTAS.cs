using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DAL.WSPrint
{
    public class DETALLE_VTAS:DALBase
    {
        public int ID_VENTA { get; set; }
        public int ID_PRODUCTO { get; set; }
        public int CANTIDAD { get; set; }
        public string COMENTARIO { get; set; }
        public decimal IMPORTE { get; set; }
        public string NOMBRE_PRODUCTO { get; set; }
        public int CondicionIVA { get; set; }
        public decimal AlicuotaIVA { get; set; }
        public DETALLE_VTAS()
        {
            ID_VENTA = 0;
            ID_PRODUCTO = 0;
            CANTIDAD = 0;
            COMENTARIO = string.Empty;
            IMPORTE = 0;
            NOMBRE_PRODUCTO = string.Empty;
            CondicionIVA = 0;
            AlicuotaIVA = 0;
        }
        public static List<DETALLE_VTAS> getByVta(int idVenta)
        {
            try
            {
                List<DETALLE_VTAS> lst = new List<DETALLE_VTAS>();
                DETALLE_VTAS obj;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT A.*, B.NOMBRE, B.CondicionIVA, B.AlicuotaIVA FROM DETALLE_VTAS A INNER JOIN PRODUCTOS B ON A.ID_PRODUCTO = B.ID WHERE ID_VENTA = @ID";
                    cmd.Parameters.AddWithValue("@ID", idVenta);
                    cmd.CommandTimeout = 90000;
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_VENTA = dr.GetOrdinal("ID_VENTA");
                        int ID_PRODUCTO = dr.GetOrdinal("ID_PRODUCTO");
                        int CANTIDAD = dr.GetOrdinal("CANTIDAD");
                        int COMENTARIO = dr.GetOrdinal("COMENTARIO");
                        int IMPORTE = dr.GetOrdinal("IMPORTE");
                        int NOMBRE = dr.GetOrdinal("NOMBRE");
                        int CondicionIVA = dr.GetOrdinal("CondicionIVA");
                        int AlicuotaIVA = dr.GetOrdinal("AlicuotaIVA");
                        while (dr.Read())
                        {
                            obj = new DETALLE_VTAS();
                            if (!dr.IsDBNull(ID_VENTA)) { obj.ID_VENTA = dr.GetInt32(ID_VENTA); }
                            if (!dr.IsDBNull(ID_PRODUCTO)) { obj.ID_PRODUCTO = dr.GetInt32(ID_PRODUCTO); }
                            if (!dr.IsDBNull(CANTIDAD)) { obj.CANTIDAD = dr.GetInt32(CANTIDAD); }
                            if (!dr.IsDBNull(COMENTARIO)) { obj.COMENTARIO = dr.GetString(COMENTARIO); }
                            if (!dr.IsDBNull(IMPORTE)) { obj.IMPORTE = dr.GetDecimal(IMPORTE); }
                            if (!dr.IsDBNull(NOMBRE)) { obj.NOMBRE_PRODUCTO = dr.GetString(NOMBRE); }
                            if (!dr.IsDBNull(CondicionIVA)) { obj.CondicionIVA = dr.GetInt32(CondicionIVA); }
                            if (!dr.IsDBNull(AlicuotaIVA)) { obj.AlicuotaIVA = dr.GetDecimal(AlicuotaIVA); }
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
