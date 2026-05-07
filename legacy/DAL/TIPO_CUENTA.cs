using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
  public class TIPO_CUENTA:DALBase
  {

    public int ID_TIPO_CUENTA { get; set; }
    public string DESCRIPCION { get; set; }

    public TIPO_CUENTA()
    {
      ID_TIPO_CUENTA = 0;
      DESCRIPCION = string.Empty;
    }


    private static List<TIPO_CUENTA> mapeo(SqlDataReader dr)
    {
      List<TIPO_CUENTA> lst = new List<TIPO_CUENTA>();
      TIPO_CUENTA obj;
      if (dr.HasRows)
      {
        int ID_TIPO_CUENTA = dr.GetOrdinal("ID_TIPO_CUENTA");
        int DESCRIPCION = dr.GetOrdinal("DESCRIPCION");

        while (dr.Read())
        {
          obj = new TIPO_CUENTA();
          if (!dr.IsDBNull(ID_TIPO_CUENTA)) { obj.ID_TIPO_CUENTA = dr.GetInt32(ID_TIPO_CUENTA); }
          if (!dr.IsDBNull(DESCRIPCION)) { obj.DESCRIPCION = dr.GetString(DESCRIPCION); }
          lst.Add(obj);
        }
      }
      return lst;
    }

    public static List<TIPO_CUENTA> read()
    {
      try
      {
        List<TIPO_CUENTA> lst = new List<TIPO_CUENTA>();

        using (SqlConnection con = GetConnection())
        {
          SqlCommand cmd = con.CreateCommand();
          cmd.CommandType = CommandType.Text;
          cmd.CommandText = "SELECT * FROM TIPO_CUENTA";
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






  }

}
