using Practica2Moviles.Modelo;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica2Moviles.Control
{
    internal class ServicioLibro
    {
        SQLiteConnection conn;
        public ServicioLibro()
        {
            this.conn = new
            SQLiteConnection(System.IO.Path.Combine(FileSystem.AppDataDirectory, "libreria.db3"));
            
        }

        public void insertar(Libro libro)
        {
            conn.Insert(libro);
        }
        public void modificar(Libro l) 
        {
            conn.Update(l);
        }

        public bool eliminar(Libro libro)
        {
            if(libro != null)
            {
                conn.Delete(libro);
                return true;
            }
            return false;
        }

        public Libro buscar(string titulo)
        {
            List<Libro> lista = conn.Table<Libro>().ToList();
            foreach(Libro l in lista)
            {
                if (l.isbn == titulo)
                    return l;
            }
            return null;
        }
        public List<Libro> listarLibros()
        {
            return conn.Table<Libro>().ToList();
        }

    }
}
