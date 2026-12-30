using MySql.Data.MySqlClient;
using PKHeX.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace BxnnyLocke
{
    public static class RewardProgram
    {

        public static void ComprobarRecompensas(VistaPrograma Main, bool showWhenEmpty = true)
        {
            Main.LoadPuntos();

            string jugador = Main.Puntos.usuario;

            if (string.IsNullOrWhiteSpace(jugador))
            {
                MessageBox.Show("No se pudo determinar el usuario actual.", "Recompensas",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool ok = ObtenerEntregasDeDB(
                jugador,
                out int[] items,
                out int puntos,
                out int tiradaPocha,
                out int tiradaDecente,
                out int tiradaBuena,
                out int tiradaRuleta,
                out int tiradaWondertrade,
                out int tiradaGuarderia);

            if (!ok)
            {
                return;
            }

            bool hayItems = items != null && items.Any(i => i != 0);
            bool hayTiradasGratis = tiradaPocha != 0 || tiradaDecente != 0 || tiradaBuena != 0;
            bool hayPuntos = puntos != 0;
            bool hayRuleta = tiradaRuleta != 0;
            bool hayWondertrade = tiradaWondertrade != 0;
            bool hayGuarderia = tiradaGuarderia != 0;

            if (!hayItems && !hayTiradasGratis && !hayPuntos && !hayRuleta && !hayWondertrade && !hayGuarderia)
            {
                if (showWhenEmpty)
                {
                    MessageBox.Show("No hay ninguna recompensa disponible.", "Recompensas",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return;
            }

            if (hayItems)
                AñadirItems(Main, items);

            if (hayPuntos || hayTiradasGratis || hayRuleta || hayWondertrade || hayGuarderia)
            {
                // Recargamos por si AñadirItems tocó algo o hubo cambios concurrentes
                Main.LoadPuntos();

                if (hayPuntos)
                    Main.Puntos.puntos += puntos;

                if (hayTiradasGratis)
                {
                    Main.Puntos.tiradas_gratis[0] += tiradaPocha;
                    Main.Puntos.tiradas_gratis[1] += tiradaDecente;
                    Main.Puntos.tiradas_gratis[2] += tiradaBuena;
                }

                if (hayRuleta)
                    Main.Puntos.tiradas_ruleta += tiradaRuleta;

                if (hayWondertrade)
                    Main.Puntos.tiradas_wondertrade += tiradaWondertrade;

                if (hayGuarderia)
                    Main.Puntos.tiradas_guarderia += tiradaGuarderia;

                Main.SavePuntos();      // esto ya llama internamente a uploadPtsToDB()
                Main.UpdatePuntos();
            }

            MostrarResumen(hayItems, items, hayPuntos, puntos, hayTiradasGratis,
                tiradaPocha, tiradaDecente, tiradaBuena, hayRuleta, tiradaRuleta,
                hayWondertrade, tiradaWondertrade, hayGuarderia, tiradaGuarderia);
        }

        private static void AñadirItems(VistaPrograma Main, int[] items)
        {
            SAV7USUM save = Main.getSave();
            if (save == null)
                return;

            IReadOnlyList<InventoryPouch> bolsillosRO = save.Items.Inventory;
            List<InventoryPouch> bolsillos = bolsillosRO.ToList();

            foreach (int itemId in items)
            {
                if (itemId == 0)
                    continue;

                foreach (InventoryPouch pouch in bolsillos)
                {
                    ReadOnlySpan<ushort> possibleItems = pouch.Info.GetItems(pouch.Type);
                    if (possibleItems.Contains((ushort)itemId))
                    {
                        pouch.GiveItem(save, (ushort)itemId, 1);
                        break;
                    }
                }
            }

            save.Items.Inventory = bolsillos;
            Main.writeSave(save);
        }

        private static bool ObtenerEntregasDeDB(
            string jugadorBuscado,
            out int[] items,
            out int puntos,
            out int tiradaPocha,
            out int tiradaDecente,
            out int tiradaBuena,
            out int tiradaRuleta,
            out int tiradaWondertrade,
            out int tiradaGuarderia)
        {
            items = Array.Empty<int>();
            puntos = 0;
            tiradaPocha = 0;
            tiradaDecente = 0;
            tiradaBuena = 0;
            tiradaRuleta = 0;
            tiradaWondertrade = 0;
            tiradaGuarderia = 0;

            try
            {
                var builder = AppConfig.Current.ConnectionString();

                string tablaEntregas = "Entregas";

                using (var conn = new MySqlConnection(builder.ConnectionString))
                {
                    conn.Open();

                    // 1. LEER DATOS
                    using (var selectCmd = conn.CreateCommand())
                    {
                        selectCmd.CommandText = $@"
                            SELECT
                                items,
                                tiradaPocha,
                                tiradaDecente,
                                tiradaBuena,
                                tiradaRuleta,
                                tiradaWondertrade,
                                tiradaGuarderia,
                                puntos
                            FROM {tablaEntregas}
                            WHERE jugador = @jugador
                            LIMIT 1;";
                        selectCmd.Parameters.AddWithValue("@jugador", jugadorBuscado);

                        using (var reader = selectCmd.ExecuteReader())
                        {
                            if (!reader.Read())
                                return true; // No hay fila = no hay recompensas, no es un error

                            string itemsRaw = reader.GetString("items");
                            items = string.IsNullOrWhiteSpace(itemsRaw)
                                ? Array.Empty<int>()
                                : itemsRaw.Split(',')
                                          .Select(i => int.Parse(i.Trim()))
                                          .ToArray();

                            tiradaPocha = reader.GetInt32("tiradaPocha");
                            tiradaDecente = reader.GetInt32("tiradaDecente");
                            tiradaBuena = reader.GetInt32("tiradaBuena");
                            tiradaRuleta = reader.GetInt32("tiradaRuleta");
                            tiradaWondertrade = reader.GetInt32("tiradaWondertrade");
                            tiradaGuarderia = reader.GetInt32("tiradaGuarderia");
                            puntos = reader.GetInt32("puntos");
                        }
                    }

                    // 2. RESETEAR DATOS EN LA DB para no repartirlos dos veces
                    using (var updateCmd = conn.CreateCommand())
                    {
                        updateCmd.CommandText = $@"
                            UPDATE {tablaEntregas}
                            SET
                                items = '0',
                                tiradaPocha = 0,
                                tiradaDecente = 0,
                                tiradaBuena = 0,
                                tiradaRuleta = 0,
                                tiradaWondertrade = 0,
                                tiradaGuarderia = 0,
                                puntos = 0
                            WHERE jugador = @jugador;";
                        updateCmd.Parameters.AddWithValue("@jugador", jugadorBuscado);
                        updateCmd.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"Error MySQL: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado: {ex.Message}");
                return false;
            }
        }

        private static void MostrarResumen(
            bool hayItems, int[] items,
            bool hayPuntos, int puntos,
            bool hayTiradasGratis, int pocha, int decente, int buena,
            bool hayRuleta, int ruleta,
            bool hayWondertrade, int wondertrade,
            bool hayGuarderia, int guarderia)
        {
            var lineas = new List<string>();

            if (hayItems)
                lineas.Add($"Items añadidos: {items.Count(i => i != 0)}");

            if (hayPuntos)
                lineas.Add($"Puntos añadidos: {puntos}");

            if (hayTiradasGratis)
                lineas.Add($"Tiradas gratis añadidas -> Pocha: {pocha}, Decente: {decente}, Buena: {buena}");

            if (hayRuleta)
                lineas.Add($"Tiradas de ruleta añadidas: {ruleta}");

            if (hayWondertrade)
                lineas.Add($"Tiradas de wondertrade añadidas: {wondertrade}");

            if (hayGuarderia)
                lineas.Add($"Tiradas de guardería añadidas: {guarderia}");

            MessageBox.Show(string.Join(Environment.NewLine, lineas), "Recompensas recibidas",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}