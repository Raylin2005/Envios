using Envios.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Envios.Services
{
    public class CalculadoraFactory : ICalculadoraFactory
    {
        public IcalculadoraEnvio ObtenerCalculadora(TipoEnvio tipo)
        {
            return tipo switch
            {
                TipoEnvio.Nacional => new CalculadoraNacional(),
                TipoEnvio.Internacional => new CalculadoraInternacional(),
                TipoEnvio.Express => new CalculadoraExpress(),
                _ => throw new Exception("Tipo inválido")
            };
        }
    }
}
