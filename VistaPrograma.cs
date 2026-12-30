using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using PKHeX.Core;
using SkiaSharp;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;


namespace BxnnyLocke
{
    public partial class VistaPrograma : Form
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, int wParam, IntPtr lParam);

        [DllImport("gdi32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern int AddFontResourceEx(string lpszFilename, uint fl, IntPtr pdv);

        [DllImport("gdi32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern int RemoveFontResourceEx(string lpszFilename, uint fl, IntPtr pdv);

        private const uint FR_PRIVATE = 0x10;

        private static bool fuentePersonalizadaRegistrada = false;
        private static string rutaFuenteTemporal;

        private const uint WM_SETICON = 0x80u;
        private const int ICON_SMALL = 0;
        private const int ICON_BIG = 1;



        /// <summary>
        /// Folder that contains the bundled emulator. In Debug builds it can point to a test
        /// install through the NUZLOCKE_DATA_DIR environment variable.
        /// </summary>
#if DEBUG
        internal static readonly string baseDir = Environment.GetEnvironmentVariable("NUZLOCKE_DATA_DIR") ?? AppContext.BaseDirectory;
#else
        internal static readonly string baseDir = AppContext.BaseDirectory;
#endif

        public static string savePath = Path.Combine(baseDir, "Emulador", "user", "sdmc", "Nintendo 3DS",
        "00000000000000000000000000000000", "00000000000000000000000000000000", "title", "00040000", "001b5100", "data", "00000001", "main");

        public static string puntosPath = Path.Combine(baseDir, "Emulador", "user", "rtp", "p", "pts.json");

        public static string hashPuntosPath = baseDir + "\\Emulador\\bin\\bin6";

        static string hashSavePath = baseDir + "\\Emulador\\bin\\bin1";

        static string hashUserPath = baseDir + "\\Emulador\\bin\\bin8";

        static string rutaMedallas = Path.Combine(baseDir, "Emulador", "user", "rtp", "p", "m");

        


        public archivoPuntos Puntos;

        public bool tiradaActiva = false;

        public VistaHome home;
        VistaGacha gacha;
        VistaTienda tienda;
        VistaLogros logros;
        VistaPokePaste pokePaste;
        VistaVisorPokemon visorPokemon;
        VistaMiscelanea miscelanea;
        VistaRuleta ruleta;
        VistaGuarderia guarderia;

        public VistaPrograma()
        {
            checkEmuladorYSave();

            RegistrarFuentePersonalizada();
            InitializeComponent();
            ThemeManager.ApplyRecursive(this);

            rolTitulo.Font = new Font("MS Gothic", 20f, FontStyle.Bold);
            rolValor.Font = new Font("MS Gothic", 18f, FontStyle.Bold);
            puntosTitulo.Font = new Font("MS Gothic", 20f, FontStyle.Bold);
            puntosValor.Font = new Font("MS Gothic", 18f, FontStyle.Bold);

            this.ControlAdded += ApplyThemeToControl;
        }

        private async void VistaPrograma_Load(object sender, EventArgs e)
        {
            LoadPuntos();
            UpdatePuntos();
            DBUtils.uploadPtsToDB(Puntos);

            rolValor.Text = Puntos.rol.Replace("_", " ");
            setBotonRol();

            home = new VistaHome(this);
            gacha = new VistaGacha(this);
            gacha.GachaConfirmado += Gacha_GachaConfirmado;
            tienda = new VistaTienda(this);
            logros = new VistaLogros(this);
            pokePaste = new VistaPokePaste(this);
            visorPokemon = new VistaVisorPokemon(this);
            visorPokemon.WonderTradeConfirmado += VisorPokemon_WonderTradeConfirmado;
            miscelanea = new VistaMiscelanea(this);
            ruleta = new VistaRuleta(this);
            guarderia = new VistaGuarderia(this);

            if (!tiradaActiva)
                CargarVista(home);

#if DEBUG
    bool actualizando = false;
#else
            bool actualizando = await UpdateChecker.Check(this);
#endif

            if (actualizando)
                return; // el proceso va a morir (Environment.Exit) o ya reinici�; no toques nada m�s



            checkMecanicasProhibidas();
            RewardProgram.ComprobarRecompensas(this, false);



        }

        private void ApplyThemeToControl(object sender, ControlEventArgs e)
        {
            ThemeManager.Apply(e.Control);
        }
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            SendMessage(this.Handle, WM_SETICON, ICON_SMALL, Properties.Resources.iconSmall.Handle);
            SendMessage(this.Handle, WM_SETICON, ICON_BIG, Properties.Resources.bxnnyicon.Handle);
        }


        public SAV7USUM getSave()
        {
            byte[] originalData = File.ReadAllBytes(savePath);
            byte[] decryptedData = XorBytes(originalData, "ivo708");

            string tempPath = Path.GetTempFileName();
            File.WriteAllBytes(tempPath, decryptedData);
            try
            {
                SAV7USUM saveDescifrada = SaveUtil.GetSaveFile(tempPath) as SAV7 as SAV7USUM;
                return saveDescifrada;
            }
            finally
            {
                if (File.Exists(tempPath))
                    File.Delete(tempPath);
            }

        }

        public void writeSave(SAV7USUM save, int maxIntentos = 3, int esperaMs = 250)
        {
            byte[] nuevaSave = save.Write().ToArray();
            byte[] saveEncriptada = XorBytes(nuevaSave, "ivo708");

            string directorio = Path.GetDirectoryName(savePath);
            string tempPath = Path.Combine(directorio, Path.GetFileName(savePath) + ".tmp_" + Guid.NewGuid().ToString("N"));

            Exception ultimoError = null;

            for (int intento = 1; intento <= maxIntentos; intento++)
            {
                try
                {
                    File.WriteAllBytes(tempPath, saveEncriptada);

                    try
                    {
                        File.Replace(tempPath, savePath, null);
                    }
                    catch (PlatformNotSupportedException)
                    {
                        File.Delete(savePath);
                        File.Move(tempPath, savePath);
                    }

                    string hashSaveFinal = ObtenerHash(savePath);
                    File.WriteAllText(hashSavePath, hashSaveFinal);

                    Logger.Log($"[writeSave] Guardado correctamente (intento {intento}/{maxIntentos}).");
                    return;
                }
                catch (Exception ex)
                {
                    ultimoError = ex;
                    Logger.LogException($"[writeSave] Intento {intento} de {maxIntentos} fall�", ex);

                    if (File.Exists(tempPath))
                    {
                        try { File.Delete(tempPath); } catch { /* best effort */ }
                    }

                    if (intento < maxIntentos)
                        Thread.Sleep(esperaMs * intento);
                }
            }

            Logger.Log($"[writeSave] FALLO DEFINITIVO tras {maxIntentos} intentos. La save NO se ha actualizado.");
            throw new IOException($"No se pudo guardar la partida tras {maxIntentos} intentos.", ultimoError);
        }

        public static byte[] XorBytes(byte[] data, string key)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            int keyLen = keyBytes.Length;

            byte[] output = new byte[data.Length];

            for (int i = 0; i < data.Length; i++)
            {
                output[i] = (byte)(data[i] ^ keyBytes[i % keyLen]);
            }

            return output;
        }

        public void LoadPuntos()
        {
            byte[] originalData = File.ReadAllBytes(puntosPath);
            byte[] decryptedData = XorBytes(originalData, "ivo708");
            string json = System.Text.Encoding.UTF8.GetString(decryptedData);
            //string json = System.Text.Encoding.UTF8.GetString(originalData);
            Puntos = JsonConvert.DeserializeObject<archivoPuntos>(json);
        }

        public void SavePuntos(int maxIntentos = 3, int esperaMs = 250)
        {
            if (Puntos == null)
                throw new ArgumentNullException(nameof(Puntos));

            string json = JsonConvert.SerializeObject(Puntos);
            byte[] data = Encoding.UTF8.GetBytes(json);
            byte[] xoredData = XorBytes(data, "ivo708");

            string directorio = Path.GetDirectoryName(puntosPath);
            string tempPath = Path.Combine(directorio, Path.GetFileName(puntosPath) + ".tmp_" + Guid.NewGuid().ToString("N"));

            Exception ultimoError = null;

            for (int intento = 1; intento <= maxIntentos; intento++)
            {
                try
                {
                    File.WriteAllBytes(tempPath, xoredData);

                    if (File.Exists(puntosPath))
                    {
                        try
                        {
                            File.Replace(tempPath, puntosPath, null);
                        }
                        catch (PlatformNotSupportedException)
                        {
                            File.Delete(puntosPath);
                            File.Move(tempPath, puntosPath);
                        }
                    }
                    else
                    {
                        File.Move(tempPath, puntosPath);
                    }

                    string hashPtsFinal = ObtenerHash(puntosPath);
                    File.WriteAllText(hashPuntosPath, hashPtsFinal);

                    Logger.Log($"[SavePuntos] Guardado correctamente (intento {intento}/{maxIntentos}).");

                    DBUtils.uploadPtsToDB(Puntos);
                    return;
                }
                catch (Exception ex)
                {
                    ultimoError = ex;
                    Logger.LogException($"[SavePuntos] Intento {intento} de {maxIntentos} fall�", ex);

                    if (File.Exists(tempPath))
                    {
                        try { File.Delete(tempPath); } catch { /* best effort */ }
                    }

                    if (intento < maxIntentos)
                        Thread.Sleep(esperaMs * intento);
                }
            }

            Logger.Log($"[SavePuntos] FALLO DEFINITIVO tras {maxIntentos} intentos. Los puntos NO se han actualizado.");
            throw new IOException($"No se pudieron guardar los puntos tras {maxIntentos} intentos.", ultimoError);
        }

        public void UpdatePuntos()
        {
            Panel panelSidebar = this.Controls["panelSidebar"] as Panel;
            Label puntosValor = panelSidebar.Controls["puntosValor"] as Label;
            puntosValor.Text = Puntos.puntos.ToString();
        }

        public void UpdateHashPuntos()
        {
            string hashPtsFinal = ObtenerHash(puntosPath);
            File.WriteAllText(hashPuntosPath, hashPtsFinal);
        }

        static string ObtenerHash(string ruta)
        {
            if (!File.Exists(ruta))
            {
                return "0";
            }

            using (var sha = SHA256.Create())
            using (var stream = File.OpenRead(ruta))
            {
                return Convert.ToHexString(sha.ComputeHash(stream));
            }
        }

        public int[] getMedallasZ()
        {
            SAV7USUM save = this.getSave();

            int[] itemIds = new int[]
            {
        807, // 1  Normalium Z
        813, // 2  Fightinium Z
        809, // 3  Waterium Z
        808, // 4  Firium Z
        811, // 5  Grassium Z
        819, // 6  Rockium Z
        810, // 7  Electrium Z
        820, // 8  Ghostium Z
        822, // 9  Darkinium Z
        821, // 10 Dragonium Z
        824, // 11 Fairium Z
        815, // 12 Groundium Z
            };

            int[] resultado = new int[itemIds.Length];

            for(int i = 0; i < itemIds.Length; i++)
            {
                string rutaArchivo = Path.Combine(rutaMedallas, (i+1) + ".bin");
                if (File.Exists(rutaArchivo))
                {
                    resultado[i] = 1;
                }
            }

            // 1. Buscar en la bolsa (pouch de Z-Crystals)
            IReadOnlyList<InventoryPouch> bolsillos = save.Items.Inventory;
            foreach (InventoryPouch pouch in bolsillos)
            {
                if (pouch.Type != InventoryType.ZCrystals)
                    continue;

                foreach (InventoryItem item in pouch.Items)
                {
                    if (item.Count <= 0)
                        continue;

                    int idx = System.Array.IndexOf(itemIds, item.Index);
                    if (idx >= 0)
                        resultado[idx] = 1;
                }
            }

            // 2. Buscar en Pok�mon del equipo y las cajas que est�n sosteniendo el cristal
            List<PKM> pokemonList = new List<PKM>(save.PartyData);
            pokemonList.AddRange(save.BoxData);

            for (int i = 0; i < itemIds.Length; i++)
            {
                if (resultado[i] == 1)
                    continue; // ya lo encontramos en la bolsa

                if (ItemStorage7USUM.GetCrystalHeld((ushort)itemIds[i], out ushort heldId))
                {
                    foreach (PKM pk in pokemonList)
                    {
                        if (pk != null && pk.HeldItem == heldId)
                        {
                            resultado[i] = 1;
                            break;
                        }
                    }
                }
            }

            return resultado;
        }

        private void setBotonRol()
        {
            if (Puntos.rol == "ludopata")
            {
                botonRol.Text = "RULETA";
            }
            else if (Puntos.rol.StartsWith("monotype") || Puntos.rol.StartsWith("tematico"))
            {
                botonRol.Text = "GUARDERIA";
            }
            else
            {
                botonRol.Visible = false;
            }
        }

        private void botonHome_Click(object sender, EventArgs e)
        {
            if (tiradaActiva) return;
            CargarVista(home);

        }
        private void botonGacha_Click(object sender, EventArgs e)
        {
            if (tiradaActiva) return;
            LoadPuntos();
            UpdatePuntos();
            gacha.updateBotones();
            CargarVista(gacha);

        }
        private void botonTienda_Click(object sender, EventArgs e)
        {
            if (tiradaActiva) return;
            CargarVista(tienda);

        }
        private void botonLogros_Click(object sender, EventArgs e)
        {
            if (tiradaActiva) return;
            LoadPuntos();
            UpdatePuntos();
            DBUtils.uploadPtsToDB(Puntos);
            CargarVista(logros);
        }

        private void botonPokePaste_Click(object sender, EventArgs e)
        {
            if (tiradaActiva) return;
            CargarVista(pokePaste);

        }

        private void botonVisorPokemon_Click(object sender, EventArgs e)
        {
            if (tiradaActiva) return;
            visorPokemon.cargarCaja(visorPokemon.CajaActual);
            visorPokemon.cargarEquipo();    
            visorPokemon.actualizarTiradas();
            CargarVista(visorPokemon);
        }

        private void botonMiscelanea_Click(object sender, EventArgs e)
        {
            if (tiradaActiva) return;
            CargarVista(miscelanea);
        }


        private void botonRol_Click(object sender, EventArgs e)
        {
            if(Puntos.rol == "ludopata")
            {
                ruleta.updateTiradas();
                CargarVista(ruleta);
            }
            if(Puntos.rol.StartsWith("monotype") || Puntos.rol.StartsWith("tematico"))
            {
                guarderia.updateTiradas();
                CargarVista(guarderia);
            }

            //CargarVista(guarderia);

        }

        public void CargarVista(UserControl vista)
        {
            vista.Dock = DockStyle.Fill;       // Ocupa todo el panelContenido
            panelContenido.Controls.Clear();   // Limpia lo que estaba antes
            panelContenido.Controls.Add(vista);// Agrega la nueva vista
        }
        private void Gacha_GachaConfirmado(int tier)
        {
            int coste = 0;
            switch (tier)
            {
                case 1:
                    if (Puntos.tiradas_gratis[0] > 0)
                    {
                        coste = 0;
                        Puntos.tiradas_gratis[0]--;
                    }
                    else
                    {
                        coste = 100;
                    }
                    break;
                case 2:
                    if (Puntos.tiradas_gratis[1] > 0)
                    {
                        coste = 0;
                        Puntos.tiradas_gratis[1]--;
                    }
                    else
                    {
                        coste = 225;
                    }
                    break;
                case 3:
                    if (Puntos.tiradas_gratis[2] > 0)
                    {
                        coste = 0;
                        Puntos.tiradas_gratis[2]--;
                    }
                    else
                    {
                        coste = 300;
                    }
                    break;
            }
            SavePuntos();
            LoadPuntos();
            if (coste > Puntos.puntos && coste != 0)
            {
                return;
            }
            Puntos.puntos -= coste;
            SavePuntos();
            UpdatePuntos();
            vistaTiradaGacha tirada = new vistaTiradaGacha(this, tier);
            tiradaActiva = true;
            tirada.TiradaFinalizada += Tirada_TiradaFinalizada;
            CargarVista(tirada);
        }

        private void VisorPokemon_WonderTradeConfirmado(WonderTradeEventArgs e)
        {

            SavePuntos();
            LoadPuntos();

            Puntos.tiradas_wondertrade--;

            SavePuntos();
            UpdatePuntos();

            visorPokemon.actualizarTiradas();

            VistaTiradaWonderTrade tirada = new VistaTiradaWonderTrade(this, e);
            tiradaActiva = true;
            tirada.TiradaFinalizada += Tirada_TiradaFinalizada;
            CargarVista(tirada);
        }

        private void Tirada_TiradaFinalizada()
        {
            tiradaActiva = false;
        }

        private static void RegistrarFuentePersonalizada()
        {
            if (fuentePersonalizadaRegistrada) return;

            try
            {
                byte[] datosFuente = Properties.Resources.PowerRedAndBlue;

                rutaFuenteTemporal = Path.Combine(
                    Path.GetTempPath(),
                    "PowerRedAndBlue_" + Guid.NewGuid().ToString("N") + ".ttf");

                File.WriteAllBytes(rutaFuenteTemporal, datosFuente);

                int fontsAdded = AddFontResourceEx(rutaFuenteTemporal, FR_PRIVATE, IntPtr.Zero);

                if (fontsAdded == 0)
                {
                    Debug.WriteLine("No se pudo registrar la fuente PowerRedAndBlue.");
                }
                else
                {
                    fuentePersonalizadaRegistrada = true; // solo true si realmente se registr�
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error al registrar fuente personalizada: {ex.Message}");
            }
        }

        private void checkMecanicasProhibidas()
        {
            var save = this.getSave();
            var RecordBlock = save.Records;
            int vecesPokeRecreo = RecordBlock.GetRecord(142);
            int vecesCafeteria = RecordBlock.GetRecord(132);
            int vecesPokePelago = RecordBlock.GetRecord(54);
            int vecesQR = RecordBlock.GetRecord(130);

            SavePuntos();
            LoadPuntos();

            int puntos_restados = 0;
            puntos_restados += vecesPokeRecreo * 30;
            puntos_restados += vecesCafeteria * 100;
            puntos_restados += vecesPokePelago * 300;
            puntos_restados += vecesQR * 300;

            Puntos.puntos -= puntos_restados;

            SavePuntos();
            UpdatePuntos();

            RecordBlock.SetRecord(142, 0);
            RecordBlock.SetRecord(132, 0);
            RecordBlock.SetRecord(54, 0);
            RecordBlock.SetRecord(130, 0);

            save = deleteDuplicateEggs(save);

            this.writeSave(save);

        }

        private class EggLocation
        {
            public bool IsParty;
            public int Box;
            public int Slot;
            public int PartyIndex;
        }

        private SAV7USUM deleteDuplicateEggs(SAV7USUM save)
        {
            var eggLocations = new List<EggLocation>();

            // Recorrer todas las cajas
            for (int i = 0; i < save.BoxesUnlocked; i++)
            {
                for (int j = 0; j < 30; j++)
                {
                    var pkm = save.GetBoxSlotAtIndex(i, j);
                    if (pkm.Species != 0 && pkm.WasEgg)
                    {
                        eggLocations.Add(new EggLocation { IsParty = false, Box = i, Slot = j });
                    }
                }
            }

            // Recorrer la party
            for (int p = 0; p < save.PartyCount; p++)
            {
                var pkm = save.GetPartySlotAtIndex(p);
                if (pkm.Species != 0 && pkm.WasEgg)
                {
                    eggLocations.Add(new EggLocation { IsParty = true, PartyIndex = p });
                }
            }

            // Si hay más de un Pokémon que fue huevo, borrar los duplicados (dejo el primero intacto)
            if (eggLocations.Count > 1)
            {
                string resourceNamepk7 = "BxnnyLocke.Resources.shd.pk7";
                byte[] pk7Data;
                using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceNamepk7))
                using (var ms = new MemoryStream())
                {
                    stream.CopyTo(ms);
                    pk7Data = ms.ToArray();
                }
                PK7 shedinja = new PK7(pk7Data);

                for (int k = 0; k < eggLocations.Count; k++)
                {
                    var loc = eggLocations[k];
                    if (loc.IsParty)
                        save.SetPartySlotAtIndex(shedinja, loc.PartyIndex);
                    else
                        save.SetBoxSlotAtIndex(shedinja, loc.Box, loc.Slot);
                }
            }

            return save;
        }


private void checkEmuladorYSave()
        {
            var procesosAzahar = Process.GetProcesses()
                .Where(p =>
                {
                    try
                    {
                        return p.ProcessName.IndexOf("azahar", StringComparison.OrdinalIgnoreCase) >= 0;
                    }
                    catch
                    {
                        return false;
                    }
                })
                .ToList();

            if (procesosAzahar.Any())
            {
                MessageBox.Show(
                    "Cierra el emulador antes de usar la app...",
                    "Cierra el emulador",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                Environment.Exit(0);
                return;
            }

            // 2. Comprobar que la save est� disponible para lectura y escritura
            if (!File.Exists(savePath))
            {
                MessageBox.Show(
                    $"No se ha encontrado el archivo de la save",
                    "Save no encontrada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Environment.Exit(0);
                return;
            }

            try
            {
                using (FileStream fs = new FileStream(savePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                {
                    // Si se puede abrir en modo exclusivo lectura/escritura, est� disponible.
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"No se puede acceder a la save.\nAseg�rate de que el emulador est� cerrado y de que el archivo no est� en uso por otro programa.",
                    "Save no disponible",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Environment.Exit(0);
            }
        }

    }




    public class archivoPuntos
    {
        public String usuario { get; set; }
        public int puntos { get; set; }
        public int[] flags_logros { get; set; }
        public int muertes { get; set; }
        public int[] medallas { get; set; }
        public int altomando { get; set; }
        public int[] tiradas_gratis { get; set; }
        public int tiradas_wondertrade { get; set; }
        public int tiradas_ruleta { get; set; }
        public int tiradas_guarderia { get; set; }
        public String rol { get; set; }

    }

}
