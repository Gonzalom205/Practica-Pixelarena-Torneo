namespace PixelArena
{
    internal class PruebaPersonajes
    {
        static void Main(string[] args)
        {
            Personaje personaje1 = new Personaje("Alberto el Fuerte", 5, 3, 2);
            Personaje personaje2 = new Personaje("Pablo el Grande", 7, 1, 1);
            personaje1.Atacar();
            personaje2.Atacar();
        }
    }
}
