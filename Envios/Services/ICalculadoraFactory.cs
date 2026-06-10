using Envios.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Envios.Services
{
    public interface ICalculadoraFactory
    {
        IcalculadoraEnvio ObtenerCalculadora(TipoEnvio tipo);
    }
}
