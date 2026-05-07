using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class InformeProducto
    {
        public int id_producto { get; set; }
        public string fecha_venta { get; set; }
        public int id_venta { get; set; }
        public string camarero { get; set; }
        public string categoria { get; set; }
        public string producto { get; set; }
        public decimal importe { get; set; }
        public int cantidad { get; set; }
        public decimal importe_total { get; set; }


        public InformeProducto()
        {
            id_producto = 0;
            fecha_venta = string.Empty;
            id_venta = 0;
            camarero = string.Empty;
            categoria = string.Empty;
            producto = string.Empty;
            importe = 0;
            cantidad = 0;
            importe_total = 0;

        }
    }
}
