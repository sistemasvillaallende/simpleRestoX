using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class InformeVenta
    {
        public string fecha { get; set; }
        public string turno { get; set; }
        public string cajero { get; set; }
        public string camarero { get; set; }
        public string numero_mesa { get; set; }
        public int id_venta { get; set; }
        public string nro_factura { get; set; }
        public decimal importe_total { get; set; }
        public string mediosdepago { get; set; }

        public InformeVenta()
        {
            fecha = string.Empty;
            turno = string.Empty;
            cajero = string.Empty;
            camarero = string.Empty;
            numero_mesa = string.Empty; 
            id_venta = 0;
            nro_factura = string.Empty;
            importe_total = 0;
            mediosdepago = string.Empty;
        }


    }
}
