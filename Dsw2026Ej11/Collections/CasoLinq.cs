using Dsw2026Ej11.Domain;

namespace Dsw2026Ej11.Collections;

/*
 * Para cada punto crear un método que permita:
 * 1. Obtener el primer libro (GetPrimero)
 * 2. Obtener el último libro (GetUltimo)
 * 3. Obtener la suma de precios (GetTotalPrecios)
 * 4. Obtener el promedio de precios (GetPromedioPrecios)
 * 5. Obtener la lista de libros con Id mayor a 15 (GetListById)
 * 6. Obtener una lista de cada libro con su título y precio en formato moneda (GetLibros) (debe retornar una lista de string)
 * 7. Obtener el libro con el precio más alto (GetMayorPrecio)
 * 8. Obtener el libro con el precio más bajo (GetMenorPrecio)
 * 9. Obtener los libros cuyo precio sea mayor al promedio (GetMayorPromedio)
 * 10. Obtener los libros ordenados por título de forma descendente
 * En todos los casos debe aplicarse LINQ
 */
public class CasoLinq
{
    private List<Libro> _libros = new List<Libro>();
    
    public void Agregar(Libro libro)  => _libros.Add(libro);

    public Libro? GetPrimero() => _libros.FirstOrDefault(); //Si la coleccion es nula, en first o firstordefault devuelve null. 

    public Libro? GetUltimo() => _libros.LastOrDefault();

    public decimal GetTotalPrecios() => _libros.Sum(l => l.Precio);

    public decimal GetPromedioPrecios() => _libros.Average(l => l.Precio);

    public IEnumerable<Libro> GetListById() => _libros.Where(l => l.Id > 15).ToList();

    public IEnumerable<String> GetLibros() => _libros.Select(l => $"{l.Titulo}, Precio: {l.Precio:C}").ToList(); //Usar Ienumerable, ya que el Ienumerable devuelve una list de las iteraciones, el List<> Devuelve todo, usando mas recursos.

    public Libro? GetMayorPrecio() => _libros.MaxBy(l => l.Precio);

    public Libro? GetMenorPrecio() => _libros.MinBy(l => l.Precio);

    public IEnumerable<Libro> GetMayorPromedio()
    {
        decimal promedio = GetPromedioPrecios();
        return _libros.Where(l => l.Precio > promedio).ToList();

    }

    public IEnumerable<Libro> OrdenarDescendente() => _libros.OrderByDescending(l => l.Titulo).ToList();
}
