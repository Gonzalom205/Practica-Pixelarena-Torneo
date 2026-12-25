namespace PixelArena
{
    internal class PruebaPersonajes
    {
        static void Main(string[] args)
        {
            Mago personaje1 = new Mago("Merlin el Sabio");
            Arquero personaje2 = new Arquero("Arthur el Tirador");
            personaje1.MostrarFicha();
            personaje2.MostrarFicha();
            personaje1.Atacar(personaje2);
            personaje2.Atacar(personaje1);
            personaje1.MostrarFicha();
            personaje2.MostrarFicha();
        }
    }
}
