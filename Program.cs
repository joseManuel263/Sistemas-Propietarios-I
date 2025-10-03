using MiPrimerProyecto;
using System.Text.Json;
using Newtonsoft.Json;

/*
var perro = new Perro("Zayu");
var animal = new Animal("Cow");
var pajaro = new Pajaro("Pajarraco");

perro.Ladrar();
perro.Presentarse();
animal.Presentarse();
pajaro.Presentarse();
pajaro.Volar();


var lap = new Almacen();

lap.Guardar("lap");
lap.Obtener();

var cajaEntero = new Caja<int>();

cajaEntero.Guardar(5);
Console.WriteLine($"Contenido de caja: {cajaEntero.Sacar()}");

var cajaTexto = new Caja<string>();
cajaTexto.Guardar("computadora");
Console.WriteLine($"Contenido de caja: {cajaTexto.Sacar()}");

var lista = new Repositorio<int>();
lista.Agregar(1);
lista.Agregar(2);
lista.Agregar(3);
lista.Agregar(4);
lista.Agregar(5);
lista.Agregar(6);
lista.Agregar(7);

Console.WriteLine($"elemento: {lista.Get(2)}\n");

// Serializacion y deserializacion...

var alumno = new Alumno{ Nombre = "Jose", Edad = 21};
Console.WriteLine($"Alumno: {alumno}");
Console.WriteLine($"Alumno: {alumno.Nombre} - {alumno.Edad}");

string json = JsonSerializer.Serialize(alumno);
Console.WriteLine($"JSON: {json}");

var obj = JsonSerializer.Deserialize<Alumno>(json);
Console.WriteLine($"obj: {obj.Nombre} - {obj.Edad}\n");

// programacion funcional
List<int> numeros = new List<int>{1,2,3,4,5,6,7,8,9,10};

// imperativo
Console.Write("Imperativo: ");
foreach (var numero in numeros)
{
    Console.Write($"{numero*2} ");
}

// funcional con lambda
Console.WriteLine("Funcional:");
numeros.ForEach(n => Console.Write($" {n*2}"));

// el cuadrado de x
Func<int, int> cuadrado = x => x * x;
Console.WriteLine($"\nEl cuadrado de 5 es: {cuadrado(5)}");

// multiplique x * 10
Func<int, int> multiplique = x => x * 10;
Console.WriteLine($"El resultado de multiplicar 5 * 10 es: {multiplique(5)}");

// devuelva true si el numero es par
Func<int, bool> esPar = x => x % 2 == 0;
Console.WriteLine($"El numero 5 es par: {esPar(5)}");

// for funcional completo
numeros.ForEach(n => Console.Write($"\nNumero: {n}\nEl numero {n} al cuadrado es: {cuadrado(n)}\nEl numero {n} multiplicado por 10 es: {multiplique(n)}\nEl numero {n} es par: {esPar(n)}\n"));

// LINQ (Language Integrated Query)
List<string> nombres = new List<string>{"Ana", "Luis", "Kana", "Maria", "Juan", "Alberto", "Beatriz", "Carla"};
var resultado = nombres.Where(n => n.StartsWith("A"));
Console.Write($"Nombres que empiezan con A: {string.Join(", ", resultado)}\n");

var ordenados = nombres.OrderBy(n => n);
Console.Write($"Nombres ordenados: {string.Join(", ", ordenados)}\n");

var transformados = nombres.Select(n => n.ToUpper());
Console.Write($"Nombres en mayusculas: {string.Join(", ", transformados)}\n");

// obtener los numeros pares
var pares = numeros.Where(n => n % 2 == 0);
Console.WriteLine($"\nNumeros pares: {string.Join(", ", pares)}");

// obtener los numeros mayores a 5
var mayores = numeros.Where(n => n > 5);
Console.WriteLine($"Numeros mayores a 5: {string.Join(", ", mayores)}");

// obtener la suma de todos
var suma = numeros.Sum();
Console.WriteLine($"La suma de todos {suma}");
*/

// Serialización, Lambda, LINQ

