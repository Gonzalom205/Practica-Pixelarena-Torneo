namespace PixelArena
{
    internal class PruebaPersonajes
    {
        static void Main(string[] args)
        {
            Mago personaje1 = new Mago("Merlín el Sabio");
            Arquero personaje2 = new Arquero();
            personaje1.MostrarFicha();
            personaje2.MostrarFicha();
            personaje1.Atacar(personaje2);
            personaje2.Atacar(personaje1);
            personaje1.MostrarFicha();
            personaje2.MostrarFicha();
            personaje1.Meditar();
            personaje2.Recargar();
            personaje1.MostrarFicha();
            personaje2.MostrarFicha();
            Console.WriteLine(personaje1.ContadorPersonajes);
            Console.WriteLine(personaje2.ContadorPersonajes);

        }
    }
}
