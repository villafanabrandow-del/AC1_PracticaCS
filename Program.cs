using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int pinSecreto = 1234;
            double saldo = 1000.0;
            int intentosRestantes = 3;

            // 1: Control de acceso
            Console.WriteLine("Introduzca su PIN:");
            int pinIngresado = int.Parse(Console.ReadLine());

            while (pinIngresado != pinSecreto && intentosRestantes > 1)
            {
                intentosRestantes--;
                Console.WriteLine($"PIN incorrecto. Le quedan {intentosRestantes} intentos.");
                Console.WriteLine("Introduzca su PIN:");
                pinIngresado = int.Parse(Console.ReadLine());
            }

            if (pinIngresado == pinSecreto)
            {
                Console.WriteLine("PIN correcto. ¡Bienvenido!");

                int opcion = 0;

                // 2: Menú principal (usando do-while)
                do
                {
                    Console.WriteLine("\n=== CAJERO AUTOMÁTICO ===");
                    Console.WriteLine("1. Consultar saldo");
                    Console.WriteLine("2. Ingresar dinero");
                    Console.WriteLine("3. Retirar dinero");
                    Console.WriteLine("4. Simular ahorro mensual");
                    Console.WriteLine("5. Salir");
                    Console.Write("Elige una opción: ");
                    opcion = int.Parse(Console.ReadLine());

                    // 3: Operaciones bancarias y validaciones
                    switch (opcion)
                    {
                        case 1:
                            Console.WriteLine($"Su saldo disponible actual es: {saldo} €");
                            break;

                        case 2:
                            Console.Write("Ingrese la cantidad a depositar: ");
                            double deposito = double.Parse(Console.ReadLine());
                            if (deposito <= 0)
                            {
                                Console.WriteLine("Error: la cantidad debe ser mayor que 0.");
                            }
                            else
                            {
                                saldo += deposito;
                                Console.WriteLine($"Tu saldo actual es: {saldo} €");
                            }
                            break;

                        case 3:
                            Console.Write("Ingrese la cantidad a retirar: ");
                            double retiro = double.Parse(Console.ReadLine());
                            if (retiro <= 0)
                            {
                                Console.WriteLine("Error: la cantidad debe ser mayor que 0.");
                            }
                            else if (retiro > saldo)
                            {
                                Console.WriteLine("Error: saldo insuficiente.");
                            }
                            else
                            {
                                saldo -= retiro;
                                Console.WriteLine($"Tu saldo actual es: {saldo} €");
                            }
                            break;

                        // 4: Simulador de ahorro mensual
                        case 4:
                            Console.Write("¿Cuántos meses quieres simular? ");
                            int meses = int.Parse(Console.ReadLine());
                            Console.Write("¿Cuánta cantidad aportarás cada mes? ");
                            double ahorroMensual = double.Parse(Console.ReadLine());

                            double saldoSimulado = saldo;
                            Console.WriteLine("Simulación de ahorro");
                            for (int i = 1; i <= meses; i++)
                            {
                                saldoSimulado += ahorroMensual;
                                Console.WriteLine($"Mes {i}: {saldoSimulado} €");
                            }
                            break;

                        case 5:
                            Console.WriteLine("Gracias por utilizar el cajero automático. ¡Hasta pronto!");
                            break;

                        default:
                            Console.WriteLine("Opción no válida. Inténtalo de nuevo.");
                            break;
                    }

                } while (opcion != 5);
            }
            else
            {
                Console.WriteLine("Tarjeta bloqueada. Contacte con su banco.");
            }
        }
    }
}
