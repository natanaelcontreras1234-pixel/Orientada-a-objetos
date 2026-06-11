using System;

abstract class Animal
{
    public string Nombre { get; set; }
    public int Edad { get; set; }

    public Animal(string nombre, int edad)
    {
        Nombre = nombre;
        Edad = edad;
    }

    public abstract void HacerSonido();

    public void MostrarInfo()
    {
        Console.WriteLine("Nombre: " + Nombre);
        Console.WriteLine("Edad: " + Edad + " años");
    }
}

class Leon : Animal
{
    public Leon(string nombre, int edad) : base(nombre, edad)
    {
    }

    public override void HacerSonido()
    {
        Console.WriteLine(Nombre + " Ruge : Grrrr");
    }
}

class Mono : Animal
{
    public Mono(string nombre, int edad) : base(nombre, edad)
    {
    }

    public override void HacerSonido()
    {
        Console.WriteLine(Nombre + " hace: Uh uh ah ah");
    }
}

class Cuidador
{
    public string Nombre { get; set; }

    public Cuidador(string nombre)
    {
        Nombre = nombre;
    }

    public void AlimentarAnimal(Animal animal)
    {
        Console.WriteLine(Nombre + " está alimentando a " + animal.Nombre);
    }
}

class Jaula
{
    private int capacidad;
    private int cantidadAnimales;

    public Jaula(int capacidad)
    {
        this.capacidad = capacidad;
        cantidadAnimales = 0;
    }

    public void AgregarAnimal()
    {
        if (cantidadAnimales < capacidad)
        {
            cantidadAnimales++;
            Console.WriteLine("Animal agregado a la jaula.");
        }
        else
        {
            Console.WriteLine("La jaula está llena.");
        }
    }

    public void MostrarEstado()
    {
        Console.WriteLine("Animales en la jaula: " + cantidadAnimales + "/" + capacidad);
    }
}

class Veterinario
{
    public string Nombre { get; set; }

    public Veterinario(string nombre)
    {
        Nombre = nombre;
    }

    public void RevisarAnimal(Animal animal)
    {
        Console.WriteLine("El veterinario " + Nombre + " está revisando a " + animal.Nombre);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Leon leon = new Leon("Simba", 5);
        Mono mono = new Mono("Tito", 3);

        Cuidador cuidador = new Cuidador("Carlos");
        Veterinario veterinario = new Veterinario("Ana");
        Jaula jaula = new Jaula(2);

        Console.WriteLine("SISTEA DE ZOOLÓGICO ");

        leon.MostrarInfo();
        leon.HacerSonido();

        Console.WriteLine();

        mono.MostrarInfo();
        mono.HacerSonido();

        Console.WriteLine();

        cuidador.AlimentarAnimal(leon);
        veterinario.RevisarAnimal(mono);

        Console.WriteLine();

        jaula.AgregarAnimal();
        jaula.AgregarAnimal();
        jaula.AgregarAnimal();
        jaula.MostrarEstado();
    }
}