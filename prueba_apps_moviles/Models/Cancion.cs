using System;
using System.Collections.Generic;
using System.Text;

namespace prueba_apps_moviles.Models
{
    public class Cancion
    {
        public int Id { get; set; }
        public int AlbumId { get; set; }
        public int NumeroPista { get; set; }
        public string Nombre { get; set; }
        public string Colaboradores { get; set; }
        public string Duracion { get; set; }
        public string Reproducciones { get; set; }
        public bool EsExplicita { get; set; }
        public bool EsFavorita { get; set; }
    }
}
