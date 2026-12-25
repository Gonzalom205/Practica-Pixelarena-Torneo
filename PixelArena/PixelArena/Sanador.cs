using System;
using System.Collections.Generic;
using System.Text;

namespace PixelArena
{
    internal class Sanador : Personaje
    {
        // Vida alta, daño bajo, defensa media, puede curar con pociones limitadas
        int pociones;
        public Sanador(string nombre) : base(nombre)
        {
            this.nombre = nombre;
            vida = 130;
            ataque = 10;
            pociones = 3;
            defensa = 3;
        }
        public override bool Atacar(Personaje enemigo)
        {
            return base.Atacar(enemigo);
        }
    }
}
