using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Transactions;

namespace DAL
{
    public class MESAS : DALBase
    {
        public int ID_MESA { get; set; }
        public int NUMERO_MESA { get; set; }
        public int CANT_SILLAS { get; set; }
        public int FORMA { get; set; }
        public int ID_SALON { get; set; }
        public int POSICION { get; set; }
        public int ESTADO { get; set; }
        public int ID_VTA { get; set; }
        public int ID_EMPRESA { get; set; }
        public int ID_SUCURSAL { get; set; }

        public MESAS()
        {
            ID_MESA = 0;
            NUMERO_MESA = 0;
            CANT_SILLAS = 0;
            FORMA = 0;
            ID_SALON = 0;
            POSICION = 0;
            ESTADO = 0;
            ID_VTA = 0;
            ID_EMPRESA = 0;
            ID_SUCURSAL = 0;
        }
        public static List<MESAS> read(int idSalon, int id_empresa, int id_sucursal)
        {
            try
            {
                List<MESAS> lst = new List<MESAS>();
                MESAS obj;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT * FROM MESAS WHERE ID_SALON = @ID AND id_empresa=@id_empresa AND id_sucursal=@id_sucursal";
                    cmd.Parameters.AddWithValue("@ID", idSalon);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);   

                    cmd.CommandTimeout = 90000;
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_MESA = dr.GetOrdinal("ID_MESA");
                        int NUMERO_MESA = dr.GetOrdinal("NUMERO_MESA");
                        int CANT_SILLAS = dr.GetOrdinal("CANT_SILLAS");
                        int FORMA = dr.GetOrdinal("FORMA");
                        int ID_SALON = dr.GetOrdinal("ID_SALON");
                        int POSICION = dr.GetOrdinal("POSICION");
                        int ESTADO = dr.GetOrdinal("ESTADO");
                        int ID_VTA = dr.GetOrdinal("ID_VTA");
                        int ID_EMPRESA = dr.GetOrdinal("id_empresa");
                        int ID_SUCURSAL = dr.GetOrdinal("id_sucursal");

                        while (dr.Read())
                        {
                            obj = new MESAS();
                            if (!dr.IsDBNull(ID_MESA)) { obj.ID_MESA = dr.GetInt32(ID_MESA); }
                            if (!dr.IsDBNull(NUMERO_MESA)) { obj.NUMERO_MESA = dr.GetInt32(NUMERO_MESA); }
                            if (!dr.IsDBNull(CANT_SILLAS)) { obj.CANT_SILLAS = dr.GetInt32(FORMA); }
                            if (!dr.IsDBNull(FORMA)) { obj.FORMA = dr.GetInt32(FORMA); }
                            if (!dr.IsDBNull(ID_SALON)) { obj.ID_SALON = dr.GetInt32(ID_SALON); }
                            if (!dr.IsDBNull(POSICION)) { obj.POSICION = dr.GetInt32(POSICION); }
                            if (!dr.IsDBNull(ESTADO)) { obj.ESTADO = dr.GetInt32(ESTADO); }
                            if (!dr.IsDBNull(ID_VTA)) { obj.ID_VTA = dr.GetInt32(ID_VTA); }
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
        public static List<MESAS> readActivas(int idSalon, int id_empresa, int id_sucursal)
        {
            try
            {
                List<MESAS> lst = new List<MESAS>();
                MESAS obj;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT * FROM MESAS WHERE estado<>-1 AND ID_SALON = @ID AND id_empresa=@id_empresa AND id_sucursal=@id_sucursal";
                    cmd.Parameters.AddWithValue("@ID", idSalon);
                    cmd.CommandTimeout = 90000;
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_MESA = dr.GetOrdinal("ID_MESA");
                        int NUMERO_MESA = dr.GetOrdinal("NUMERO_MESA");
                        int CANT_SILLAS = dr.GetOrdinal("CANT_SILLAS");
                        int FORMA = dr.GetOrdinal("FORMA");
                        int ID_SALON = dr.GetOrdinal("ID_SALON");
                        int POSICION = dr.GetOrdinal("POSICION");
                        int ESTADO = dr.GetOrdinal("ESTADO");
                        int ID_VTA = dr.GetOrdinal("ID_VTA");
                        int ID_EMPRESA = dr.GetOrdinal("id_empresa");
                        int ID_SUCURSAL = dr.GetOrdinal("id_sucursal");
                        while (dr.Read())
                        {
                            obj = new MESAS();
                            if (!dr.IsDBNull(ID_MESA)) { obj.ID_MESA = dr.GetInt32(ID_MESA); }
                            if (!dr.IsDBNull(NUMERO_MESA)) { obj.NUMERO_MESA = dr.GetInt32(NUMERO_MESA); }
                            if (!dr.IsDBNull(CANT_SILLAS)) { obj.CANT_SILLAS = dr.GetInt32(FORMA); }
                            if (!dr.IsDBNull(FORMA)) { obj.FORMA = dr.GetInt32(FORMA); }
                            if (!dr.IsDBNull(ID_SALON)) { obj.ID_SALON = dr.GetInt32(ID_SALON); }
                            if (!dr.IsDBNull(POSICION)) { obj.POSICION = dr.GetInt32(POSICION); }
                            if (!dr.IsDBNull(ESTADO)) { obj.ESTADO = dr.GetInt32(ESTADO); }
                            if (!dr.IsDBNull(ID_VTA)) { obj.ID_VTA = dr.GetInt32(ID_VTA); }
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
        public static List<MESAS> readLibre(int idSalon, int id_empresa, int id_sucursal)
        {
            try
            {
                List<MESAS> lst = new List<MESAS>();
                MESAS obj;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT *FROM MESAS WHERE ID_SALON = @ID AND (ESTADO IS NULL OR ESTADO = 0) AND id_empresa=@id_empresa " +
                        "AND id_sucursal=@id_sucursal ORDER BY NUMERO_MESA";
                    cmd.Parameters.AddWithValue("@ID", idSalon);
                    cmd.Parameters.AddWithValue("@ID_EMPRESA", id_empresa);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", id_sucursal);
                    cmd.CommandTimeout = 90000;
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_MESA = dr.GetOrdinal("ID_MESA");
                        int NUMERO_MESA = dr.GetOrdinal("NUMERO_MESA");
                        int CANT_SILLAS = dr.GetOrdinal("CANT_SILLAS");
                        int FORMA = dr.GetOrdinal("FORMA");
                        int ID_SALON = dr.GetOrdinal("ID_SALON");
                        int POSICION = dr.GetOrdinal("POSICION");
                        int ESTADO = dr.GetOrdinal("ESTADO");
                        int ID_VTA = dr.GetOrdinal("ID_VTA");
                        int ID_EMPRESA = dr.GetOrdinal("id_empresa");
                        int ID_SUCURSAL = dr.GetOrdinal("id_sucursal");
                        while (dr.Read())
                        {
                            obj = new MESAS();
                            if (!dr.IsDBNull(ID_MESA)) { obj.ID_MESA = dr.GetInt32(ID_MESA); }
                            if (!dr.IsDBNull(NUMERO_MESA)) { obj.NUMERO_MESA = dr.GetInt32(NUMERO_MESA); }
                            if (!dr.IsDBNull(CANT_SILLAS)) { obj.CANT_SILLAS = dr.GetInt32(FORMA); }
                            if (!dr.IsDBNull(FORMA)) { obj.FORMA = dr.GetInt32(FORMA); }
                            if (!dr.IsDBNull(ID_SALON)) { obj.ID_SALON = dr.GetInt32(ID_SALON); }
                            if (!dr.IsDBNull(POSICION)) { obj.POSICION = dr.GetInt32(POSICION); }
                            if (!dr.IsDBNull(ESTADO)) { obj.ESTADO = dr.GetInt32(ESTADO); }
                            if (!dr.IsDBNull(ID_VTA)) { obj.ID_VTA = dr.GetInt32(ID_VTA); }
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
        public static List<MESAS> readOcupadas(int id_empresa, int id_sucursal)
        {
            try
            {
                List<MESAS> lst = new List<MESAS>();
                MESAS obj;

                using (SqlConnection con = GetConnection())
                {
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine("SELECT *FROM MESAS A");
                    sql.AppendLine("INNER JOIN SALONES B ON A.ID_SALON=B.ID");
                    sql.AppendLine("WHERE (ESTADO > 0)");
                    sql.AppendLine("AND A.id_empresa=@id_empresa AND A.id_sucursal=@id_sucursal");
                    sql.AppendLine("ORDER BY NUMERO_MESA");
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Parameters.AddWithValue("@ID_SUCURSAL", id_sucursal);
                    cmd.CommandText = sql.ToString();
                    //cmd.Parameters.AddWithValue("@ID", idSalon);
                    cmd.CommandTimeout = 90000;
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_MESA = dr.GetOrdinal("ID_MESA");
                        int NUMERO_MESA = dr.GetOrdinal("NUMERO_MESA");
                        int CANT_SILLAS = dr.GetOrdinal("CANT_SILLAS");
                        int FORMA = dr.GetOrdinal("FORMA");
                        int ID_SALON = dr.GetOrdinal("ID_SALON");
                        int POSICION = dr.GetOrdinal("POSICION");
                        int ESTADO = dr.GetOrdinal("ESTADO");
                        int ID_VTA = dr.GetOrdinal("ID_VTA");
                        int ID_EMPRESA = dr.GetOrdinal("id_empresa");
                        int ID_SUCURSAL = dr.GetOrdinal("id_sucursal");
                        while (dr.Read())
                        {
                            obj = new MESAS();
                            if (!dr.IsDBNull(ID_MESA)) { obj.ID_MESA = dr.GetInt32(ID_MESA); }
                            if (!dr.IsDBNull(NUMERO_MESA)) { obj.NUMERO_MESA = dr.GetInt32(NUMERO_MESA); }
                            if (!dr.IsDBNull(CANT_SILLAS)) { obj.CANT_SILLAS = dr.GetInt32(FORMA); }
                            if (!dr.IsDBNull(FORMA)) { obj.FORMA = dr.GetInt32(FORMA); }
                            if (!dr.IsDBNull(ID_SALON)) { obj.ID_SALON = dr.GetInt32(ID_SALON); }
                            if (!dr.IsDBNull(POSICION)) { obj.POSICION = dr.GetInt32(POSICION); }
                            if (!dr.IsDBNull(ESTADO)) { obj.ESTADO = dr.GetInt32(ESTADO); }
                            if (!dr.IsDBNull(ID_VTA)) { obj.ID_VTA = dr.GetInt32(ID_VTA); }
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
        public static MESAS getByPk(int pk)
        {
            try
            {
                MESAS obj = null;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT * FROM MESAS WHERE ID_MESA = @ID";
                    cmd.Parameters.AddWithValue("@ID", pk);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_MESA = dr.GetOrdinal("ID_MESA");
                        int NUMERO_MESA = dr.GetOrdinal("NUMERO_MESA");
                        int CANT_SILLAS = dr.GetOrdinal("CANT_SILLAS");
                        int FORMA = dr.GetOrdinal("FORMA");
                        int ID_SALON = dr.GetOrdinal("ID_SALON");
                        int POSICION = dr.GetOrdinal("POSICION");
                        int ESTADO = dr.GetOrdinal("ESTADO");
                        int ID_VTA = dr.GetOrdinal("ID_VTA");
                        //int ID_EMPRESA = dr.GetOrdinal("id_empresa");
                        //int ID_SUCURSAL = dr.GetOrdinal("id_sucursal");
                        while (dr.Read())
                        {
                            obj = new MESAS();
                            if (!dr.IsDBNull(ID_MESA)) { obj.ID_MESA = dr.GetInt32(ID_MESA); }
                            if (!dr.IsDBNull(NUMERO_MESA)) { obj.NUMERO_MESA = dr.GetInt32(NUMERO_MESA); }
                            if (!dr.IsDBNull(CANT_SILLAS)) { obj.CANT_SILLAS = dr.GetInt32(CANT_SILLAS); }
                            if (!dr.IsDBNull(FORMA)) { obj.FORMA = dr.GetInt32(FORMA); }
                            if (!dr.IsDBNull(ID_SALON)) { obj.ID_SALON = dr.GetInt32(ID_SALON); }
                            if (!dr.IsDBNull(POSICION)) { obj.POSICION = dr.GetInt32(POSICION); }
                            if (!dr.IsDBNull(ESTADO)) { obj.ESTADO = dr.GetInt32(ESTADO); }
                            if (!dr.IsDBNull(ID_VTA)) { obj.ID_VTA = dr.GetInt32(ID_VTA); }
                            //if (!dr.IsDBNull(ID_EMPRESA)) { obj.ID_EMPRESA = dr.GetInt32(ID_EMPRESA); }
                            //if (!dr.IsDBNull(ID_SUCURSAL)) { obj.ID_SUCURSAL = dr.GetInt32(ID_SUCURSAL); }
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
        public static MESAS getByNroMesa(int nroMesa, int id_salon)
        {
            try
            {
                MESAS obj = null;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT *FROM MESAS WHERE NUMERO_MESA = @ID AND ID_SALON = @ID_SALON";
                    cmd.Parameters.AddWithValue("@ID", nroMesa);
                    cmd.Parameters.AddWithValue("@ID_SALON", id_salon);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_MESA = dr.GetOrdinal("ID_MESA");
                        int NUMERO_MESA = dr.GetOrdinal("NUMERO_MESA");
                        int CANT_SILLAS = dr.GetOrdinal("CANT_SILLAS");
                        int FORMA = dr.GetOrdinal("FORMA");
                        int ID_SALON = dr.GetOrdinal("ID_SALON");
                        int POSICION = dr.GetOrdinal("POSICION");
                        int ESTADO = dr.GetOrdinal("ESTADO");
                        int ID_VTA = dr.GetOrdinal("ID_VTA");

                        while (dr.Read())
                        {
                            obj = new MESAS();
                            if (!dr.IsDBNull(ID_MESA)) { obj.ID_MESA = dr.GetInt32(ID_MESA); }
                            if (!dr.IsDBNull(NUMERO_MESA)) { obj.NUMERO_MESA = dr.GetInt32(NUMERO_MESA); }
                            if (!dr.IsDBNull(CANT_SILLAS)) { obj.CANT_SILLAS = dr.GetInt32(CANT_SILLAS); }
                            if (!dr.IsDBNull(FORMA)) { obj.FORMA = dr.GetInt32(FORMA); }
                            if (!dr.IsDBNull(ID_SALON)) { obj.ID_SALON = dr.GetInt32(ID_SALON); }
                            if (!dr.IsDBNull(POSICION)) { obj.POSICION = dr.GetInt32(POSICION); }
                            if (!dr.IsDBNull(ESTADO)) { obj.ESTADO = dr.GetInt32(ESTADO); }
                            if (!dr.IsDBNull(ID_VTA)) { obj.ID_VTA = dr.GetInt32(ID_VTA); }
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
        public static MESAS getByPosicion(int posicion, int id_salon)
        {

            try
            {
                MESAS obj = null;

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT *FROM MESAS WHERE POSICION = @ID AND ID_SALON = @ID_SALON";
                    cmd.Parameters.AddWithValue("@ID", posicion);
                    cmd.Parameters.AddWithValue("@ID_SALON", id_salon);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_MESA = dr.GetOrdinal("ID_MESA");
                        int NUMERO_MESA = dr.GetOrdinal("NUMERO_MESA");
                        int CANT_SILLAS = dr.GetOrdinal("CANT_SILLAS");
                        int FORMA = dr.GetOrdinal("FORMA");
                        int ID_SALON = dr.GetOrdinal("ID_SALON");
                        int POSICION = dr.GetOrdinal("POSICION");
                        int ESTADO = dr.GetOrdinal("ESTADO");
                        int ID_VTA = dr.GetOrdinal("ID_VTA");

                        while (dr.Read())
                        {
                            obj = new MESAS();
                            if (!dr.IsDBNull(ID_MESA)) { obj.ID_MESA = dr.GetInt32(ID_MESA); }
                            if (!dr.IsDBNull(NUMERO_MESA)) { obj.NUMERO_MESA = dr.GetInt32(NUMERO_MESA); }
                            if (!dr.IsDBNull(CANT_SILLAS)) { obj.CANT_SILLAS = dr.GetInt32(FORMA); }
                            if (!dr.IsDBNull(FORMA)) { obj.FORMA = dr.GetInt32(FORMA); }
                            if (!dr.IsDBNull(ID_SALON)) { obj.ID_SALON = dr.GetInt32(ID_SALON); }
                            if (!dr.IsDBNull(POSICION)) { obj.POSICION = dr.GetInt32(POSICION); }
                            if (!dr.IsDBNull(ESTADO)) { obj.ESTADO = dr.GetInt32(ESTADO); }
                            if (!dr.IsDBNull(ID_VTA)) { obj.ID_VTA = dr.GetInt32(ID_VTA); }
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
        public static void insert(MESAS obj)
        {

            try
            {
                StringBuilder SQL = new StringBuilder();
                SQL.AppendLine("INSERT INTO MESAS");
                SQL.AppendLine("(NUMERO_MESA,CANT_SILLAS,FORMA,ID_SALON,POSICION)");
                SQL.AppendLine("VALUES");
                SQL.AppendLine("(@NUMERO_MESA,@CANT_SILLAS,@FORMA,@ID_SALON,@POSICION)");
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = SQL.ToString();
                    cmd.Parameters.AddWithValue("@NUMERO_MESA", obj.NUMERO_MESA);
                    cmd.Parameters.AddWithValue("@CANT_SILLAS", obj.CANT_SILLAS);
                    cmd.Parameters.AddWithValue("@FORMA", obj.FORMA);
                    cmd.Parameters.AddWithValue("@ID_SALON", obj.ID_SALON);
                    cmd.Parameters.AddWithValue("@POSICION", obj.POSICION);

                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void delete(int id, int id_empresa, int id_sucursal)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "DELETE MESAS  WHERE ID_MESA = @ID " +
                                      "AND id_empresa=@id_empresa AND id_sucursal=@id_sucursal";
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void deleteAll(int idSalon, int id_empresa, int id_sucursal)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "DELETE MESAS  WHERE ID_SALON = @ID " +
                                      "AND id_empresa=@id_empresa AND id_sucursal=@id_sucursal";
                    cmd.Parameters.AddWithValue("@ID", idSalon);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void updatePosicion(int id, int posicion, int id_empresa, int id_sucursal)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "UPDATE MESAS SET POSICION = @POS WHERE ID_MESA = @ID " +
                                      "AND id_empresa=@id_empresa AND id_sucursal=@id_sucursal";
                    cmd.Parameters.AddWithValue("@POS", posicion);
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void updateEstado(int id, int estado, int idVta, int id_empresa, int id_sucursal)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "UPDATE MESAS SET ESTADO = @ESTADO, ID_VTA=@ID_VTA " +
                        "WHERE ID_MESA = @ID AND id_empresa=@id_empresa AND id_sucursal=@id_sucursal";
                    cmd.Parameters.AddWithValue("@ESTADO", estado);
                    cmd.Parameters.AddWithValue("@ID_VTA", idVta);
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void Ocultar(int id, int id_empresa, int id_sucursal)
        {
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "UPDATE MESAS SET ESTADO = @ESTADO WHERE ID_MESA = @ID " +
                                        "AND id_empresa=@id_empresa AND id_sucursal=@id_sucursal";
                    cmd.Parameters.AddWithValue("@ESTADO", -1);
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                    cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void updateEstado(int id, int estado, SqlConnection cn, SqlTransaction trx, int idVta,
            int id_empresa, int id_sucursal)
        {
            SqlCommand cmd = new SqlCommand();

            try
            {
                string SQL = "UPDATE MESAS SET ESTADO = @ESTADO, ID_VTA=@ID_VTA WHERE ID_MESA = @ID " +
                             "AND id_empresa=@id_empresa AND id_sucursal=@id_sucursal";
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = SQL.ToString();
                cmd.Parameters.AddWithValue("@ESTADO", estado);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@ID_VTA", idVta);
                cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                cmd.Connection = cn;
                cmd.Transaction = trx;
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                cmd = null;
            }
        }

        public static void update(MESAS obj)
        {
            try
            {

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "UPDATE MESAS SET NUMERO_MESA = @NUMERO_MESA, CANT_SILLAS = @CANT_SILLAS, FORMA = @FORMA, Estado=0 WHERE ID_MESA = @ID " +
                                      "AND id_empresa=@id_empresa AND id_sucursal=@id_sucursal";
                    cmd.Parameters.AddWithValue("@NUMERO_MESA", obj.NUMERO_MESA);
                    cmd.Parameters.AddWithValue("@CANT_SILLAS", obj.CANT_SILLAS);
                    cmd.Parameters.AddWithValue("@FORMA", obj.FORMA);
                    cmd.Parameters.AddWithValue("@ID", obj.ID_MESA);
                    cmd.Parameters.AddWithValue("@id_empresa", obj.ID_EMPRESA);
                    cmd.Parameters.AddWithValue("@id_sucursal", obj.ID_SUCURSAL);
                    cmd.Connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void cambioMesa(int idComanda, int idMesaLiberar, int idMesaOcupar, int id_empresa, int id_sucursal)
        {
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (SqlConnection con = GetConnection())
                    {
                        SqlCommand cmd = con.CreateCommand();
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = "UPDATE MESAS SET ESTADO = 0, ID_VTA=0 WHERE ID_MESA = @idLiberar " +
                                          "AND id_empresa=@id_empresa AND id_sucursal=@id_sucursal";
                        cmd.Parameters.AddWithValue("@idLiberar", idMesaLiberar);
                        cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                        cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                        cmd.Connection.Open();
                        cmd.ExecuteNonQuery();

                        cmd.Parameters.Clear();
                        cmd.CommandText = "UPDATE MESAS SET ESTADO = 1, ID_VTA=@ID_VTA WHERE ID_MESA = @idOcupar " +
                                          " AND id_empresa=@id_empresa AND id_sucursal=@id_sucursal";
                        cmd.Parameters.AddWithValue("@idOcupar", idMesaOcupar);
                        cmd.Parameters.AddWithValue("@ID_VTA", idComanda);
                        cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                        cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                        cmd.ExecuteNonQuery();

                        cmd.Parameters.Clear();
                        cmd.CommandText = "UPDATE COMANDA SET ID_MESA = @idOcupar WHERE ID = @ID " +
                                          " AND id_empresa=@id_empresa AND id_sucursal=@id_sucursal";
                        cmd.Parameters.AddWithValue("@idOcupar", idMesaOcupar);
                        cmd.Parameters.AddWithValue("@ID", idComanda);
                        cmd.Parameters.AddWithValue("@id_empresa", id_empresa);
                        cmd.Parameters.AddWithValue("@id_sucursal", id_sucursal);
                        cmd.ExecuteNonQuery();

                        scope.Complete();
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
