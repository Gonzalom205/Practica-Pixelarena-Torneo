using System;
using System.Collections.Generic;
using System.Text;

namespace PixelArena
{
    internal class Gigante : Personaje
    {
        // Mucha defensa, mucha vida, poco ataque
        public Gigante(string nombre) : base(nombre)
        {
            Console.WriteLine("Nace un gigante!");
            vidaMaxima = 140;
            Vida = 140;
            ataque = 10;
            defensa = 10;
        }
        public Gigante() : this("Gigante sin nombre")
        {

        }
        public override bool Atacar(Personaje enemigo)
        {
            return base.Atacar(enemigo);
        }
        public override void MostrarFicha()
        {
            base.MostrarFicha();
        }
    }
}
