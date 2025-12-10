// TODO PATRON SINGLETON

using System;
using System.Security.Cryptography.X509Certificates;
public class logger 
{
    private static logger _instancia = new logger();
    // usamos el contructor privado para evitar que se creen instancias desde fuera de la clase
    private logger() 
    {
     
    }
    // usamos una propiedad publica para acceder a la instancia
    public static logger Instancia 
    {
        get { return _instancia; }
    }

    public void Log(string message) 
    {
        Console.WriteLine($"[LOG] {message}");
    }
}

class Program 
{

    static void Main(string[] args) 
    {
    logger logger1 = logger.Instancia;
    logger logger2 = logger.Instancia;

        logger1.Log("Hola desde el Log");
        Console.WriteLine($"Es la misma instancia {object.ReferenceEquals(logger1, logger2)}");
        //BASICAMENTE PERMITE QUE NO SE HAGA MAS DE UNA INSTANCIA
    }
}