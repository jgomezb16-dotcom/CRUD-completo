using System;
using Microsoft.Data.SqlClient;

namespace MantenimientoAlumnos
{
    internal class Program
    {
        static string connectionString = @"Server=localhost\SQLEXPRESS;Database=Escuela;Trusted_Connection=True;TrustServerCertificate=True";

        static void Main(string[] args)
        {
            CrearTabla();

            while (true)
            {
                Console.WriteLine("\nMENÚ");
                Console.WriteLine("1. Crear alumno");
                Console.WriteLine("2. Listar alumnos");
                Console.WriteLine("3. Actualizar alumno");
                Console.WriteLine("4. Eliminar alumno");
                Console.WriteLine("5. Salir");
                Console.Write("Elige una opción: ");
                string opcion = Console.ReadLine();

                if (opcion == "1") CrearAlumno();
                else if (opcion == "2") ListarAlumnos();
                else if (opcion == "3") ActualizarAlumno();
                else if (opcion == "4") EliminarAlumno();
                else if (opcion == "5") break;
                else Console.WriteLine("Opción inválida.");
            }
        }

        static void CrearTabla()
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            string sql = @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Alumnos')
                           CREATE TABLE Alumnos (
                               Id INT PRIMARY KEY IDENTITY,
                               Nombre VARCHAR(100),
                               Apellido VARCHAR(100),
                               Edad INT,
                               Carnet VARCHAR(20)
                           )";
            new SqlCommand(sql, conn).ExecuteNonQuery();
        }

        static void CrearAlumno()
        {
            Console.Write("Nombre: "); string nombre = Console.ReadLine();
            Console.Write("Apellido: "); string apellido = Console.ReadLine();
            Console.Write("Edad: "); string edad = Console.ReadLine();
            Console.Write("Carnet: "); string carnet = Console.ReadLine();

            using SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            string sql = "INSERT INTO Alumnos (Nombre, Apellido, Edad, Carnet) VALUES (@n, @a, @e, @c)";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@n", nombre);
            cmd.Parameters.AddWithValue("@a", apellido);
            cmd.Parameters.AddWithValue("@e", int.Parse(edad));
            cmd.Parameters.AddWithValue("@c", carnet);
            cmd.ExecuteNonQuery();
            Console.WriteLine(" Alumno creado.");
        }

        static void ListarAlumnos()
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            SqlDataReader reader = new SqlCommand("SELECT * FROM Alumnos", conn).ExecuteReader();
            bool hayAlumnos = false;
            while (reader.Read())
            {
                hayAlumnos = true;
                Console.WriteLine($"ID:{reader[0]} | {reader[1]} {reader[2]} | Edad:{reader[3]} | Carnet:{reader[4]}");
            }
            if (!hayAlumnos) Console.WriteLine("No hay alumnos registrados.");
        }

        static void ActualizarAlumno()
        {
            ListarAlumnos();
            Console.Write("ID del alumno a actualizar: "); string id = Console.ReadLine();
            Console.Write("Nuevo nombre: "); string nombre = Console.ReadLine();
            Console.Write("Nuevo apellido: "); string apellido = Console.ReadLine();
            Console.Write("Nueva edad: "); string edad = Console.ReadLine();
            Console.Write("Nuevo carnet: "); string carnet = Console.ReadLine();

            using SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            string sql = "UPDATE Alumnos SET Nombre=@n, Apellido=@a, Edad=@e, Carnet=@c WHERE Id=@id";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@n", nombre);
            cmd.Parameters.AddWithValue("@a", apellido);
            cmd.Parameters.AddWithValue("@e", int.Parse(edad));
            cmd.Parameters.AddWithValue("@c", carnet);
            cmd.Parameters.AddWithValue("@id", int.Parse(id));
            cmd.ExecuteNonQuery();
            Console.WriteLine(" Alumno actualizado.");
        }

        static void EliminarAlumno()
        {
            ListarAlumnos();
            Console.Write("ID del alumno a eliminar: "); string id = Console.ReadLine();

            using SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM Alumnos WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@id", int.Parse(id));
            cmd.ExecuteNonQuery();
            Console.WriteLine(" Alumno eliminado.");
        }
    }
}