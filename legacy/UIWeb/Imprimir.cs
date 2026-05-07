using BarControls;
using DAL;
using GoogleCloudPrintApi.Infrastructures;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using System.Web;

namespace UIWeb
{
    public class Imprimir
    {
        public static string printFactura(int idLote, int idFactura, int id_empresa, int id_sucursal)
        {
            try
            {
                LOTE_FACTURA obj = LOTE_FACTURA.getByPk(idLote, id_empresa, id_sucursal);

                VENTAS objFactura = VENTAS.getByPk(obj.ID_FACTURA, id_empresa, id_sucursal);
                List<DETALLE_VTAS> lstDetalle = DETALLE_VTAS.getByVta(objFactura.ID_VENTA, id_empresa, id_sucursal);
                List<PAGOS_X_FACTURA> lstPagos = PAGOS_X_FACTURA.read(obj.ID_FACTURA, id_empresa, id_sucursal);

                if (objFactura.TIPO_COMPROBANTE == 5000 || objFactura.TIPO_COMPROBANTE == 0)
                {
                    Ticket ticket = new Ticket();
                    EMPRESA objEmpresa = EMPRESA.getByPk(1, id_empresa, id_sucursal);
                    ticket.AddHeaderLine(objEmpresa.RAZON_SOCIAL);
                    ticket.AddHeaderLine("");
                    ticket.AddHeaderLine(string.Format("C.U.I.T. Nro.: {0}", objEmpresa.CUIT));
                    ticket.AddHeaderLine(string.Format("Ing. Brutos: {0}", objEmpresa.ING_BRUTOS));
                    ticket.AddHeaderLine(string.Format("Inicio de Actividades: {0}", objEmpresa.INICIO_ACTIVIDADES));
                    ticket.AddHeaderLine(string.Format("IVA {0}", objEmpresa.CONDICION_IVA));
                    ticket.AddSubHeaderLine("A CONSUMIDOR FINAL");
                    ticket.AddSubHeaderLine("Documento no valido como Factura");
                    ticket.AddSubHeaderLine(string.Format("Fecha: {0}", DateTime.Now.ToShortDateString()));
                    ticket.AddSubHeaderLine(string.Format("Hora: {0}", DateTime.Now.ToShortTimeString()));
                    ticket.AddSubHeaderLine(string.Format("Mesa: {0}", objFactura.NUMERO_MESA));
                    foreach (var item in lstDetalle)
                    {
                        ticket.AddItem(item.CANTIDAD.ToString(), item.NOMBRE_PRODUCTO,
                            string.Format("{0:c}", item.IMPORTE * item.CANTIDAD));
                    }
                    ticket.AddTotal("TOTAL: ", string.Format("{0:c}",
                        lstDetalle.Sum(d => d.IMPORTE * d.CANTIDAD)));

                    obj.ESTADO = 1;
                    obj.USUARIO_IMPRIME = idFactura;
                    obj.FECHA_IMPRIME = DateTime.Now;
                    LOTE_FACTURA.update(obj);

                    ticket.PrintTicket(objEmpresa.IMPRESORA);
                }
                else
                {
                    Ticket ticket = new Ticket();
                    EMPRESA objEmpresa = EMPRESA.getByPk(1, id_empresa, id_sucursal);
                    ticket.AddHeaderLine(objEmpresa.RAZON_SOCIAL);
                    ticket.AddHeaderLine("");
                    ticket.AddHeaderLine(string.Format("C.U.I.T. Nro.: {0}", objEmpresa.CUIT));
                    ticket.AddHeaderLine(string.Format("Ing. Brutos: {0}", objEmpresa.ING_BRUTOS));
                    ticket.AddHeaderLine(string.Format("Inicio de Actividades: {0}", objEmpresa.INICIO_ACTIVIDADES));
                    ticket.AddHeaderLine(string.Format("IVA {0}", objEmpresa.CONDICION_IVA));
                    ticket.AddSubHeaderLine("A CONSUMIDOR FINAL");
                    //ticket.AddSubHeaderLine("Documento no valido como Factura");
                    ticket.AddSubHeaderLine(string.Format("Fecha: {0}", DateTime.Now.ToShortDateString()));
                    ticket.AddSubHeaderLine(string.Format("Hora: {0}", DateTime.Now.ToShortTimeString()));
                    ticket.AddSubHeaderLine(string.Format("Mesa: {0}", objFactura.NUMERO_MESA));
                    foreach (var item in lstDetalle)
                    {
                        ticket.AddItem(item.CANTIDAD.ToString(), item.NOMBRE_PRODUCTO,
                            string.Format("{0:c}", item.IMPORTE * item.CANTIDAD));
                    }
                    ticket.AddTotal("TOTAL: ", string.Format("{0:c}",
                        lstDetalle.Sum(d => d.IMPORTE * d.CANTIDAD)));

                    ticket.AddTotal("CAE: ", objFactura.CAE.ToString());
                    ticket.AddTotal("VENC. CAE: ", objFactura.FECHA_FACTURA_AFIP.ToShortDateString());
                    obj.ESTADO = 1;
                    obj.USUARIO_IMPRIME = idFactura;
                    obj.FECHA_IMPRIME = DateTime.Now;
                    LOTE_FACTURA.update(obj);

                    ticket.PrintTicket(objEmpresa.IMPRESORA);
                }
                return "OK";
            }
            catch (Exception ex)
            {


                throw ex;

            }
        }

