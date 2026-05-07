using System;
using System.Collections.Generic;
using System.Text;
using AFIP.FE;

namespace AFIP
{
    public class FE_AFIP
    {
        private static FE.Service fe = new FE.Service();

        public static FE.DummyResponse dummy()
        {
            return fe.FEDummy();
        }
        public static FE.CbteTipoResponse GetTipoComprobante()
        {
            return fe.FEParamGetTiposCbte(LogIn.ObtenerLoginTicketResponse());
        }
        public static FE.FETributoResponse GetTtipoTribbuto()
        {
            return fe.FEParamGetTiposTributos(LogIn.ObtenerLoginTicketResponse());
        }
        public static FE.FEPtoVentaResponse GetPtoVta()
        {
            return fe.FEParamGetPtosVenta(LogIn.ObtenerLoginTicketResponse());
        }
        public static FE.ConceptoTipoResponse GetTipoConceptos()
        {
            return fe.FEParamGetTiposConcepto(LogIn.ObtenerLoginTicketResponse());
        }
        public static FE.DocTipoResponse GetTiposDoc()
        {
            return fe.FEParamGetTiposDoc(LogIn.ObtenerLoginTicketResponse());
        }
        public static FE.IvaTipoResponse GetTiposIva()
        {
            return fe.FEParamGetTiposIva(LogIn.ObtenerLoginTicketResponse());
        }
        public static int GetNroComprobante(int ptoVta, int cbteTipo)
        {
            FEAuthRequest aut = LogIn.ObtenerLoginTicketResponse();
            FERecuperaLastCbteResponse ultimo = fe.FECompUltimoAutorizado(aut, ptoVta, cbteTipo);
            return ultimo.CbteNro;
        }
        public static FECompConsultaResponse ConsultaComprobante(int CbteTipo, int PtoVta, int NroComp)
        {
            FECompConsultaReq comp = new FECompConsultaReq();
            comp.CbteNro = NroComp;
            comp.CbteTipo = CbteTipo;
            comp.PtoVta = PtoVta;
          
            return fe.FECompConsultar(LogIn.ObtenerLoginTicketResponse(), comp);
        }
        public static FE.FECAEResponse AutorizaCAE_A_B(int PtoVta, int Concepto,
            int DocTipo, Int64 DocNro, double impTotal, AlicIva[] lstIva, double impNeto, int tipoComp)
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
            det.CbteDesde = GetNroComprobante(PtoVta, tipoComp) + 1;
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
            return fe.FECAESolicitar(LogIn.ObtenerLoginTicketResponse(), req);

        }

        public static FE.FECAEResponse NotaCredito_A_B(int PtoVta, int Concepto,
            int DocTipo, Int64 DocNro, double impTotal, AlicIva[] lstIva, double impNeto, int tipoComp,
            FE.CbteAsoc factAnular)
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
            det.CbteDesde = GetNroComprobante(PtoVta, tipoComp) + 1;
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

            FE.FECAEResponse respuesta = fe.FECAESolicitar(LogIn.ObtenerLoginTicketResponse(), req);
            return respuesta;

        }
    }
}
