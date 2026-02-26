using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Ejercicio_4___Transporte_Urbano
{
    public abstract class Vehiculo
    {
        private string placa;
        private int capacidad;
        private int velocidadMaxima;
        private int kilometrosRecorridos;
        // Agregué este atributo para almacenar la tarifa por kilómetro, ya que es necesario para calcular el costo del viaje en todos los vehículos.
        private double tarifaPorKm;

        // Constructor
        public Vehiculo(string placa, int capacidad, int velocidadMaxima, int kilometrosRecorridos, double tarifaPorKm)
        {
            this.Placa = placa;
            this.Capacidad = capacidad;
            this.VelocidadMaxima = velocidadMaxima;
            this.KilometrosRecorridos = kilometrosRecorridos;
            this.tarifaPorKm = tarifaPorKm;
        }

        // Getters y setters

        public string Placa
        {
            get { return placa; }
            set 
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("La placa no puede estar vacía.");
                }
                else
                {
                    placa = value;
                }
            }
        }

        public int Capacidad
        {
            get { return capacidad; }
            set 
            { 
                if (value < 0)
                {
                    throw new ArgumentException("La capacidad no puede ser negativa.");
                }
                else {
                    capacidad = value;
                }
            }
        }

        public int VelocidadMaxima
        {
            get { return velocidadMaxima; }
            set 
            { 
                if (value < 0)
                {
                    throw new ArgumentException("La velocidad máxima no puede ser negativa.");
                }
                else
                {
                    velocidadMaxima = value;
                }
            }
        }

        public int KilometrosRecorridos
        {
            get { return kilometrosRecorridos; }
            set 
            { 
                if (value < 0)
                {
                    throw new ArgumentException("Los kilómetros recorridos no pueden ser negativos.");
                }
                else
                {
                    kilometrosRecorridos = value;
                }
            }
        }

        public double TarifaPorKm
        {
            get { return tarifaPorKm; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("La tarifa por kilómetro no puede ser negativa.");
                }
                else
                {
                    tarifaPorKm = value;
                }
            }
        }


        public abstract double costoViaje();

        public abstract String mostrarInformacion();

        public void recorrerKilometros(double distancia)
        {
            if (distancia < 0)
            {
                throw new ArgumentException("La distancia no puede ser negativa.");
            }
            else
            {
                this.KilometrosRecorridos += (int)distancia;
                Console.WriteLine($"Se recorrieron: {distancia} kilometros");
            }
        }

    }
}
