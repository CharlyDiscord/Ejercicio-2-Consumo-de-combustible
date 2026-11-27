using System;
using System.Collections.Generic;
using System.Text;

namespace Consumo_de_combustible.Models
{
    public class ConsumoModel
    {
        public double Kilometros { get; set; }
        public double Litros { get; set; }

        public double CalcularRendimiento()
        {
            return Kilometros / Litros;
        }

        public string ObtenerNivel(double rendimiento)
        {
            if (rendimiento < 10)
            {
                return "Bajo";
            }
            else if (rendimiento < 15)
            {
                return "Medio";
            }
            else
            {
                return "Alto";
            }
        }
    }

}
