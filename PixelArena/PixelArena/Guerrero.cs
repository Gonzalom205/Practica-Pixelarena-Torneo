using System;
using System.Collections.Generic;
using System.Text;

namespace PixelArena
{
    internal class Guerrero : Personaje
    {
        // Daño medio, vida media, defensa media, puede hacer criticos con el doble de daño
        public Guerrero(string nombre) : base(nombre)
        {
            Console.WriteLine("Nace un guerrero!");
            vidaMaxima = 100;
            Vida = 100;
            ataque = 20;
            defensa = 2;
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
