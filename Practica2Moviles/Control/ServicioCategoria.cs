using Practica2Moviles.Modelo;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica2Moviles.Control
{
    public class ServicioCategoria
    {
        SQLiteConnection conn;
        public ServicioCategoria()
        {
            this.conn = new
                SQLiteConnection(System.IO.Path.Combine(FileSystem.AppDataDirectory, "libreria.db3"));
        }
        public void insertar(Categoria categoria)
        {
            conn.Insert(categoria);
        }
        public void modificar(Categoria categoria)

        {
            if (categoria != null)
            {
                conn.Delete(categoria);
            }
        }
        public Categoria buscar(string nombre)
        {
            List<Categoria> lista = conn.Table<Categoria>().ToList();
            foreach (Categoria c in lista)
            {
                if (c.nombre == nombre)
                    return c;
            }
            return null;
        }
        public List<Categoria> listarCategorias()
        {
            return conn.Table<Categoria>().ToList();
        }

    }

}
