using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P002_Actividad_de_Aprendizaje
{
    internal class Program
    {
        static void Main(string[] args)
        {
             string usuarioCorrecto = "admin";
             string passwordCorrecto = "12345";

            List<Intento> intentos = new List<Intento>();

            for (int i = 0; i < 3; i++) 
            {
                Console.Write("Usuario: ");
                string usuario = Console.ReadLine();

                Console.Write("Password: ");
                string password = Console.ReadLine();

                bool exitoso = (usuario == usuarioCorrecto && password == passwordCorrecto);

                Intento intento = new Intento
                {
                    Usuario = usuario,
                    PasswordIngresada = password,
                    Fecha = DateTime.Now,
                    Exitoso = exitoso
                };

                intentos.Add(intento);
                if (exitoso)
                {
                    Console.WriteLine("Acceso correcto");
                }
                else
                {
                    Console.WriteLine(" Acceso denegado ");
                }
            }

            Console.WriteLine("LOG DE INTENTOS");
            foreach (var intento in intentos)
            {
                Console.WriteLine($"Usuario: {intento.Usuario}, " + $"Password: {intento.PasswordIngresada}, " + $"Fecha: {intento.Fecha}, " + $"Exitoso: {intento.Exitoso}");
            }
        }
    }
}

