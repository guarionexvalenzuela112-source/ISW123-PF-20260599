using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Data.Sqlite;

namespace Gimnasio
{
    // Fila leída de la base. Plan = "Mensual" | "Trimestral" | "Anual"; Tipo = "Regular" | "Premium".
    public record FilaMiembro(long Id, string Nombre, int Edad, DateTime FechaInscripcion, string Plan, string Tipo);

    public class GimnasioDb
    {
        private readonly string _cs;

        public GimnasioDb(string ruta = "gimnasio.db")
        {
            _cs = $"Data Source={ruta}";
            Inicializar();
        }

        private SqliteConnection Abrir()
        {
            var con = new SqliteConnection(_cs);
            con.Open();
            using var pragma = con.CreateCommand();
            pragma.CommandText = "PRAGMA foreign_keys = ON;";
            pragma.ExecuteNonQuery();
            return con;
        }

        private void Inicializar()
        {
            using var con = Abrir();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Miembros (
                    Id               INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nombre           TEXT    NOT NULL CHECK (length(trim(Nombre)) > 0),
                    Edad             INTEGER NOT NULL CHECK (Edad BETWEEN 12 AND 80),
                    FechaInscripcion TEXT    NOT NULL,   -- yyyy-MM-dd
                    Plan             TEXT    NOT NULL CHECK (Plan IN ('Mensual', 'Trimestral', 'Anual')),
                    Tipo             TEXT    NOT NULL CHECK (Tipo IN ('Regular', 'Premium'))
                );

                CREATE TABLE IF NOT EXISTS Entradas (
                    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                    MiembroId INTEGER NOT NULL REFERENCES Miembros(Id) ON DELETE CASCADE,
                    FechaHora TEXT    NOT NULL,          -- yyyy-MM-dd HH:mm:ss
                    Permitida INTEGER NOT NULL CHECK (Permitida IN (0, 1))
                );

                CREATE TABLE IF NOT EXISTS Pagos (
                    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                    MiembroId INTEGER NOT NULL REFERENCES Miembros(Id) ON DELETE CASCADE,
                    Monto     TEXT    NOT NULL,          -- decimal como texto (SQLite no tiene decimal exacto)
                    Fecha     TEXT    NOT NULL,          -- yyyy-MM-dd
                    Plan      TEXT    NOT NULL
                );

                CREATE INDEX IF NOT EXISTS IX_Entradas_Miembro ON Entradas(MiembroId);
                CREATE INDEX IF NOT EXISTS IX_Pagos_Miembro    ON Pagos(MiembroId);";
            cmd.ExecuteNonQuery();
        }

        // Devuelve el Id generado.
        public long GuardarMiembro(string nombre, int edad, DateTime fecha, string plan, string tipo)
        {
            using var con = Abrir();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Miembros (Nombre, Edad, FechaInscripcion, Plan, Tipo)
                VALUES ($n, $e, $f, $p, $t);
                SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("$n", nombre);
            cmd.Parameters.AddWithValue("$e", edad);
            cmd.Parameters.AddWithValue("$f", fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("$p", plan);
            cmd.Parameters.AddWithValue("$t", tipo);
            return (long)cmd.ExecuteScalar()!;
        }

        public List<FilaMiembro> Listar()
        {
            var lista = new List<FilaMiembro>();
            using var con = Abrir();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT Id, Nombre, Edad, FechaInscripcion, Plan, Tipo FROM Miembros ORDER BY Id;";
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                lista.Add(new FilaMiembro(
                    r.GetInt64(0),
                    r.GetString(1),
                    r.GetInt32(2),
                    DateTime.ParseExact(r.GetString(3), "yyyy-MM-dd", CultureInfo.InvariantCulture),
                    r.GetString(4),
                    r.GetString(5)));
            }
            return lista;
        }

        public void RegistrarEntrada(long miembroId, bool permitida)
        {
            using var con = Abrir();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "INSERT INTO Entradas (MiembroId, FechaHora, Permitida) VALUES ($m, $h, $p);";
            cmd.Parameters.AddWithValue("$m", miembroId);
            cmd.Parameters.AddWithValue("$h", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("$p", permitida ? 1 : 0);
            cmd.ExecuteNonQuery();
        }

        public void RegistrarPago(long miembroId, decimal monto, DateTime fecha, string plan)
        {
            using var con = Abrir();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "INSERT INTO Pagos (MiembroId, Monto, Fecha, Plan) VALUES ($m, $mo, $f, $p);";
            cmd.Parameters.AddWithValue("$m", miembroId);
            cmd.Parameters.AddWithValue("$mo", monto.ToString(CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("$f", fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("$p", plan);
            cmd.ExecuteNonQuery();
        }
    }
}
