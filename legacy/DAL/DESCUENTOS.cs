using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DAL
{
    public class DESCUENTOS : DALBase
    {
        public int id_descuento { get; set; }
        public DateTime fecha_descuento { get; set; }
        public int id_comanda { get; set; }
        public Int16 opcion { get; set; }
        public string stropcion { get; set; }
        public Int16 tipo { get; set; }
        public string strtipo { get; set; }
        public decimal total { get; set; }
        public decimal descuento { get; set; }
        public decimal montodescuento { get; set; }
        public decimal montofinal { get; set; }
        public string usuario { get; set; }
        public string id_cupon { get; set; }
        public string observaciones { get; set; }
        public int id_venta { get; set; }
        public int ID_SUCURSAL { get; set; }

        public DESCUENTOS()
        {
            id_descuento = 0;
            fecha_descuento = DateTime.Now;
            id_comanda = 0;
            opcion = 0;
            stropcion = string.Empty;
            tipo = 0;
            strtipo = string.Empty;
            total = 0;
            descuento = 0;
            montodescuento = 0;
            montofinal = 0;
            usuario = string.Empty;
            id_cupon = string.Empty;
            observaciones = string.Empty;
            id_venta = 0;
            ID_SUCURSAL = 0;
        }

        private static List<DESCUENTOS> mapeo(SqlDataReader dr)
        {
            List<DESCUENTOS> lst = new List<DESCUENTOS>();
            DESCUENTOS obj;
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    obj = new DESCUENTOS();
                    if (!dr.IsDBNull(0)) { obj.id_descuento = dr.GetInt32(0); }
                    if (!dr.IsDBNull(1)) { obj.fecha_descuento = dr.GetDateTime(1); }
                    if (!dr.IsDBNull(2)) { obj.id_comanda = dr.GetInt32(2); }
                    if (!dr.IsDBNull(3))
                    {
                        //  1 Dto Monto, 2 Dto Porcentaje
                        obj.opcion = dr.GetInt16(3);
                        switch (obj.opcion)
                        {
                            case 1:
                                {
                                    obj.stropcion = "Dto Monto";
                                    break;
                                }
                            case 2:
                                {
                                    obj.stropcion = "Dto Porcentaje";
                                    break;
                                }
                            default:
                                break;
                        }
                    }
                    if (!dr.IsDBNull(4))
                    {
                        //1 Invitacion, 2 Empleados, 3 Propietarios, 4 Cupon, 5 Promocion
                        obj.tipo = dr.GetInt16(4);
                        switch (obj.tipo)
                        {
                            case 1:
                                {
                                    obj.strtipo = "Invitacion";
                                    break;
                                }
                            case 2:
                                {
                                    obj.strtipo = "Empleados";
                                    break;
                                }
                            case 3:
                                {
                                    obj.strtipo = "Propietarios";
                                    break;
                                }
                            case 4:
                                {
                                    obj.strtipo = "Cupon";
                                    break;
                                }
                            case 5:
                                {
                                    obj.strtipo = "Promocion";
                                    break;
                                }
                            default:
                                break;
                        }
                    }
                    if (!dr.IsDBNull(5)) { obj.total = dr.GetDecimal(5); }
                    if (!dr.IsDBNull(6)) { obj.descuento = dr.GetDecimal(6); }
                    if (!dr.IsDBNull(7)) { obj.montodescuento = dr.GetDecimal(7); }
                    if (!dr.IsDBNull(8)) { obj.montofinal = dr.GetDecimal(8); }
                    if (!dr.IsDBNull(9)) { obj.usuario = dr.GetString(9); }
                    if (!dr.IsDBNull(10)) { obj.id_cupon = dr.GetString(10); }
                    if (!dr.IsDBNull(11)) { obj.observaciones = dr.GetString(11); }
                    if (!dr.IsDBNull(12)) { obj.id_venta = dr.GetInt32(12); }
                    if (!dr.IsDBNull(13)) { obj.ID_SUCURSAL = dr.GetInt32(13); }
                    lst.Add(obj);
                }
            }
            return lst;
        }

        public static List<DESCUENTOS> read(int idSucursal)
        {
            try
            {
                List<DESCUENTOS> lst = new List<DESCUENTOS>();
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT * FROM DESCUENTOS WHERE ID_SUCURSAL=@ID_SUCURSAL";
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", idSucursal);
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

        public static DESCUENTOS getByPk(int id_descuento)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT * FROM DESCUENTOS");
                sql.AppendLine("WHERE id_descuento = @id_descuento");
                DESCUENTOS obj = null;
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@id_descuento", id_descuento);
                    cmd.Connection.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    List<DESCUENTOS> lst = mapeo(dr);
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

        public static int insert(DESCUENTOS obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("INSERT INTO DESCUENTOS(");
                sql.AppendLine("fecha_descuento");
                sql.AppendLine(", id_comanda");
                sql.AppendLine(", id_venta");
                sql.AppendLine(", opcion");
                sql.AppendLine(", tipo");
                sql.AppendLine(", total");
                sql.AppendLine(", descuento");
                sql.AppendLine(", montodescuento");
                sql.AppendLine(", montofinal");
                sql.AppendLine(", usuario");
                if (obj.id_cupon != string.Empty)
                    sql.AppendLine(", id_cupon");
                if (obj.observaciones != string.Empty)
                    sql.AppendLine(", observaciones");
                sql.AppendLine(", ID_SUCURSAL");
                sql.AppendLine(")");
                sql.AppendLine("VALUES");
                sql.AppendLine("(");
                sql.AppendLine("@fecha_descuento");
                sql.AppendLine(", @id_comanda");
                sql.AppendLine(", @id_venta");
                sql.AppendLine(", @opcion");
                sql.AppendLine(", @tipo");
                sql.AppendLine(", @total");
                sql.AppendLine(", @descuento");
                sql.AppendLine(", @montodescuento");
                sql.AppendLine(", @montofinal");
                sql.AppendLine(", @usuario");
                if (obj.id_cupon != string.Empty)
                    sql.AppendLine(", @id_cupon");
                if (obj.observaciones != string.Empty)
                    sql.AppendLine(", @observaciones");
                sql.AppendLine(", @ID_SUCURSAL");
                sql.AppendLine(")");
                sql.AppendLine("SELECT SCOPE_IDENTITY()");
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@fecha_descuento", obj.fecha_descuento);
                    cmd.Parameters.AddWithValue("@id_comanda", obj.id_comanda);
                    cmd.Parameters.AddWithValue("@id_venta", obj.id_venta);
                    cmd.Parameters.AddWithValue("@opcion", obj.opcion);
                    cmd.Parameters.AddWithValue("@tipo", obj.tipo);
                    cmd.Parameters.AddWithValue("@total", obj.total);
                    cmd.Parameters.AddWithValue("@descuento", obj.descuento);
                    cmd.Parameters.AddWithValue("@montodescuento", obj.montodescuento);
                    cmd.Parameters.AddWithValue("@montofinal", obj.montofinal);
                    cmd.Parameters.AddWithValue("@usuario", obj.usuario);
                    if (obj.id_cupon != string.Empty)
                        cmd.Parameters.AddWithValue("@id_cupon", obj.id_cupon);
                    if (obj.observaciones != string.Empty)
                        cmd.Parameters.AddWithValue("@observaciones", obj.observaciones);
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

        public static void update(DESCUENTOS obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE  DESCUENTOS SET");
                sql.AppendLine("fecha_descuento=@fecha_descuento");
                sql.AppendLine(", id_comanda=@id_comanda");
                sql.AppendLine(", id_venta=@id_venta");
                sql.AppendLine(", opcion=@opcion");
                sql.AppendLine(", tipo=@tipo");
                sql.AppendLine(", total=@total");
                sql.AppendLine(", descuento=@descuento");
                sql.AppendLine(", montodescuento=@montodescuento");
                sql.AppendLine(", montofinal=@montofinal");
                sql.AppendLine(", usuario=@usuario");
                sql.AppendLine(", montofinal=@montofinal");
                sql.AppendLine(", usuario=@usuario");
                sql.AppendLine(", id_cupon=@id_cupon");
                sql.AppendLine(", observaciones=@observaciones");
                sql.AppendLine("WHERE");
                sql.AppendLine("id_descuento=@id_descuento");
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@fecha_descuento", obj.fecha_descuento);
                    cmd.Parameters.AddWithValue("@id_comanda", obj.id_comanda);
                    cmd.Parameters.AddWithValue("@id_venta", obj.id_venta);
                    cmd.Parameters.AddWithValue("@opcion", obj.opcion);
                    cmd.Parameters.AddWithValue("@tipo", obj.tipo);
                    cmd.Parameters.AddWithValue("@total", obj.total);
                    cmd.Parameters.AddWithValue("@descuento", obj.descuento);
                    cmd.Parameters.AddWithValue("@montodescuento", obj.montodescuento);
                    cmd.Parameters.AddWithValue("@montofinal", obj.montofinal);
                    cmd.Parameters.AddWithValue("@usuario", obj.usuario);
                    cmd.Parameters.AddWithValue("@id_cupon", obj.id_cupon);
                    cmd.Parameters.AddWithValue("@observaciones", obj.observaciones);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void delete(DESCUENTOS obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("DELETE  DESCUENTOS ");
                sql.AppendLine("WHERE");
                sql.AppendLine("id_descuento=@id_descuento");
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@id_descuento", obj.id_descuento);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public static List<DESCUENTOS> readDescuentos(DateTime fecha_desde, 
            DateTime fecha_hasta, int idSucursal)
        {
            try
            {
                List<DESCUENTOS> lst = new List<DESCUENTOS>();
                using (SqlConnection con = GetConnection())
                {
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine("set dateformat dmy;");
                    sql.AppendLine("SELECT * FROM DESCUENTOS");
                    sql.AppendLine("WHERE fecha_descuento between @fecha_desde");
                    sql.AppendLine("AND Dateadd(day, 1, @fecha_hasta)");
                    sql.AppendLine("AND ID_SUCURSAL=@ID_SUCURSAL");
                    sql.AppendLine("");
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@fecha_desde", fecha_desde);
                    cmd.Parameters.AddWithValue("@fecha_hasta", fecha_hasta);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", idSucursal);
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

        private static string InformeDescuentoXml(DateTime fecha_desde, DateTime fecha_hasta,
            int idSucursal)
        {
            string strXML = "";
            List<DESCUENTOS> lst = new List<DESCUENTOS>();
            lst = readDescuentos(fecha_desde, fecha_hasta, idSucursal);
            return strXML;
        }


    }
}

