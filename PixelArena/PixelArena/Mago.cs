using System;
using System.Collections.Generic;
using System.Text;

namespace PixelArena
{
    internal class Mago : Personaje
    {
        // Daño muy alto, vida baja, defensa baja, usa 1 de mana para atacar, puede recargarlo meditando
        const byte GANANCIA_MANA = 3;
        int mana;
        public Mago(string nombre) : base(nombre)
        {
            this.nombre = nombre;
            vida = 70;
            ataque = 35;
            mana = 2;
            defensa = 0;
        }
        public override bool Atacar(Personaje enemigo)
        {
            bool ataqueRealizado = false;
            if (mana > 0)
            {
                ataqueRealizado = base.Atacar(enemigo);
                mana--;
            }
            else
            {
                Console.WriteLine($"{nombre} no tiene mana para atacar!");
            }
            return ataqueRealizado;
        }
        public void Meditar()
        {
            Console.WriteLine($"{nombre} se ha puesto a meditar y ha ganado {GANANCIA_MANA} de mana! ");
            mana += GANANCIA_MANA;
        }
    }
}
