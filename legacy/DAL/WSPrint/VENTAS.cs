using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DAL.WSPrint
{
    public class VENTAS:DALBase
    {
        public int ID_VENTA { get; set; }
        public DateTime FECHA_VENTA { get; set; }

        public int ID_CAMARERO { get; set; }
        public string CAMARERO { get; set; }
        public int ID_CLIENTE { get; set; }
        public string CLIENTE { get; set; }
        public int ID_MESA { get; set; }
        public string MESA { get; set; }
        public int ID_ESTADO_MESA { get; set; }
        public string ESTADO_MESA { get; set; }
        public string COMENTARIO { get; set; }
        public int CANT_PERSONA { get; set; }
        public decimal IMPORTE_TOTAL { get; set; }
        public int ID_TURNO { get; set; }
        public string TURNO { get; set; }
        public int ID_TIPO_VTA { get; set; }
        public string TIPO_VTA { get; set; }
        public int NUMERO_MESA { get; set; }
        public int ID_COMANDA { get; set; }

        public bool PAGADO { get; set; }

        public Int64 CAE { get; set; }
        public int PTO_VTA { get; set; }
        public Int64 NRO_COMP { get; set; }
        public DateTime FECHA_FACTURA_AFIP { get; set; }
        public Int64 CUIT_CLIENTE { get; set; }
        public int TIPO_COMPROBANTE { get; set; }

        //ANULA
        public DateTime FECHA_ANULA { get; set; }
        public int TIPO_COMPROBANTE_ANULA { get; set; }
        public Int64 CAE_ANULA { get; set; }
        public int PTO_VTA_ANULA { get; set; }
        public Int64 NRO_COMP_ANULA { get; set; }
        public int USUARIO_ANULA { get; set; }
        public int USUARIO_FACTURA { get; set; }

        public VENTAS()
        {
            ID_VENTA = 0;
            FECHA_VENTA = DateTime.Now;
            ID_CAMARERO = 0;
            ID_CLIENTE = 0;
            ID_MESA = 0;
            ID_ESTADO_MESA = 0;
            COMENTARIO = string.Empty;
            CANT_PERSONA = 0;
            IMPORTE_TOTAL = 0;
            NUMERO_MESA = 0;
            ID_COMANDA = 0;

            PAGADO = false;
            CAE = 0;
            PTO_VTA = 0;
            NRO_COMP = 0;
            FECHA_FACTURA_AFIP = DateTime.Now;
            CUIT_CLIENTE = 0;
            TIPO_COMPROBANTE = 0;

            //ANULA
            FECHA_ANULA = DateTime.Now;
            TIPO_COMPROBANTE_ANULA = 0;
            CAE_ANULA = 0;
            PTO_VTA_ANULA = 0;
            NRO_COMP_ANULA = 0;
            USUARIO_ANULA = 0;
            USUARIO_FACTURA = 0;
        }
        public static VENTAS getByPk(int pk)
        {
            try
            {
                VENTAS obj = null; ;
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT A.*, B.NUMERO_MESA FROM VENTAS A");
                sql.AppendLine("INNER JOIN MESAS B ON A.ID_MESA = B.ID_MESA");
                sql.AppendLine("WHERE ID_VENTA = @ID_VENTA");

                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql.ToString();
                    cmd.Parameters.AddWithValue("@ID_VENTA", pk);
                    cmd.Connection.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        int ID_VENTA = dr.GetOrdinal("ID_VENTA");
                        int FECHA_VENTA = dr.GetOrdinal("FECHA_VENTA");
                        int ID_TIPO_VTA = dr.GetOrdinal("ID_TIPO_VTA");
                        int ID_CAMARERO = dr.GetOrdinal("ID_CAMARERO");
                        int ID_CLIENTE = dr.GetOrdinal("ID_CLIENTE");
                        int ID_TURNO = dr.GetOrdinal("ID_TURNO");
                        int COMENTARIO = dr.GetOrdinal("COMENTARIO");
                        int IMPORTE_TOTAL = dr.GetOrdinal("IMPORTE_TOTAL");
                        int ID_COMANDA = dr.GetOrdinal("ID_COMANDA");
                        int ID_MESA = dr.GetOrdinal("ID_MESA");

                        int PAGADO = dr.GetOrdinal("PAGADO");
                        int CAE = dr.GetOrdinal("CAE");
                        int PTO_VTA = dr.GetOrdinal("PTO_VTA");
                        int NRO_COMP = dr.GetOrdinal("NRO_COMP");
                        int FECHA_FACTURA_AFIP = dr.GetOrdinal("FECHA_FACTURA_AFIP");
                        int CUIT_CLIENTE = dr.GetOrdinal("CUIT_CLIENTE");
                        int TIPO_COMPROBANTE = dr.GetOrdinal("TIPO_COMPROBANTE");

                        //ANULA
                        int FECHA_ANULA = dr.GetOrdinal("FECHA_ANULA");
                        int TIPO_COMPROBANTE_ANULA = dr.GetOrdinal("TIPO_COMPROBANTE_ANULA");
                        int CAE_ANULA = dr.GetOrdinal("CAE_ANULA");
                        int PTO_VTA_ANULA = dr.GetOrdinal("PTO_VTA_ANULA");
                        int NRO_COMP_ANULA = dr.GetOrdinal("NRO_COMP_ANULA");
                        int USUARIO_ANULA = dr.GetOrdinal("USUARIO_ANULA");
                        int USUARIO_FACTURA = dr.GetOrdinal("USUARIO_FACTURA");

                        int NUMERO_MESA = dr.GetOrdinal("NUMERO_MESA");

                        while (dr.Read())
                        {
                            obj = new VENTAS();
                            if (!dr.IsDBNull(ID_VENTA)) { obj.ID_VENTA = dr.GetInt32(ID_VENTA); }
                            if (!dr.IsDBNull(FECHA_VENTA)) { obj.FECHA_VENTA = dr.GetDateTime(FECHA_VENTA); }
                            if (!dr.IsDBNull(ID_TIPO_VTA)) { obj.ID_TIPO_VTA = dr.GetInt32(ID_TIPO_VTA); }
                            if (!dr.IsDBNull(ID_CAMARERO)) { obj.ID_CAMARERO = dr.GetInt32(ID_CAMARERO); }
                            if (!dr.IsDBNull(ID_CLIENTE)) { obj.ID_CLIENTE = dr.GetInt32(ID_CLIENTE); }
                            if (!dr.IsDBNull(ID_TURNO)) { obj.ID_TURNO = dr.GetInt32(ID_TURNO); }
                            if (!dr.IsDBNull(COMENTARIO)) { obj.COMENTARIO = dr.GetString(COMENTARIO); }
                            if (!dr.IsDBNull(IMPORTE_TOTAL)) { obj.IMPORTE_TOTAL = dr.GetDecimal(IMPORTE_TOTAL); }
                            if (!dr.IsDBNull(ID_COMANDA)) { obj.ID_COMANDA = dr.GetInt32(ID_COMANDA); }
                            if (!dr.IsDBNull(ID_MESA)) { obj.ID_MESA = dr.GetInt32(ID_MESA); }

                            if (!dr.IsDBNull(PAGADO)) { obj.PAGADO = dr.GetBoolean(PAGADO); }
                            if (!dr.IsDBNull(CAE)) { obj.CAE = dr.GetInt64(CAE); }
                            if (!dr.IsDBNull(PTO_VTA)) { obj.PTO_VTA = dr.GetInt32(PTO_VTA); }
                            if (!dr.IsDBNull(NRO_COMP)) { obj.NRO_COMP = dr.GetInt64(NRO_COMP); }
                            if (!dr.IsDBNull(FECHA_FACTURA_AFIP)) { obj.FECHA_FACTURA_AFIP = dr.GetDateTime(FECHA_FACTURA_AFIP); }
                            if (!dr.IsDBNull(CUIT_CLIENTE)) { obj.CUIT_CLIENTE = dr.GetInt64(CUIT_CLIENTE); }
                            if (!dr.IsDBNull(TIPO_COMPROBANTE)) { obj.TIPO_COMPROBANTE = dr.GetInt32(TIPO_COMPROBANTE); }

                            //ANULA
                            if (!dr.IsDBNull(FECHA_ANULA)) { obj.FECHA_ANULA = dr.GetDateTime(FECHA_ANULA); }
                            if (!dr.IsDBNull(TIPO_COMPROBANTE_ANULA)) { obj.TIPO_COMPROBANTE_ANULA = dr.GetInt32(TIPO_COMPROBANTE_ANULA); }
                            if (!dr.IsDBNull(CAE_ANULA)) { obj.CAE_ANULA = dr.GetInt64(CAE_ANULA); }
                            if (!dr.IsDBNull(PTO_VTA_ANULA)) { obj.PTO_VTA_ANULA = dr.GetInt32(PTO_VTA_ANULA); }
                            if (!dr.IsDBNull(NRO_COMP_ANULA)) { obj.NRO_COMP_ANULA = dr.GetInt64(NRO_COMP_ANULA); }
                            if (!dr.IsDBNull(USUARIO_ANULA)) { obj.USUARIO_ANULA = dr.GetInt32(USUARIO_ANULA); }
                            if (!dr.IsDBNull(USUARIO_FACTURA)) { obj.USUARIO_FACTURA = dr.GetInt32(USUARIO_FACTURA); }

                            if (!dr.IsDBNull(NUMERO_MESA)) { obj.NUMERO_MESA = dr.GetInt32(NUMERO_MESA); }
                        }
                    }
                }
                return obj;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
