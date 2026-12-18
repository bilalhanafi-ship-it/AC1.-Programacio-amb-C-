using System;

namespace CajeroAutomatico
{
    class Program
    {
        static void Main(string[] args)
        {
            // ===== Datos iniciales =====
            const int PIN_SECRETO = 1234;
            const int INTENTOS_MAXIMOS = 3;
            decimal saldo = 1000.0m; // decimal es el tipo recomendado para dinero

            // ===== 1: Control de acceso =====
            int intentosRestantes = INTENTOS_MAXIMOS;
            bool accesoConcedido = false;

            while (intentosRestantes > 0 && !accesoConcedido)
            {
                Console.Write("Introduce tu PIN: ");
                var entradaPin = Console.ReadLine();

                // Si no es un número o no coincide, cuenta como intento fallido
                if (int.TryParse(entradaPin, out int pin) && pin == PIN_SECRETO)
                {
                    accesoConcedido = true;
                }
                else
                {
                    intentosRestantes--;
                    if (intentosRestantes > 0)
                    {
                        Console.WriteLine($"PIN incorrecto. Te quedan {intentosRestantes} intento(s).");
                    }
                }
            }

            if (!accesoConcedido)
            {
                Console.WriteLine("Tarjeta bloqueada. Contacte con su banco.");
                // Termina el programa inmediatamente, sin mostrar el menú
                Environment.Exit(0);
            }

            Console.WriteLine();
            Console.WriteLine("¡Bienvenido/a a su cajero automático!");

            // ===== 2: Menú principal =====
            int opcion;

            do
            {
                Console.WriteLine();
                Console.WriteLine("=== CAJERO AUTOMÁTICO ===");
                Console.WriteLine("1. Consultar saldo");
                Console.WriteLine("2. Ingresar dinero");
                Console.WriteLine("3. Retirar dinero");
                Console.WriteLine("4. Simular ahorro mensual");
                Console.WriteLine("5. Salir");
                Console.Write("Elige una opción: ");

                // Si no escribe un número válido, opcion = 0 (cae en el default del switch)
                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = 0;
                }

                switch (opcion)
                {
                    case 1:
                        // ===== 1. Consultar saldo =====
                        Console.WriteLine($"Saldo disponible: {saldo:0.##} €");
                        break;

                    case 2:
                        // ===== 2. Ingresar dinero =====
                        Console.Write("Cantidad a ingresar: ");
                        if (!decimal.TryParse(Console.ReadLine(), out decimal ingreso))
                        {
                            Console.WriteLine("Error: introduce un número válido.");
                        }
                        else if (ingreso <= 0)
                        {
                            Console.WriteLine("Error: la cantidad debe ser mayor que 0.");
                        }
                        else
                        {
                            saldo += ingreso;
                            Console.WriteLine($"Ingreso realizado. Nuevo saldo: {saldo:0.##} €");
                        }
                        break;

                    case 3:
                        // ===== 3. Retirar dinero =====
                        Console.Write("Cantidad a retirar: ");
                        if (!decimal.TryParse(Console.ReadLine(), out decimal retirada))
                        {
                            Console.WriteLine("Error: introduce un número válido.");
                        }
                        else if (retirada <= 0)
                        {
                            Console.WriteLine("Error: la cantidad debe ser mayor que 0.");
                        }
                        else if (retirada > saldo)
                        {
                            Console.WriteLine("Error: saldo insuficiente.");
                        }
                        else
                        {
                            saldo -= retirada;
                            Console.WriteLine($"Retirada realizada. Nuevo saldo: {saldo:0.##} €");
                        }
                        break;

                    case 4:
                        // ===== 4. Simulador de ahorro mensual =====
                        Console.Write("¿Cuántos meses quieres simular? ");
                        bool mesesValidos = int.TryParse(Console.ReadLine(), out int meses) && meses > 0;

                        if (!mesesValidos)
                        {
                            Console.WriteLine("Error: introduce un número de meses válido (mayor que 0).");
                            break;
                        }

                        Console.Write("¿Cuánto dinero aportarás cada mes? ");
                        bool aporteValido = decimal.TryParse(Console.ReadLine(), out decimal aporte) && aporte > 0;

                        if (!aporteValido)
                        {
                            Console.WriteLine("Error: la cantidad debe ser mayor que 0.");
                            break;
                        }

                        // Se usa una variable auxiliar para no modificar el saldo real
                        decimal saldoSimulado = saldo;

                        Console.WriteLine("--- Simulación de ahorro ---");
                        for (int mes = 1; mes <= meses; mes++)
                        {
                            saldoSimulado += aporte;
                            Console.WriteLine($"Mes {mes}: {saldoSimulado:0.##} €");
                        }
                        // 'saldo' sigue intacto
                        break;

                    case 5:
                        // ===== Salir =====
                        Console.WriteLine("Gracias por usar nuestro cajero. ¡Hasta pronto!");
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Inténtalo de nuevo.");
                        break;
                }

            } while (opcion != 5);
        }
    }
}