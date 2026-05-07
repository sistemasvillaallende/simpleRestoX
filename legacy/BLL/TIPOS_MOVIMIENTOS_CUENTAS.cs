using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace BLL
{
  public class TIPOS_MOVIMIENTOS_CUENTAS
  {
    public static DataSet listTipo_movimiento(int id)
    {
      return DAL.TIPOS_MOVIMIENTOS_CUENTAS.listTipo_movimiento(id);
    }


    public static void insert(DAL.TIPOS_MOVIMIENTOS_CUENTAS obj)
    {

      try
      {
        using (TransactionScope scope = new TransactionScope())
        {
          DAL.TIPOS_MOVIMIENTOS_CUENTAS.insert(obj);
          scope.Complete();
        }
      }
      catch (Exception ex)
      {
        throw ex;
      }

    }


    public static List<DAL.TIPOS_MOVIMIENTOS_CUENTAS> read()
    {
      try
      {
        return DAL.TIPOS_MOVIMIENTOS_CUENTAS.read();
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }

    public static int ValidaDescripcion(DAL.TIPOS_MOVIMIENTOS_CUENTAS obj)
    {
      try
      {
        return DAL.TIPOS_MOVIMIENTOS_CUENTAS.ValidaDescripcion(obj);
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }


    public static void update(DAL.TIPOS_MOVIMIENTOS_CUENTAS obj)
    {
      try
      {
        DAL.TIPOS_MOVIMIENTOS_CUENTAS.update(obj);
      }
      catch (Exception ex)
      {

        throw ex;
      }
    }


    public static void delete(int id_tipo_movimiento)
    {
      try
      {
        DAL.TIPOS_MOVIMIENTOS_CUENTAS.delete(id_tipo_movimiento);
      }
      catch (Exception ex)
      {

        throw ex;
      }
    }


    public static DAL.TIPOS_MOVIMIENTOS_CUENTAS getByPk(int id_tipo_movimiento)
    {
      try
      {
        return DAL.TIPOS_MOVIMIENTOS_CUENTAS.getByPk(id_tipo_movimiento);
      }
      catch (Exception ex)
      {
        throw ex;
      }
    }


  }
}

