using System;
using System.Collections.Generic;

namespace EjerciciosMultiples
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=======================================");
            Console.WriteLine("   MENÚ PRINCIPAL - 9 EJERCICIOS EN C# ");
            Console.WriteLine("=======================================");
            Console.WriteLine("Seleccione el número del ejercicio que desea ejecutar:");
            Console.WriteLine("1. Cálculo de intereses de préstamo");
            Console.WriteLine("2. Colilla de pago de empleados");
            Console.WriteLine("3. Programa Agenda (Clase Persona)");
            Console.WriteLine("4. Administración de Biblioteca");
            Console.WriteLine("5. Matrícula Universitaria");
            Console.WriteLine("6. Ventas empresa COMPUTRONIC");
            Console.WriteLine("7. Accidentes de tránsito en Bogotá");
            Console.WriteLine("8. Bonificación empleados TikTok");
            Console.WriteLine("9. Distribución de Alcohol (camiones)");
            Console.Write("Ingrese opción (1-9): ");
            int opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1: Ejercicio1(); break;
                case 2: Ejercicio2(); break;
                case 3: Ejercicio3(); break;
                case 4: Ejercicio4(); break;
                case 5: Ejercicio5(); break;
                case 6: Ejercicio6(); break;
                case 7: Ejercicio7(); break;
                case 8: Ejercicio8(); break;
                case 9: Ejercicio9(); break;
                default: Console.WriteLine("Opción inválida."); break;
            }
        }

        // ============================================================
        // PUNTO 1: CÁLCULO DE INTERESES DE UN PRÉSTAMO
        // Un estudiante realiza un préstamo con tasa fija del 5% anual.
        // Se calcula:
        // - Interés anual
        // - Interés en el tercer trimestre
        // - Interés en el primer mes
        // - Total a pagar (capital + intereses)
        // ============================================================
        static void Ejercicio1()
        {
            Console.Write("Ingrese el monto del préstamo: ");
            double monto = double.Parse(Console.ReadLine());
            double tasa = 0.05;
            double interesAnual = monto * tasa;
            double interesTrimestre = interesAnual / 4;
            double interesMensual = interesAnual / 12;
            double totalPagar = monto + (interesAnual * 5);

            Console.WriteLine($"Interés en un año: ${interesAnual}");
            Console.WriteLine($"Interés en el tercer trimestre: ${interesTrimestre}");
            Console.WriteLine($"Interés en el primer mes: ${interesMensual}");
            Console.WriteLine($"Total a pagar al final del préstamo (5 años): ${totalPagar}");
        }

        // ============================================================
        // PUNTO 2: COLILLA DE PAGO DE EMPLEADOS
        // Se calcula:
        // - Aportes a Salud (12.5%) y Pensión (16%)
        // - Ahorro mensual programado
        // - Total neto a recibir
        // ============================================================
        static void Ejercicio2()
        {
            Console.Write("Ingrese el salario del empleado: ");
            double salario = double.Parse(Console.ReadLine());
            Console.Write("Ingrese el valor del ahorro mensual programado: ");
            double ahorro = double.Parse(Console.ReadLine());

            double salud = salario * 0.125;
            double pension = salario * 0.16;
            double totalRecibir = salario - (salud + pension + ahorro);

            Console.WriteLine($"Salario: ${salario}");
            Console.WriteLine($"Ahorro mensual: ${ahorro}");
            Console.WriteLine($"Aporte a Salud (12.5%): ${salud}");
            Console.WriteLine($"Aporte a Pensión (16%): ${pension}");
            Console.WriteLine($"Total a recibir: ${totalRecibir}");
        }

        // ============================================================
        // PUNTO 3: PROGRAMA AGENDA
        // Clase Persona con:
        // - Nombre, Edad, Género y Teléfono
        // Métodos para:
        // - Editar información
        // - Imprimir detalles
        // - Calcular edad en días
        // ============================================================
        static void Ejercicio3()
        {
            Persona persona = new Persona();
            Console.Write("Ingrese nombre: ");
            persona.Nombre = Console.ReadLine();
            Console.Write("Ingrese edad: ");
            persona.Edad = int.Parse(Console.ReadLine());
            Console.Write("Ingrese género (F o M): ");
            persona.Genero = Console.ReadLine();
            Console.Write("Ingrese teléfono: ");
            persona.Telefono = Console.ReadLine();

            Console.WriteLine("\n1. Imprimir detalles");
            Console.WriteLine("2. Calcular edad en días");
            Console.Write("Seleccione una opción: ");
            int opcion = int.Parse(Console.ReadLine());

            if (opcion == 1)
                persona.ImprimirDetalles();
            else if (opcion == 2)
                Console.WriteLine($"Edad en días: {persona.CalcularEdadEnDias()} días");
            else
                Console.WriteLine("Opción no válida");
        }

        // Clase Persona usada en el punto 3
        class Persona
        {
            public string Nombre { get; set; }
            public int Edad { get; set; }
            public string Genero { get; set; }
            public string Telefono { get; set; }

            public void ImprimirDetalles()
            {
                Console.WriteLine($"\nNombre: {Nombre}");
                Console.WriteLine($"Edad: {Edad}");
                Console.WriteLine($"Género: {Genero}");
                Console.WriteLine($"Teléfono: {Telefono}");
            }

            public int CalcularEdadEnDias()
            {
                return Edad * 365;
            }
        }

        // ============================================================
        // PUNTO 4: ADMINISTRACIÓN DE BIBLIOTECA
        // Clase Libro con atributos: Título, Autor, Editorial, Año
        // Clase Biblioteca que permite:
        // - Agregar libros
        // - Listarlos
        // - Buscar libro por nombre
        // ============================================================
        static void Ejercicio4()
        {
            Biblioteca biblioteca = new Biblioteca();
            biblioteca.AgregarLibro(new Libro("Cien años de soledad", "García Márquez", "Sudamericana", 1967));
            biblioteca.AgregarLibro(new Libro("El principito", "Saint-Exupéry", "Reynal", 1943));

            biblioteca.ListarLibros();
            biblioteca.BuscarLibro("El principito");
        }

        class Libro
        {
            public string Titulo, Autor, Editorial;
            public int AnioPublicacion;

            public Libro(string titulo, string autor, string editorial, int anio)
            {
                Titulo = titulo;
                Autor = autor;
                Editorial = editorial;
                AnioPublicacion = anio;
            }
        }

        class Biblioteca
        {
            List<Libro> libros = new List<Libro>();

            public void AgregarLibro(Libro libro) => libros.Add(libro);

            public void ListarLibros()
            {
                Console.WriteLine("\nLibros en la biblioteca:");
                foreach (var libro in libros)
                    Console.WriteLine($"{libro.Titulo} - {libro.Autor}");
            }

            public void BuscarLibro(string nombre)
            {
                var encontrado = libros.Find(l => l.Titulo.ToLower() == nombre.ToLower());
                if (encontrado != null)
                    Console.WriteLine($"Libro encontrado: {encontrado.Titulo}, Autor: {encontrado.Autor}");
                else
                    Console.WriteLine("Libro no encontrado");
            }
        }

        // ============================================================
        // PUNTO 5: MATRÍCULA UNIVERSITARIA
        // Se calculan:
        // - Créditos totales
        // - Descuentos según programa y forma de pago
        // - Valor neto total
        // ============================================================
        static void Ejercicio5()
        {
            Console.Write("Ingrese número de estudiantes a matricular: ");
            int n = int.Parse(Console.ReadLine());

            string[] programas = { "Ingeniería de sistemas", "Psicología", "Economía", "Comunicación Social", "Administración de Empresas" };
            int[] creditos = { 20, 16, 18, 18, 20 };
            double[] descuentos = { 0.18, 0.12, 0.10, 0.05, 0.15 };
            double valorCredito = 200000;

            int[] cantidadEstudiantes = new int[5];
            double totalCreditos = 0, totalSinDescuento = 0, totalDescuento = 0;

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("\nSeleccione programa:");
                for (int j = 0; j < programas.Length; j++)
                    Console.WriteLine($"{j + 1}. {programas[j]}");

                int prog = int.Parse(Console.ReadLine()) - 1;
                Console.Write("Forma de pago (1=Efectivo, 2=Línea): ");
                int pago = int.Parse(Console.ReadLine());

                cantidadEstudiantes[prog]++;
                totalCreditos += creditos[prog];
                double valor = creditos[prog] * valorCredito;
                totalSinDescuento += valor;
                if (pago == 1)
                    totalDescuento += valor * descuentos[prog];
            }

            Console.WriteLine("\nResultados:");
            for (int i = 0; i < programas.Length; i++)
                Console.WriteLine($"{programas[i]}: {cantidadEstudiantes[i]} estudiantes");
            Console.WriteLine($"Total créditos: {totalCreditos}");
            Console.WriteLine($"Total sin descuento: ${totalSinDescuento}");
            Console.WriteLine($"Total descuentos: ${totalDescuento}");
            Console.WriteLine($"Valor neto: ${totalSinDescuento - totalDescuento}");
        }

        // ============================================================
        // PUNTO 6: EMPRESA COMPUTRONIC
        // Clasifica ventas por rangos y calcula bonificación según venta.
        // Bonos:
        // - >=400.000 → 3%
        // - 400.001-800.000 → 5%
        // - >800.000 → 10%
        // ============================================================
        static void Ejercicio6()
        {
            Console.Write("Ingrese número de empleados: ");
            int n = int.Parse(Console.ReadLine());
            double pagoBasico = 500000;

            for (int i = 1; i <= n; i++)
            {
                Console.WriteLine($"\nEmpleado #{i}");
                Console.Write("Ingrese número de ventas realizadas: ");
                int ventas = int.Parse(Console.ReadLine());
                double totalVentas = 0;
                int menores = 0, medios = 0, mayores = 0;

                for (int j = 1; j <= ventas; j++)
                {
                    Console.Write($"Valor venta #{j}: ");
                    double valor = double.Parse(Console.ReadLine());
                    totalVentas += valor;
                    if (valor <= 300000) menores++;
                    else if (valor < 800000) medios++;
                    else mayores++;
                }

                double bono = 0;
                if (totalVentas >= 800000) bono = totalVentas * 0.10;
                else if (totalVentas > 400000) bono = totalVentas * 0.05;
                else if (totalVentas >= 400000) bono = totalVentas * 0.03;

                Console.WriteLine($"Ventas ≤300k: {menores}, entre 300k y 800k: {medios}, ≥800k: {mayores}");
                Console.WriteLine($"Total ventas: ${totalVentas}, Bonificación: ${bono}, Total a pagar: ${pagoBasico + bono}");
            }
        }

        // ============================================================
        // PUNTO 7: ACCIDENTES DE TRÁNSITO EN BOGOTÁ
        // Calcula porcentajes de:
        // - Conductores < 30 años
        // - Por sexo
        // - Masculinos entre 12 y 30
        // - Vehículos registrados fuera de Bogotá
        // ============================================================
        static void Ejercicio7()
        {
            Console.Write("Ingrese número de conductores: ");
            int n = int.Parse(Console.ReadLine());

            int menores30 = 0, masculinos = 0, femeninos = 0, masc12a30 = 0, fueraBogota = 0;

            for (int i = 0; i < n; i++)
            {
                Console.Write("Año de nacimiento: ");
                int nacimiento = int.Parse(Console.ReadLine());
                int edad = 2025 - nacimiento;
                Console.Write("Sexo (1=F, 2=M): ");
                int sexo = int.Parse(Console.ReadLine());
                Console.Write("Registro del carro (1=Bogotá, 2=Otras): ");
                int reg = int.Parse(Console.ReadLine());

                if (edad < 30) menores30++;
                if (sexo == 2) masculinos++; else femeninos++;
                if (sexo == 2 && edad >= 12 && edad <= 30) masc12a30++;
                if (reg == 2) fueraBogota++;
            }

            Console.WriteLine($"\nMenores de 30 años: {menores30 * 100.0 / n}%");
            Console.WriteLine($"Masculinos: {masculinos * 100.0 / n}%");
            Console.WriteLine($"Femeninos: {femeninos * 100.0 / n}%");
            Console.WriteLine($"Masculinos entre 12 y 30: {masc12a30 * 100.0 / n}%");
            Console.WriteLine($"Vehículos fuera de Bogotá: {fueraBogota * 100.0 / n}%");
        }

        // ============================================================
        // PUNTO 8: BONIFICACIÓN EMPLEADOS TIKTOK
        // Se otorga un bono de $150.000 a empleados entre 18 y 50 años.
        // Calcula:
        // - Promedio de edad
        // - Lista de cumpleaños por mes
        // - Total dinero en bonos
        // ============================================================
        static void Ejercicio8()
        {
            Console.Write("Ingrese número de empleados: ");
            int n = int.Parse(Console.ReadLine());
            int[] meses = new int[12];
            int sumaEdades = 0, totalBonos = 0;

            for (int i = 0; i < n; i++)
            {
                Console.Write("Edad: ");
                int edad = int.Parse(Console.ReadLine());
                Console.Write("Mes de cumpleaños (1-12): ");
                int mes = int.Parse(Console.ReadLine());
                sumaEdades += edad;
                if (edad >= 18 && edad <= 50)
                {
                    meses[mes - 1]++;
                    totalBonos += 150000;
                }
            }

            Console.WriteLine($"\nPromedio de edad: {sumaEdades / (double)n}");
            Console.WriteLine("\nMes | Empleados | Dinero en Bonos");
            for (int i = 0; i < 12; i++)
                if (meses[i] > 0)
                    Console.WriteLine($"{i + 1} | {meses[i]} empleados | ${meses[i] * 150000}");
            Console.WriteLine($"Total dinero en bonos: ${totalBonos}");
        }

        // ============================================================
        // PUNTO 9: DISTRIBUCIÓN DE ALCOHOL
        // Carga camiones según capacidad máxima y peso de sacas.
        // Cuando se supera la capacidad, se despacha el camión.
        // ============================================================
        static void Ejercicio9()
        {
            Console.Write("Ingrese cantidad de camiones (por día): ");
            int camiones = int.Parse(Console.ReadLine());

            for (int i = 1; i <= camiones; i++)
            {
                Console.Write($"\nCapacidad del camión #{i} (en litros): ");
                double capacidad = double.Parse(Console.ReadLine());
                double cargaActual = 0;

                while (true)
                {
                    Console.Write("Ingrese litros de la siguiente saca (0 para finalizar): ");
                    double saca = double.Parse(Console.ReadLine());
                    if (saca == 0) break;

                    if (cargaActual + saca > capacidad)
                    {
                        Console.WriteLine("Capacidad máxima alcanzada. Despachando camión...");
                        break;
                    }
                    else
                    {
                        cargaActual += saca;
                        Console.WriteLine($"Carga actual: {cargaActual}/{capacidad}");
                    }
                }
            }
        }
    }
}
