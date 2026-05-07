using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class TipoMovimientoPago
    {
        public int id_tipo_pago { get; set; }
        public string tipo_movimiento_pago { get; set; }
        public decimal cantidad { get; set; }
        public decimal monto { get; set; }

        public TipoMovimientoPago()
        {
            id_tipo_pago = 0;
            tipo_movimiento_pago = string.Empty;
            cantidad = 0;
            monto = 0;
        }
    }
}
