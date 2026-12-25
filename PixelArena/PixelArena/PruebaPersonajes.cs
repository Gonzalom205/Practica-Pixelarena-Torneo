namespace PixelArena
{
    internal class PruebaPersonajes
    {
        static void Main(string[] args)
        {
            Mago personaje1 = new Mago("Merlín el Sabio");
            Guerrero personaje2 = new Guerrero();
            personaje1.MostrarFicha();
            personaje2.MostrarFicha();
            personaje1.Atacar(personaje2);
            personaje2.Atacar(personaje1);
            personaje1.MostrarFicha();
            personaje2.MostrarFicha();
            personaje1.Meditar();
            personaje1.MostrarFicha();
            personaje2.MostrarFicha();
            Console.WriteLine(personaje1.ContadorPersonajes);
            Console.WriteLine(personaje2.ContadorPersonajes);
            Console.WriteLine(personaje1.ToString());
            Console.WriteLine(personaje2.ToString());

        }
    }
}
