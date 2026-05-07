using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class USUARIOS
    {
        public static List<DAL.USUARIOS> read(int id_empresa, int id_sucursal)              
        {
            try
            {
                return DAL.USUARIOS.read(id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static DAL.USUARIOS getByPk(int pk, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.USUARIOS.getByPk(pk, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static DAL.USUARIOS valida(string usu, string pass, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.USUARIOS.valida(usu, pass, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void insert(DAL.USUARIOS obj)
        {
            try
            {
                DAL.USUARIOS.insert(obj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void update(DAL.USUARIOS obj)
        {
            try
            {
                DAL.USUARIOS.update(obj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void activaDesactiva(int id, bool activa, int id_empresa, int id_sucursal)
        {
            try
            {
                DAL.USUARIOS.activaDesactiva(id, activa, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void blanqueoPass(int id, string pass, int id_empresa, int id_sucursal)
        {
            try
            {
                DAL.USUARIOS.BlanqueoPass(id, pass, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static int cambioPass(string oldPass, string newPass, int ID, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.USUARIOS.cambioPass(oldPass, newPass, ID, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static int NuevaPassword(string newPass, int ID, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.USUARIOS.NuevaPassword(newPass, ID, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void cambioRol(int id, int rol, int id_empresa, int id_sucursal)
        {
            try
            {
                DAL.USUARIOS.cambioRol(id, rol, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static DataSet readRoles(int id)
        {
            try
            {
                return DAL.USUARIOS.readRoles(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
