using System;
using System.Data;
//using Microsoft.Practices.EnterpriseLibrary.Data;
//using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System.Data.Common;
using System.Data.SqlClient;
using System.Configuration;


namespace DAL
{
    /// Libreria y Funciones para Base de Datos
    /// Autor: Ing Manuel A. Andrés.
    /// Implementa EnterpriseLibrary
    /// 

    public class DBHelper : DALBase
    {
        public int TotalRows { get; set; }
        public DBHelper()
        {
            TotalRows = 0;
        }

        ~DBHelper()
        {
            //oDal = null;
        }

        public static string GetXML(string strCom, long Page, long RowsPerPage)
        {
            return GetXMLRs("Records", "Record", strCom, Page, RowsPerPage);
        }
        public static string GetXML(string RootNodeName, string NodeName, string strCom, long Page, long RowsPerPage)
        {
            return GetXMLRs(RootNodeName, NodeName, strCom, Page, RowsPerPage);
        }
        public static string GetXML(string RootNodeName, string NodeName, DbDataReader reader, long Page, long RowsPerPage)
        {
            return GetXMLRs(RootNodeName, NodeName, reader, Page, RowsPerPage);
        }
        private static string GetXMLRs(string NodeName, string SubNodeName, string strSQL, long Page, long RowsPerPage)
        {
            string GetXML = "";
            using (SqlConnection cn = GetConnection())
            {
                SqlCommand cmd = null;
                cmd = new SqlCommand();
                cmd.Connection = cn;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = strSQL;
                cmd.Connection.Open();
                SqlDataReader reader = null;
                try
                {
                    reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                        GetXML = XMLHelper.RsToXMLStr(reader, NodeName, SubNodeName, Page, RowsPerPage);
                    else
                        GetXML = "<" + NodeName.Trim() + "/>";
                    reader.Close();
                    return GetXML;
                }
                finally
                {
                    cn.Close();
                }
            }
        }
        private static string GetXMLRs(string NodeName, string SubNodeName, DbDataReader reader, long Page, long RowsPerPage)
        {
            string GetXML = "";
            try
            {
                if (reader.HasRows)
                    GetXML = XMLHelper.RsToXMLStr(reader, NodeName, SubNodeName, Page, RowsPerPage);
                else
                    GetXML = "<" + NodeName.Trim() + "/>";

                //reader.Close();
                return GetXML;
            }
            finally
            {
            }
        }
        protected static int RowCount(string strSQL)
        {

            string sqlCount = "";
            int count = 0;


            SqlConnection cn = null;
            SqlCommand cmd = null;
            cn = GetConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandType = CommandType.Text;

            SqlDataReader reader = null;

            if (strSQL.ToLower().IndexOf("group", 0) > 0)
            {
                sqlCount = "select count(*) as TotalRows " + strSQL.Substring(strSQL.ToLower().LastIndexOf("from"));

                cmd.CommandText = sqlCount;
                reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    reader.Read();
                    count = reader.GetInt32(0);
                }
                reader.Close();
            }
            else
            {
                if (strSQL.ToLower().IndexOf("order", 0) > 0)
                {
                    int i1 = strSQL.ToLower().IndexOf("select");
                    int i2 = strSQL.ToLower().LastIndexOf("order");


                    strSQL = strSQL.Substring(i1, i2 - 1);
                    sqlCount = "select count(*) as TotalRows " + strSQL.Substring(strSQL.ToLower().LastIndexOf("from"));
                    cmd.CommandText = sqlCount;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        reader.Read();
                        count = reader.GetInt32(0);
                    }
                    reader.Close();
                }

                else
                {
                    sqlCount = "SELECT COUNT(*) as TotalRows " + strSQL.Substring(strSQL.ToLower().LastIndexOf("from"));

                    cmd.CommandText = sqlCount;
                    cmd.Connection.Open();
                    reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        reader.Read();
                        count = reader.GetInt32(0);
                    }

                    reader.Close();
                }
            }
            cn.Close();
            cmd = null;
            return count;
        }
    }
}
