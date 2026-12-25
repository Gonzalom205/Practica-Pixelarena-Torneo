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
            this.nombre = nombre;
            vida = 140;
            ataque = 10;
            defensa = 10;
        }
        public override bool Atacar(Personaje enemigo)
        {
            return base.Atacar(enemigo);
        }
    }
}
