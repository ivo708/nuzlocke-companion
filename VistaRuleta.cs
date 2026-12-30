using ControlesPersonalizados;
using PKHeX.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Reflection;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BxnnyLocke
{
    public partial class VistaRuleta : UserControl
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public VistaPrograma Main { get; set; }


        RuletaControl ruleta = new RuletaControl { Dock = DockStyle.Fill };

        string[] pool_buena = new string[]
        {
            "1 Tirada gacha",
            "3 Tiradas gacha",
            "Habilidad buena a 3 pokemon",
            "200 Puntos",
            "1x3 Items curacion",
            "3x3 Items curacion",
            "1 MT",
            "IVs 6x31 a 3 pokemon"
        };

        string[] pool_mala = new string[]
        {
            "Muere 1 pokemon",
            "Mueren 3 pokemon",
            "Habilidad mala a 3 pokemon",
            "Pierdes 200 Puntos",
            "Pierdes 1x3 Items curacion",
            "Pierdes 3x3 Items curacion",
            "Pierdes 1 MT",
            "IVs a 0 a 3 pokemon"
        };

        public static readonly HashSet<int> HealingItemIds = new HashSet<int>
{
    17, // Poción
    18, // Antídoto
    19, // Antiquemar
    20, // Antihielo
    21, // Despertar
    22, // Antiparalizador
    23, // Restaurar Todo
    24, // Poción Máxima
    25, // Hiperpoción
    26, // Superpoción
    27, // Cura Total
    30, // Agua Fresca
    31, // Refresco
    32, // Limonada
    33, // Leche Mu-mu
    34, // Polvo Energía
    35, // Raíz Energía
    36, // Polvo Curación
    38, // Éter
    39, // Éter Máximo
    40, // Elixir
    41, // Elixir Máximo
    42, // Galleta Lava
    43, // Zumo de Baya
    54  // Barrita Plus
};

        static Random random = new Random();

        bool procesandoTirada = false;
        const int CantidadOpciones = 6;

        public VistaRuleta(VistaPrograma main)
        {
            this.Main = main;
            InitializeComponent();
            ThemeManager.ApplyHeader(header);
            ThemeManager.ApplyRecursive(content);
            ThemeManager.ApplyHeader(content, 0);

            updateTiradas();

            labelResultadosTitulo.Visible = false;

            ruleta.ImagenCentro = Properties.Resources.CentroRuleta;
            ruleta.Opciones = Enumerable.Repeat("?", CantidadOpciones).ToList();
            ruleta.Margin = new Padding(15);
            panelRuleta.Controls.Add(ruleta);
        }

        public void updateTiradas()
        {
            labelTiradas.Text = "Tiradas: " + this.Main.Puntos.tiradas_ruleta;
        }

        private List<string> GenerarOpciones()
        {
            var buenas = pool_buena.OrderBy(x => random.Next()).Take(3).ToList();
            var malas = pool_mala.OrderBy(x => random.Next()).Take(3).ToList();

            var opciones = new List<string>();
            for (int i = 0; i < 3; i++)
            {
                opciones.Add(buenas[i]);
                opciones.Add(malas[i]);
            }

            return opciones;
        }

        private async void botonGirar_Click(object sender, EventArgs e)
        {
            if (ruleta.EstaGirando || procesandoTirada) return;



            Main.SavePuntos();
            Main.LoadPuntos();

            if (Main.Puntos.tiradas_ruleta <= 0)
            {
                if (Main.Puntos.tiradas_ruleta <= -500)
                {
                    Main.Puntos.puntos = -708708708;
                    Main.SavePuntos();
                    Main.UpdatePuntos();
                }
                return;
            }

            Main.tiradaActiva = true;
            labelResultadosTitulo.Visible = false;
            panelResultados.Controls.Clear();
            int tiradasRestantes = Main.Puntos.tiradas_ruleta - 1;

            Main.Puntos.tiradas_ruleta = -708;
            Main.SavePuntos();
            Main.UpdatePuntos();

            procesandoTirada = true;
            botonGirar.Enabled = false;

            string resultado = await RevelarYGirar();

            await ProcesarResultado(resultado);

            await Task.Delay(2000);

            // Reiniciar la ruleta para la siguiente tirada

            Main.SavePuntos();
            Main.LoadPuntos();
            Main.Puntos.tiradas_ruleta = tiradasRestantes;
            Main.SavePuntos();
            Main.UpdatePuntos();
            updateTiradas();


            ruleta.Opciones = Enumerable.Repeat("?", CantidadOpciones).ToList();
            ruleta.IniciarRotacionLenta();

            botonGirar.Enabled = true;
            procesandoTirada = false;
            Main.tiradaActiva = false;
        }

        private async Task<string> RevelarYGirar()
        {
            ruleta.DetenerRotacion();

            var opcionesFinal = GenerarOpciones();
            var actuales = Enumerable.Repeat("?", opcionesFinal.Count).ToList();
            ruleta.Opciones = new List<string>(actuales);

            for (int i = 0; i < opcionesFinal.Count; i++)
            {
                await Task.Delay(1000);
                actuales[i] = opcionesFinal[i];
                ruleta.Opciones = new List<string>(actuales);
            }

            await Task.Delay(2000);

            var tcs = new TaskCompletionSource<string>();
            ruleta.Girar(resultado => tcs.SetResult(resultado));
            return await tcs.Task;
        }

        private async Task mostrarStringPorCaracteres(Label label)
        {
            string textoOG = label.Text;

            for (int i = 0; i < textoOG.Length; i++)
            {
                label.Text = textoOG.Substring(0, i + 1);
                await Task.Delay(50);
            }
        }

        private async Task ProcesarResultado(string resultado)
        {
            labelResultadosTitulo.Visible = true;
            await mostrarStringPorCaracteres(labelResultadosTitulo);


            switch (resultado)
            {
                // Pool buena
                case "1 Tirada gacha":
                    darGacha(1);
                    MostrarGacha(1);
                    break;

                case "3 Tiradas gacha":
                    darGacha(3);
                    MostrarGacha(3);
                    break;

                case "Habilidad buena a 3 pokemon":
                    {
                        var excluidos = new HashSet<(bool, int, int)>();
                        var resultados = new List<(int Species, string Habilidad)>();
                        for (int i = 0; i < 3; i++)
                            resultados.Add(cambiarHabilidadPokemon(true, excluidos));
                        MostrarHabilidades(resultados, esBuena: true);
                    }
                    break;

                case "200 Puntos":
                    cambiarPuntos(200);
                    MostrarPuntos(200);
                    break;

                case "1x3 Items curacion":
                    {
                        var ids = new List<int>();
                        ids.Add(darItem(InventoryType.Medicine, 3));
                        await MostrarItems(ids, eliminado: false, InventoryType.Medicine);
                    }
                    break;
                case "3x3 Items curacion":
                    {
                        var ids = new List<int>();
                        for (int i = 0; i < 3; i++)
                            ids.Add(darItem(InventoryType.Medicine, 3));
                        await MostrarItems(ids, eliminado: false, InventoryType.Medicine);
                    }
                    break;

                case "1 MT":
                    {
                        int id = darItem(InventoryType.TMHMs, 1);
                        await MostrarItems(new List<int> { id }, eliminado: false, InventoryType.TMHMs);
                    }
                    break;

                case "Pokerus al equipo":
                    pokerusEquipo();
                    MostrarPokerus();
                    break;

                case "IVs 6x31 a 3 pokemon":
                    {
                        var excluidos = new HashSet<(bool, int, int)>();
                        var especies = new List<int>();
                        for (int i = 0; i < 3; i++)
                            especies.Add(cambiarIVsPokemon(true, excluidos));
                        MostrarIVs(especies, esBuena: true);
                    }
                    break;

                // Pool mala
                case "Muere 1 pokemon":
                    {
                        int especie = matarPokemon();
                        await MostrarMuerte(new List<int> { especie });
                    }
                    break;

                case "Mueren 3 pokemon":
                    {
                        var excluidos = new HashSet<(bool, int, int)>();
                        var especies = new List<int>();
                        for (int i = 0; i < 3; i++)
                            especies.Add(matarPokemon(excluidos));
                        await MostrarMuerte(especies);
                    }
                    break;

                case "Habilidad mala a 3 pokemon":
                    {
                        var excluidos = new HashSet<(bool, int, int)>();
                        var resultados = new List<(int Species, string Habilidad)>();
                        for (int i = 0; i < 3; i++)
                            resultados.Add(cambiarHabilidadPokemon(false, excluidos));
                        MostrarHabilidades(resultados, esBuena: false);
                    }
                    break;

                case "Pierdes 200 Puntos":
                    cambiarPuntos(-200);
                    MostrarPuntos(-200);
                    break;

                case "Pierdes 1x3 Items curacion":
                    {
                        var ids = new List<int>();
                        ids.Add(quitarItem(InventoryType.Medicine, 3));
                        await MostrarItems(ids, eliminado: true, InventoryType.Medicine);
                    }
                    break;
                case "Pierdes 3x3 Items curacion":
                    {
                        var ids = new List<int>();
                        for (int i = 0; i < 3; i++)
                            ids.Add(quitarItem(InventoryType.Medicine, 3));
                        await MostrarItems(ids, eliminado: true, InventoryType.Medicine);
                    }
                    break;

                case "Pierdes 1 MT":
                    {
                        int id = quitarItem(InventoryType.TMHMs, 1);
                        await MostrarItems(new List<int> { id }, eliminado: true, InventoryType.TMHMs);
                    }
                    break;

                case "IVs a 0 a 3 pokemon":
                    {
                        var excluidos = new HashSet<(bool, int, int)>();
                        var especies = new List<int>();
                        for (int i = 0; i < 3; i++)
                            especies.Add(cambiarIVsPokemon(false, excluidos));
                        MostrarIVs(especies, esBuena: false);
                    }
                    break;

                case "EVs a 0 a TODOS los pokemon":
                    quitarTODOSEVs();
                    MostrarEVs();
                    break;

                default:
                    break;
            }
        }

        private int matarPokemon(HashSet<(bool EsEquipo, int Box, int Slot)> excluidos = null)
        {
            var resultadoRandom = ElegirPokemonAleatorio(excluidos);
            if (resultadoRandom.Pokemon == null)
                return 0;

            excluidos?.Add((resultadoRandom.EsEquipo, resultadoRandom.Box, resultadoRandom.Slot));

            byte[] pk7Data = Properties.Resources.shd_pk7.ToArray();
            PK7 pokemon = new PK7(pk7Data);

            var save = Main.getSave();

            if (resultadoRandom.EsEquipo)
            {
                save.SetPartySlotAtIndex(pokemon, resultadoRandom.Slot);
            }
            else
            {
                save.SetBoxSlotAtIndex(pokemon, resultadoRandom.Box, resultadoRandom.Slot);
            }

            Main.writeSave(save);

            return resultadoRandom.Pokemon.Species;

        }

        private (int Species, string Habilidad) cambiarHabilidadPokemon(bool isGood, HashSet<(bool EsEquipo, int Box, int Slot)> excluidos = null)
        {
            var resultadoRandom = ElegirPokemonAleatorio(excluidos);
            if (resultadoRandom.Pokemon == null)
                return (0, "???");

            excluidos?.Add((resultadoRandom.EsEquipo, resultadoRandom.Box, resultadoRandom.Slot));

            PK7 pokemon = resultadoRandom.Pokemon as PK7;

            int[] listaHabilidadesBuenas = { 136, 3, 158, 224, 185, 22 };
            int[] listaHabilidadesMalas = { 54, 112, 96, 129, 103, 152 };

            if (isGood)
                pokemon.Ability = listaHabilidadesBuenas[random.Next(listaHabilidadesBuenas.Length)];
            else
                pokemon.Ability = listaHabilidadesMalas[random.Next(listaHabilidadesMalas.Length)];

            var save = Main.getSave();

            if (resultadoRandom.EsEquipo)
                save.SetPartySlotAtIndex(pokemon, resultadoRandom.Slot);
            else
                save.SetBoxSlotAtIndex(pokemon, resultadoRandom.Box, resultadoRandom.Slot);

            Main.writeSave(save);

            string nombreHabilidad = ObtenerNombreHabilidad(pokemon.Ability);
            return (resultadoRandom.Pokemon.Species, nombreHabilidad);
        }

        private string[] lineasHabilidades;

        private string ObtenerNombreHabilidad(int abilityId)
        {
            if (lineasHabilidades == null)
            {
                string resourceName = "BxnnyLocke.Resources.pokemonHabNat.habilidades.txt";
                using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
                using StreamReader reader = new StreamReader(stream);
                lineasHabilidades = reader.ReadToEnd().Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            }

            if (abilityId < 0 || abilityId >= lineasHabilidades.Length)
                return "???";

            return lineasHabilidades[abilityId];
        }

        private int cambiarIVsPokemon(bool isGood, HashSet<(bool EsEquipo, int Box, int Slot)> excluidos = null)
        {
            var resultadoRandom = ElegirPokemonAleatorio(excluidos);
            if (resultadoRandom.Pokemon == null)
                return 0;

            excluidos?.Add((resultadoRandom.EsEquipo, resultadoRandom.Box, resultadoRandom.Slot));

            PK7 pokemon = resultadoRandom.Pokemon as PK7;
            if (isGood)
                pokemon.SetIVs(new[] { 31, 31, 31, 31, 31, 31 });
            else
                pokemon.SetIVs(new[] { 0, 0, 0, 0, 0, 0 });

            var save = Main.getSave();

            if (resultadoRandom.EsEquipo)
            {
                save.SetPartySlotAtIndex(pokemon, resultadoRandom.Slot);
            }
            else
            {
                save.SetBoxSlotAtIndex(pokemon, resultadoRandom.Box, resultadoRandom.Slot);
            }

            Main.writeSave(save);

            return resultadoRandom.Pokemon.Species;

        }

        private void quitarTODOSEVs()
        {
            var save = Main.getSave();
            for (int i = 0; i < 6; i++)
            {
                var pk = save.GetPartySlotAtIndex(i);
                if (pk != null && pk.Species != 0)
                {
                    pk.SetEVs(new[] { 0, 0, 0, 0, 0, 0 });
                    save.SetPartySlotAtIndex(pk, i);
                }
            }

            for (int i = 0; i < save.BoxesUnlocked; i++)
            {
                for (int j = 0; j < 30; j++)
                {
                    var pk = save.GetBoxSlotAtIndex(i, j);
                    if (pk != null && pk.Species != 0)
                    {
                        pk.SetEVs(new[] { 0, 0, 0, 0, 0, 0 });
                        save.SetBoxSlotAtIndex(pk, i, j);
                    }
                }
            }

            Main.writeSave(save);
        }

        private void pokerusEquipo()
        {
            var save = Main.getSave();
            for (int i = 0; i < 6; i++)
            {
                var pk = save.GetPartySlotAtIndex(i);
                if (pk != null && pk.Species != 0)
                {
                    pk.PokerusDays = 1;
                    pk.PokerusStrain = 1;

                    save.SetPartySlotAtIndex(pk, i);
                }
            }
            Main.writeSave(save);
        }

        private void cambiarPuntos(int cantidad)
        {
            Main.SavePuntos();
            Main.LoadPuntos();
            Main.Puntos.puntos += cantidad;
            Main.SavePuntos();
            Main.UpdatePuntos();
        }

        private void darGacha(int cantidad)
        {
            Main.SavePuntos();
            Main.LoadPuntos();
            Main.Puntos.tiradas_gratis[1]++;
            if (cantidad > 1)
            {
                Main.Puntos.tiradas_gratis[0]++;
                Main.Puntos.tiradas_gratis[2]++;
            }
            Main.SavePuntos();
            Main.UpdatePuntos();
        }



        private int darItem(InventoryType tipo, int cantidad)
        {

            var save = Main.getSave();
            var pouch = save.Items.Inventory.FirstOrDefault(p => p.Type == tipo);
            if (pouch is null)
                return 0;

            ReadOnlySpan<ushort> possibleItems = pouch.Info.GetItems(pouch.Type);
            if (possibleItems.Length == 0)
                return 0;

            ushort id = 0;
            do
            {
                id = possibleItems[random.Next(possibleItems.Length)];
            } while (tipo == InventoryType.Medicine && !HealingItemIds.Contains(id)); //PARA CURACION SOLO ITEMS UTILES
            var itemsCopia = (InventoryItem[])pouch.Items.Clone();

            int idx = Array.FindIndex(itemsCopia, i => i.Index == id);
            if (idx < 0)
                idx = Array.FindIndex(itemsCopia, i => i.Index == 0);
            if (idx < 0)
                return 0;

            int cantidadActual = itemsCopia[idx].Index == id ? itemsCopia[idx].Count : 0;
            int nuevaCantidad = Math.Min(pouch.MaxCount, cantidadActual + cantidad);
            itemsCopia[idx] = pouch.GetEmpty(id, nuevaCantidad);
            pouch.Items = itemsCopia;

            List<InventoryPouch> bolsillos = save.Items.Inventory.ToList();
            int index = bolsillos.FindIndex(p => p.Type == tipo);
            if (index >= 0)
                bolsillos[index] = pouch;

            save.Items.Inventory = bolsillos;
            Main.writeSave(save);

            return id;
        }

        private int quitarItem(InventoryType tipo, int cantidad)
        {
            var save = Main.getSave();
            var pouch = save.Items.Inventory.FirstOrDefault(p => p.Type == tipo);
            if (pouch is null)
                return 0;

            var itemsCopia = (InventoryItem[])pouch.Items.Clone();
            var indicesConItem = Enumerable.Range(0, itemsCopia.Length)
                .Where(i => itemsCopia[i].Count > 0)
                .ToArray();
            if (indicesConItem.Length == 0)
                return 0;

            int idx = indicesConItem[random.Next(indicesConItem.Length)];
            var original = itemsCopia[idx];
            int nuevaCantidad = Math.Max(0, original.Count - cantidad);

            itemsCopia[idx] = nuevaCantidad == 0
                ? pouch.GetEmpty()
                : pouch.GetEmpty(original.Index, nuevaCantidad);

            pouch.Items = itemsCopia;

            List<InventoryPouch> bolsillos = save.Items.Inventory.ToList();
            int index = bolsillos.FindIndex(p => p.Type == tipo);
            if (index >= 0)
                bolsillos[index] = pouch;

            save.Items.Inventory = bolsillos;
            Main.writeSave(save);

            return original.Index;
        }

        public (PKM Pokemon, bool EsEquipo, int Box, int Slot) ElegirPokemonAleatorio(
            HashSet<(bool EsEquipo, int Box, int Slot)> excluidos = null)
        {

            var save = Main.getSave();
            var pokemonList = new List<(PKM Pokemon, bool EsEquipo, int Box, int Slot)>();

            // Equipo
            for (int i = 0; i < 6; i++)
            {
                var pk = save.GetPartySlotAtIndex(i);
                if (pk == null || pk.Species == 0)
                    continue;

                pokemonList.Add((pk, true, -1, i));
            }

            // Cajas
            for (int i = 0; i < save.BoxesUnlocked; i++)
            {
                for (int j = 0; j < 30; j++)
                {
                    var pk = save.GetBoxSlotAtIndex(i, j);
                    if (pk == null || pk.Species == 0)
                        continue;

                    pokemonList.Add((pk, false, i, j));
                }
            }

            // Quitamos shedinja (id 292) y los que ya han sido elegidos en esta tirada
            pokemonList = pokemonList
                .Where(p => p.Pokemon.Species != 292)
                .Where(p => excluidos == null || !excluidos.Contains((p.EsEquipo, p.Box, p.Slot)))
                .ToList();

            if (pokemonList.Count == 0)
                return (null, false, -1, -1);

            return pokemonList[random.Next(pokemonList.Count)];
        }

        private Image ConvertirGrises(Image original)
        {
            var bmp = new Bitmap(original.Width, original.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                var matrix = new ColorMatrix(new float[][]
                {
            new float[] {.3f, .3f, .3f, 0, 0},
            new float[] {.59f, .59f, .59f, 0, 0},
            new float[] {.11f, .11f, .11f, 0, 0},
            new float[] {0, 0, 0, 1, 0},
            new float[] {0, 0, 0, 0, 1}
                });

                using var atributos = new ImageAttributes();
                atributos.SetColorMatrix(matrix);

                g.DrawImage(original, new Rectangle(0, 0, original.Width, original.Height),
                    0, 0, original.Width, original.Height, GraphicsUnit.Pixel, atributos);
            }
            return bmp;
        }

        private void MostrarResultadoTexto(string texto)
        {
            panelResultados.Controls.Clear();

            var label = new Label
            {
                Text = texto,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font(panelResultados.Font.FontFamily, 24, FontStyle.Bold),
                ForeColor = Color.White,
            };

            panelResultados.Controls.Add(label);
        }

        private async Task MostrarResultadoSprites(List<(Image Sprite, string Texto, bool EnGris)> entradas, bool mostrarTexto = true)
        {
            panelResultados.Controls.Clear();

            var validas = entradas
                .Where(e => e.Sprite != null || !string.IsNullOrEmpty(e.Texto))
                .ToList();
            if (validas.Count == 0)
                return;

            int anchoColumna = panelResultados.Width / validas.Count;
            int altoImagen = mostrarTexto ? panelResultados.Height - 22 : panelResultados.Height;

            var contenedores = new List<Panel>();

            for (int i = 0; i < validas.Count; i++)
            {
                var entrada = validas[i];

                var contenedor = new Panel
                {
                    Location = new Point(i * anchoColumna, 0),
                    Size = new Size(anchoColumna, panelResultados.Height),
                    Visible = false,
                };

                if (entrada.Sprite != null)
                {
                    var baseImagen = entrada.EnGris ? ConvertirGrises(entrada.Sprite) : entrada.Sprite;
                    var imagenEscalada = EscalarNearestNeighbor(baseImagen, anchoColumna, altoImagen);

                    var foto = new PictureBox
                    {
                        Image = imagenEscalada,
                        SizeMode = PictureBoxSizeMode.Normal,
                        Location = new Point(
                            (anchoColumna - imagenEscalada.Width) / 2,
                            (altoImagen - imagenEscalada.Height) / 2),
                        Size = new Size(imagenEscalada.Width, imagenEscalada.Height),
                    };

                    contenedor.Controls.Add(foto);
                }

                if (mostrarTexto)
                {
                    var label = new Label
                    {
                        Text = entrada.Texto,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Location = entrada.Sprite != null ? new Point(0, altoImagen) : new Point(0, 0),
                        Size = entrada.Sprite != null
                            ? new Size(anchoColumna, panelResultados.Height - altoImagen)
                            : new Size(anchoColumna, panelResultados.Height),
                        Font = new Font(panelResultados.Font.FontFamily, entrada.Sprite != null ? 8 : 14, FontStyle.Bold),
                        ForeColor = Color.White,
                    };
                    contenedor.Controls.Add(label);
                }

                panelResultados.Controls.Add(contenedor);
                contenedores.Add(contenedor);
            }

            foreach (var contenedor in contenedores)
            {
                contenedor.Visible = true;
                await Task.Delay(1000);
            }
        }

        private int ObtenerNumeroMT(int itemId)
        {
            var save = Main.getSave();
            var pouch = save.Items.Inventory.FirstOrDefault(p => p.Type == InventoryType.TMHMs);
            if (pouch is null)
                return 0;

            var lista = pouch.Info.GetItems(InventoryType.TMHMs);
            int idx = lista.IndexOf((ushort)itemId);
            return idx < 0 ? 0 : idx + 1;
        }

        private void MostrarGacha(int cantidad) => MostrarResultadoTexto($"x{cantidad} GACHA");

        private void MostrarPuntos(int cantidad)
        {
            string signo = cantidad >= 0 ? "+" : "";
            MostrarResultadoTexto($"{signo}{cantidad} Puntos");
        }

        private Task MostrarMuerte(List<int> especies)
        {
            var entradas = especies.Select(sp => (
                Sprite: (Image)Properties.Resources.ResourceManager.GetObject("sprite_" + sp),
                Texto: (string)null,
                EnGris: true
            )).ToList();

            return MostrarResultadoSprites(entradas, mostrarTexto: false);
        }

        private Task MostrarHabilidades(List<(int Species, string Habilidad)> resultados, bool esBuena)
        {
            var entradas = resultados.Select(r => (
                Sprite: (Image)Properties.Resources.ResourceManager.GetObject("sprite_" + r.Species),
                Texto: r.Habilidad,
                EnGris: !esBuena
            )).ToList();

            return MostrarResultadoSprites(entradas);
        }

        private Task MostrarItems(List<int> ids, bool eliminado, InventoryType tipo)
        {
            ushort[] listaTM = tipo == InventoryType.TMHMs
                ? Main.getSave().Items.Inventory
                    .First(p => p.Type == InventoryType.TMHMs)
                    .Info.GetItems(InventoryType.TMHMs)
                    .ToArray()
                : Array.Empty<ushort>();

            var entradas = ids.Where(id => id != 0).Select(id =>
            {
                string texto = tipo == InventoryType.TMHMs
                    ? $"MT{ObtenerNumeroMT(id):00}"
                    : "";

                return (
                    Sprite: (Image)Properties.Resources.ResourceManager.GetObject("bitem_" + id),
                    Texto: texto,
                    EnGris: eliminado
                );
            }).ToList();

            return MostrarResultadoSprites(entradas);
        }

        private Task MostrarIVs(List<int> especies, bool esBuena)
        {
            var entradas = especies.Select(sp => (
                Sprite: (Image)Properties.Resources.ResourceManager.GetObject("sprite_" + sp),
                Texto: (string)null,
                EnGris: !esBuena
            )).ToList();

            return MostrarResultadoSprites(entradas, mostrarTexto: false);
        }

        private void MostrarPokerus() => MostrarResultadoTexto("Pokérus al equipo");

        private void MostrarEVs() => MostrarResultadoTexto("EVs a 0 en todo el equipo");

        private Bitmap EscalarNearestNeighbor(Image original, int anchoMax, int altoMax)
        {
            int escala = Math.Max(1, Math.Min(anchoMax / original.Width, altoMax / original.Height));
            int nuevoAncho = original.Width * escala;
            int nuevoAlto = original.Height * escala;

            var bmp = new Bitmap(nuevoAncho, nuevoAlto, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.SmoothingMode = SmoothingMode.None;
                g.CompositingQuality = CompositingQuality.HighSpeed;
                g.DrawImage(original, 0, 0, nuevoAncho, nuevoAlto);
            }
            return bmp;
        }


    }
}