using Dapper;
using Microsoft.Data.Sqlite;
using prueba_apps_moviles.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace prueba_apps_moviles.Data
{
    public class Canciones
    {
        private SqliteConnection _connection;

        public Canciones(string nombreBdd)
        {
            string rutaBdd = Path.Combine(FileSystem.AppDataDirectory, nombreBdd);
            var connectionString = $"Data Source={rutaBdd}";

            _connection = new SqliteConnection(connectionString);
            _connection.Open();

            // Habilitar claves foráneas en SQLite
            _connection.Execute("PRAGMA foreign_keys = ON;");

            string tablaSQL = @"CREATE TABLE IF NOT EXISTS Canciones (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    AlbumId INTEGER NOT NULL,
                                    NumeroPista INTEGER NOT NULL,
                                    Nombre TEXT NOT NULL,
                                    Colaboradores TEXT,
                                    Duracion TEXT NOT NULL,
                                    Reproducciones TEXT,
                                    EsExplicita INTEGER NOT NULL DEFAULT 0,
                                    EsFavorita INTEGER NOT NULL DEFAULT 0,
                                    FOREIGN KEY (AlbumId) REFERENCES Albumes(Id) ON DELETE CASCADE
                                );";

            _connection.Execute(tablaSQL);
        }

        // Operaciones CRUD
        public Cancion Insertar(Cancion cancion)
        {
            string sql = @"INSERT INTO Canciones(AlbumId, NumeroPista, Nombre, Colaboradores, Duracion, Reproducciones, EsExplicita, EsFavorita)
                           VALUES (@AlbumId, @NumeroPista, @Nombre, @Colaboradores, @Duracion, @Reproducciones, @EsExplicita, @EsFavorita);
                           SELECT last_insert_rowid();";

            int nuevoId = _connection.ExecuteScalar<int>(sql, cancion);
            cancion.Id = nuevoId;

            return cancion;
        }

        public List<Cancion> Leer()
        {
            string sql = "SELECT * FROM Canciones ORDER BY NumeroPista";
            return _connection.Query<Cancion>(sql).AsList();
        }

        // Método clave para el Maestro-Detalle: trae solo las canciones de un Álbum
        public List<Cancion> LeerPorAlbumId(int albumId)
        {
            string sql = @"SELECT * FROM Canciones 
                           WHERE AlbumId = @AlbumId 
                           ORDER BY NumeroPista";
            return _connection.Query<Cancion>(sql, new { AlbumId = albumId }).AsList();
        }

        public Cancion LeerPorId(int id)
        {
            string sql = @"SELECT * FROM Canciones WHERE Id = @Id";
            return _connection.QueryFirstOrDefault<Cancion>(sql, new { Id = id });
        }

        public bool Actualizar(Cancion cancion)
        {
            string sql = @"UPDATE Canciones 
                           SET AlbumId = @AlbumId,
                               NumeroPista = @NumeroPista,
                               Nombre = @Nombre,
                               Colaboradores = @Colaboradores,
                               Duracion = @Duracion,
                               Reproducciones = @Reproducciones,
                               EsExplicita = @EsExplicita,
                               EsFavorita = @EsFavorita
                           WHERE Id = @Id";

            int filasAfectadas = _connection.Execute(sql, cancion);
            return filasAfectadas > 0;
        }

        public bool Eliminar(int id)
        {
            string sql = @"DELETE FROM Canciones WHERE Id = @Id";
            int filasAfectadas = _connection.Execute(sql, new { Id = id });
            return filasAfectadas > 0;
        }
    }
}
