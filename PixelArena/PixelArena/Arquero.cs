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
            this.nombre = nombre;
            vida = 90;
            ataque = 20;
            flechas = 5;
            defensa = 1;
        }
        public override bool Atacar(Personaje enemigo)
        {
            bool ataqueRealizado = false;
            if (flechas > 0)
            {
                ataqueRealizado = base.Atacar(enemigo);
            }
            else
            {
                Console.WriteLine($"{nombre} no tiene flechas para disparar!");
            }
            return ataqueRealizado;
        }
        public void Recargar()
        {
            Console.WriteLine($"{nombre} ha recargado su carcaj! (+{FLECHAS_MAX} flechas)");
            flechas += FLECHAS_MAX;
        }
    }
}
