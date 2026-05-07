using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DAL
{
    public class SUCURSALES : DALBase
    {
        public int ID { get; set; }
        public int ID_EMPRESA { get; set; }
        public string NOMBRE { get; set; }
        public string RAZON_SOCIAL { get; set; }
        public string CERTIFICADO { get; set; }
        public int PUNTO_VENTA { get; set; }
        public string TIPO_IMPRESION_COMANDA { get; set; }
        public string TIPO_IMPRESION_FACTURA { get; set; }
        public string LOGO { get; set; }
        public string DIRECCION { get; set; }
        public string CUIT { get; set; }

        public SUCURSALES()
        {
            ID = 0;
            ID_EMPRESA = 0;
            NOMBRE = string.Empty;
            RAZON_SOCIAL = string.Empty;
            CERTIFICADO = string.Empty;
            PUNTO_VENTA = 0;
            TIPO_IMPRESION_COMANDA = string.Empty;
            TIPO_IMPRESION_FACTURA = string.Empty;
            LOGO = string.Empty;
            DIRECCION = string.Empty;
            CUIT = string.Empty;
        }

        private static List<SUCURSALES> mapeo(SqlDataReader dr)
        {
            List<SUCURSALES> lst = new List<SUCURSALES>();
            SUCURSALES obj;
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    obj = new SUCURSALES();
                    if (!dr.IsDBNull(0)) { obj.ID = dr.GetInt32(0); }
                    if (!dr.IsDBNull(1)) { obj.ID_EMPRESA = dr.GetInt32(1); }
                    if (!dr.IsDBNull(2)) { obj.NOMBRE = dr.GetString(2); }
                    if (!dr.IsDBNull(3)) { obj.RAZON_SOCIAL = dr.GetString(3); }
                    if (!dr.IsDBNull(4)) { obj.CERTIFICADO = dr.GetString(4); }
                    if (!dr.IsDBNull(5)) { obj.PUNTO_VENTA = dr.GetInt32(5); }
                    if (!dr.IsDBNull(6)) { obj.TIPO_IMPRESION_COMANDA = dr.GetString(6); }
                    if (!dr.IsDBNull(7)) { obj.TIPO_IMPRESION_FACTURA = dr.GetString(7); }
                    if (!dr.IsDBNull(8)) { obj.LOGO = dr.GetString(8); }
                    if (!dr.IsDBNull(0)) { obj.DIRECCION = dr.GetString(9); }
                    if (!dr.IsDBNull(10)) { obj.CUIT = dr.GetString(10); }
                    lst.Add(obj);
                }
            }
            return lst;
        }

        public static List<SUCURSALES> read(int idEmpresa)
        {
            try
            {
                List<SUCURSALES> lst = new List<SUCURSALES>();
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT *FROM SUCURSALES WHERE ID_EMPRESA=@ID_EMPRESA";
                    cmd.Parameters.AddWithValue("@ID_EMPRESA", idEmpresa);
                    cmd.Connection.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    lst = mapeo(dr);
                    return lst;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static SUCURSALES getByPk(
        int ID)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT *FROM SUCURSALES WHERE");
                sql.AppendLine("ID = @ID");
                SUCURSALES obj = null;
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID", ID);
                    cmd.Connection.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    List<SUCURSALES> lst = mapeo(dr);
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

        public static int insert(SUCURSALES obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("INSERT INTO SUCURSALES(");
                sql.AppendLine("ID_EMPRESA");
                sql.AppendLine(", NOMBRE");
                sql.AppendLine(", RAZON_SOCIAL");
                sql.AppendLine(", CERTIFICADO");
                sql.AppendLine(", PUNTO_VENTA");
                sql.AppendLine(", TIPO_IMPRESION_COMANDA");
                sql.AppendLine(", TIPO_IMPRESION_FACTURA");
                sql.AppendLine(", LOGO");
                sql.AppendLine(", DIRECCION");
                sql.AppendLine(", CUIT");
                sql.AppendLine(")");
                sql.AppendLine("VALUES");
                sql.AppendLine("(");
                sql.AppendLine("@ID_EMPRESA");
                sql.AppendLine(", @NOMBRE");
                sql.AppendLine(", @RAZON_SOCIAL");
                sql.AppendLine(", @CERTIFICADO");
                sql.AppendLine(", @PUNTO_VENTA");
                sql.AppendLine(", @TIPO_IMPRESION_COMANDA");
                sql.AppendLine(", @TIPO_IMPRESION_FACTURA");
                sql.AppendLine(", @LOGO");
                sql.AppendLine(", @DIRECCION");
                sql.AppendLine(", @CUIT");
                sql.AppendLine(")");
                sql.AppendLine("SELECT SCOPE_IDENTITY()");
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID_EMPRESA", obj.ID_EMPRESA);
                    cmd.Parameters.AddWithValue("@NOMBRE", obj.NOMBRE);
                    cmd.Parameters.AddWithValue("@RAZON_SOCIAL", obj.RAZON_SOCIAL);
                    cmd.Parameters.AddWithValue("@CERTIFICADO", obj.CERTIFICADO);
                    cmd.Parameters.AddWithValue("@PUNTO_VENTA", obj.PUNTO_VENTA);
                    cmd.Parameters.AddWithValue("@TIPO_IMPRESION_COMANDA", obj.TIPO_IMPRESION_COMANDA);
                    cmd.Parameters.AddWithValue("@TIPO_IMPRESION_FACTURA", obj.TIPO_IMPRESION_FACTURA);
                    cmd.Parameters.AddWithValue("@LOGO", obj.LOGO);
                    cmd.Parameters.AddWithValue("@DIRECCION", obj.DIRECCION);
                    cmd.Parameters.AddWithValue("@CUIT", obj.CUIT);
                    cmd.Connection.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void update(SUCURSALES obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE  SUCURSALES SET");
                sql.AppendLine("ID_EMPRESA=@ID_EMPRESA");
                sql.AppendLine(", NOMBRE=@NOMBRE");
                sql.AppendLine(", RAZON_SOCIAL=@RAZON_SOCIAL");
                sql.AppendLine(", CERTIFICADO=@CERTIFICADO");
                sql.AppendLine(", PUNTO_VENTA=@PUNTO_VENTA");
                sql.AppendLine(", TIPO_IMPRESION_COMANDA=@TIPO_IMPRESION_COMANDA");
                sql.AppendLine(", TIPO_IMPRESION_FACTURA=@TIPO_IMPRESION_FACTURA");
                sql.AppendLine(", LOGO=@LOGO");
                sql.AppendLine(", DIRECCION=@DIRECCION");
                sql.AppendLine(", CUIT=@CUIT");
                sql.AppendLine("WHERE");
                sql.AppendLine("ID=@ID");
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID_EMPRESA", obj.ID_EMPRESA);
                    cmd.Parameters.AddWithValue("@NOMBRE", obj.NOMBRE);
                    cmd.Parameters.AddWithValue("@RAZON_SOCIAL", obj.RAZON_SOCIAL);
                    cmd.Parameters.AddWithValue("@CERTIFICADO", obj.CERTIFICADO);
                    cmd.Parameters.AddWithValue("@PUNTO_VENTA", obj.PUNTO_VENTA);
                    cmd.Parameters.AddWithValue("@TIPO_IMPRESION_COMANDA", obj.TIPO_IMPRESION_COMANDA);
                    cmd.Parameters.AddWithValue("@TIPO_IMPRESION_FACTURA", obj.TIPO_IMPRESION_FACTURA);
                    cmd.Parameters.AddWithValue("@LOGO", obj.LOGO);
                    cmd.Parameters.AddWithValue("@DIRECCION", obj.DIRECCION);
                    cmd.Parameters.AddWithValue("@CUIT", obj.CUIT);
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

        public static void setImagen(int id, string img)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE  SUCURSALES SET");
                sql.AppendLine("LOGO=@LOGO");
                sql.AppendLine("WHERE");
                sql.AppendLine("ID=@ID");
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@LOGO", img);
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

        public static void delete(SUCURSALES obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("DELETE  SUCURSALES ");
                sql.AppendLine("WHERE");
                sql.AppendLine("ID=@ID");
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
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

    }
}

