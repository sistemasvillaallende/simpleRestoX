using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
  public class Resultado
  {
    public decimal cantidad { get; set; }
    public decimal importe { get; set; }

    public Resultado()
    {
      cantidad = 0;
      importe = 0;
    }

  }


}