// paso 1
List<AlumnoTConCalificacion> alumnoConCalificacion = new List<AlumnoTConCalificacion>{};
alumnoConCalificacion.Add(new AlumnoTConCalificacion { Nombre = "Jose", Edad = 21, Calificacion = 8.5 });
alumnoConCalificacion.Add(new AlumnoTConCalificacion { Nombre = "Oscar", Edad = 22, Calificacion = 9.0 });
alumnoConCalificacion.Add(new AlumnoTConCalificacion { Nombre = "Alexis", Edad = 20, Calificacion = 7.5 });
alumnoConCalificacion.Add(new AlumnoTConCalificacion { Nombre = "Miguel", Edad = 23, Calificacion = 10.0 });
alumnoConCalificacion.Add(new AlumnoTConCalificacion { Nombre = "Armani", Edad = 21, Calificacion = 6.5 });

// paso 2
List<string> alumnoConCalificacionJson = new List<string>();
foreach (var alumno in alumnoConCalificacion)
{
    Console.WriteLine($"Alumno: {alumno.Nombre} - {alumno.Edad} - {alumno.Calificacion}");
    alumnoConCalificacionJson.Add(JsonConvert.SerializeObject(alumno));
    Console.WriteLine($"Alumno JSON: {alumnoConCalificacionJson.Last()}");
}

Console.WriteLine();

// paso 3
List<AlumnoTConCalificacion> alumnosDeserializados = new List<AlumnoTConCalificacion>();
foreach (var alumnoJson in alumnoConCalificacionJson)
{
    var obj = JsonConvert.DeserializeObject<AlumnoTConCalificacion>(alumnoJson);
    if (obj != null)
    {
        alumnosDeserializados.Add(obj);
        Console.WriteLine($"Alumno Deserializado: {obj.Nombre} - {obj.Edad} - {obj.Calificacion}");
    }
}

// paso 4
Func<List<AlumnoTConCalificacion>, double> promedio = lista => lista.Sum(x => x.Calificacion) / lista.Count;
Console.WriteLine($"\nEl promedio de calificaciones es: {promedio(alumnosDeserializados)}");

Func<List<AlumnoTConCalificacion>, double> maximo = lista => lista.Max(x => x.Calificacion);
Console.WriteLine($"La calificacion maxima es: {maximo(alumnosDeserializados)}");

Func<List<AlumnoTConCalificacion>, double> minimo = lista => lista.Min(x => x.Calificacion);
Console.WriteLine($"La calificacion minima es: {minimo(alumnosDeserializados)}");

Func<List<AlumnoTConCalificacion>, double> sumaTotal = lista => lista.Sum(x => x.Calificacion);
Console.WriteLine($"La suma total de calificaciones es: {sumaTotal(alumnosDeserializados)}");

Func<List<AlumnoTConCalificacion>, int> totalAlumnos = lista => lista.Count;
Console.WriteLine($"El total de alumnos es: {totalAlumnos(alumnosDeserializados)}");

Func<List<AlumnoTConCalificacion>, double> promedioAprobados = lista => lista.Where(a => a.Calificacion >= 8.0).Sum(x => x.Calificacion) / lista.Where(a => a.Calificacion >= 8.0).Count();
Console.WriteLine($"El promedio de calificaciones de los alumnos aprobados es: {promedioAprobados(alumnosDeserializados)}");

Func<List<AlumnoTConCalificacion>, int> totalAprobados = lista => lista.Where(a => a.Calificacion >= 8.0).Count();
Console.WriteLine($"El total de alumnos aprobados es: {totalAprobados(alumnosDeserializados)}");

// paso 5
var aprobados = alumnosDeserializados.Where(a => a.Calificacion >= 8.0);
Console.WriteLine($"\nAlumnos aprobados: [{string.Join(", ", aprobados.Select(a => a.Nombre))}]");

var ordenados = alumnosDeserializados.OrderBy(a => a.Nombre);
Console.WriteLine($"Alumnos ordenados por nombre: [{string.Join(", ", ordenados.Select(a => a.Nombre))}]");