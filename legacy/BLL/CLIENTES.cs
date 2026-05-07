using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class CLIENTES
    {
        public static List<DAL.CLIENTES> read(int idSucursal)
        {
            try
            {
                return DAL.CLIENTES.read(idSucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static DAL.CLIENTES getByPk(int pk)
        {
            try
            {
                return DAL.CLIENTES.getByPk(pk);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void insert(DAL.CLIENTES obj)
        {
            try
            {
                DAL.CLIENTES.insert(obj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void update(DAL.CLIENTES obj)
        {
            try
            {
                DAL.CLIENTES.update(obj);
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
                DAL.CLIENTES.activaDesactiva(id, activo, usuario);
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
                DAL.CLIENTES.delete(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
