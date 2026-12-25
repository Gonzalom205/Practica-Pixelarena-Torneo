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
            Console.WriteLine("Nace un sanador!");
            vidaMaxima = 130;
            Vida = 130;
            ataque = 10;
            pociones = 3;
            defensa = 3;
        }
        public Sanador() : this("Sanador sin nombre")
        {

        }
        public override bool Atacar(Personaje enemigo)
        {
            return base.Atacar(enemigo);
        }
        public override void MostrarFicha()
        {
            base.MostrarFicha();
            Console.WriteLine($"Pociones: {pociones}");
        }
    }
}
