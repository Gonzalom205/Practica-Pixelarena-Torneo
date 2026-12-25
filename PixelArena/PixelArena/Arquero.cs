using System;
using System.Collections.Generic;
using System.Text;

namespace PixelArena
{
    internal class Arquero : Personaje
    {
        // Daño medio que ignora defensa, flechas recargables, defensa baja, vida media
        const byte FLECHAS_MAX = 10;
        int flechas;
        public Arquero(string nombre) : base(nombre)
        {
            Console.WriteLine("Nace un arquero!");
            vidaMaxima = 80;
            Vida = 90;
            ataque = 20;
            flechas = FLECHAS_MAX;
            defensa = 1;
        }
        public Arquero() : this("Arquero sin nombre")
        {

        }
        public override bool Atacar(Personaje enemigo)
        {
            bool ataqueRealizado = false;
            if (flechas > 0)
            {
                ataqueRealizado = base.Atacar(enemigo);
                flechas--;
            }
            else
            {
                Console.WriteLine($"{nombre} no tiene flechas para disparar!");
            }
            return ataqueRealizado;
        }
        public void Recargar()
        {
            Console.WriteLine($"{nombre} ha recargado su carcaj! (+{FLECHAS_MAX - flechas} flecha/s)");
            flechas = FLECHAS_MAX;
        }
        public override void MostrarFicha()
        {
            base.MostrarFicha();
            Console.WriteLine($"Flechas: {flechas}/{FLECHAS_MAX}");
        }
    }
}
