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
            Console.WriteLine("Nace un guerrero!");
            vida = 100;
            ataque = 25;
            defensa = 3;
        }
        public Guerrero() : this("Guerrero sin nombre")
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
