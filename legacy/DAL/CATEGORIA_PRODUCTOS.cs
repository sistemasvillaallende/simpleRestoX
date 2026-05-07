using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class CATEGORIA_PRODUCTOS : DALBase
    {
        public int ID_CATE_PRODUCTO { get; set; }
        public string DESCRIPCION { get; set; }
        public DateTime FECHA_ALTA { get; set; }
        public int USUARIO_ALTA { get; set; }
        public bool SUBCATEGORIA { get; set; }
        public int ID_CATE_PADRE { get; set; }
        public bool ACTIVO { get; set; }
        public DateTime FECHA_BAJA { get; set; }
        public string USUARIO_BAJA { get; set; }
        public bool APP_MOVIL { get; set; }
        public int ORDEN { get; set; }
        public string IMAGEN { get; set; }
        public int ID_SUCURSAL { get; set; }

        public CATEGORIA_PRODUCTOS()
        {
            ID_CATE_PRODUCTO = 0;
            DESCRIPCION = string.Empty;
            FECHA_ALTA = DateTime.Now;
            USUARIO_ALTA = 0;
            SUBCATEGORIA = false;
            ID_CATE_PADRE = 0;
            ACTIVO = true;
            FECHA_BAJA = DateTime.Now;
            USUARIO_BAJA = string.Empty;
            APP_MOVIL = false;
            ORDEN = 0;
            IMAGEN = string.Empty;
            ID_SUCURSAL = 0;
        }
        private static List<CATEGORIA_PRODUCTOS> mapeo(SqlDataReader dr)
        {
            List<CATEGORIA_PRODUCTOS> lst = new List<CATEGORIA_PRODUCTOS>();
            CATEGORIA_PRODUCTOS obj;
            if (dr.HasRows)
            {
                int ID_CATE_PRODUCTO = dr.GetOrdinal("ID_CATE_PRODUCTO");
                int DESCRIPCION = dr.GetOrdinal("DESCRIPCION");
                int FECHA_ALTA = dr.GetOrdinal("FECHA_ALTA");
                int USUARIO_ALTA = dr.GetOrdinal("USUARIO_ALTA");
                int SUBCATEGORIA = dr.GetOrdinal("SUBCATEGORIA");
                int ID_CATE_PADRE = dr.GetOrdinal("ID_CATEGORIA_PADRE");
                int ACTIVO = dr.GetOrdinal("ACTIVO");
                int FECHA_BAJA = dr.GetOrdinal("FECHA_BAJA");
                int USUARIO_BAJA = dr.GetOrdinal("USUARIO_BAJA");
                int APP_MOVIL = dr.GetOrdinal("APP_MOVIL");
                int ORDEN = dr.GetOrdinal("ORDEN");
                int IMAGEN = dr.GetOrdinal("IMAGEN");
                int ID_SUCURSAL = dr.GetOrdinal("ID_SUCURSAL");
                while (dr.Read())
                {
                    obj = new CATEGORIA_PRODUCTOS();
                    if (!dr.IsDBNull(ID_CATE_PRODUCTO)) { obj.ID_CATE_PRODUCTO = dr.GetInt32(ID_CATE_PRODUCTO); }
                    if (!dr.IsDBNull(DESCRIPCION)) { obj.DESCRIPCION = dr.GetString(DESCRIPCION); }
                    if (!dr.IsDBNull(FECHA_ALTA)) { obj.FECHA_ALTA = dr.GetDateTime(FECHA_ALTA); }
                    if (!dr.IsDBNull(USUARIO_ALTA)) { obj.USUARIO_ALTA = dr.GetInt32(USUARIO_ALTA); }
                    if (!dr.IsDBNull(ACTIVO)) { obj.ACTIVO = dr.GetBoolean(ACTIVO); }
                    if (!dr.IsDBNull(SUBCATEGORIA)) { obj.SUBCATEGORIA = dr.GetBoolean(SUBCATEGORIA); }
                    if (!dr.IsDBNull(ID_CATE_PADRE)) { obj.ID_CATE_PADRE = dr.GetInt32(ID_CATE_PADRE); }
                    if (!dr.IsDBNull(FECHA_BAJA)) { obj.FECHA_ALTA = dr.GetDateTime(FECHA_BAJA); }
                    if (!dr.IsDBNull(USUARIO_BAJA)) { obj.USUARIO_ALTA = dr.GetInt32(USUARIO_BAJA); }
                    if (!dr.IsDBNull(APP_MOVIL)) { obj.APP_MOVIL = dr.GetBoolean(APP_MOVIL); }
                    if (!dr.IsDBNull(ORDEN)) { obj.ORDEN = dr.GetInt32(ORDEN); }
                    if (!dr.IsDBNull(IMAGEN)) { obj.IMAGEN = dr.GetString(IMAGEN); }
                    if (!dr.IsDBNull(ID_SUCURSAL)) { obj.ID_SUCURSAL = dr.GetInt32(ID_SUCURSAL); }
                    lst.Add(obj);
                }
            }
            return lst;
        }
        public static List<CATEGORIA_PRODUCTOS> getRaiz(int id_empresa, int id_sucursal)
        {
            try
            {
                List<CATEGORIA_PRODUCTOS> lst = new List<CATEGORIA_PRODUCTOS>();
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT * FROM CATEGORIA_PRODUCTOS WHERE (SUBCATEGORIA = 1 OR ID_CATEGORIA_PADRE = 0) AND id_empresa=@id_empresa AND ID_SUCURSAL=@ID_SUCURSAL";
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", id_sucursal);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();
                    return mapeo(dr);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static List<CATEGORIA_PRODUCTOS> getRaizConProductos(int idSucursal)
        {
            try
            {
                List<CATEGORIA_PRODUCTOS> lst = new List<CATEGORIA_PRODUCTOS>();
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", idSucursal);
                    cmd.CommandText = "SELECT * FROM CATEGORIA_PRODUCTOS WHERE SUBCATEGORIA = 0 AND ID_CATEGORIA_PADRE = 0 AND ID_SUCURSAL=@ID_SUCURSAL";
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();
                    return mapeo(dr);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static List<CATEGORIA_PRODUCTOS> getNoRaiz(int id_empresa, int id_sucursal)
        {
            try
            {
                List<CATEGORIA_PRODUCTOS> lst = new List<CATEGORIA_PRODUCTOS>();
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT * FROM CATEGORIA_PRODUCTOS WHERE SUBCATEGORIA = 0 AND id_empresa=@id_empresa AND ID_SUCURSAL=@ID_SUCURSAL";
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();
                    return mapeo(dr);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static List<CATEGORIA_PRODUCTOS> getByPadre(int padre)
        {
            try
            {
                List<CATEGORIA_PRODUCTOS> lst = new List<CATEGORIA_PRODUCTOS>();
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT * FROM CATEGORIA_PRODUCTOS WHERE ID_CATEGORIA_PADRE = @ID";
                    cmd.Parameters.AddWithValue("@ID", padre);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();
                    return mapeo(dr);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static List<CATEGORIA_PRODUCTOS> read(int id_empresa, int id_sucursal)
        {
            try
            {
                List<CATEGORIA_PRODUCTOS> lst = new List<CATEGORIA_PRODUCTOS>();
                CATEGORIA_PRODUCTOS obj;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT * FROM CATEGORIA_PRODUCTOS WHERE id_empresa=@id_empresa AND ID_SUCURSAL=@ID_SUCURSAL";
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", id_sucursal);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);                    
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    return mapeo(dr);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static CATEGORIA_PRODUCTOS getByPk(int pk)
        {
            try
            {
                CATEGORIA_PRODUCTOS obj = null;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT *FROM CATEGORIA_PRODUCTOS WHERE ID_CATE_PRODUCTO=@ID";
                    cmd.Parameters.AddWithValue("@ID", pk);

                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_CATE_PRODUCTO = dr.GetOrdinal("ID_CATE_PRODUCTO");
                        int DESCRIPCION = dr.GetOrdinal("DESCRIPCION");
                        int FECHA_ALTA = dr.GetOrdinal("FECHA_ALTA");
                        int USUARIO_ALTA = dr.GetOrdinal("USUARIO_ALTA");
                        int SUBCATEGORIA = dr.GetOrdinal("SUBCATEGORIA");
                        int ID_CATE_PADRE = dr.GetOrdinal("ID_CATEGORIA_PADRE");
                        int ACTIVO = dr.GetOrdinal("ACTIVO");
                        int FECHA_BAJA = dr.GetOrdinal("FECHA_BAJA");
                        int USUARIO_BAJA = dr.GetOrdinal("USUARIO_BAJA");
                        int APP_MOVIL = dr.GetOrdinal("APP_MOVIL");

                        while (dr.Read())
                        {
                            obj = new CATEGORIA_PRODUCTOS();
                            if (!dr.IsDBNull(ID_CATE_PRODUCTO)) { obj.ID_CATE_PRODUCTO = dr.GetInt32(ID_CATE_PRODUCTO); }
                            if (!dr.IsDBNull(DESCRIPCION)) { obj.DESCRIPCION = dr.GetString(DESCRIPCION); }
                            if (!dr.IsDBNull(FECHA_ALTA)) { obj.FECHA_ALTA = dr.GetDateTime(FECHA_ALTA); }
                            if (!dr.IsDBNull(USUARIO_ALTA)) { obj.USUARIO_ALTA = dr.GetInt32(USUARIO_ALTA); }
                            if (!dr.IsDBNull(ACTIVO)) { obj.ACTIVO = dr.GetBoolean(ACTIVO); }
                            if (!dr.IsDBNull(SUBCATEGORIA)) { obj.SUBCATEGORIA = dr.GetBoolean(SUBCATEGORIA); }
                            if (!dr.IsDBNull(ID_CATE_PADRE)) { obj.ID_CATE_PADRE = dr.GetInt32(ID_CATE_PADRE); }
                            if (!dr.IsDBNull(FECHA_BAJA)) { obj.FECHA_ALTA = dr.GetDateTime(FECHA_BAJA); }
                            if (!dr.IsDBNull(USUARIO_BAJA)) { obj.USUARIO_BAJA = dr.GetString(USUARIO_BAJA); }
                            if (!dr.IsDBNull(APP_MOVIL)) { obj.APP_MOVIL = dr.GetBoolean(APP_MOVIL); }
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

        public static int insert(CATEGORIA_PRODUCTOS obj)
        {
            StringBuilder strSQL = new StringBuilder();
            try
            {
                strSQL.AppendLine("INSERT INTO CATEGORIA_PRODUCTOS");
                strSQL.AppendLine("(FECHA_ALTA, USUARIO_ALTA, DESCRIPCION, ACTIVO,SUBCATEGORIA,");
                strSQL.AppendLine("ID_CATEGORIA_PADRE, APP_MOVIL,ORDEN,ID_SUCURSAL)");
                strSQL.AppendLine("VALUES");
                strSQL.AppendLine("(@FECHA_ALTA, @USUARIO_ALTA, @DESCRIPCION, @ACTIVO, @SUBCATEGORIA,");
                strSQL.AppendLine("@ID_CATEGORIA_PADRE, @APP_MOVIL,@ORDEN,@ID_SUCURSAL); SELECT SCOPE_IDENTITY();");
                using (SqlConnection conn = GetConnection())
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@descripcion", obj.DESCRIPCION);
                    cmd.Parameters.AddWithValue("@fecha_alta", obj.FECHA_ALTA);
                    cmd.Parameters.AddWithValue("@usuario_alta", obj.USUARIO_ALTA);
                    cmd.Parameters.AddWithValue("@activo", obj.ACTIVO);
                    cmd.Parameters.AddWithValue("@subcategoria", obj.SUBCATEGORIA);
                    cmd.Parameters.AddWithValue("@ID_CATEGORIA_PADRE", obj.ID_CATE_PADRE);
                    cmd.Parameters.AddWithValue("@app_movil", obj.APP_MOVIL);
                    cmd.Parameters.AddWithValue("@ORDEN", obj.ORDEN);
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

        public static void update(CATEGORIA_PRODUCTOS obj)
        {
            StringBuilder strSQL = new StringBuilder();

            strSQL.AppendLine("UPDATE CATEGORIA_PRODUCTOS SET");
            strSQL.AppendLine("descripcion=@descripcion");
            strSQL.AppendLine("WHERE id_cate_producto=@id");

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@descripcion", obj.DESCRIPCION);
                    cmd.Parameters.AddWithValue("@id", obj.ID_CATE_PRODUCTO);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void setImagen(int id, string imgen)
        {
            StringBuilder strSQL = new StringBuilder();

            strSQL.AppendLine("UPDATE CATEGORIA_PRODUCTOS SET");
            strSQL.AppendLine("IMAGEN=@IMAGEN");
            strSQL.AppendLine("where id_cate_producto=@id");

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@IMAGEN", imgen);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void bajaCategoria(CATEGORIA_PRODUCTOS obj)
        {
            StringBuilder strSQL = new StringBuilder();

            strSQL.AppendLine("update CATEGORIA_PRODUCTOS set");
            strSQL.AppendLine("@activo, @fecha_baja, @usuario_baja");
            strSQL.AppendLine("where id_cate_producto=@id");

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@activo", obj.ACTIVO);
                    cmd.Parameters.AddWithValue("@fecha_baja", obj.FECHA_BAJA);
                    cmd.Parameters.AddWithValue("@usuario_baja", obj.USUARIO_BAJA);
                    cmd.Parameters.AddWithValue("@id", obj.ID_CATE_PRODUCTO);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void activarCategoria(int id, bool activa)
        {
            StringBuilder strSQL = new StringBuilder();

            strSQL.AppendLine("UPDATE CATEGORIA_PRODUCTOS SET");
            strSQL.AppendLine("ACTIVO=@ACTIVO");
            strSQL.AppendLine("WHERE ID_CATE_PRODUCTO=@id");

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@ACTIVO", activa);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void deleteCategoria(int id)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "DELETE CATEGORIA_PRODUCTOS WHERE ID_CATE_PRODUCTO = @ID";
                    cmd.Parameters.AddWithValue("@ID", id);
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
