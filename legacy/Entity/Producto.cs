using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class Producto
    {
       
        public string producto { get; set; }
        public int cantidad { get; set; }
        public decimal total { get; set; }
     
        public Producto()
        {
            producto = string.Empty;
            cantidad = 0;
            total = 0;
        }
    }
}