        public static string printFacturaConDescuento(int idLote, int idFactura, decimal monto_descuento,
            int id_empresa, int id_sucursal)
        //List<DAL.DESCUENTOS> lstDescuento)
        {
            try
            {
                LOTE_FACTURA obj = LOTE_FACTURA.getByPk(idLote, id_empresa, id_sucursal);

                VENTAS objFactura = VENTAS.getByPk(obj.ID_FACTURA, id_empresa, id_sucursal);
                List<DETALLE_VTAS> lstDetalle = DETALLE_VTAS.getByVta(objFactura.ID_VENTA, id_empresa, id_sucursal);
                List<PAGOS_X_FACTURA> lstPagos = PAGOS_X_FACTURA.read(obj.ID_FACTURA, id_empresa, id_sucursal);
                decimal descuento = monto_descuento;
                decimal total = 0;
                decimal total_final = 0;
                //List<DAL.DESCUENTOS> lstItem = lstDescuento;

                if (objFactura.TIPO_COMPROBANTE == 5000 || objFactura.TIPO_COMPROBANTE == 0)
                {
                    Ticket ticket = new Ticket();
                    EMPRESA objEmpresa = EMPRESA.getByPk(1, id_empresa, id_sucursal);
                    ticket.AddHeaderLine(objEmpresa.RAZON_SOCIAL);
                    ticket.AddHeaderLine("");
                    ticket.AddHeaderLine(string.Format("C.U.I.T. Nro.: {0}", objEmpresa.CUIT));
                    ticket.AddHeaderLine(string.Format("Ing. Brutos: {0}", objEmpresa.ING_BRUTOS));
                    ticket.AddHeaderLine(string.Format("Inicio de Actividades: {0}", objEmpresa.INICIO_ACTIVIDADES));
                    ticket.AddHeaderLine(string.Format("IVA {0}", objEmpresa.CONDICION_IVA));
                    ticket.AddSubHeaderLine("A CONSUMIDOR FINAL");
                    ticket.AddSubHeaderLine("Documento no valido como Factura");
                    ticket.AddSubHeaderLine(string.Format("Fecha: {0}", DateTime.Now.ToShortDateString()));
                    ticket.AddSubHeaderLine(string.Format("Hora: {0}", DateTime.Now.ToShortTimeString()));
                    ticket.AddSubHeaderLine(string.Format("Mesa: {0}", objFactura.NUMERO_MESA));
                    foreach (var item in lstDetalle)
                    {
                        ticket.AddItem(item.CANTIDAD.ToString(), item.NOMBRE_PRODUCTO,
                            string.Format("{0:c}", item.IMPORTE * item.CANTIDAD));
                    }
                    ticket.AddTotal("TOTAL: ", string.Format("{0:c}", lstDetalle.Sum(d => d.IMPORTE * d.CANTIDAD)));
                    //ticket.AddTotal("DESCUENTO: ", string.Format("{0:c}",
                    //    lstDescuento.Sum(a => a.montodescuento * -1)));
                    //ticket.AddTotal("TOTAL: ", string.Format("{0:c}",
                    // lstDescuento.Sum(a => a.montofinal)));
                    total = lstDetalle.Sum(d => d.IMPORTE * d.CANTIDAD);
                    ticket.AddTotal("DESCUENTO: ", string.Format("{0:c}", descuento * -1));
                    total_final = total - descuento;
                    ticket.AddTotal("TOTAL: ", string.Format("{0:c}", total_final));
                    obj.ESTADO = 1;
                    obj.USUARIO_IMPRIME = idFactura;
                    obj.FECHA_IMPRIME = DateTime.Now;
                    LOTE_FACTURA.update(obj);

                    ticket.PrintTicket(objEmpresa.IMPRESORA);
                }
                else
                {
                    Ticket ticket = new Ticket();
                    EMPRESA objEmpresa = EMPRESA.getByPk(1, id_empresa, id_sucursal);
                    ticket.AddHeaderLine(objEmpresa.RAZON_SOCIAL);
                    ticket.AddHeaderLine("");
                    ticket.AddHeaderLine(string.Format("C.U.I.T. Nro.: {0}", objEmpresa.CUIT));
                    ticket.AddHeaderLine(string.Format("Ing. Brutos: {0}", objEmpresa.ING_BRUTOS));
                    ticket.AddHeaderLine(string.Format("Inicio de Actividades: {0}", objEmpresa.INICIO_ACTIVIDADES));
                    ticket.AddHeaderLine(string.Format("IVA {0}", objEmpresa.CONDICION_IVA));
                    ticket.AddSubHeaderLine("A CONSUMIDOR FINAL");
                    //ticket.AddSubHeaderLine("Documento no valido como Factura");
                    ticket.AddSubHeaderLine(string.Format("Fecha: {0}", DateTime.Now.ToShortDateString()));
                    ticket.AddSubHeaderLine(string.Format("Hora: {0}", DateTime.Now.ToShortTimeString()));
                    ticket.AddSubHeaderLine(string.Format("Mesa: {0}", objFactura.NUMERO_MESA));
                    foreach (var item in lstDetalle)
                    {
                        ticket.AddItem(item.CANTIDAD.ToString(), item.NOMBRE_PRODUCTO,
                            string.Format("{0:c}", item.IMPORTE * item.CANTIDAD));
                    }
                    ticket.AddTotal("TOTAL: ", string.Format("{0:c}",
                        lstDetalle.Sum(d => d.IMPORTE * d.CANTIDAD)));

                    ticket.AddTotal("CAE: ", objFactura.CAE.ToString());
                    ticket.AddTotal("VENC. CAE: ", objFactura.FECHA_FACTURA_AFIP.ToShortDateString());
                    obj.ESTADO = 1;
                    obj.USUARIO_IMPRIME = idFactura;
                    obj.FECHA_IMPRIME = DateTime.Now;
                    LOTE_FACTURA.update(obj);

                    ticket.PrintTicket(objEmpresa.IMPRESORA);
                }
                return "OK";
            }
            catch (Exception ex)
            {


                throw ex;

            }
        }

