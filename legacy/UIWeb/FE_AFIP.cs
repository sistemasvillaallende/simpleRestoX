using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using UIWeb.FE;

namespace UIWeb
{
    public class FE_AFIP
    {
        private static FE.Service fe = new FE.Service();

        public static FE.DummyResponse dummy()
        {
            return fe.FEDummy();
        }
        public static FE.CbteTipoResponse GetTipoComprobante(string path)
        {
            return fe.FEParamGetTiposCbte(LoginAfip.ObtenerLoginTicketResponse(path));
        }
        public static FE.FETributoResponse GetTtipoTribbuto(string path)
        {
            return fe.FEParamGetTiposTributos(LoginAfip.ObtenerLoginTicketResponse(path));
        }
        public static FE.FEPtoVentaResponse GetPtoVta(string path)
        {
            return fe.FEParamGetPtosVenta(LoginAfip.ObtenerLoginTicketResponse(path));
        }
        public static FE.ConceptoTipoResponse GetTipoConceptos(string path)
        {
            return fe.FEParamGetTiposConcepto(LoginAfip.ObtenerLoginTicketResponse(path));
        }
        public static FE.DocTipoResponse GetTiposDoc(string path)
        {
            return fe.FEParamGetTiposDoc(LoginAfip.ObtenerLoginTicketResponse(path));
        }
        public static FE.IvaTipoResponse GetTiposIva(string path)
        {
            return fe.FEParamGetTiposIva(LoginAfip.ObtenerLoginTicketResponse(path));
        }
        public static int GetNroComprobante(int ptoVta, int cbteTipo, string path)
        {
            FEAuthRequest aut = LoginAfip.ObtenerLoginTicketResponse(path);
            FERecuperaLastCbteResponse ultimo = fe.FECompUltimoAutorizado(aut, ptoVta, cbteTipo);
            return ultimo.CbteNro;
        }
        public static FECompConsultaResponse ConsultaComprobante(int CbteTipo, int PtoVta, int NroComp,
            string path)
        {
            FECompConsultaReq comp = new FECompConsultaReq();
            comp.CbteNro = NroComp;
            comp.CbteTipo = CbteTipo;
            comp.PtoVta = PtoVta;

            return fe.FECompConsultar(LoginAfip.ObtenerLoginTicketResponse(path), comp);
        }
        public static FE.FECAEResponse AutorizaCAE_A_B(int PtoVta, int Concepto,
            int DocTipo, Int64 DocNro, double impTotal, AlicIva[] lstIva, double impNeto, int tipoComp,
            string path)
        {
            FECAERequest req = new FECAERequest();
            FECAECabRequest cab = new FECAECabRequest();
            FECAEDetRequest det = new FECAEDetRequest();

            //---------------------------------------------------------------------------------------------------------------------
            cab.CantReg = 1;
            cab.CbteTipo = tipoComp;
            cab.PtoVta = PtoVta;
            req.FeCabReq = cab;
            //---------------------------------------------------------------------------------------------------------------------

            //---------------------------------------------------------------------------------------------------------------------
            /*Concepto del Comprobante. Valores permitidos: 1 Productos 2 Servicios 3 Productos y Servicios*/
            det.Concepto = Concepto;
            det.DocTipo = DocTipo;
            det.DocNro = DocNro;
            det.CbteDesde = GetNroComprobante(PtoVta, tipoComp, path) + 1;
            det.CbteHasta = det.CbteDesde;
            det.CbteFch = string.Format("{0}{1}{2}", DateTime.Now.Year,
                DateTime.Now.Month.ToString().PadLeft(2, Convert.ToChar("0")),
                DateTime.Now.Day.ToString().PadLeft(2, Convert.ToChar("0")));

            det.ImpTotal = impTotal;
            det.ImpNeto = impNeto;

            det.ImpTotConc = 0;


            det.ImpOpEx = 0;

            det.MonId = "PES";
            det.MonCotiz = 1;

            det.Iva = lstIva;
            foreach (var item in lstIva)
            {
                det.ImpIVA += item.Importe;
            }
            det.Iva = lstIva;
            
            req.FeDetReq = new FECAEDetRequest[1];

            FE.Service fe = new Service();

            req.FeDetReq[0] = det;
            return fe.FECAESolicitar(LoginAfip.ObtenerLoginTicketResponse(path), req);

        }

        public static FE.FECAEResponse NotaCredito_A_B(int PtoVta, int Concepto,
            int DocTipo, Int64 DocNro, double impTotal, AlicIva[] lstIva, double impNeto, int tipoComp,
            FE.CbteAsoc factAnular, string path)
        {
            FECAERequest req = new FECAERequest();
            FECAECabRequest cab = new FECAECabRequest();
            FECAEDetRequest det = new FECAEDetRequest();

            //---------------------------------------------------------------------------------------------------------------------
            cab.CantReg = 1;
            cab.CbteTipo = tipoComp;
            cab.PtoVta = PtoVta;

            req.FeCabReq = cab;
            //---------------------------------------------------------------------------------------------------------------------

            //---------------------------------------------------------------------------------------------------------------------
            /*Concepto del Comprobante. Valores permitidos: 1 Productos 2 Servicios 3 Productos y Servicios*/
            det.Concepto = Concepto;
            det.DocTipo = DocTipo;
            det.DocNro = DocNro;
            det.CbteDesde = GetNroComprobante(PtoVta, tipoComp, path) + 1;
            det.CbteHasta = det.CbteDesde;
            det.CbteFch = string.Format("{0}{1}{2}", DateTime.Now.Year,
                DateTime.Now.Month.ToString().PadLeft(2, Convert.ToChar("0")),
                DateTime.Now.Day.ToString().PadLeft(2, Convert.ToChar("0")));

            det.ImpTotal = impTotal;
            det.ImpNeto = impNeto;

            det.ImpTotConc = 0;


            det.ImpOpEx = 0;

            det.MonId = "PES";
            det.MonCotiz = 1;

            det.Iva = lstIva;
            foreach (var item in lstIva)
            {
                det.ImpIVA += item.Importe;
            }
            det.Iva = lstIva;

            req.FeDetReq = new FECAEDetRequest[1];

            FE.Service fe = new Service();
            FE.CbteAsoc cbteAsoc = new CbteAsoc();

            req.FeDetReq[0] = det;

            FE.FECAEResponse respuesta = fe.FECAESolicitar(LoginAfip.ObtenerLoginTicketResponse(path), req);
            return respuesta;

        }
    }
}