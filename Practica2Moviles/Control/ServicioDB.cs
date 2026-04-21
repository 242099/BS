using Practica2Moviles.Modelo;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica2Moviles.Control
{
    public class ServicioDB
    {
        string _dbPath;
        SQLiteConnection conn;
    

    public void crear()
        {
            _dbPath = Path.Combine(FileSystem.AppDataDirectory, "libreria.db3");
            conn = new SQLiteConnection(_dbPath);
            conn.CreateTable<Libro>();
            conn.CreateTable<Categoria>();
        }

    } 
}
