using Dsw2026Ej11.Domain;

namespace Dsw2026Ej11.Collections;

//Crear un campo que represente una lista de alumnos (List<>)
//Incluir un método para agregar alumnos a la lista
//Incluir un método para retornar la lista
//Incluir un método para buscar un alumno por nombre
//Incluir un método para eliminar un alumno (debe recibir un alumno)
//Incluir un método para eliminar un alumno en una determinada posición de la lista
public class CasoList
{

    // Creo el campo que representa la lista de alumnos.
    private List<Alumno> _alumnos = new List<Alumno>();

    public void Agregar(Alumno alumno) => _alumnos.Add(alumno);
    public List<Alumno> Retornar() => _alumnos;

    public Alumno? BuscarPorNombre(String nombre)
    {

        return _alumnos.Find(alu => alu.Nombre == nombre); //Aqui usamos el metodo aprendido en clase, find. El cual tiene un predicado.

    }
    public void EliminarAlumno(Alumno alumno) => _alumnos.Remove(alumno); 

    public void EliminarAlumnoPosicion(int index) => _alumnos.RemoveAt(index);



}
