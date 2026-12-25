using System;
using System.Collections.Generic;
using System.Text;

namespace PixelArena
{
    internal class Personaje
    {
        protected string nombre;
        protected int vida = 100;
        protected int ataque = 20;
        protected int defensa = 5;
        static int contadorPersonajes = 0;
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
        public int ContadorPersonajes
        {
            get { return contadorPersonajes; }
            set { contadorPersonajes = value; }

        }
        public Personaje(string nombre)
        {
            ContadorPersonajes++;
            Console.WriteLine("Nace un personaje!");
            this.nombre = nombre;
        }
        public Personaje() : this("Personaje sin nombre")
        {

        }
        public virtual void MostrarFicha()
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
