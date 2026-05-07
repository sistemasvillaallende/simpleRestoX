using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class MESAS
    {

        public static List<DAL.MESAS> read(int idSalon, int id_empresa, int id_sucural)
        {
            try
            {
                return DAL.MESAS.read(idSalon, id_empresa, id_sucural);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static List<DAL.MESAS> readActivas(int idSalon, int id_empresa, int id_sucural)
        {
            try
            {
                return DAL.MESAS.read(idSalon, id_empresa, id_sucural);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static List<DAL.MESAS> readOcupadas(int id_empresa, int id_sucural)
        {
            try
            {
                return DAL.MESAS.readOcupadas(id_empresa, id_sucural);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static DAL.MESAS getByPk(int pk)
        {
            try
            {
                return DAL.MESAS.getByPk(pk);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static DAL.MESAS getByNroMesa(int nroMesa, int idSalon)
        {
            try
            {
                return DAL.MESAS.getByNroMesa(nroMesa, idSalon);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void insert(DAL.MESAS obj)
        {
            try
            {
                DAL.MESAS.insert(obj);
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
                DAL.MESAS.delete(id, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void ocultar(int id, int id_empresa, int id_sucursal)
        {
            try
            {
                DAL.MESAS.Ocultar(id, id_empresa, id_sucursal);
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
                DAL.MESAS.updatePosicion(id, posicion, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void updateEstado(int id, int estado, int idVta, int id_empresa, int id_sucural)
        {
            try
            {
                DAL.MESAS.updateEstado(id, estado, idVta, id_empresa, id_sucural);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void updateEstado(int id, int estado, SqlConnection cn, SqlTransaction trx, int idVta, int id_emppresa, int id_sucural)
        {
            try
            {
                DAL.MESAS.updateEstado(id, estado, cn, trx, idVta, id_emppresa, id_sucural);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void update(DAL.MESAS obj)
        {
            try
            {
                DAL.MESAS.update(obj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
