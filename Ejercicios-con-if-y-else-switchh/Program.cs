using System;

class Program
{
    static void Main()
    {
        // 1. Control de acceso a zona gamer
        Console.WriteLine("1. Control de acceso a zona gamer");
        Console.Write("Ingrese su edad: ");
        int edad = int.Parse(Console.ReadLine());

        if (edad >= 18)
        {
            Console.WriteLine("Acceso permitido. Bienvenido al torneo gamer.");
        }
        else
        {
            Console.WriteLine("Acceso denegado. Puedes ingresar a la zona familiar.");
        }

        Console.WriteLine();


        // 2. Sistema de calificación con mensaje motivador
        Console.WriteLine("2. Sistema de calificación escolar");
        Console.Write("Ingrese la calificación: ");
        double nota = double.Parse(Console.ReadLine());

        if (nota >= 60)
        {
            Console.WriteLine("Aprobado. Buen trabajo, sigue así.");
        }
        else
        {
            Console.WriteLine("Reprobado. Debes reforzar el contenido.");
        }

        Console.WriteLine();


        // 3. Detector de número para misión espacial
        Console.WriteLine("3. Detector de número par o impar");
        Console.Write("Ingrese un número entero: ");
        int numero = int.Parse(Console.ReadLine());

        if (numero % 2 == 0)
        {
            Console.WriteLine("Número Par. Se abre la compuerta A.");
        }
        else
        {
            Console.WriteLine("Número Impar. Se abre la compuerta B.");
        }

        Console.WriteLine();


        // 4. Cajero automático con saldo restante
        Console.WriteLine("4. Simulador de cajero automático");
        Console.Write("Ingrese su saldo actual: ");
        double saldo = double.Parse(Console.ReadLine());

        Console.Write("Ingrese el monto que desea retirar: ");
        double retiro = double.Parse(Console.ReadLine());

        if (saldo >= retiro)
        {
            saldo = saldo - retiro;
            Console.WriteLine("Retiro exitoso.");
            Console.WriteLine("Saldo restante: " + saldo);
        }
        else
        {
            Console.WriteLine("Fondos insuficientes. Transacción cancelada.");
        }

        Console.WriteLine();


        // 5. Clasificador de temperatura para app de ropa
        Console.WriteLine("5. Clasificador de temperatura ambiental");
        Console.Write("Ingrese la temperatura en grados Celsius: ");
        double temperatura = double.Parse(Console.ReadLine());

        if (temperatura < 15)
        {
            Console.WriteLine("Clima frío. Se recomienda usar abrigo.");
        }
        else if (temperatura <= 28)
        {
            Console.WriteLine("Clima templado. Usa ropa cómoda.");
        }
        else
        {
            Console.WriteLine("Clima cálido. Usa ropa fresca y toma agua.");
        }

        Console.WriteLine();


        // 6. Selector de días de la semana
        Console.WriteLine("6. Selector de días de la semana");
        Console.Write("Ingrese un número del 1 al 7: ");
        int dia = int.Parse(Console.ReadLine());

        switch (dia)
        {
            case 1:
                Console.WriteLine("Lunes: inicio de la semana.");
                break;
            case 2:
                Console.WriteLine("Martes: día de avanzar tareas.");
                break;
            case 3:
                Console.WriteLine("Miércoles: mitad de semana.");
                break;
            case 4:
                Console.WriteLine("Jueves: casi llegando al viernes.");
                break;
            case 5:
                Console.WriteLine("Viernes: cierre de semana escolar.");
                break;
            case 6:
                Console.WriteLine("Sábado: día de descanso.");
                break;
            case 7:
                Console.WriteLine("Domingo: día familiar.");
                break;
            default:
                Console.WriteLine("Día inválido. Debe ingresar un número del 1 al 7.");
                break;
        }

        Console.WriteLine();


        // 7. Calculadora básica de operaciones
        Console.WriteLine("7. Calculadora básica");
        Console.Write("Ingrese el primer número: ");
        double numero1 = double.Parse(Console.ReadLine());

        Console.Write("Ingrese el segundo número: ");
        double numero2 = double.Parse(Console.ReadLine());

        Console.Write("Ingrese la operación (+, -, *, /): ");
        string operacion = Console.ReadLine();

        switch (operacion)
        {
            case "+":
                Console.WriteLine("Resultado: " + (numero1 + numero2));
                break;
            case "-":
                Console.WriteLine("Resultado: " + (numero1 - numero2));
                break;
            case "*":
                Console.WriteLine("Resultado: " + (numero1 * numero2));
                break;
            case "/":
                if (numero2 != 0)
                {
                    Console.WriteLine("Resultado: " + (numero1 / numero2));
                }
                else
                {
                    Console.WriteLine("No se puede dividir entre cero.");
                }
                break;
            default:
                Console.WriteLine("Operación inválida.");
                break;
        }

        Console.WriteLine();


        // 8. Conversor de tipo de usuario// use T para evitar repetir las latras que representan al tipo de usuario
        Console.WriteLine("8. Conversor de roles de sistema");
        Console.WriteLine("A = Administrador");
        Console.WriteLine("E = Editor");
        Console.WriteLine("T = Autor");
        Console.WriteLine("L = Lector");

        Console.Write("Ingrese la letra del rol: ");
        string rol = Console.ReadLine().ToUpper();

      
        switch (rol)
        {
            case "A":
                Console.WriteLine("Administrador: acceso completo al sistema, gestión de usuarios y configuración.");
                break;
            case "E":
                Console.WriteLine("Editor: puede revisar, corregir y publicar contenido.");
                break;
            case "T":
                Console.WriteLine("Autor: puede crear y administrar sus propios artículos.");
                break;
            case "L":
                Console.WriteLine("Lector: puede consultar el contenido publicado.");
                break;
            default:
                Console.WriteLine("Invitado: acceso limitado, solo puede visualizar información pública.");
                break;
        }

        Console.WriteLine();


        // 9. Dispensador automático de bebidas
        Console.WriteLine("9. Dispensador automático de bebidas");
        Console.WriteLine("1. Café");
        Console.WriteLine("2. Té");
        Console.WriteLine("3. Chocolate");
        Console.WriteLine("4. Capuchino");
        Console.Write("Seleccione una bebida: ");
        int bebida = int.Parse(Console.ReadLine());

        switch (bebida)
        {
            case 1:
                Console.WriteLine("Café seleccionado. Precio: RD$50");
                break;
            case 2:
                Console.WriteLine("Té seleccionado. Precio: RD$35");
                break;
            case 3:
                Console.WriteLine("Chocolate seleccionado. Precio: RD$60");
                break;
            case 4:
                Console.WriteLine("Capuchino seleccionado. Precio: RD$75");
                break;
            default:
                Console.WriteLine("Opción no disponible.");
                break;
        }

        Console.WriteLine();


        // 10. Identificador de estaciones del año por mes
        Console.WriteLine("10. Identificador de estaciones del año");
        Console.Write("Ingrese el nombre de un mes: ");
        string mes = Console.ReadLine().ToLower();

        switch (mes)
        {
            case "diciembre":
            case "enero":
            case "febrero":
                Console.WriteLine("Ese mes pertenece al invierno.");
                break;

            case "marzo":
            case "abril":
            case "mayo":
                Console.WriteLine("Ese mes pertenece a la primavera.");
                break;

            case "junio":
            case "julio":
            case "agosto":
                Console.WriteLine("Ese mes pertenece al verano.");
                break;

            case "septiembre":
            case "octubre":
            case "noviembre":
                Console.WriteLine("Ese mes pertenece al otoño.");
                break;

            default:
                Console.WriteLine("Mes inválido. Revise que esté escrito correctamente.");
                break;
        }
    }
}