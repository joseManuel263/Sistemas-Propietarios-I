using MiPrimerProyecto;
using System.Text.Json;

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