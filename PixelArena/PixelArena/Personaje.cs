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
        public Personaje(string nombre)
        {
            this.nombre = nombre;
            vida = 100;
            ataque = 20;
            defensa = 5;
        }
        public void MostrarFicha()
        {
            Console.WriteLine($"Nombre: {nombre}");
            Console.WriteLine($"Vida: {vida}");
            Console.WriteLine($"Ataque: {ataque}");
            Console.WriteLine($"Defensa: {defensa}");
        }
        public virtual bool Atacar(Personaje enemigo)
        {
            bool ataqueRealizado = true;
            int danyo = Ataque - enemigo.Defensa;
            enemigo.Vida -= danyo;
            Console.WriteLine($"{nombre} ha atacado a {enemigo.Nombre} por {danyo} de daño!");
            return ataqueRealizado;
        }

    }
}
