using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Examen.Clases;

namespace Examen
{
    class Program
    {
        static void Main()
        {
            int opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("=== MENÚ PRINCIPAL ===");
                Console.WriteLine("1. Registrar Pokémon");
                Console.WriteLine("2. Consultar todos los Pokémon");
                Console.WriteLine("3. Consultar Pokémon por tipo");
                Console.WriteLine("4. Modificar Pokémon por tipo");
                Console.WriteLine("5. Eliminar Pokémon por tipo");
                Console.WriteLine("6. Registrar Maestro Pokémon");
                Console.WriteLine("7. Consultar todos los Maestros");
                Console.WriteLine("8. Consultar Maestro por ID");
                Console.WriteLine("9. Modificar Maestro por ID");
                Console.WriteLine("10. Eliminar Maestro por ID");
                Console.WriteLine("11. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1: RegistrarPokemon(); break;
                    case 2: ConsultarPokemones(); break;
                    case 3: ConsultarPokemonPorTipo(); break;
                    case 4: ModificarPokemon(); break;
                    case 5: EliminarPokemon(); break;
                    case 6: RegistrarMaestro(); break;
                    case 7: ConsultarMaestros(); break;
                    case 8: ConsultarMaestroPorID(); break;
                    case 9: ModificarMaestro(); break;
                    case 10: EliminarMaestro(); break;
                    case 11: Console.WriteLine("Saliendo..."); break;
                    default: Console.WriteLine("Opción inválida."); break;
                }

                Console.WriteLine("\nPresiona una tecla para continuar...");
                Console.ReadKey();

            } while (opcion != 11);
        }

        // 1
        static void RegistrarPokemon()
        {
            Console.Write("Tipo: ");
            string tipo = Console.ReadLine();
            Console.Write("Nivel: ");
            int nivel = int.Parse(Console.ReadLine());
            Console.Write("Poder Base: ");
            double poderBase = double.Parse(Console.ReadLine());
            Console.Write("Región: ");
            string region = Console.ReadLine();

            Pokemon p = new Pokemon(tipo, nivel, poderBase, region);

            using (StreamWriter sw = new StreamWriter("pokemones.txt", true))
            {
                sw.WriteLine($"{p.Tipo},{p.Nivel},{p.PoderBase},{p.PoderFinal},{p.Region},{p.EsLegendario},{p.FechaRegistro}");
            }

            Console.WriteLine("Pokémon registrado correctamente.");
        }

        // 2
        static void ConsultarPokemones()
        {
            if (File.Exists("pokemones.txt"))
            {
                Console.WriteLine("\n--- Lista de Pokemones ---");
                string[] lineas = File.ReadAllLines("pokemones.txt");

                foreach (string linea in lineas)
                {
                    string[] datos = linea.Split(',');
                    Console.WriteLine($"Tipo: {datos[0]}");
                    Console.WriteLine($"Nivel: {datos[1]}");
                    Console.WriteLine($"Poder Base: {datos[2]}");
                    Console.WriteLine($"Poder Final: {datos[3]}");
                    Console.WriteLine($"Región: {datos[4]}");
                    Console.WriteLine($"¿Legendario?: {(datos[5] == "True" ? "Sí" : "No")}");
                    Console.WriteLine($"Fecha de registro: {datos[6]}");
                    Console.WriteLine("--------------------------");
                }
            }
            else
            {
                Console.WriteLine("No hay pokemones registrados.");
            }
        }


        // 3
        static void ConsultarPokemonPorTipo()
        {
            Console.Write("Tipo a buscar: ");
            string tipoBuscar = Console.ReadLine();
            bool encontrado = false;

            if (File.Exists("pokemones.txt"))
            {
                string[] lineas = File.ReadAllLines("pokemones.txt");
                foreach (string linea in lineas)
                {
                    string[] datos = linea.Split(',');
                    if (datos[0].ToLower() == tipoBuscar.ToLower())
                    {
                        Console.WriteLine($"Tipo: {datos[0]}");
                        Console.WriteLine($"Nivel: {datos[1]}");
                        Console.WriteLine($"Poder Base: {datos[2]}");
                        Console.WriteLine($"Poder Final: {datos[3]}");
                        Console.WriteLine($"Región: {datos[4]}");
                        Console.WriteLine($"¿Legendario?: {(datos[5] == "True" ? "Sí" : "No")}");
                        Console.WriteLine($"Fecha de Registro: {datos[6]}");
                        Console.WriteLine("--------------------------");
                        encontrado = true;
                    }
                }
            }

            if (!encontrado)
            {
                Console.WriteLine("No se encontró ningún Pokémon con ese tipo.");
            }
        }


        // 4
        static void ModificarPokemon()
        {
            Console.Write("Tipo del Pokémon a modificar: ");
            string tipoBuscar = Console.ReadLine();
            string[] lineas = File.ReadAllLines("pokemones.txt");
            using (StreamWriter sw = new StreamWriter("pokemones_temp.txt"))
            {
                foreach (string linea in lineas)
                {
                    if (linea.StartsWith(tipoBuscar + ","))
                    {
                        Console.WriteLine("Ingrese nuevos datos:");
                        Console.Write("Nivel: ");
                        int nivel = int.Parse(Console.ReadLine());
                        Console.Write("Poder Base: ");
                        double poderBase = double.Parse(Console.ReadLine());
                        Console.Write("Región: ");
                        string region = Console.ReadLine();

                        Pokemon p = new Pokemon(tipoBuscar, nivel, poderBase, region);
                        sw.WriteLine($"{p.Tipo},{p.Nivel},{p.PoderBase},{p.PoderFinal},{p.Region},{p.EsLegendario},{p.FechaRegistro}");
                    }
                    else
                    {
                        sw.WriteLine(linea);
                    }
                }
            }
            File.Delete("pokemones.txt");
            File.Move("pokemones_temp.txt", "pokemones.txt");
            Console.WriteLine("Pokémon modificado correctamente.");
        }

