using System;
using System.Collections.Generic;
using System.Text;

namespace PixelArena
{
    internal class Personaje
    {
        protected string nombre;
        protected int vida;
        protected int vidaMaxima = 100;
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
            set 
            {
                if (value > vidaMaxima) // Usado por cada hijo independiente usando su vida máxima iniciado en sus constructores
                {
                    vida = vidaMaxima;
                }
                else if (vida < 0)
                {
                    vida = 0;
                }
                else
                {
                    vida = value;
                }
            }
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
        public string Estado
        {
            get
            {
                string estado = "";
                if (Vida <= vidaMaxima/3)
                {
                    estado = "Al borde de la muerte";
                }
                else if (Vida < vidaMaxima)
                {
                    estado = "Herido";
                }
                else
                {
                    estado = "Sanado";
                }
                return estado;
            }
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
            if (danyo < 0)
            {
                danyo = 1;
            }
            if (this is Guerrero)
            {
                Random random = new Random();
                int critico = random.Next(101);
                if (critico > 70)
                {
                    Console.WriteLine($"{nombre} ha hecho un golpe crítico!");
                    danyo = (int) (danyo * 1.5);
                }
            }
            enemigo.Vida -= danyo;
            Console.WriteLine($"{nombre} ha atacado a {enemigo.Nombre} por {danyo} de daño!");
            return ataqueRealizado;
        }
        public override string ToString()
        {
            return $"{nombre}: {Estado}";
        }
    }
}
