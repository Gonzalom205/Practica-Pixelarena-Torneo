using System;
using System.Collections.Generic;
using System.Text;

namespace PixelArena
{
    internal class Personaje
    {
        protected string nombre;
        protected int vida;
        protected int ataque;
        protected int defensa;
        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        public int Vida
        {
            get { return vida; }
            set { vida = value; }
        }
        public int Ataque 
        {
            get { return ataque; }
            set { ataque = value; }
        }
        public int Defensa
        {
            get { return defensa; }
            set { defensa = value; }
        }
        public Personaje(string nombre, int vida, int ataque, int defensa)
        {
            this.nombre = nombre;
            this.vida = vida;
            this.ataque = ataque;
            this.defensa = defensa;
        }
        public void MostrarFicha()
        {
            Console.WriteLine($"Nombre: {nombre}");
            Console.WriteLine($"Vida: {vida}");
            Console.WriteLine($"Ataque: {ataque}");
            Console.WriteLine($"Defensa: {defensa}");
        }
        public void Atacar()
        {
            Console.WriteLine($"{nombre} ataca!");
        }

    }
}
