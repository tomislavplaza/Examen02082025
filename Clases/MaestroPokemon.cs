using System;

namespace Examen.Clases
{
    public class MaestroPokemon
    {
        // Atrib.
        private string id;
        private string rango;
        private int medallas;
        private int experiencia;
        private string especialidad;        
        private double puntuacionTotal;     
        private DateTime fechaRegistro;     

        
        public MaestroPokemon(string id, string rango, int medallas, int experiencia)
        {
            this.id = id;
            this.rango = rango;
            this.medallas = medallas;
            this.experiencia = experiencia;

            // Atr. Calc. Autom
            this.especialidad = medallas >= 8 ? "Elite" : "Regular";
            this.puntuacionTotal = (medallas * 1.5) + (experiencia * 2);
            this.fechaRegistro = DateTime.Now;
        }

        // Prop. public
        public string Id { get => id; set => id = value; }
        public string Rango { get => rango; set => rango = value; }
        public int Medallas { get => medallas; set => medallas = value; }
        public int Experiencia { get => experiencia; set => experiencia = value; }

        // Lectura
        public string Especialidad => especialidad;
        public double PuntuacionTotal => puntuacionTotal;
        public DateTime FechaRegistro => fechaRegistro;
    }
}