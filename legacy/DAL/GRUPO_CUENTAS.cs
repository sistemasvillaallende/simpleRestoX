using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
  public class GRUPO_CUENTAS : DALBase
  {
    public int ID_GRUPO_CUENTA { get; set; }
    public string DESCRIPCION { get; set; }


    public GRUPO_CUENTAS()
    {
      ID_GRUPO_CUENTA = 0;
      DESCRIPCION = string.Empty;
    }


    //public static List<DAL.GRUPO_CUENTAS> read(int id)
    //{

    //  try
    //  {
    //    List<GRUPO_CUENTAS> lst = new List<GRUPO_CUENTAS>();

    //    using (SqlConnection con = GetConnection())
    //    {
    //      SqlCommand cmd = con.CreateCommand();
    //      cmd.CommandType = CommandType.Text;
    //      if (id > 0)
    //      {
    //        cmd.CommandText = "SELECT * FROM GRUPO_CUENTAS WHERE ID_GRUPO_CUENTA=@id";
    //        cmd.Parameters.AddWithValue("@id", id);
    //      }
    //      else
    //        cmd.CommandText = "SELECT * FROM GRUPO_CUENTAS";
    //      cmd.Connection.Open();
    //      SqlDataReader dr = cmd.ExecuteReader();
    //      return mapeo(dr);
    //    }

    //  }
    //  catch (Exception ex)
    //  {
    //    throw ex;
    //  }
    //}

    //private static List<GRUPO_CUENTAS> mapeo(SqlDataReader dr)
    //{
    //  List<GRUPO_CUENTAS> lst = new List<GRUPO_CUENTAS>();
    //  GRUPO_CUENTAS obj;
    //  if (dr.HasRows)
    //  {
    //    int ID_GRUPO_CUENTA = dr.GetOrdinal("ID_GRUPO_CUENTA");
    //    int DESCRIPCION = dr.GetOrdinal("DESCRIPCION");

    //    while (dr.Read())
    //    {
    //      obj = new GRUPO_CUENTAS();
    //      if (!dr.IsDBNull(ID_GRUPO_CUENTA)) { obj.ID_GRUPO_CUENTA = dr.GetInt32(ID_GRUPO_CUENTA); }
    //      if (!dr.IsDBNull(DESCRIPCION)) { obj.DESCRIPCION = dr.GetString(DESCRIPCION); }
    //      lst.Add(obj);
    //    }
    //  }
    //  return lst;
    //}


  }



}
