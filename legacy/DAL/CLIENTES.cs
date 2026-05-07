using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class CLIENTES : DALBase
    {
        public int ID { get; set; }
        public string APELLIDO { get; set; }
        public string NOMBRE { get; set; }
        public string CUIT { get; set; }
        public string SEXO { get; set; }
        public DateTime FEC_NAC { get; set; }
        public string TELEFONO { get; set; }
        public string MAIL { get; set; }
        public string CALLE { get; set; }
        public string NRO { get; set; }
        public string BARRIO { get; set; }
        public string LOCALIDAD { get; set; }
        public int PROVINCIA { get; set; }
        public int PAIS { get; set; }
        public string CELULAR { get; set; }
        public string CP { get; set; }
        public bool ACTIVO { get; set; }
        public DateTime FECHA_ALTA { get; set; }
        public DateTime FECHA_BAJA { get; set; }
        public int USUARIO_ALTA { get; set; }
        public int USUARIO_BAJA { get; set; }
        public int ID_CONDICION_IVA { get; set; }
        public string PROVINCIA_NOMBRE { get; set; }
        public string CONDICION_IVA_NOMBRE { get; set; }
        public int ID_SUCURSAL { get; set; }

        public CLIENTES()
        {
            ID = 0;
            APELLIDO = string.Empty;
            NOMBRE = string.Empty;
            CUIT = string.Empty;
            SEXO = string.Empty;
            FEC_NAC = DateTime.Now;
            TELEFONO = string.Empty;
            MAIL = string.Empty;
            CALLE = string.Empty;
            NRO = string.Empty;
            BARRIO = string.Empty;
            LOCALIDAD = string.Empty;
            PROVINCIA = 0;
            PAIS = 0;
            CELULAR = string.Empty;
            CP = string.Empty;
            ACTIVO = true;
            FECHA_ALTA = DateTime.Now;
            FECHA_BAJA = DateTime.Now;
            USUARIO_ALTA = 0;
            USUARIO_BAJA = 0; ID_CONDICION_IVA = 0;
            PROVINCIA_NOMBRE = string.Empty;
            CONDICION_IVA_NOMBRE = string.Empty;
            ID_SUCURSAL = 0;
        }

        public static List<CLIENTES> read(int idSucursal)
        {
            try
            {
                List<CLIENTES> lst = new List<CLIENTES>();
                CLIENTES obj;
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT c.*, P.provincia, CI.DESCRIPCION FROM CLIENTES c ");
                sql.AppendLine("FULL JOIN provincias P ON C.PROVINCIA = P.id_provincia");
                sql.AppendLine("FULL JOIN CONDICION_IVA CI ON C.ID_CONDICION_IVA = CI.ID");
                sql.AppendLine("WHERE ID_SUCURSAL=@ID_SUCURSAL");
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", idSucursal);
                    cmd.CommandText = sql.ToString();

                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID = dr.GetOrdinal("ID");
                        int APELLIDO = dr.GetOrdinal("APELLIDO");
                        int NOMBRE = dr.GetOrdinal("NOMBRE");
                        int CUIT = dr.GetOrdinal("CUIT");
                        int SEXO = dr.GetOrdinal("SEXO");
                        int FEC_NAC = dr.GetOrdinal("FEC_NAC");
                        int TELEFONO = dr.GetOrdinal("TELEFONO");
                        int MAIL = dr.GetOrdinal("MAIL");
                        int CALLE = dr.GetOrdinal("CALLE");
                        int NRO = dr.GetOrdinal("NRO");
                        int BARRIO = dr.GetOrdinal("BARRIO");
                        int LOCALIDAD = dr.GetOrdinal("LOCALIDAD");
                        int PROVINCIA = dr.GetOrdinal("PROVINCIA");
                        int PAIS = dr.GetOrdinal("PAIS");
                        int CELULAR = dr.GetOrdinal("CELULAR");
                        int CP = dr.GetOrdinal("CP");
                        int ACTIVO = dr.GetOrdinal("ACTIVO");
                        int FECHA_ALTA = dr.GetOrdinal("FECHA_ALTA");
                        int FECHA_BAJA = dr.GetOrdinal("FECHA_BAJA");
                        int USUARIO_ALTA = dr.GetOrdinal("USUARIO_ALTA");
                        int USUARIO_BAJA = dr.GetOrdinal("USUARIO_BAJA");
                        int ID_CONDICION_IVA = dr.GetOrdinal("ID_CONDICION_IVA");
                        int ID_SUCURSAL = dr.GetOrdinal("ID_SUCURSAL");

                        while (dr.Read())
                        {
                            obj = new CLIENTES();
                            if (!dr.IsDBNull(ID)) { obj.ID = dr.GetInt32(ID); }
                            if (!dr.IsDBNull(APELLIDO)) { obj.APELLIDO = dr.GetString(APELLIDO); }
                            if (!dr.IsDBNull(NOMBRE)) { obj.NOMBRE = dr.GetString(NOMBRE); }
                            if (!dr.IsDBNull(CUIT)) { obj.CUIT = dr.GetString(CUIT); }
                            if (!dr.IsDBNull(SEXO)) { obj.SEXO = dr.GetString(SEXO); }
                            if (!dr.IsDBNull(FEC_NAC)) { obj.FEC_NAC = dr.GetDateTime(FEC_NAC); }
                            if (!dr.IsDBNull(TELEFONO)) { obj.TELEFONO = dr.GetString(TELEFONO); }
                            if (!dr.IsDBNull(MAIL)) { obj.MAIL = dr.GetString(MAIL); }
                            if (!dr.IsDBNull(CALLE)) { obj.CALLE = dr.GetString(CALLE); }
                            if (!dr.IsDBNull(NRO)) { obj.NRO = dr.GetString(NRO); }
                            if (!dr.IsDBNull(BARRIO)) { obj.BARRIO = dr.GetString(BARRIO); }
                            if (!dr.IsDBNull(LOCALIDAD)) { obj.LOCALIDAD = dr.GetString(LOCALIDAD); }
                            if (!dr.IsDBNull(PROVINCIA)) { obj.PROVINCIA = dr.GetInt32(PROVINCIA); }
                            if (!dr.IsDBNull(PAIS)) { obj.PAIS = dr.GetInt32(PAIS); }
                            if (!dr.IsDBNull(CELULAR)) { obj.CELULAR = dr.GetString(CELULAR); }
                            if (!dr.IsDBNull(CP)) { obj.CP = dr.GetString(CP); }
                            if (!dr.IsDBNull(ACTIVO)) { obj.ACTIVO = dr.GetBoolean(ACTIVO); }
                            if (!dr.IsDBNull(FECHA_ALTA)) { obj.FECHA_ALTA = dr.GetDateTime(FECHA_ALTA); }
                            if (!dr.IsDBNull(FECHA_BAJA)) { obj.FECHA_BAJA = dr.GetDateTime(FECHA_BAJA); }
                            if (!dr.IsDBNull(USUARIO_ALTA)) { obj.USUARIO_ALTA = dr.GetInt32(USUARIO_ALTA); }
                            if (!dr.IsDBNull(USUARIO_BAJA)) { obj.USUARIO_BAJA = dr.GetInt32(USUARIO_BAJA); }
                            if (!dr.IsDBNull(ID_CONDICION_IVA)) { obj.ID_CONDICION_IVA = dr.GetInt32(ID_CONDICION_IVA); }
                            if (!dr.IsDBNull(ID_SUCURSAL)) { obj.ID_SUCURSAL = dr.GetInt32(ID_SUCURSAL); }

                            if (!dr.IsDBNull(23)) { obj.PROVINCIA_NOMBRE = dr.GetString(23); }
                            if (!dr.IsDBNull(24)) { obj.CONDICION_IVA_NOMBRE = dr.GetString(24); }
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
        public static CLIENTES getByPk(int pk)
        {
            try
            {
                List<CLIENTES> lst = new List<CLIENTES>();
                CLIENTES obj = null;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT *FROM CLIENTES WHERE ID = @ID";
                    cmd.Parameters.AddWithValue("@ID", pk);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID = dr.GetOrdinal("ID");
                        int APELLIDO = dr.GetOrdinal("APELLIDO");
                        int NOMBRE = dr.GetOrdinal("NOMBRE");
                        int CUIT = dr.GetOrdinal("CUIT");
                        int SEXO = dr.GetOrdinal("SEXO");
                        int FEC_NAC = dr.GetOrdinal("FEC_NAC");
                        int TELEFONO = dr.GetOrdinal("TELEFONO");
                        int MAIL = dr.GetOrdinal("MAIL");
                        int CALLE = dr.GetOrdinal("CALLE");
                        int NRO = dr.GetOrdinal("NRO");
                        int BARRIO = dr.GetOrdinal("BARRIO");
                        int LOCALIDAD = dr.GetOrdinal("LOCALIDAD");
                        int PROVINCIA = dr.GetOrdinal("PROVINCIA");
                        int PAIS = dr.GetOrdinal("PAIS");
                        int CELULAR = dr.GetOrdinal("CELULAR");
                        int CP = dr.GetOrdinal("CP");
                        int ACTIVO = dr.GetOrdinal("ACTIVO");
                        int FECHA_ALTA = dr.GetOrdinal("FECHA_ALTA");
                        int FECHA_BAJA = dr.GetOrdinal("FECHA_BAJA");
                        int USUARIO_ALTA = dr.GetOrdinal("USUARIO_ALTA");
                        int USUARIO_BAJA = dr.GetOrdinal("USUARIO_BAJA");
                        int ID_CONDICION_IVA = dr.GetOrdinal("ID_CONDICION_IVA");
                        int ID_SUCURSAL = dr.GetOrdinal("ID_SUCURSAL");
                        while (dr.Read())
                        {
                            obj = new CLIENTES();
                            if (!dr.IsDBNull(ID)) { obj.ID = dr.GetInt32(ID); }
                            if (!dr.IsDBNull(APELLIDO)) { obj.APELLIDO = dr.GetString(APELLIDO); }
                            if (!dr.IsDBNull(NOMBRE)) { obj.NOMBRE = dr.GetString(NOMBRE); }
                            if (!dr.IsDBNull(CUIT)) { obj.CUIT = dr.GetString(CUIT); }
                            if (!dr.IsDBNull(SEXO)) { obj.SEXO = dr.GetString(SEXO); }
                            if (!dr.IsDBNull(FEC_NAC)) { obj.FEC_NAC = dr.GetDateTime(FEC_NAC); }
                            if (!dr.IsDBNull(TELEFONO)) { obj.TELEFONO = dr.GetString(TELEFONO); }
                            if (!dr.IsDBNull(MAIL)) { obj.MAIL = dr.GetString(MAIL); }
                            if (!dr.IsDBNull(CALLE)) { obj.CALLE = dr.GetString(CALLE); }
                            if (!dr.IsDBNull(NRO)) { obj.NRO = dr.GetString(NRO); }
                            if (!dr.IsDBNull(BARRIO)) { obj.BARRIO = dr.GetString(BARRIO); }
                            if (!dr.IsDBNull(LOCALIDAD)) { obj.LOCALIDAD = dr.GetString(LOCALIDAD); }
                            if (!dr.IsDBNull(PROVINCIA)) { obj.PROVINCIA = dr.GetInt32(PROVINCIA); }
                            if (!dr.IsDBNull(PAIS)) { obj.PAIS = dr.GetInt32(PAIS); }
                            if (!dr.IsDBNull(CELULAR)) { obj.CELULAR = dr.GetString(CELULAR); }
                            if (!dr.IsDBNull(CP)) { obj.CP = dr.GetString(CP); }
                            if (!dr.IsDBNull(ACTIVO)) { obj.ACTIVO = dr.GetBoolean(ACTIVO); }
                            if (!dr.IsDBNull(FECHA_ALTA)) { obj.FECHA_ALTA = dr.GetDateTime(FECHA_ALTA); }
                            if (!dr.IsDBNull(FECHA_BAJA)) { obj.FECHA_BAJA = dr.GetDateTime(FECHA_BAJA); }
                            if (!dr.IsDBNull(USUARIO_ALTA)) { obj.USUARIO_ALTA = dr.GetInt32(USUARIO_ALTA); }
                            if (!dr.IsDBNull(USUARIO_BAJA)) { obj.USUARIO_BAJA = dr.GetInt32(USUARIO_BAJA); }
                            if (!dr.IsDBNull(ID_CONDICION_IVA)) { obj.ID_CONDICION_IVA = dr.GetInt32(ID_CONDICION_IVA); }
                            if (!dr.IsDBNull(ID_SUCURSAL)) { obj.ID_SUCURSAL = dr.GetInt32(ID_SUCURSAL); }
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
        public static int insert(CLIENTES obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("INSERT INTO CLIENTES");
                sql.AppendLine("(APELLIDO,NOMBRE,CUIT,CALLE,");
                sql.AppendLine("ACTIVO,FECHA_ALTA,USUARIO_ALTA,ID_SUCURSAL)");
                sql.AppendLine("VALUES");
                sql.AppendLine("(@APELLIDO,@NOMBRE,@CUIT,@CALLE,");
                sql.AppendLine("1,GETDATE(),@USUARIO_ALTA,@ID_SUCURSAL);SELECT SCOPE_IDENTITY();");

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@APELLIDO", obj.APELLIDO);
                    cmd.Parameters.AddWithValue("@NOMBRE", obj.NOMBRE);
                    cmd.Parameters.AddWithValue("@CUIT", obj.CUIT);                    
                    cmd.Parameters.AddWithValue("@CALLE", obj.CALLE);
                    cmd.Parameters.AddWithValue("@USUARIO_ALTA", obj.USUARIO_ALTA);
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
        public static void update(CLIENTES obj)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("UPDATE CLIENTES");
                sql.AppendLine("SET APELLIDO=@APELLIDO,NOMBRE=@NOMBRE,CUIT=@CUIT,SEXO=@SEXO,");
                sql.AppendLine("FEC_NAC=@FEC_NAC,TELEFONO=@TELEFONO,MAIL=@MAIL,CALLE=@CALLE,");
                sql.AppendLine("NRO=@NRO,BARRIO=@BARRIO,LOCALIDAD=@LOCALIDAD,PROVINCIA=@PROVINCIA,");
                sql.AppendLine("PAIS=@PAIS,CELULAR=@CELULAR,CP=@CP,ID_CONDICION_IVA=@ID_CONDICION_IVA");
                sql.AppendLine("WHERE ID=@ID");

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@APELLIDO", obj.APELLIDO);
                    cmd.Parameters.AddWithValue("@NOMBRE", obj.NOMBRE);
                    cmd.Parameters.AddWithValue("@CUIT", obj.CUIT);
                    cmd.Parameters.AddWithValue("@SEXO", obj.SEXO);
                    cmd.Parameters.AddWithValue("@FEC_NAC", obj.FEC_NAC);
                    cmd.Parameters.AddWithValue("@TELEFONO", obj.TELEFONO);
                    cmd.Parameters.AddWithValue("@MAIL", obj.MAIL);
                    cmd.Parameters.AddWithValue("@CALLE", obj.CALLE);
                    cmd.Parameters.AddWithValue("@NRO", obj.NRO);
                    cmd.Parameters.AddWithValue("@BARRIO", obj.BARRIO);
                    cmd.Parameters.AddWithValue("@LOCALIDAD", obj.LOCALIDAD);
                    cmd.Parameters.AddWithValue("@PROVINCIA", obj.PROVINCIA);
                    cmd.Parameters.AddWithValue("@PAIS", obj.PAIS);
                    cmd.Parameters.AddWithValue("@CELULAR", obj.CELULAR);
                    cmd.Parameters.AddWithValue("@CP", obj.CP);
                    cmd.Parameters.AddWithValue("@ID_CONDICION_IVA", obj.ID_CONDICION_IVA);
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
        public static void activaDesactiva(int id, bool activo, int usuario)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    if (!activo)
                    {
                        sql.AppendLine("UPDATE CLIENTES");
                        sql.AppendLine("SET ACTIVO=@ACTIVO, FECHA_BAJA=GETDATE(), USUARIO_BAJA=@USUARIO_BAJA");
                        sql.AppendLine("WHERE ID=@ID");
                        cmd.Parameters.AddWithValue("@USUARIO_BAJA", usuario);
                    }
                    else
                    {
                        sql.AppendLine("UPDATE CLIENTES");
                        sql.AppendLine("SET ACTIVO=@ACTIVO");
                        sql.AppendLine("WHERE ID=@ID");
                    }


                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ACTIVO", activo);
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
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("DELETE CLIENTES");
                sql.AppendLine("WHERE ID=@ID");

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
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
