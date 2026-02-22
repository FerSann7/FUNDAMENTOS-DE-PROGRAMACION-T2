using System;
using System.Collections.Generic;

namespace RunningApp
{
    class Program
    {
        static List<Usuario> usuarios = new List<Usuario>();
        static Usuario usuarioLogeado = null;

        static void Main(string[] args)
        {
            bool salir = false;

            while (!salir)
            {
                if (usuarioLogeado == null)
                {
                    Console.WriteLine("\n--- RUNNING APP ---");
                    Console.WriteLine("1. Registrar usuario");
                    Console.WriteLine("2. Iniciar sesión");
                    Console.WriteLine("3. Salir");
                    Console.Write("Seleccione una opción: ");
                    string opcion = Console.ReadLine();

                    switch (opcion)
                    {
                        case "1":
                            RegistrarUsuario();
                            break;
                        case "2":
                            Login();
                            break;
                        case "3":
                            salir = true;
                            break;
                        default:
                            Console.WriteLine("Opción no válida");
                            break;
                    }
                }
                else
                {
                    MenuUsuario();
                }
            }
        }

        static void RegistrarUsuario()
        {
            Console.Write("Correo: ");
            string correo = Console.ReadLine();

            foreach (Usuario u in usuarios)
            {
                if (u.Correo == correo)
                {
                    Console.WriteLine("Ya existe un usuario con ese correo.");
                    return;
                }
            }

            Console.Write("Contraseña: ");
            string password = Console.ReadLine();

            usuarios.Add(new Usuario(correo, password));
            Console.WriteLine("Usuario registrado correctamente.");
        }

        static void Login()
        {
            Console.Write("Correo: ");
            string correo = Console.ReadLine();
            Console.Write("Contraseña: ");
            string password = Console.ReadLine();

            foreach (Usuario u in usuarios)
            {
                if (u.Correo == correo && u.Password == password)
                {
                    usuarioLogeado = u;
                    Console.WriteLine("Inicio de sesión correcto.");
                    return;
                }
            }

            Console.WriteLine("Correo o contraseña incorrectos.");
        }

        static void MenuUsuario()
        {
            Console.WriteLine($"\n--- Bienvenido {usuarioLogeado.Correo} ---");
            Console.WriteLine("1. Registrar entrenamiento");
            Console.WriteLine("2. Listar entrenamientos");
            Console.WriteLine("3. Vaciar entrenamientos");
            Console.WriteLine("4. Cerrar sesión");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    RegistrarEntrenamiento();
                    break;
                case "2":
                    usuarioLogeado.ListarEntrenamientos();
                    break;
                case "3":
                    usuarioLogeado.VaciarEntrenamientos();
                    break;
                case "4":
                    usuarioLogeado = null;
                    Console.WriteLine("Sesión cerrada.");
                    break;
                default:
                    Console.WriteLine("Opción no válida");
                    break;
            }
        }

        static void RegistrarEntrenamiento()
        {
            Console.Write("Distancia (km): ");
            double distancia = Convert.ToDouble(Console.ReadLine());

            Console.Write("Tiempo (minutos): ");
            double tiempo = Convert.ToDouble(Console.ReadLine());

            usuarioLogeado.AgregarEntrenamiento(distancia, tiempo);
            Console.WriteLine("Entrenamiento registrado.");
        }
    }

    class Usuario
    {
        public string Correo { get; set; }
        public string Password { get; set; }
        private List<Entrenamiento> entrenamientos;

        public Usuario(string correo, string password)
        {
            Correo = correo;
            Password = password;
            entrenamientos = new List<Entrenamiento>();
        }

        public void AgregarEntrenamiento(double distancia, double tiempo)
        {
            entrenamientos.Add(new Entrenamiento(distancia, tiempo));
        }

        public void ListarEntrenamientos()
        {
            if (entrenamientos.Count == 0)
            {
                Console.WriteLine("No hay entrenamientos registrados.");
                return;
            }

            Console.WriteLine("\n--- Lista de entrenamientos ---");
            foreach (Entrenamiento e in entrenamientos)
            {
                Console.WriteLine($"Distancia: {e.Distancia} km - Tiempo: {e.Tiempo} min");
            }
        }

        public void VaciarEntrenamientos()
        {
            entrenamientos.Clear();
            Console.WriteLine("Entrenamientos eliminados.");
        }
    }

    class Entrenamiento
    {
        public double Distancia { get; set; }
        public double Tiempo { get; set; }

        public Entrenamiento(double distancia, double tiempo)
        {
            Distancia = distancia;
            Tiempo = tiempo;
        }
    }
}