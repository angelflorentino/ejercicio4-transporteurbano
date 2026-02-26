using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio_4___Transporte_Urbano
{
    public class BicicletaElectrica : Vehiculo
    {

        public BicicletaElectrica(string placa, int capacidad, int velocidadMaxima, int kilometrosRecorridos, double tarifaPorKm) : base(placa, capacidad, velocidadMaxima, kilometrosRecorridos, tarifaPorKm)
        {
        }
        public override double costoViaje()
        {
            return this.KilometrosRecorridos * this.TarifaPorKm;
        }
        public override string mostrarInformacion()
        {
            return $"Tipo de vehículo: Bicicleta Eléctrica" +
                $"\nPlaca: {this.Placa}" +
                $"\nCapacidad de pasajeros: {this.Capacidad}" +
                $"\nVelocidad Máxima: {this.VelocidadMaxima}" +
                $"\nKilometros Recorridos: {this.KilometrosRecorridos}" +
                $"\nTarifa por kilometro: {this.TarifaPorKm}" +
                $"\nTotal viaje: {costoViaje():C}";
        }

    }
}
