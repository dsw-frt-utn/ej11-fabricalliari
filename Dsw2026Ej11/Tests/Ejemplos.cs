using Dsw2026Ej11.Collections;
using Dsw2026Ej11.Domain;

namespace Dsw2026Ej11.Tests;

internal class Ejemplos
{
    public static void EjemploList()
    {
        CasoList lista = new CasoList();

        // Agregar 3 alumnos
        lista.Agregar(new Alumno(1, "Juan", 8.5));
        lista.Agregar(new Alumno(2, "María", 9.0));
        lista.Agregar(new Alumno(3, "Pedro", 7.5));

        // Listar
        Console.WriteLine("=== Lista de alumnos ===");
        foreach (Alumno a in lista.Retornar())
            Console.WriteLine(a);

        // Buscar uno que existe
        Alumno? encontrado = lista.BuscarPorNombre("María");
        Console.WriteLine($"\nBúsqueda 'María': {encontrado}");

        // Buscar uno que no existe
        Alumno? noExiste = lista.BuscarPorNombre("Carlos");
        Console.WriteLine($"Búsqueda 'Carlos': {(noExiste == null ? "No existe" : noExiste.ToString())}");

        // Eliminar por objeto y listar
        lista.EliminarAlumno(encontrado!);
        Console.WriteLine("\n=== Después de eliminar a María ===");
        foreach (Alumno a in lista.Retornar())
            Console.WriteLine(a);

        // Eliminar posición 0 y listar
        lista.EliminarAlumnoPosicion(0);
        Console.WriteLine("\n=== Después de eliminar posición 0 ===");
        foreach (Alumno a in lista.Retornar())
            Console.WriteLine(a);
    }

    public static void EjemploDictionary()
    {
        CasoDictionary diccionario = new CasoDictionary();

        // Agregar 3 alumnos
        diccionario.AgregarAlumno(1, new Alumno(1, "Juan", 8.5));
        diccionario.AgregarAlumno(2, new Alumno(2, "María", 9.0));
        diccionario.AgregarAlumno(3, new Alumno(3, "Pedro", 7.5));

        // Listar
        Console.WriteLine("=== Diccionario de alumnos ===");
        foreach (var par in diccionario.DevolverTodos())
            Console.WriteLine($"- Clave: {par.Key} | {par.Value}");

        // Buscar uno que existe
        Alumno? encontrado = diccionario.BuscarPorLegajo(2);
        Console.WriteLine($"\nBúsqueda clave 2: {encontrado}");

        // Buscar uno que no existe
        Alumno? noExiste = diccionario.BuscarPorLegajo(99);
        Console.WriteLine($"Búsqueda clave 99: {(noExiste == null ? "No existe" : noExiste.ToString())}");

        // Eliminar y listar
        diccionario.Eliminar(2);
        Console.WriteLine("\n=== Después de eliminar clave 2 ===");
        foreach (var par in diccionario.DevolverTodos())
            Console.WriteLine($"- Clave: {par.Key} | {par.Value}");
    }

    public static void EjemploLinq()
    {
        CasoLinq linq = new CasoLinq();

        // Usamos la lista predefinida de Libro
        foreach (Libro l in Libro.CrearLista())
            linq.Agregar(l);

        // 1. Primer libro
        Console.WriteLine($"1. Primero: {linq.GetPrimero()?.Titulo}");

        // 2. Último libro
        Console.WriteLine($"2. Último: {linq.GetUltimo()?.Titulo}");

        // 3. Suma de precios
        Console.WriteLine($"3. Total precios: {linq.GetTotalPrecios():C}");

        // 4. Promedio de precios
        Console.WriteLine($"4. Promedio precios: {linq.GetPromedioPrecios():C}");

        // 5. Libros con Id > 15
        Console.WriteLine("\n5. Libros con Id > 15:");
        foreach (Libro l in linq.GetListById())
            Console.WriteLine($"   [{l.Id}] {l.Titulo}");

        // 6. Título y precio formateado
        Console.WriteLine("\n6. Libros formateados:");
        foreach (string s in linq.GetLibros())
            Console.WriteLine($"   {s}");

        // 7. Mayor precio
        Libro? mayor = linq.GetMayorPrecio();
        Console.WriteLine($"\n7. Mayor precio: {mayor?.Titulo} - {mayor?.Precio:C}");

        // 8. Menor precio
        Libro? menor = linq.GetMenorPrecio();
        Console.WriteLine($"8. Menor precio: {menor?.Titulo} - {menor?.Precio:C}");

        // 9. Libros sobre el promedio
        Console.WriteLine("\n9. Libros sobre el promedio:");
        foreach (Libro l in linq.GetMayorPromedio())
            Console.WriteLine($"   {l.Titulo} - {l.Precio:C}");

        // 10. Ordenados por título descendente
        Console.WriteLine("\n10. Ordenados por título (desc):");
        foreach (Libro l in linq.OrdenarDescendente())
            Console.WriteLine($"    {l.Titulo}");
    }
}