        public static string print(int lote, int idUsuario, int id_empresa, int id_sucursal)
        {
            try
            {
                LOTE obj = LOTE.getByPk(lote, id_empresa, id_sucursal);
                DAL.USUARIOS objUsuario = DAL.USUARIOS.getByPk(idUsuario, id_empresa, id_sucursal);
                List<DETALLE_COMANDA> lst = DETALLE_COMANDA.getByLote(lote, id_empresa, id_sucursal);
                COMANDA objComanda = COMANDA.getByPk(obj.ID_COMANDA, id_empresa, id_sucursal);
                List<COCINAS> lstCocinas = COCINAS.read(objUsuario.ID_EMPRESA, objUsuario.ID_SUCURSAL);
                using (TransactionScope scope = new TransactionScope())
                {
                    foreach (var item3 in lstCocinas)
                    {
                        int id = Convert.ToInt32(obj.USUARIO_ENVIA);

                        Ticket ticket = new Ticket();

                        List<DETALLE_COMANDA> lstProductos = lst.FindAll(l => l.ID_COCINA == item3.ID_COCINA);
                        if (lstProductos.Count > 0)
                        {
                            ticket.AddHeaderLine("===================================");
                            ticket.AddHeaderLine("SimpleResto");
                            ticket.AddHeaderLine("===================================");

                            ticket.AddHeaderLine("");
                            ticket.AddHeaderLine(string.Format("{0}", item3.DESCRIPCION.ToUpper()));
                            ticket.AddHeaderLine("");
                            ticket.AddHeaderLine(string.Format("MESA: {0}", obj.NRO_MESA));
                            ticket.AddHeaderLine(string.Format("SALON: {0}", obj.NOMBRE_SALON));
                            ticket.AddHeaderLine(string.Format("CAMARERO: {0}", obj.NOMBRE_USUARIO_ENVIA));
                            ticket.AddHeaderLine("===================================");
                            ticket.AddHeaderLine(DateTime.Now.ToShortDateString() + " " + DateTime.Now.ToShortTimeString());
                            ticket.AddHeaderLine("===================================");
                            ticket.AddHeaderLine("");
                            ticket.AddHeaderLine((string.Format("COMANDA: {0}", obj.ID_COMANDA)));
                            ticket.AddHeaderLine("");
                            foreach (var item in lstProductos)
                            {
                                if (item.ESTADO == 1)
                                {
                                    DETALLE_COMANDA.updateEstado(item.ID, 2, id_empresa, id_sucursal);

                                    if (item.ANULADO)
                                    {
                                        ticket.AddHeaderLine("CANCELA COMANDA");
                                    }
                                    ticket.AddHeaderLine(string.Format("* {0}", item.NOMBRE_PRODUCTO));
                                    List<TAGS_X_COMANDA> lstTag = TAGS_X_COMANDA.read(item.ID, id_empresa, id_sucursal);
                                    string tags = string.Empty;
                                    foreach (var item2 in lstTag)
                                    {
                                        tags += string.Format("{0} - ", item2.TAGS);
                                    }
                                    if (tags.Length > 0)
                                    {
                                        tags = tags.Substring(0, tags.Length - 2);
                                    }
                                    if (tags.Length > 0)
                                    {
                                        ticket.AddHeaderLine(string.Format("   ({0})", tags.ToLower().Trim()));
                                    }
                                    if (item.OBS != string.Empty)
                                    {
                                        ticket.AddHeaderLine(string.Format("   ({0})", item.OBS.ToLower().Trim()));
                                    }
                                    ticket.AddHeaderLine("            ---------            ");
                                }
                            }

                            LOTE objLot = new LOTE();
                            objLot.ID = obj.ID;
                            objLot.ESTADO = 1;
                            objLot.USUARIO_IMPRIME = idUsuario;
                            objLot.ID_EMPRESA = id_empresa;
                            objLot.ID_SUCURSAL = id_sucursal;
                            LOTE.updateEstado(objLot);
                            //CAMBIO A COMANDA ELECTRONICA
                            if (lst.Count > 0)
                                ticket.PrintTicket(item3.COMANDERA); //Nombre de la impresora de tickets

                        }
                    }

                    scope.Complete();
                }
                return "OK";
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


    }
}