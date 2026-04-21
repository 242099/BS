using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica2Moviles.Modelo
{
    [Table("categorias")]
    public class Categoria
    {
        [PrimaryKey, AutoIncrement]

        public int idCategoria { get; set; }

        public string nombre { get; set; } = null!;

    }
}
