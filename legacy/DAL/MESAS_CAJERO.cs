using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class MESAS_CAJERO : DALBase
    {
        public int ID_MESA { get; set; }
        public string USUARIO { get; set; }
        public decimal TOTAL { get; set; }
        public int ESTADO { get; set; }
        public int NUMERO_MESA { get; set; }
        public string SALON { get; set; }
        //
        public int ID_SUCURSAL { get; set; }
        public int ID_EMPRESA { get; set; }

        public MESAS_CAJERO()
        {
            ID_MESA = 0;
            USUARIO = string.Empty;
            TOTAL = 0;
            ESTADO = 0;
            NUMERO_MESA = 0;
            SALON = string.Empty;
            ID_EMPRESA = 0;
            ID_SUCURSAL = 0;
        }

        //public static List<MESAS_CAJERO> read(int idSalon, int id_empresa, int id_sucursal)
        public static List<MESAS_CAJERO> read(int idSalon)
        {
            try
            {
                List<MESAS_CAJERO> lst = new List<MESAS_CAJERO>();
                MESAS_CAJERO obj;
                const string sql = @"
                    SELECT A.ID_MESA, NUMERO_MESA, isnull(C.USUARIO,'USUARIO') as USUARIO, ISNULL(SUM(D.PRECIO),0) AS TOTAL,
                    s.NOMBRE as salon, A.ESTADO
                    FROM MESAS A
                    LEFT JOIN COMANDA B ON A.ID_MESA = B.ID_MESA AND B.ESTADO IN (1,2)
                    LEFT JOIN USUARIOS C ON C.ID = B.USUARIO_APERTURA
                    LEFT JOIN DETALLE_COMANDA D ON B.ID = D.ID_COMANDA AND ANULADO IS NULL
                    LEFT JOIN SALONES s on
                    A.ID_SALON=s.id
                    WHERE A.ID_SALON = @ID
                    GROUP BY A.ID_MESA, NUMERO_MESA, C.USUARIO, s.NOMBRE, A.ESTADO
                    ORDER BY NUMERO_MESA";
                //A.ID_EMPRESA = @ID_EMPRESA AND A.ID_SUCURSAL = @ID_SUCURSAL

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID", idSalon);
                    //cmd.Parameters.AddWithValue("@ID_EMPRESA", id_empresa);
                    //cmd.Parameters.AddWithValue("@ID_SUCURSAL", id_sucursal);
                    cmd.CommandTimeout = 90000;
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_MESA = dr.GetOrdinal("ID_MESA");
                        int NUMERO_MESA = dr.GetOrdinal("NUMERO_MESA");
                        int USUARIO = dr.GetOrdinal("USUARIO");
                        int TOTAL = dr.GetOrdinal("TOTAL");
                        int ESTADO = dr.GetOrdinal("ESTADO");
                        int SALON = dr.GetOrdinal("SALON");
                        //int ID_EMPRESA = dr.GetOrdinal("ID_EMPRESA");
                        //int ID_SUCURSAL = dr.GetOrdinal("ID_SUCURSAL");
                        while (dr.Read())
                        {
                            obj = new MESAS_CAJERO();
                            if (!dr.IsDBNull(ID_MESA)) { obj.ID_MESA = dr.GetInt32(ID_MESA); }
                            if (!dr.IsDBNull(USUARIO)) { obj.USUARIO = dr.GetString(USUARIO); }
                            if (!dr.IsDBNull(TOTAL)) { obj.TOTAL = dr.GetDecimal(TOTAL); }
                            if (!dr.IsDBNull(ESTADO)) { obj.ESTADO = dr.GetInt32(ESTADO); }
                            if (!dr.IsDBNull(NUMERO_MESA)) { obj.NUMERO_MESA = dr.GetInt32(NUMERO_MESA); }
                            if (!dr.IsDBNull(SALON)) {
                                //obj.SALON = dr.GetString(SALON);
                                obj.SALON = !dr.IsDBNull(SALON) ? dr.GetString(SALON) : string.Empty;
                            }
                            //if (!dr.IsDBNull(ID_EMPRESA)) { obj.ID_EMPRESA = dr.GetInt32(ID_EMPRESA); }
                            //if (!dr.IsDBNull(ID_SUCURSAL)) { obj.ID_SUCURSAL = dr.GetInt32(ID_SUCURSAL); }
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
        public static List<MESAS_CAJERO> getEsperaFactura()
        {
            try
            {
                List<MESAS_CAJERO> lst = new List<MESAS_CAJERO>();
                MESAS_CAJERO obj;
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT A.ID_MESA, NUMERO_MESA, C.USUARIO, ISNULL(SUM(D.PRECIO),0) AS TOTAL, E.NOMBRE, A.ESTADO");
                sql.AppendLine("FROM MESAS A");
                sql.AppendLine("LEFT JOIN COMANDA B ON A.ID_MESA = B.ID_MESA AND B.ESTADO IN (1,2)");
                sql.AppendLine("LEFT JOIN USUARIOS C ON C.ID = B.USUARIO_APERTURA");
                sql.AppendLine("LEFT JOIN DETALLE_COMANDA D ON B.ID = D.ID_COMANDA AND ANULADO IS NULL");
                sql.AppendLine("LEFT JOIN SALONES E ON A.ID_SALON = E.ID");
                sql.AppendLine("WHERE A.ESTADO = 2");
                sql.AppendLine("GROUP BY A.ID_MESA, NUMERO_MESA, C.USUARIO, E.NOMBRE, A.ESTADO ORDER BY NUMERO_MESA");


                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();

                    cmd.CommandTimeout = 90000;
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_MESA = dr.GetOrdinal("ID_MESA");
                        int NUMERO_MESA = dr.GetOrdinal("NUMERO_MESA");
                        int USUARIO = dr.GetOrdinal("USUARIO");
                        int TOTAL = dr.GetOrdinal("TOTAL");
                        int SALON = dr.GetOrdinal("NOMBRE");
                        int ESTADO = dr.GetOrdinal("ESTADO");

                        while (dr.Read())
                        {
                            obj = new MESAS_CAJERO();
                            if (!dr.IsDBNull(ID_MESA)) { obj.ID_MESA = dr.GetInt32(ID_MESA); }
                            if (!dr.IsDBNull(ESTADO)) { obj.ESTADO = dr.GetInt32(ESTADO); }
                            if (!dr.IsDBNull(USUARIO)) { obj.USUARIO = dr.GetString(USUARIO); }
                            if (!dr.IsDBNull(TOTAL)) { obj.TOTAL = dr.GetDecimal(TOTAL); }
                            if (!dr.IsDBNull(SALON)) { obj.SALON = dr.GetString(SALON); }
                            if (!dr.IsDBNull(NUMERO_MESA)) { obj.NUMERO_MESA = dr.GetInt32(NUMERO_MESA); }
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