        // 5
        static void EliminarPokemon()
        {
            Console.Write("Tipo del Pokémon a eliminar: ");
            string tipoEliminar = Console.ReadLine();
            string[] lineas = File.ReadAllLines("pokemones.txt");
            using (StreamWriter sw = new StreamWriter("pokemones_temp.txt"))
            {
                foreach (string linea in lineas)
                {
                    if (!linea.StartsWith(tipoEliminar + ","))
                    {
                        sw.WriteLine(linea);
                    }
                }
            }
            File.Delete("pokemones.txt");
            File.Move("pokemones_temp.txt", "pokemones.txt");
            Console.WriteLine("Pokémon eliminado correctamente.");
        }

        // 6
        static void RegistrarMaestro()
        {
            Console.Write("ID: ");
            string id = Console.ReadLine();
            Console.Write("Rango: ");
            string rango = Console.ReadLine();
            Console.Write("Cantidad de Medallas: ");
            int medallas = int.Parse(Console.ReadLine());
            Console.Write("Años de Experiencia: ");
            int experiencia = int.Parse(Console.ReadLine());

            MaestroPokemon m = new MaestroPokemon(id, rango, medallas, experiencia);

            using (StreamWriter sw = new StreamWriter("maestros.txt", true))
            {
                sw.WriteLine($"{m.Id},{m.Rango},{m.Medallas},{m.Experiencia},{m.Especialidad},{m.PuntuacionTotal},{m.FechaRegistro}");
            }

            Console.WriteLine("Maestro Pokémon registrado correctamente.");
        }

        // 7
        static void ConsultarMaestros()
        {
            if (File.Exists("maestros.txt"))
            {
                Console.WriteLine("\n--- Lista de Maestros Pokémon ---");
                string[] lineas = File.ReadAllLines("maestros.txt");

                foreach (string linea in lineas)
                {
                    string[] datos = linea.Split(',');
                    Console.WriteLine($"ID: {datos[0]}");
                    Console.WriteLine($"Rango: {datos[1]}");
                    Console.WriteLine($"Cantidad de Medallas: {datos[2]}");
                    Console.WriteLine($"Años de Experiencia: {datos[3]}");
                    Console.WriteLine($"Especialidad: {datos[4]}");
                    Console.WriteLine($"Puntuación Total: {datos[5]}");
                    Console.WriteLine($"Fecha de Registro: {datos[6]}");
                    Console.WriteLine("-------------------------------");
                }
            }
            else
            {
                Console.WriteLine("No hay maestros registrados.");
            }
        }


        // 8
        static void ConsultarMaestroPorID()
        {
            Console.Write("ID a buscar: ");
            string idBuscar = Console.ReadLine();
            bool encontrado = false;

            if (File.Exists("maestros.txt"))
            {
                string[] lineas = File.ReadAllLines("maestros.txt");
                foreach (string linea in lineas)
                {
                    if (linea.StartsWith(idBuscar + ","))
                    {
                        Console.WriteLine(linea);
                        encontrado = true;
                    }
                }
            }

            if (!encontrado)
            {
                Console.WriteLine("Maestro no encontrado.");
            }
        }

        // 9
        static void ModificarMaestro()
        {
            Console.Write("ID del Maestro a modificar: ");
            string idBuscar = Console.ReadLine();
            string[] lineas = File.ReadAllLines("maestros.txt");
            using (StreamWriter sw = new StreamWriter("maestros_temp.txt"))
            {
                foreach (string linea in lineas)
                {
                    if (linea.StartsWith(idBuscar + ","))
                    {
                        Console.WriteLine("Ingrese nuevos datos:");
                        Console.Write("Rango: ");
                        string rango = Console.ReadLine();
                        Console.Write("Cantidad de Medallas: ");
                        int medallas = int.Parse(Console.ReadLine());
                        Console.Write("Años de Experiencia: ");
                        int experiencia = int.Parse(Console.ReadLine());

                        MaestroPokemon m = new MaestroPokemon(idBuscar, rango, medallas, experiencia);
                        sw.WriteLine($"{m.Id},{m.Rango},{m.Medallas},{m.Experiencia},{m.Especialidad},{m.PuntuacionTotal},{m.FechaRegistro}");
                    }
                    else
                    {
                        sw.WriteLine(linea);
                    }
                }
            }
            File.Delete("maestros.txt");
            File.Move("maestros_temp.txt", "maestros.txt");
            Console.WriteLine("Maestro modificado correctamente.");
        }

        // 10
        static void EliminarMaestro()
        {
            Console.Write("ID del Maestro a eliminar: ");
            string idEliminar = Console.ReadLine();
            string[] lineas = File.ReadAllLines("maestros.txt");
            using (StreamWriter sw = new StreamWriter("maestros_temp.txt"))
            {
                foreach (string linea in lineas)
                {
                    if (!linea.StartsWith(idEliminar + ","))
                    {
                        sw.WriteLine(linea);
                    }
                }
            }
            File.Delete("maestros.txt");
            File.Move("maestros_temp.txt", "maestros.txt");
            Console.WriteLine("Maestro eliminado correctamente.");
        }
    }
}