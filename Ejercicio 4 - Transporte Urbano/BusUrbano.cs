using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio_4___Transporte_Urbano
{
    public class BusUrbano : Vehiculo
    {
        public BusUrbano(string placa, int capacidad, int velocidadMaxima, int kilometrosRecorridos, double tarifaPorkm) : base(placa, capacidad, velocidadMaxima, kilometrosRecorridos, tarifaPorkm)
        {
            
        }

        public override double costoViaje()
        {
            return this.KilometrosRecorridos * this.TarifaPorKm;
        }

        public override string mostrarInformacion()
        {
            return $"Tipo de vehículo: Bus Urbano" +
                $"\nPlaca: {this.Placa}" +
                $"\nCapacidad de pasajeros: {this.Capacidad}" +
                $"\nVelocidad Máxima: {this.VelocidadMaxima}" +
                $"\nKilometros Recorridos: {this.KilometrosRecorridos}" +
                $"\nTarifa por kilometro: {this.TarifaPorKm:C}" +
                $"\nTotal del viaje: {this.costoViaje():C}";
        }

        
    }
}
