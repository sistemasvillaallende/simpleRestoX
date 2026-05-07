using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class TAGS_PRODUCTOS
    {
        public static List<DAL.TAGS_PRODUCTOS> read()
        {
            try
            {
                return DAL.TAGS_PRODUCTOS.read();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static List<DAL.TAGS_PRODUCTOS> getByProducto(int prod)
        {
            try
            {
                return DAL.TAGS_PRODUCTOS.getByProducto(prod);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static DAL.TAGS_PRODUCTOS getByPk(int pk)
        {
            try
            {
                return DAL.TAGS_PRODUCTOS.getByPk(pk);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void insert(DAL.TAGS_PRODUCTOS obj)
        {
            try
            {
                DAL.TAGS_PRODUCTOS.insert(obj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void update(DAL.TAGS_PRODUCTOS obj)
        {
            try
            {
                DAL.TAGS_PRODUCTOS.update(obj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void updateEstado(int pk, int estado)
        {
            try
            {
                DAL.TAGS_PRODUCTOS.updateEstado(pk, estado);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void delete(int pk)
        {
            try
            {
                DAL.TAGS_PRODUCTOS.delete(pk);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
