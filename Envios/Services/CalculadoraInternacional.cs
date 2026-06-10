using System;
using System.Collections.Generic;
using System.Text;
using Envios.Models;    

namespace Envios.Services
{
    public class CalculadoraInternacional : Envio, IcalculadoraEnvio
    {
        
        public decimal CalcularCosto(Envio envio)
        {
            return envio.peso * 350;
        }

    }
}
