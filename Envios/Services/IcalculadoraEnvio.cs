using System;
using System.Collections.Generic;
using System.Text;
using Envios.Models;

namespace Envios.Services
{
    public interface IcalculadoraEnvio
    {
        public decimal CalcularCosto(Envio enviar);
    }
}
