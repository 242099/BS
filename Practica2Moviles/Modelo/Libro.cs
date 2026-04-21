using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica2Moviles.Modelo
{
    [Table("libros")]
    public class Libro
    {
        [PrimaryKey, AutoIncrement]

        public int idLibro {  get; set; }

        [MaxLength(20), Unique]

        public string isbn { get; set; } = null!;

        public string titulo { get; set; } = null!;

        public string autor {  get; set; } = null!;

        public string editorial { get; set; } = null!;

        public string categoria { get; set; } = null!;

        public int numeroEdicion {  get; set; } 

    }
}
