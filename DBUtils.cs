using System;
using MySql.Data.MySqlClient;

namespace BxnnyLocke
{
    public static class DBUtils
    {
        private static MySqlConnectionStringBuilder GetConnectionStringBuilder() => AppConfig.Current.ConnectionString();

        public static void uploadPtsToDB(archivoPuntos puntos)
        {
            try
            {
                TimeZoneInfo madridTz = TimeZoneInfo.FindSystemTimeZoneById("Europe/Madrid");
                DateTime ahora = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, madridTz);
                string jugador = puntos.usuario;
                int puntosValor = puntos.puntos;
                int muertes = puntos.muertes;
                int medallas = 0;
                string rol = puntos.rol;
                for (int i = 0; i < puntos.medallas.Length; i++)
                {
                    if (puntos.medallas[i] == 1)
                    {
                        medallas++;
                    }
                }

                int altomando = puntos.altomando;

                var builder = GetConnectionStringBuilder();

                using (MySqlConnection conn = new MySqlConnection(builder.ConnectionString))
                {
                    conn.Open();

#if DEBUG
                    String tabla = "usuariosDEBUG";
#else
                    String tabla = "usuarios";
#endif
                    string insertSql = $@"
                INSERT INTO {tabla} (jugador, puntos, muertes, medallas, altomando, fecha, rol)
                VALUES (@jugador, @puntos, @muertes, @medallas, @altomando, @fecha, @rol)
                ON DUPLICATE KEY UPDATE
                    puntos = VALUES(puntos),
                    muertes = VALUES(muertes),
                    medallas = VALUES(medallas),
                    altomando = VALUES(altomando),
                    fecha = VALUES(fecha),
                    rol = VALUES(rol)";

                    using (MySqlCommand cmd = new MySqlCommand(insertSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@jugador", jugador);
                        cmd.Parameters.AddWithValue("@puntos", puntosValor);
                        cmd.Parameters.AddWithValue("@muertes", muertes);
                        cmd.Parameters.AddWithValue("@medallas", medallas);
                        cmd.Parameters.AddWithValue("@altomando", altomando);
                        cmd.Parameters.AddWithValue("@fecha", ahora);
                        cmd.Parameters.AddWithValue("@rol", rol);
                        int rowsAffected = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"Error de conexión o consulta MySQL: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado: {ex.Message}");
            }
        }

        public static bool uploadLogroToDB(archivoPuntos puntos, int index)
        {
            var jugador = puntos.usuario;
            try
            {
                var builder = GetConnectionStringBuilder();

                using (MySqlConnection conn = new MySqlConnection(builder.ConnectionString))
                {
                    conn.Open();

                    String tabla = "logros_jugadores";

                    string insertSql = $@"
                INSERT IGNORE INTO {tabla} (jugador, achievement_code)
                VALUES (@jugador, @code)";

                    using (MySqlCommand cmd = new MySqlCommand(insertSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@jugador", jugador);
                        cmd.Parameters.AddWithValue("@code", index);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0; // true = era nuevo, false = ya lo tenía
                    }
                }
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"Error de conexión o consulta MySQL: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado: {ex.Message}");
                return false;
            }
        }
    }
}