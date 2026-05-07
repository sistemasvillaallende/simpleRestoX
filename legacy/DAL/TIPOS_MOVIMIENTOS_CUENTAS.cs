using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{

  public class TIPOS_MOVIMIENTOS_CUENTAS : DALBase
  {
    //static EntityDataContext dc = new EntityDataContext();

    public int ID_TIPO_MOVIMIENTO { get; set; }
    public string DES_TIPO_MOVIMIENTO { get; set; }
    public bool BANCARIO { get; set; }
    public bool INGRESO { get; set; }


    public TIPOS_MOVIMIENTOS_CUENTAS()
    {
      ID_TIPO_MOVIMIENTO = 0;
      DES_TIPO_MOVIMIENTO = string.Empty;
      BANCARIO = false;
      INGRESO = false;
    }


    public static DataSet listTipo_movimiento(int id)
    {
      DataSet ds;
      SqlDataAdapter adapter;

      using (SqlConnection conn = GetConnection())
      {
        try
        {
          ds = new DataSet();

          SqlCommand cmd = conn.CreateCommand();
          cmd.CommandType = CommandType.Text;
          if (id > 0)
          {
            cmd.CommandText = "SELECT a.id_tipo_movimiento, a.des_tipo_movimiento FROM TIPOS_MOVIMIENTOS_CUENTAS a " +
              " WHERE a.id_tipo_movimiento=@id";
            cmd.Parameters.AddWithValue("@id", id);
          }
          else
            cmd.CommandText = "SELECT a.id_tipo_movimiento, a.des_tipo_movimiento FROM TIPOS_MOVIMIENTOS_CUENTAS a";

          cmd.Connection.Open();
          adapter = new SqlDataAdapter(cmd);
          adapter.SelectCommand = cmd;
          adapter.Fill(ds);

          return ds;
        }
        catch (Exception ex)
        {
          throw ex;
        }
      }
    }

    public static void insert(TIPOS_MOVIMIENTOS_CUENTAS obj)
    {
      SqlCommand cmd;
      SqlCommand cmd1;
      StringBuilder strSQL = new StringBuilder();
      try
      {
        using (SqlConnection cn = GetConnection())
        {
          if (obj.ID_TIPO_MOVIMIENTO == 0)
          {
            StringBuilder SQL = new StringBuilder();
            SQL.AppendLine("SELECT isnull(max(id_tipo_movimiento),0) FROM TIPOS_MOVIMIENTOS_CUENTAS a");
            cmd1 = cn.CreateCommand();
            cmd1.Parameters.AddWithValue("@id_tipo_movimiento", obj.ID_TIPO_MOVIMIENTO);
            cmd1.CommandType = CommandType.Text;
            cmd1.CommandText = SQL.ToString();
            cmd1.Connection.Open();
            obj.ID_TIPO_MOVIMIENTO = Convert.ToInt32(cmd1.ExecuteScalar()) + 1;
          }
          //
          strSQL.AppendLine("insert into TIPOS_MOVIMIENTOS_CUENTAS");
          strSQL.AppendLine("(id_tipo_movimiento, des_tipo_movimiento, bancario, ingreso)");
          strSQL.AppendLine("VALUES");
          strSQL.AppendLine("(@id_tipo_movimiento, @des_tipo_movimiento, @bancario, @ingreso)");
          //
          cmd = cn.CreateCommand();
          cmd.CommandType = CommandType.Text;
          cmd.CommandText = strSQL.ToString();
          cmd.Parameters.AddWithValue("@id_tipo_movimiento", obj.ID_TIPO_MOVIMIENTO);
          cmd.Parameters.AddWithValue("@des_tipo_movimiento", obj.DES_TIPO_MOVIMIENTO);
          cmd.Parameters.AddWithValue("@bancario", obj.BANCARIO);
          cmd.Parameters.AddWithValue("@ingreso", obj.INGRESO);
          //
          //cmd.Connection.Open();
          cmd.ExecuteNonQuery();
        }
      }
      catch (Exception ex)
      {

        throw ex;
      }
      finally
      {
        cmd = null;
        cmd1 = null;
        strSQL = null;
      }
    }

    public static void delete(int id_tipo_movimiento)
    {
      try
      {
        StringBuilder strSQL = new StringBuilder();

        strSQL.AppendLine("DELETE FROM TIPOS_MOVIMIENTOS_CUENTAS");
        strSQL.AppendLine("WHERE id_tipo_movimiento=@id_tipo_movimiento");

        using (SqlConnection con = DAL.DALBase.GetConnection())
        {
          SqlCommand cmd = con.CreateCommand();
          cmd.CommandType = CommandType.Text;
          cmd.CommandText = strSQL.ToString();
          cmd.Parameters.AddWithValue("@id_tipo_movimiento", id_tipo_movimiento);
          cmd.Connection.Open();
          cmd.ExecuteNonQuery();
        }

      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public static TIPOS_MOVIMIENTOS_CUENTAS getByPk(int id_tipo_movimiento)
    {
      try
      {
        TIPOS_MOVIMIENTOS_CUENTAS obj = null;

        StringBuilder strSQL = new StringBuilder();

        strSQL.AppendLine("SELECT a.id_tipo_movimiento, a.des_tipo_movimiento, a.bancario,");
        strSQL.AppendLine("a.ingreso");
        strSQL.AppendLine("FROM TIPOS_MOVIMIENTOS_CUENTAS a");
        strSQL.AppendLine("WHERE a.id_tipo_movimiento=@id_tipo_movimiento ");

        using (SqlConnection con = GetConnection())
        {
          SqlCommand cmd = con.CreateCommand();
          cmd.Parameters.AddWithValue("@id_tipo_movimiento", id_tipo_movimiento);
          cmd.CommandType = CommandType.Text;
          cmd.CommandText = strSQL.ToString();


          cmd.Connection.Open();

          SqlDataReader dr = cmd.ExecuteReader();

          if (dr.HasRows)
          {
            int ID_TIPO_MOVIMIENTO = dr.GetOrdinal("ID_TIPO_MOVIMIENTO");
            int DES_TIPO_MOVIMIENTO = dr.GetOrdinal("DES_TIPO_MOVIMIENTO");
            int BANCARIO = dr.GetOrdinal("BANCARIO");
            int INGRESO = dr.GetOrdinal("INGRESO");

            while (dr.Read())
            {
              obj = new TIPOS_MOVIMIENTOS_CUENTAS();

              if (!dr.IsDBNull(ID_TIPO_MOVIMIENTO)) { obj.ID_TIPO_MOVIMIENTO = dr.GetInt32(ID_TIPO_MOVIMIENTO); }
              if (!dr.IsDBNull(DES_TIPO_MOVIMIENTO)) { obj.DES_TIPO_MOVIMIENTO = dr.GetString(DES_TIPO_MOVIMIENTO); }
              if (!dr.IsDBNull(BANCARIO)) { obj.BANCARIO = dr.GetBoolean(BANCARIO); }
              if (!dr.IsDBNull(INGRESO)) { obj.INGRESO = dr.GetBoolean(INGRESO); }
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


    public static List<TIPOS_MOVIMIENTOS_CUENTAS> read()
    {
      StringBuilder strSQL = new StringBuilder();
      try
      {
        strSQL.AppendLine("SELECT a.id_tipo_movimiento, a.des_tipo_movimiento, a.bancario,");
        strSQL.AppendLine("a.ingreso");
        strSQL.AppendLine("FROM TIPOS_MOVIMIENTOS_CUENTAS a");

        using (SqlConnection cn = GetConnection())
        {
          SqlCommand cmd = cn.CreateCommand();
          cmd.CommandType = System.Data.CommandType.Text;
          cmd.CommandText = strSQL.ToString();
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


    private static List<TIPOS_MOVIMIENTOS_CUENTAS> mapeo(SqlDataReader dr)
    {
      List<TIPOS_MOVIMIENTOS_CUENTAS> lst = new List<TIPOS_MOVIMIENTOS_CUENTAS>();
      TIPOS_MOVIMIENTOS_CUENTAS obj;
      if (dr.HasRows)
      {
        int ID_TIPO_MOVIMIENTO = dr.GetOrdinal("ID_TIPO_MOVIMIENTO");
        int DES_TIPO_MOVIMIENTO = dr.GetOrdinal("DES_TIPO_MOVIMIENTO");
        int BANCARIO = dr.GetOrdinal("BANCARIO");
        int INGRESO = dr.GetOrdinal("INGRESO");
        while (dr.Read())
        {
          obj = new TIPOS_MOVIMIENTOS_CUENTAS();
          if (!dr.IsDBNull(ID_TIPO_MOVIMIENTO)) { obj.ID_TIPO_MOVIMIENTO = dr.GetInt32(ID_TIPO_MOVIMIENTO); }
          if (!dr.IsDBNull(DES_TIPO_MOVIMIENTO)) { obj.DES_TIPO_MOVIMIENTO = dr.GetString(DES_TIPO_MOVIMIENTO); }
          if (!dr.IsDBNull(BANCARIO)) { obj.BANCARIO = dr.GetBoolean(BANCARIO); }
          if (!dr.IsDBNull(INGRESO)) { obj.INGRESO = dr.GetBoolean(INGRESO); }
          lst.Add(obj);
        }
      }
      return lst;
    }



    public static void update(TIPOS_MOVIMIENTOS_CUENTAS obj)
    {
      try
      {
        StringBuilder SQL = new StringBuilder();
        SQL.AppendLine("UPDATE TIPOS_MOVIMIENTOS_CUENTAS");
        SQL.AppendLine("SET des_tipo_movimiento = @des_tipo_movimiento, bancario = @bancario");
        SQL.AppendLine(",ingreso = @ingreso");
        SQL.AppendLine("WHERE id_tipo_movimiento=@id_tipo_movimiento");


        using (SqlConnection con = DAL.DALBase.GetConnection())
        {
          SqlCommand cmd = con.CreateCommand();
          cmd.CommandType = CommandType.Text;
          cmd.CommandText = SQL.ToString();
          cmd.Parameters.AddWithValue("@des_tipo_movimiento", obj.DES_TIPO_MOVIMIENTO);
          cmd.Parameters.AddWithValue("@bancario", obj.BANCARIO);
          cmd.Parameters.AddWithValue("@ingreso", obj.INGRESO);
          cmd.Parameters.AddWithValue("@id_tipo_movimiento", obj.ID_TIPO_MOVIMIENTO);
          cmd.Connection.Open();
          cmd.ExecuteNonQuery();
        }
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public static int ValidaDescripcion(TIPOS_MOVIMIENTOS_CUENTAS obj)
    {
      int verifica = 0;
      StringBuilder SQL = new StringBuilder();
      try
      {
        SQL.AppendLine("SELECT count(*) FROM TIPOS_MOVIMIENTOS_CUENTAS");
        SQL.AppendLine("WHERE id_tipo_movimiento=@id_tipo_movimiento");
        SQL.AppendLine("and des_tipo_movimiento=@descripcion");
        using (SqlConnection con = DAL.DALBase.GetConnection())
        {
          SqlCommand cmd = con.CreateCommand();
          cmd.CommandType = CommandType.Text;
          cmd.CommandText = SQL.ToString();
          cmd.Parameters.AddWithValue("@descripcion", obj.DES_TIPO_MOVIMIENTO);
          cmd.Parameters.AddWithValue("@id_tipo_movimiento", obj.ID_TIPO_MOVIMIENTO);
          cmd.Connection.Open();
          verifica = Convert.ToInt32(cmd.ExecuteScalar());
        }
      }
      catch (Exception ex)
      {
        throw ex;
      }
      return verifica;
    }

  }
}
