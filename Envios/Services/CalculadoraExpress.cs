using Envios.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Envios.Services
{
    public class CalculadoraExpress : Envio, IcalculadoraEnvio
    {

        public decimal CalcularCosto(Envio envio)
        {
            return envio.peso * 300;
        }

    }
}
