using Consumo_de_combustible.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;

namespace Consumo_de_combustible.ViewModels
{
    public class ConsumoViewModel : INotifyPropertyChanged
    {
        private string kilometros;
        private string litros;
        private string rendimiento;
        private string nivel;
        private string mensaje;

        public string Kilometros
        {
            get { return kilometros; }
            set
            {
                kilometros = value;
                OnPropertyChanged();
            }
        }

        public string Litros
        {
            get { return litros; }
            set
            {
                litros = value;
                OnPropertyChanged();
            }
        }

        public string Rendimiento
        {
            get { return rendimiento; }
            set
            {
                rendimiento = value;
                OnPropertyChanged();
            }
        }

        public string Nivel
        {
            get { return nivel; }
            set
            {
                nivel = value;
                OnPropertyChanged();
            }
        }

        public string Mensaje
        {
            get { return mensaje; }
            set
            {
                mensaje = value;
                OnPropertyChanged();
            }
        }

        public ICommand CalcularCommand { get; }

        public ConsumoViewModel()
        {
            kilometros = "";
            litros = "";
            rendimiento = "";
            nivel = "";
            mensaje = "";

            CalcularCommand = new Command(Calcular);
        }

        private void Calcular()
        {
            Rendimiento = "";
            Nivel = "";
            Mensaje = "";

            if (string.IsNullOrWhiteSpace(Kilometros) ||
                string.IsNullOrWhiteSpace(Litros))
            {
                Mensaje = "Completa ambos campos.";
                return;
            }

            double km, lt;

            bool kilometrosValidos = double.TryParse(
                Kilometros,
                System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture,
                out km);

            bool litrosValidos = double.TryParse(
                Litros,
                System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture,
                out lt);

            if (!kilometrosValidos || !litrosValidos)
            {
                Mensaje = "Ingresa valores numéricos válidos.";
                return;
            }

            if (km <= 0 || lt <= 0)
            {
                Mensaje = "Los valores deben ser mayores que cero.";
                return;
            }

            ConsumoModel modelo = new ConsumoModel();

            modelo.Kilometros = km;
            modelo.Litros = lt;

            double resultado = modelo.CalcularRendimiento();

            Nivel = modelo.ObtenerNivel(resultado);

            Rendimiento = resultado.ToString(
                "F2",
                System.Globalization.CultureInfo.InvariantCulture
            ) + " km/L";
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string nombre = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(nombre));
        }
    }
}
