using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class PRODUCTOS : DALBase
    {
        public int ID { get; set; }
        public string NOMBRE { get; set; }
        public int ID_CATE_PRODUCTO { get; set; }
        public string CARACTERISTICAS { get; set; }
        public string IMAGEN { get; set; }
        public int ID_MARCA { get; set; }
        public string COD_BARRA { get; set; }
        public bool ACTIVO { get; set; }
        public DateTime FECHA_ALTA { get; set; }
        public int USUARIO_ALTA { get; set; }
        public string USUARIO_BAJA { get; set; }
        public DateTime FECHA_BAJA { get; set; }
        public bool GESTIONA_STOCK { get; set; }
        public int STOCK_MINIMO { get; set; }
        public int ID_UNIDAD_MEDIDA_VENTA { get; set; }
        public int ID_PRESENTACION { get; set; }
        public decimal TAMANO { get; set; }
        public int ID_UNIDAD_MEDIDA_PRESENTACION { get; set; }
        public decimal PRECIO { get; set; }
        public int ID_COCINA { get; set; }

        public string CATEGORIA { get; set; }
        public int ID_EMPRESA { get; set; }
        public int ID_SUCURSAL { get; set; }

        public PRODUCTOS()
        {
            ID = 0;
            NOMBRE = "";
            ID_CATE_PRODUCTO = 0;
            CARACTERISTICAS = "";
            IMAGEN = "";
            ID_MARCA = 0;
            COD_BARRA = "";
            ACTIVO = true;
            FECHA_ALTA = DateTime.Now;
            USUARIO_ALTA = 0;
            USUARIO_BAJA = "";
            FECHA_BAJA = DateTime.Now;
            GESTIONA_STOCK = true;
            STOCK_MINIMO = 1;
            ID_UNIDAD_MEDIDA_VENTA = 0;
            ID_PRESENTACION = 0;
            ID_UNIDAD_MEDIDA_PRESENTACION = 0;
            TAMANO = 0;
            PRECIO = 0;
            CATEGORIA = string.Empty;
            ID_COCINA = 0;
            ID_EMPRESA = 0;
            ID_SUCURSAL = 0;
        }
        public static List<PRODUCTOS> read(int id_empresa, int id_sucursal)
        {
            try
            {
                List<PRODUCTOS> lst = new List<PRODUCTOS>();
                PRODUCTOS obj;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT A.*, B.DESCRIPCION FROM PRODUCTOS A INNER JOIN CATEGORIA_PRODUCTOS B ON A.ID_CATE_PRODUCTO = B.ID_CATE_PRODUCTO " +
                        "WHERE A.ID_SUCURSAL=@ID_SUCURSAL AND A.ID_EMPRPESA=@ID_EMPRESA";
                    cmd.Parameters.AddWithValue("@ID_EMPRESA", id_empresa);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", id_sucursal);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID = dr.GetOrdinal("ID");
                        int NOMBRE = dr.GetOrdinal("NOMBRE");
                        int ID_CATE_PRODUCTO = dr.GetOrdinal("ID_CATE_PRODUCTO");
                        int CARACTERISTICAS = dr.GetOrdinal("CARACTERISTICAS");
                        int IMAGEN = dr.GetOrdinal("IMAGEN");
                        int ID_MARCA = dr.GetOrdinal("ID_MARCA");
                        int COD_BARRA = dr.GetOrdinal("COD_BARRA");
                        int ACTIVO = dr.GetOrdinal("ACTIVO");
                        int FECHA_ALTA = dr.GetOrdinal("FECHA_ALTA");
                        int USUARIO_ALTA = dr.GetOrdinal("USUARIO_ALTA");
                        int FECHA_BAJA = dr.GetOrdinal("FECHA_BAJA");
                        int USUARIO_BAJA = dr.GetOrdinal("USUARIO_BAJA");
                        int GESTIONA_STOCK = dr.GetOrdinal("GESTIONA_STOCK");
                        int STOCK_MINIMO = dr.GetOrdinal("STOCK_MINIMO");
                        int ID_UNIDAD_MEDIDA_VENTA = dr.GetOrdinal("ID_UNIDAD_MEDIDA_VENTA");
                        int ID_PRESENTACION = dr.GetOrdinal("ID_PRESENTACION");
                        int TAMAÑO = dr.GetOrdinal("TAMAÑO");
                        int ID_UNIDAD_MEDIDA_PRESENTACION = dr.GetOrdinal("ID_UNIDAD_MEDIDA_PRESENTACION");
                        int PRECIO = dr.GetOrdinal("PRECIO");
                        int CATEGORIA = dr.GetOrdinal("DESCRIPCION");
                        int ID_COCINA = dr.GetOrdinal("ID_COCINA");
                        int ID_EMPRESA = dr.GetOrdinal("ID_EMPRESA");
                        int ID_SUCURSAL = dr.GetOrdinal("ID_SUCURSAL");

                        while (dr.Read())
                        {
                            obj = new PRODUCTOS();
                            if (!dr.IsDBNull(ID)) { obj.ID = dr.GetInt32(ID); }
                            if (!dr.IsDBNull(NOMBRE)) { obj.NOMBRE = dr.GetString(NOMBRE); }
                            if (!dr.IsDBNull(ID_CATE_PRODUCTO)) { obj.ID_CATE_PRODUCTO = dr.GetInt32(ID_CATE_PRODUCTO); }
                            if (!dr.IsDBNull(CARACTERISTICAS)) { obj.CARACTERISTICAS = dr.GetString(CARACTERISTICAS); }
                            if (!dr.IsDBNull(IMAGEN)) { obj.IMAGEN = dr.GetString(IMAGEN); }
                            if (!dr.IsDBNull(ID_MARCA)) { obj.ID_MARCA = dr.GetInt32(ID_MARCA); }
                            if (!dr.IsDBNull(COD_BARRA)) { obj.COD_BARRA = dr.GetString(COD_BARRA); }
                            if (!dr.IsDBNull(ACTIVO)) { obj.ACTIVO = dr.GetBoolean(ACTIVO); }
                            if (!dr.IsDBNull(FECHA_ALTA)) { obj.FECHA_ALTA = dr.GetDateTime(FECHA_ALTA); }
                            if (!dr.IsDBNull(USUARIO_ALTA)) { obj.USUARIO_ALTA = dr.GetInt32(USUARIO_ALTA); }
                            if (!dr.IsDBNull(USUARIO_BAJA)) { obj.USUARIO_BAJA = dr.GetString(USUARIO_BAJA); }
                            if (!dr.IsDBNull(FECHA_BAJA)) { obj.FECHA_BAJA = dr.GetDateTime(FECHA_BAJA); }
                            if (!dr.IsDBNull(GESTIONA_STOCK)) { obj.GESTIONA_STOCK = dr.GetBoolean(GESTIONA_STOCK); }
                            if (!dr.IsDBNull(STOCK_MINIMO)) { obj.STOCK_MINIMO = dr.GetInt32(STOCK_MINIMO); }
                            if (!dr.IsDBNull(ID_UNIDAD_MEDIDA_VENTA)) { obj.ID_UNIDAD_MEDIDA_VENTA = dr.GetInt32(ID_UNIDAD_MEDIDA_VENTA); }
                            if (!dr.IsDBNull(ID_PRESENTACION)) { obj.ID_PRESENTACION = dr.GetInt32(ID_PRESENTACION); }
                            if (!dr.IsDBNull(ID_UNIDAD_MEDIDA_PRESENTACION)) { obj.ID_UNIDAD_MEDIDA_PRESENTACION = dr.GetInt32(ID_UNIDAD_MEDIDA_PRESENTACION); }
                            if (!dr.IsDBNull(PRECIO)) { obj.PRECIO = dr.GetDecimal(PRECIO); }
                            if (!dr.IsDBNull(CATEGORIA)) { obj.CATEGORIA = dr.GetString(CATEGORIA); }
                            if (!dr.IsDBNull(ID_COCINA)) { obj.ID_COCINA = dr.GetInt32(ID_COCINA); }
                            if (!dr.IsDBNull(ID_EMPRESA)) { obj.ID_EMPRESA = dr.GetInt32(ID_EMPRESA); }
                            if (!dr.IsDBNull(ID_SUCURSAL)) { obj.ID_SUCURSAL = dr.GetInt32(ID_SUCURSAL); }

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
        public static List<PRODUCTOS> getByCate(int ID_CATE)
        {
            try
            {
                List<PRODUCTOS> lst = new List<PRODUCTOS>();
                PRODUCTOS obj;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT * FROM PRODUCTOS WHERE ID_CATE_PRODUCTO = @ID";
                    cmd.Parameters.AddWithValue("@ID", ID_CATE);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID = dr.GetOrdinal("ID");
                        int NOMBRE = dr.GetOrdinal("NOMBRE");
                        int ID_CATE_PRODUCTO = dr.GetOrdinal("ID_CATE_PRODUCTO");
                        int CARACTERISTICAS = dr.GetOrdinal("CARACTERISTICAS");
                        int IMAGEN = dr.GetOrdinal("IMAGEN");
                        int ID_MARCA = dr.GetOrdinal("ID_MARCA");
                        int COD_BARRA = dr.GetOrdinal("COD_BARRA");
                        int ACTIVO = dr.GetOrdinal("ACTIVO");
                        int FECHA_ALTA = dr.GetOrdinal("FECHA_ALTA");
                        int USUARIO_ALTA = dr.GetOrdinal("USUARIO_ALTA");
                        int FECHA_BAJA = dr.GetOrdinal("FECHA_BAJA");
                        int USUARIO_BAJA = dr.GetOrdinal("USUARIO_BAJA");
                        int GESTIONA_STOCK = dr.GetOrdinal("GESTIONA_STOCK");
                        int STOCK_MINIMO = dr.GetOrdinal("STOCK_MINIMO");
                        int ID_UNIDAD_MEDIDA_VENTA = dr.GetOrdinal("ID_UNIDAD_MEDIDA_VENTA");
                        int ID_PRESENTACION = dr.GetOrdinal("ID_PRESENTACION");
                        int TAMAÑO = dr.GetOrdinal("TAMAÑO");
                        int ID_UNIDAD_MEDIDA_PRESENTACION = dr.GetOrdinal("ID_UNIDAD_MEDIDA_PRESENTACION");
                        int PRECIO = dr.GetOrdinal("PRECIO");
                        int ID_COCINA = dr.GetOrdinal("ID_COCINA");

                        while (dr.Read())
                        {
                            obj = new PRODUCTOS();
                            if (!dr.IsDBNull(ID)) { obj.ID = dr.GetInt32(ID); }
                            if (!dr.IsDBNull(NOMBRE)) { obj.NOMBRE = dr.GetString(NOMBRE); }
                            if (!dr.IsDBNull(ID_CATE_PRODUCTO)) { obj.ID_CATE_PRODUCTO = dr.GetInt32(ID_CATE_PRODUCTO); }
                            if (!dr.IsDBNull(CARACTERISTICAS)) { obj.CARACTERISTICAS = dr.GetString(CARACTERISTICAS); }
                            if (!dr.IsDBNull(IMAGEN)) { obj.IMAGEN = dr.GetString(IMAGEN); }
                            if (!dr.IsDBNull(ID_MARCA)) { obj.ID_MARCA = dr.GetInt32(ID_MARCA); }
                            if (!dr.IsDBNull(COD_BARRA)) { obj.COD_BARRA = dr.GetString(COD_BARRA); }
                            if (!dr.IsDBNull(ACTIVO)) { obj.ACTIVO = dr.GetBoolean(ACTIVO); }
                            if (!dr.IsDBNull(FECHA_ALTA)) { obj.FECHA_ALTA = dr.GetDateTime(FECHA_ALTA); }
                            if (!dr.IsDBNull(USUARIO_ALTA)) { obj.USUARIO_ALTA = dr.GetInt32(USUARIO_ALTA); }
                            if (!dr.IsDBNull(USUARIO_BAJA)) { obj.USUARIO_BAJA = dr.GetString(USUARIO_BAJA); }
                            if (!dr.IsDBNull(FECHA_BAJA)) { obj.FECHA_BAJA = dr.GetDateTime(FECHA_BAJA); }
                            if (!dr.IsDBNull(GESTIONA_STOCK)) { obj.GESTIONA_STOCK = dr.GetBoolean(GESTIONA_STOCK); }
                            if (!dr.IsDBNull(STOCK_MINIMO)) { obj.STOCK_MINIMO = dr.GetInt32(STOCK_MINIMO); }
                            if (!dr.IsDBNull(ID_UNIDAD_MEDIDA_VENTA)) { obj.ID_UNIDAD_MEDIDA_VENTA = dr.GetInt32(ID_UNIDAD_MEDIDA_VENTA); }
                            if (!dr.IsDBNull(ID_PRESENTACION)) { obj.ID_PRESENTACION = dr.GetInt32(ID_PRESENTACION); }
                            if (!dr.IsDBNull(ID_UNIDAD_MEDIDA_PRESENTACION)) { obj.ID_UNIDAD_MEDIDA_PRESENTACION = dr.GetInt32(ID_UNIDAD_MEDIDA_PRESENTACION); }
                            if (!dr.IsDBNull(PRECIO)) { obj.PRECIO = dr.GetDecimal(PRECIO); }
                            if (!dr.IsDBNull(ID_COCINA)) { obj.ID_COCINA = dr.GetInt32(ID_COCINA); }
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
        public static PRODUCTOS getByPk(int pk, int id_empresa, int id_sucursal)
        {
            try
            {
                PRODUCTOS obj = null;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT * FROM PRODUCTOS WHERE ID=@ID " +
                        "WHERE id_empresa=@id_empresa AND id_sucursal=@id_sucursal";
                    cmd.Parameters.AddWithValue("@ID", pk);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID = dr.GetOrdinal("ID");
                        int NOMBRE = dr.GetOrdinal("NOMBRE");
                        int ID_CATE_PRODUCTO = dr.GetOrdinal("ID_CATE_PRODUCTO");
                        int CARACTERISTICAS = dr.GetOrdinal("CARACTERISTICAS");
                        int IMAGEN = dr.GetOrdinal("IMAGEN");
                        int ID_MARCA = dr.GetOrdinal("ID_MARCA");
                        int COD_BARRA = dr.GetOrdinal("COD_BARRA");
                        int ACTIVO = dr.GetOrdinal("ACTIVO");
                        int FECHA_ALTA = dr.GetOrdinal("FECHA_ALTA");
                        int USUARIO_ALTA = dr.GetOrdinal("USUARIO_ALTA");
                        int FECHA_BAJA = dr.GetOrdinal("FECHA_BAJA");
                        int USUARIO_BAJA = dr.GetOrdinal("USUARIO_BAJA");
                        int GESTIONA_STOCK = dr.GetOrdinal("GESTIONA_STOCK");
                        int STOCK_MINIMO = dr.GetOrdinal("STOCK_MINIMO");
                        int ID_UNIDAD_MEDIDA_VENTA = dr.GetOrdinal("ID_UNIDAD_MEDIDA_VENTA");
                        int ID_PRESENTACION = dr.GetOrdinal("ID_PRESENTACION");
                        int TAMAÑO = dr.GetOrdinal("TAMAÑO");
                        int ID_UNIDAD_MEDIDA_PRESENTACION = dr.GetOrdinal("ID_UNIDAD_MEDIDA_PRESENTACION");
                        int PRECIO = dr.GetOrdinal("PRECIO");
                        int ID_COCINA = dr.GetOrdinal("ID_COCINA");
                        int ID_SUCURSAL = dr.GetOrdinal("ID_SUCURSAL");
                        int ID_EMPRESA = dr.GetOrdinal("ID_EMPRESA");

                        while (dr.Read())
                        {
                            obj = new PRODUCTOS();
                            if (!dr.IsDBNull(ID)) { obj.ID = dr.GetInt32(ID); }
                            if (!dr.IsDBNull(NOMBRE)) { obj.NOMBRE = dr.GetString(NOMBRE); }
                            if (!dr.IsDBNull(ID_CATE_PRODUCTO)) { obj.ID_CATE_PRODUCTO = dr.GetInt32(ID_CATE_PRODUCTO); }
                            if (!dr.IsDBNull(CARACTERISTICAS)) { obj.CARACTERISTICAS = dr.GetString(CARACTERISTICAS); }
                            if (!dr.IsDBNull(IMAGEN)) { obj.IMAGEN = dr.GetString(IMAGEN); }
                            if (!dr.IsDBNull(ID_MARCA)) { obj.ID_MARCA = dr.GetInt32(ID_MARCA); }
                            if (!dr.IsDBNull(COD_BARRA)) { obj.COD_BARRA = dr.GetString(COD_BARRA); }
                            if (!dr.IsDBNull(ACTIVO)) { obj.ACTIVO = dr.GetBoolean(ACTIVO); }
                            if (!dr.IsDBNull(FECHA_ALTA)) { obj.FECHA_ALTA = dr.GetDateTime(FECHA_ALTA); }
                            if (!dr.IsDBNull(USUARIO_ALTA)) { obj.USUARIO_ALTA = dr.GetInt32(USUARIO_ALTA); }
                            if (!dr.IsDBNull(USUARIO_BAJA)) { obj.USUARIO_BAJA = dr.GetString(USUARIO_BAJA); }
                            if (!dr.IsDBNull(FECHA_BAJA)) { obj.FECHA_BAJA = dr.GetDateTime(FECHA_BAJA); }
                            if (!dr.IsDBNull(GESTIONA_STOCK)) { obj.GESTIONA_STOCK = dr.GetBoolean(GESTIONA_STOCK); }
                            if (!dr.IsDBNull(STOCK_MINIMO)) { obj.STOCK_MINIMO = dr.GetInt32(STOCK_MINIMO); }
                            if (!dr.IsDBNull(ID_UNIDAD_MEDIDA_VENTA)) { obj.ID_UNIDAD_MEDIDA_VENTA = dr.GetInt32(ID_UNIDAD_MEDIDA_VENTA); }
                            if (!dr.IsDBNull(ID_PRESENTACION)) { obj.ID_PRESENTACION = dr.GetInt32(ID_PRESENTACION); }
                            if (!dr.IsDBNull(ID_UNIDAD_MEDIDA_PRESENTACION)) { obj.ID_UNIDAD_MEDIDA_PRESENTACION = dr.GetInt32(ID_UNIDAD_MEDIDA_PRESENTACION); }
                            if (!dr.IsDBNull(PRECIO)) { obj.PRECIO = dr.GetDecimal(PRECIO); }
                            if (!dr.IsDBNull(ID_COCINA)) { obj.ID_COCINA = dr.GetInt32(ID_COCINA); }
                            if (!dr.IsDBNull(ID_SUCURSAL)) { obj.ID_SUCURSAL = dr.GetInt32(ID_SUCURSAL); }
                            if (!dr.IsDBNull(ID_EMPRESA))
                            {
                                obj.ID_EMPRESA = dr.GetInt32(ID_EMPRESA);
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

        public static int insert(PRODUCTOS obj)
        {
            StringBuilder strSQL = new StringBuilder();

            strSQL.AppendLine("INSERT INTO Productos");
            strSQL.AppendLine("(NOMBRE, ID_CATE_PRODUCTO,CARACTERISTICAS,IMAGEN,ID_MARCA,COD_BARRA,ACTIVO,FECHA_ALTA,");
            strSQL.AppendLine("USUARIO_ALTA,GESTIONA_STOCK,STOCK_MINIMO,ID_UNIDAD_MEDIDA_VENTA,ID_PRESENTACION,");
            strSQL.AppendLine("TAMAÑO, ID_UNIDAD_MEDIDA_PRESENTACION, PRECIO, ID_COCINA, ID_EMPRESA, ID_SUCURSAL)");
            strSQL.AppendLine("VALUES");
            strSQL.AppendLine("(@NOMBRE,@ID_CATE_PRODUCTO,@CARACTERISTICAS,@IMAGEN,@ID_MARCA,@COD_BARRA,@ACTIVO,@FECHA_ALTA,");
            strSQL.AppendLine("@USUARIO_ALTA,@GESTIONA_STOCK,@STOCK_MINIMO,@ID_UNIDAD_MEDIDA_VENTA,@ID_PRESENTACION,");
            strSQL.AppendLine("@TAMAÑO, @ID_UNIDAD_MEDIDA_PRESENTACION, @PRECIO, @ID_COCINA, @ID_EMPRESA, @ID_SUCURSAL); SELECT SCOPE_IDENTITY();");

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    //cmd.Parameters.AddWithValue("@ID", obj.ID);
                    cmd.Parameters.AddWithValue("@NOMBRE", obj.NOMBRE);
                    cmd.Parameters.AddWithValue("@ID_CATE_PRODUCTO", obj.ID_CATE_PRODUCTO);
                    cmd.Parameters.AddWithValue("@CARACTERISTICAS", obj.CARACTERISTICAS);
                    cmd.Parameters.AddWithValue("@IMAGEN", obj.IMAGEN);
                    cmd.Parameters.AddWithValue("@ID_MARCA", obj.ID_MARCA);
                    cmd.Parameters.AddWithValue("@COD_BARRA", obj.COD_BARRA);
                    cmd.Parameters.AddWithValue("@ACTIVO", obj.ACTIVO);
                    cmd.Parameters.AddWithValue("@FECHA_ALTA", obj.FECHA_ALTA);
                    cmd.Parameters.AddWithValue("@USUARIO_ALTA", obj.USUARIO_ALTA);
                    cmd.Parameters.AddWithValue("@GESTIONA_STOCK", obj.GESTIONA_STOCK);
                    cmd.Parameters.AddWithValue("@STOCK_MINIMO", obj.STOCK_MINIMO);
                    cmd.Parameters.AddWithValue("@ID_UNIDAD_MEDIDA_VENTA", obj.ID_UNIDAD_MEDIDA_VENTA);
                    cmd.Parameters.AddWithValue("@ID_PRESENTACION", obj.ID_PRESENTACION);
                    cmd.Parameters.AddWithValue("@TAMAÑO", obj.TAMANO);
                    cmd.Parameters.AddWithValue("@ID_UNIDAD_MEDIDA_PRESENTACION", obj.ID_UNIDAD_MEDIDA_PRESENTACION);
                    cmd.Parameters.AddWithValue("@PRECIO", obj.PRECIO);
                    cmd.Parameters.AddWithValue("@ID_COCINA", obj.ID_COCINA);
                    cmd.Parameters.AddWithValue("@ID_EMPRESA", obj.ID_EMPRESA);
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

        public static void update(PRODUCTOS obj)
        {
            StringBuilder strSQL = new StringBuilder();

            strSQL.AppendLine("UPDATE Productos SET");
            strSQL.AppendLine("NOMBRE=@NOMBRE,CARACTERISTICAS=@CARACTERISTICAS,");
            strSQL.AppendLine("ID_CATE_PRODUCTO=@ID_CATE_PRODUCTO,PRECIO=@PRECIO,ID_COCINA=@ID_COCINA");
            strSQL.AppendLine("WHERE ID=@ID");

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@NOMBRE", obj.NOMBRE);
                    cmd.Parameters.AddWithValue("@CARACTERISTICAS", obj.CARACTERISTICAS);
                    cmd.Parameters.AddWithValue("@ID_CATE_PRODUCTO", obj.ID_CATE_PRODUCTO);
                    cmd.Parameters.AddWithValue("@PRECIO", obj.PRECIO);
                    cmd.Parameters.AddWithValue("@ID", obj.ID);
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

        public static void bajaProducto(PRODUCTOS obj)
        {
            StringBuilder strSQL = new StringBuilder();

            strSQL.AppendLine("UPDATE PRODUCTOS SET");
            strSQL.AppendLine("@ACTIVO, @FECHA_BAJA, @USUARIO_BAJA");
            strSQL.AppendLine("WHERE ID=@ID");

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@ACTIVO", obj.ACTIVO);
                    cmd.Parameters.AddWithValue("@FECHA_BAJA", obj.FECHA_BAJA);
                    cmd.Parameters.AddWithValue("@USUARIO_BAJA", obj.USUARIO_BAJA);
                    cmd.Parameters.AddWithValue("@ID", obj.ID);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void activarProducto(int id, bool opcion)
        {
            StringBuilder strSQL = new StringBuilder();

            strSQL.AppendLine("UPDATE Productos SET");
            strSQL.AppendLine("ACTIVO=@ACTIVO");
            strSQL.AppendLine("WHERE ID=@ID");

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@ACTIVO", opcion);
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

        public static void delete(int id)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "DELETE PRODUCTOS WHERE ID = @ID";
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

        public static void setImagen(int id, string imagen)
        {
            StringBuilder strSQL = new StringBuilder();

            strSQL.AppendLine("UPDATE Productos SET");
            strSQL.AppendLine("IMAGEN=@IMAGEN");
            strSQL.AppendLine("WHERE id=@id");

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@imagen", imagen);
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

        public static void updatePrecio(int id, decimal precio, int id_empresa, int id_sucursal)
        {
            StringBuilder strSQL = new StringBuilder();

            strSQL.AppendLine("UPDATE Productos SET");
            strSQL.AppendLine("PRECIO=@PRECIO");
            strSQL.AppendLine("WHERE id=@id");
            strSQL.AppendLine("AND ACTIVO=1");
            strSQL.AppendLine("AND ID_EMPRESA=@ID_EMPRESA AND ID_SUCURSAL=@ID_SUCURSAL");

            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = strSQL.ToString();
                    cmd.Parameters.AddWithValue("@PRECIO", precio);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@ID_EMPRESA", id_empresa); // Assuming company ID is 1
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", id_sucursal); // Assuming branch ID is 1
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /*********************************************************************************************/

        public static List<Entity.Producto> mapeoProducto(SqlDataReader dr)
        {
            List<Entity.Producto> lst = new List<Entity.Producto>();
            Entity.Producto obj;
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    obj = new Entity.Producto();
                    if (!dr.IsDBNull(0)) { obj.producto = dr.GetString(0); }
                    if (!dr.IsDBNull(1)) { obj.cantidad = dr.GetInt32(1); }
                    if (!dr.IsDBNull(2)) { obj.total = dr.GetDecimal(2); }
                    lst.Add(obj);
                }
            }
            return lst;
        }
        public static List<Entity.Producto> readProducto(int id_empresa, int id_sucursal)
        {
            try
            {
                List<Entity.Producto> lst = new List<Entity.Producto>();
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT * FROM Productos WHERE ID_EMPRESA=@ID_EMPRESA AND ID_SUCURSAL=@ID_SUCURSAL";
                    cmd.Parameters.AddWithValue("@ID_EMPRESA", id_empresa);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", id_sucursal);
                    cmd.Connection.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    lst = mapeoProducto(dr);
                    return lst;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



    }

}


