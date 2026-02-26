// See https://aka.ms/new-console-template for more information


namespace Ejercicio_4___Transporte_Urbano
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("20241900213 Angel Florentino");

            // Taxi
            Taxi taxi = new Taxi("ABCD", 4, 90, 0, 50, 17);

            Console.WriteLine("--- Información del Taxi viaje 1 ---");
            taxi.recorrerKilometros(15);
            Console.WriteLine(taxi.mostrarInformacion());

            // Reinicio de kilometros del taxi.

            taxi.KilometrosRecorridos = 0;
            Console.WriteLine("--- Información del Taxi viaje 2 ---");
            taxi.recorrerKilometros(30);
            Console.WriteLine(taxi.mostrarInformacion());


            // Bicicleta Eléctrica
            BicicletaElectrica bici = new BicicletaElectrica("EFGH", 1, 25, 0, 10);

            Console.WriteLine("\n--- Información de la Bicicleta Eléctrica viaje 1 ---");
            bici.recorrerKilometros(10);
            Console.WriteLine(bici.mostrarInformacion());

            // Reinicio de kilometros de la bicicleta.

            Console.WriteLine("--- Información de la Bicicleta Eléctrica viaje 2 ---");
            bici.KilometrosRecorridos = 0;
            bici.recorrerKilometros(20);
            Console.WriteLine(bici.mostrarInformacion());


            // Bus Urbano
            BusUrbano bus = new BusUrbano("IJKL", 40, 60, 0, 100);

            Console.WriteLine("\n--- Información del Bus Urbano viaje 1 ---");
            bus.recorrerKilometros(25);
            Console.WriteLine(bus.mostrarInformacion());

            // Reinicio de kilometros del bus.

            Console.WriteLine("--- Información del Bus Urbano viaje 2 ---");
            bus.KilometrosRecorridos = 0;
            bus.recorrerKilometros(50);
            Console.WriteLine(bus.mostrarInformacion());

        }
    }

}

