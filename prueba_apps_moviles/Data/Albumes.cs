using Dapper;
using Microsoft.Data.Sqlite;
using prueba_apps_moviles.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace prueba_apps_moviles.Data
{
    public class Albumes
    {
        private SqliteConnection _connection;

        public Albumes(string nombreBdd)
        {
            string rutaBdd = Path.Combine(FileSystem.AppDataDirectory, nombreBdd);
            var connectionString = $"Data Source={rutaBdd}";

            _connection = new SqliteConnection(connectionString);
            _connection.Open();

            // Habilitar claves foráneas en SQLite
            _connection.Execute("PRAGMA foreign_keys = ON;");

            string tablaSQL = @"CREATE TABLE IF NOT EXISTS Albumes (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Titulo TEXT NOT NULL,
                                    Artista TEXT NOT NULL,
                                    Genero TEXT NOT NULL,
                                    Disquera TEXT NOT NULL,
                                    Anio INTEGER NOT NULL,
                                    ColorPortada TEXT NOT NULL
                                );";

            _connection.Execute(tablaSQL);
        }

        // Operaciones CRUD
        public Album Insertar(Album album)
        {
            string sql = @"INSERT INTO Albumes(Titulo, Artista, Genero, Disquera, Anio, ColorPortada)
                            VALUES (@Titulo, @Artista, @Genero, @Disquera, @Anio, @ColorPortada);
                            SELECT last_insert_rowid();";
            int nuevoId = _connection.ExecuteScalar<int>(sql, album);
            album.Id = nuevoId;

            return album;
        }

        public List<Album> Leer()
        {
            string sql = "SELECT * FROM Albumes";
            return _connection.Query<Album>(sql).AsList();
        }

        public Album LeerPorId(int Id)
        {
            string sql = @"SELECT * FROM Albumes WHERE Id = @Id";
            return _connection.QueryFirstOrDefault<Album>(sql, new { Id = Id });
        }

        public bool Actualizar(Album album)
        {
            string sql = @"UPDATE Albumes 
                           SET Titulo = @Titulo,
                               Artista = @Artista,
                               Genero = @Genero,
                               Disquera = @Disquera,
                               Anio = @Anio,
                               ColorPortada = @ColorPortada
                           WHERE Id = @Id";

            int filasAfectadas = _connection.Execute(sql, album);
            return filasAfectadas > 0;
        }

        public bool Eliminar(int id)
        {
            string sql = @"DELETE FROM Albumes WHERE Id = @Id";
            int filasAfectadas = _connection.Execute(sql, new { Id = id });
            return filasAfectadas > 0;
        }
    }
}
