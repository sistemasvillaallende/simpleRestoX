using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class CATEGORIA_PRODUCTOS
    {
        public static List<DAL.CATEGORIA_PRODUCTOS> getRaiz(int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.CATEGORIA_PRODUCTOS.getRaiz(id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static List<DAL.CATEGORIA_PRODUCTOS> getNoRaiz(int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.CATEGORIA_PRODUCTOS.getNoRaiz(id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static List<DAL.CATEGORIA_PRODUCTOS> getByPadre(int padre)
        {
            try
            {
                return DAL.CATEGORIA_PRODUCTOS.getByPadre(padre);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static List<DAL.CATEGORIA_PRODUCTOS> read(int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.CATEGORIA_PRODUCTOS.read(id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static DAL.CATEGORIA_PRODUCTOS getByPk(int pk)
        {
            try
            {
                return DAL.CATEGORIA_PRODUCTOS.getByPk(pk);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static int insert(DAL.CATEGORIA_PRODUCTOS obj)
        {
            try
            {
                return DAL.CATEGORIA_PRODUCTOS.insert(obj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void update(DAL.CATEGORIA_PRODUCTOS obj)
        {
            try
            {
                DAL.CATEGORIA_PRODUCTOS.update(obj);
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
                DAL.CATEGORIA_PRODUCTOS.setImagen(id, imagen);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void bajaCategoria(DAL.CATEGORIA_PRODUCTOS obj)
        {
            try
            {
                DAL.CATEGORIA_PRODUCTOS.bajaCategoria(obj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void activarCategoria(int id, bool activa)
        {
            try
            {
                DAL.CATEGORIA_PRODUCTOS.activarCategoria(id, activa);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void deleteCategoria(int id)
        {
            try
            {
                DAL.CATEGORIA_PRODUCTOS.deleteCategoria(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
