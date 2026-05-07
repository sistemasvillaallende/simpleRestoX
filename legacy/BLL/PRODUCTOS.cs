using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class PRODUCTOS
    {
        public static List<DAL.PRODUCTOS> read(int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.PRODUCTOS.read(id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static List<DAL.PRODUCTOS> getByCate(int cate)
        {
            try
            {
                return DAL.PRODUCTOS.getByCate(cate);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static DAL.PRODUCTOS getByPk(int pk, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.PRODUCTOS.getByPk(pk, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static int insert(DAL.PRODUCTOS obj)
        {
            try
            {
                return DAL.PRODUCTOS.insert(obj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void update(DAL.PRODUCTOS obj)
        {
            try
            {
                DAL.PRODUCTOS.update(obj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void setImagen(int id, string imagen)
        {
            try
            {
                DAL.PRODUCTOS.setImagen(id, imagen);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void updatePrecio(int id, decimal precio, int id_empresa, int id_sucursal)
        {
            try
            {
                DAL.PRODUCTOS.updatePrecio(id, precio, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void bajaProducto(DAL.PRODUCTOS obj)
        {
            try
            {
                DAL.PRODUCTOS.bajaProducto(obj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void activarProducto(int id, bool opcion)
        {
            try
            {
                DAL.PRODUCTOS.activarProducto(id, opcion);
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
                DAL.PRODUCTOS.delete(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



    }
}
