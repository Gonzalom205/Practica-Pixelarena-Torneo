using System;
using System.Collections.Generic;
using System.Text;

namespace PixelArena
{
    internal class Guerrero : Personaje
    {
        // Daño medio, vida media, defensa media
        public Guerrero(string nombre) : base(nombre)
        {
            this.nombre = nombre;
            vida = 100;
            ataque = 25;
            defensa = 3;
        }
        public override bool Atacar(Personaje enemigo)
        {
            return base.Atacar(enemigo);
        }
    }
}
