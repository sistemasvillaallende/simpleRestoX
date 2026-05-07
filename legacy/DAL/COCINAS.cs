using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class COCINAS : DALBase
    {
        public int ID_COCINA { get; set; }
        public string DESCRIPCION { get; set; }
        public string COMANDERA { get; set; }
        public bool ACTIVA { get; set; }
        public int ID_SUCURSAL { get; set; }
        public int ID_EMPRESA { get; set; }

        public COCINAS()
        {
            ID_COCINA = 0;
            DESCRIPCION = string.Empty;
            COMANDERA = string.Empty;
            ACTIVA = true;
            ID_SUCURSAL = 0;
            ID_EMPRESA = 0;
        }
        public static List<COCINAS> read(int id_empresa, int id_sucursal)
        {
            try
            {
                List<COCINAS> lst = new List<COCINAS>();
                COCINAS obj;
                string strSQL = @"SELECT * 
                                    FROM COCINAS 
                                    WHERE id_empresa=@id_empresa AND 
                                    ID_SUCURSAL=@ID_SUCURSAL";
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_COCINA = dr.GetOrdinal("ID_COCINA");
                        int DESCRIPCION = dr.GetOrdinal("DESCRIPCION");
                        int COMANDERA = dr.GetOrdinal("COMANDERA");
                        int ACTIVA = dr.GetOrdinal("ACTIVA");
                        int ID_SUCURSAL = dr.GetOrdinal("ID_SUCURSAL");
                        int ID_EMPRESA = dr.GetOrdinal("ID_EMPRESA");
                        while (dr.Read())
                        {
                            obj = new COCINAS();
                            if (!dr.IsDBNull(ID_COCINA)) { obj.ID_COCINA = dr.GetInt32(ID_COCINA); }
                            if (!dr.IsDBNull(DESCRIPCION)) { obj.DESCRIPCION = dr.GetString(DESCRIPCION); }
                            if (!dr.IsDBNull(COMANDERA)) { obj.COMANDERA = dr.GetString(COMANDERA); }
                            if (!dr.IsDBNull(ACTIVA)) { obj.ACTIVA = dr.GetBoolean(ACTIVA); }
                            if (!dr.IsDBNull(ID_SUCURSAL)) { obj.ID_SUCURSAL = dr.GetInt32(ID_SUCURSAL); }
                            if (!dr.IsDBNull(ID_EMPRESA)) { obj.ID_EMPRESA = dr.GetInt32(ID_EMPRESA); }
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
        public static COCINAS getByPk(int pk)
        {
            try
            {
                COCINAS obj = null;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT * FROM COCINAS WHERE ID_COCINA = @PK";
                    cmd.Parameters.AddWithValue("@PK", pk);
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
                        }
                    }
                }
                return obj;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static int insert(COCINAS obj)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "INSERT INTO COCINAS (DESCRIPCION,COMANDERA,ACTIVA,ID_SUCURSAL) VALUES (@DESCRIPCION,@COMANDERA,1,@ID_SUCURSAL); SELECT SCOPE_IDENTITY()";
                    cmd.Parameters.AddWithValue("@DESCRIPCION", obj.DESCRIPCION);
                    cmd.Parameters.AddWithValue("@COMANDERA", obj.COMANDERA);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", obj.ID_SUCURSAL);
                    cmd.Connection.Open();

                    return Convert.ToInt32(cmd.ExecuteScalar());

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void update(COCINAS obj)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "UPDATE COCINAS SET DESCRIPCION=@DESCRIPCION,COMANDERA=@COMANDERA WHERE ID_COCINA=@ID_COCINA";
                    cmd.Parameters.AddWithValue("@DESCRIPCION", obj.DESCRIPCION);
                    cmd.Parameters.AddWithValue("@COMANDERA", obj.COMANDERA);
                    cmd.Parameters.AddWithValue("@ID_COCINA", obj.ID_COCINA);
                    cmd.Connection.Open();

                    cmd.ExecuteNonQuery();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void updateEstado(int id, bool estado)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "UPDATE COCINAS SET ACTIVA=@ACTIVA WHERE ID_COCINA=@ID_COCINA";
                    cmd.Parameters.AddWithValue("@ACTIVA", id);
                    cmd.Parameters.AddWithValue("@ID_COCINA", estado);
                    cmd.Connection.Open();

                    cmd.ExecuteNonQuery();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void delete(COCINAS obj)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "DELETE COCINAS WHERE ID_COCINA=@ID_COCINA";
                    cmd.Parameters.AddWithValue("@ID_COCINA", obj.ID_COCINA);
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
