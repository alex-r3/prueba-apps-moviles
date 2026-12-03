using System;
using System.Collections.Generic;
using System.Text;

namespace prueba_apps_moviles.Models
{
    public class Album
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Artista { get; set; }
        public string Genero { get; set; }
        public string Disquera { get; set; }
        public int Anio { get; set; }
        public string ColorPortada { get; set; }
        public List<Cancion> Canciones { get; set; }
    }
}
