using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace UIWeb.Back
{
    public class Estilos
    {
        public string nombre { get; set; }
        public string valor { get; set; }

        public Estilos(string nombre, string valor)
        {
            this.nombre = nombre;
            this.valor = valor;
        }
        public Estilos()
        {
            this.nombre = string.Empty;
            this.valor = string.Empty;
        }
    }
}