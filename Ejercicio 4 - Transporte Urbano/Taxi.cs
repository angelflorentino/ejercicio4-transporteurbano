using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio_4___Transporte_Urbano
{
    public class Taxi : Vehiculo
    {
        private double tarifaBase;
        public Taxi(string placa, int capacidad, int velocidadMaxima, int kilometrosRecorridos, double tarifaBase, double tarifaPorKm) : base(placa, capacidad, velocidadMaxima, kilometrosRecorridos, tarifaPorKm)
        {
            this.TarifaBase = tarifaBase;
        }

        public double TarifaBase
        {
            get { return tarifaBase; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("La tarifa base no puede ser negativa.");
                }
                else
                {
                    tarifaBase = value;
                }
            }
        }

        public override double costoViaje()
        {
            return this.TarifaBase + (this.TarifaPorKm * this.KilometrosRecorridos);
        }

        public override string mostrarInformacion()
        {
            return $"Tipo de vehículo: Taxi" +
                $"\nPlaca: {this.Placa}" +
                $"\nCapacidad de pasajeros: {this.Capacidad}" +
                $"\nVelocidad Máxima: {this.VelocidadMaxima}" +
                $"\nKilometros Recorridos: {this.KilometrosRecorridos}" +
                $"\nTarifa Base: {this.TarifaBase:C}" +
                $"\nTarifa por kilómetro: {this.TarifaPorKm:C}" +
                $"\nTotal viaje: {costoViaje():C}";
        }
    }
}
