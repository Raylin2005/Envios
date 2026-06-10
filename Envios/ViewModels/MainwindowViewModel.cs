using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Envios.Models;
using Envios.Services;
using System.Linq;


namespace Envios.ViewModels
{
    public partial class MainwindowViewModel : ObservableObject
    {
        [ObservableProperty]
        private decimal peso;

        [ObservableProperty]
        private TipoEnvio tipoSeleccionado;

        [ObservableProperty]
        private string costoResultado;


        public List<TipoEnvio> TiposEnvio { get; } =
      Enum.GetValues(typeof(TipoEnvio)).Cast<TipoEnvio>().ToList();


        private readonly ICalculadoraFactory factory;

        public MainwindowViewModel()
        {
            factory = new CalculadoraFactory();
        }


        [RelayCommand]
        public void Calcular()
        {
            Envio envio = new Envio();
            envio.peso = Peso;
            envio.Tipo = TipoSeleccionado;


            IcalculadoraEnvio calculadora =
         factory.ObtenerCalculadora(envio.Tipo);

            CostoResultado = calculadora.CalcularCosto(envio).ToString();
        }
    }
    }

