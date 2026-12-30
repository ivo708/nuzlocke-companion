using Newtonsoft.Json;
using PKHeX.Core;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Mysqlx.Crud.Order.Types;

namespace BxnnyLocke
{
    public partial class vistaTiradaGacha : UserControl
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public VistaPrograma Main { get; set; }

        public event Action TiradaFinalizada;
        private int tier = 0;

        private GachaCanvas gachaCanvas;

        private GachaLayer fondoLayer;
        private GachaLayer LunalaTransparente;
        private GachaLayer CreacionTransparente;
        private GachaLayer FadeOutBlancoTransparente;

        private GachaLayer RotomDexTransparente;
        private GachaLayer EfectoScanTransparente;
        private GachaLayer fadeOutTransparente;
        private GachaLayer pokemonSpriteTransparente;
        private GachaLayer pokeBallTransparente;

        private GachaTextLayer etiquetaIVsTransparente;
        private GachaTextLayer etiquetaHabTransparente;
        private GachaTextLayer etiquetaNatTransparente;

        Dictionary<int, Bitmap> sprites = new Dictionary<int, Bitmap>();
        private int pokemonID;

        private string[] lineasNat;
        private string[] lineasHab;




        private System.Windows.Forms.Timer timerPokeball = new System.Windows.Forms.Timer();
        private float anguloPokeball = 0f;
        private int desplazamientoVelocidad = 20;
        private Bitmap pokeBallOriginal;


        private static readonly HashSet<ushort> EspeciesConFormaAlola = new()
{
    (ushort)Species.Rattata,
    (ushort)Species.Raticate,
    (ushort)Species.Raichu,
    (ushort)Species.Sandshrew,
    (ushort)Species.Sandslash,
    (ushort)Species.Vulpix,
    (ushort)Species.Ninetales,
    (ushort)Species.Diglett,
    (ushort)Species.Dugtrio,
    (ushort)Species.Meowth,
    (ushort)Species.Persian,
    (ushort)Species.Geodude,
    (ushort)Species.Graveler,
    (ushort)Species.Golem,
    (ushort)Species.Grimer,
    (ushort)Species.Muk,
    (ushort)Species.Exeggutor,
    (ushort)Species.Marowak,
};

        public bool TieneFormaAlola(ushort species) => EspeciesConFormaAlola.Contains(species);

        public vistaTiradaGacha(VistaPrograma main, int tier)
        {
            this.Main = main;
            InitializeComponent();

            Fondo.Visible = false;

            tier++;
            this.tier = tier;

            var random = new Random();
            var value = random.Next(0, 100);
            if (value <= 15)
            {
                this.tier--;
            }
            else if (15 < value && value <= 40)
            {
                this.tier++;
            }
            if(this.tier == 5)
            {
                var valueLegendario = random.Next(0, 100);
                if (valueLegendario <= 40)
                {
                    this.tier++;
                }
            }

            loadSprites();


            crearPortal();


            timerPokeball.Interval = 32;
            timerPokeball.Tick += TimerPokeball_Tick;
        }

        private void loadSprites()
        {
            Regex regex = new Regex(@"sprite_(\d+)", RegexOptions.IgnoreCase);

            foreach (PropertyInfo prop in typeof(Properties.Resources).GetProperties(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
            {
                Match match = regex.Match(prop.Name);
                if (match.Success)
                {
                    int numero = int.Parse(match.Groups[1].Value);
                    Bitmap sprite = (Bitmap)prop.GetValue(null, null);
                    sprites[numero] = sprite;
                }
            }
        }

        private async Task selectPokemonID()
        {


            string[] lineas = PoolHelper.ObtenerPoolFiltrada(this.tier, this.Main.Puntos.rol);

            var random = new Random();
            string linea = lineas[random.Next(lineas.Length)];

            int[][] evoLine = JsonConvert.DeserializeObject<int[][]>(linea.Substring(0, linea.Length - 1));

            SAV7USUM save = Main.getSave();
            int[] cristalesZ = Main.getMedallasZ();
            int countMedallas = 0;
            for (int i = 0; i < cristalesZ.Length; i++)
            {
                if (cristalesZ[i] == 1)
                {
                    countMedallas++;
                }
            }
            Debug.WriteLine("Número de cristales Z obtenidos: " + countMedallas);
            int probabilidad2, probabilidad3 = 0;
            switch (countMedallas)
            {
                case 0:
                    probabilidad2 = 0;
                    probabilidad3 = 0;
                    break;
                case 1:
                    probabilidad2 = 3;
                    probabilidad3 = 0;
                    break;
                case 2:
                    probabilidad2 = 6;
                    probabilidad3 = 0;
                    break;
                case 3:
                    probabilidad2 = 9;
                    probabilidad3 = 1;
                    break;
                case 4:
                    probabilidad2 = 12;
                    probabilidad3 = 4;
                    break;
                case 5:
                    probabilidad2 = 20;
                    probabilidad3 = 9;
                    break;
                case 6:
                    probabilidad2 = 23;
                    probabilidad3 = 10;
                    break;
                case 7:
                    probabilidad2 = 26;
                    probabilidad3 = 11;
                    break;
                case 8:
                    probabilidad2 = 29;
                    probabilidad3 = 12;
                    break;
                case 9:
                    probabilidad2 = 32;
                    probabilidad3 = 13;
                    break;
                case 10:
                    probabilidad2 = 35;
                    probabilidad3 = 14;
                    break;
                case 11:
                    probabilidad2 = 38;
                    probabilidad3 = 15;
                    break;
                case 12:
                    probabilidad2 = 45;
                    probabilidad3 = 20;
                    break;
                default:
                    probabilidad2 = 0;
                    probabilidad3 = 0;
                    break;
            }
            int probRes = random.Next(100);
            int stage = 0;
            if (probRes < (100 - probabilidad2 - probabilidad3))
            {
                stage = 0;
            }
            else if (probRes >= (100 - probabilidad2 - probabilidad3) && probRes < (100 - probabilidad3))
            {
                stage = 1;
            }
            else
            {
                stage = 2;
            }
            int evoBranch = random.Next(evoLine[Math.Min(stage, evoLine.Length - 1)].Length);

            pokemonID = evoLine[Math.Min(stage, evoLine.Length - 1)][evoBranch];

            Debug.WriteLine("Pokemon ID seleccionado: " + pokemonID);

            if (sprites.ContainsKey(pokemonID))
            {
                int duracion = ObtenerDuracionTotalGif(Properties.Resources.FadeOutBlanco);
                FadeOutBlancoTransparente.BringToFront();
                FadeOutBlancoTransparente.Visible = true;
                FadeOutBlancoTransparente.StartAnimation();
                await Task.Delay(duracion);
                FadeOutBlancoTransparente.StopAnimation();
                pokemonSpriteTransparente.Image = sprites[pokemonID];
                FadeOutBlancoTransparente.Visible = false;

            }
        }

        private async void crearPortal()
        {
            await Task.Delay(1000);

            LunalaTransparente.Top = -LunalaTransparente.Height;
            LunalaTransparente.BringToFront();
            LunalaTransparente.Visible = true;

            await MoverConEasing(LunalaTransparente, 500, Direccion.Abajo, 800);
            LunalaTransparente.StartAnimation();

            await Task.Delay(1000);

            int duracionGif = ObtenerDuracionTotalGif(Properties.Resources.Creacion2x);
            CreacionTransparente.BringToFront();
            CreacionTransparente.Visible = true;
            CreacionTransparente.StartAnimation();
            await Task.Delay(duracionGif);

            CreacionTransparente.Image = ObtenerUltimoFrameEstatico(Properties.Resources.Creacion2x);

            await Task.Delay(1000);
            CreacionTransparente.Image = Properties.Resources.Portal2x;
            CreacionTransparente.StartAnimation();

            await Task.Delay(2000);

            LunalaTransparente.BringToFront();
            LunalaTransparente.StopAnimation();
            MoverConEasing(LunalaTransparente, 150, Direccion.Arriba, 250);


            int duracionFadeOut = ObtenerDuracionTotalGif(Properties.Resources.FadeOutBlanco);

            FadeOutBlancoTransparente.Location = new Point(0, 0);
            FadeOutBlancoTransparente.Size = this.ClientSize;
            FadeOutBlancoTransparente.Stretch = true;
            FadeOutBlancoTransparente.BringToFront();
            FadeOutBlancoTransparente.StartAnimation();

            await Task.Delay(duracionFadeOut);

            //VIAJE WORMHOLE

            CreacionTransparente.Visible = false;
            fondoLayer.Image = Properties.Resources.ViajeWormhole;
            fondoLayer.StartAnimation();
            gachaCanvas.SendToBack(fondoLayer);
            FadeOutBlancoTransparente.Visible = false;

            LunalaTransparente.BringToFront();
            MoverConEasing(LunalaTransparente, 200, Direccion.Abajo, 250);
            LunalaTransparente.BringToFront();

            await Task.Delay(750);

            await MoverConEasing(CreacionTransparente, 50, Direccion.Abajo, 1);
            Point origenPortal = new Point(CreacionTransparente.Location.X, CreacionTransparente.Location.Y - 25);

            CreacionTransparente.Image = Properties.Resources.Portal;
            CreacionTransparente.BringToFront();
            CreacionTransparente.StartAnimation();
            CreacionTransparente.Visible = true;

            Random rnd = new Random();

            int numeroPortales = rnd.Next(1, 2) + 1;

            for (int i = 0; i < numeroPortales; i++)
            {
                CreacionTransparente.Location = origenPortal;
                await esquivarPortales();

            }

            await Task.Delay(300);
            if (this.tier == 1)
            {
                CreacionTransparente.Image = Properties.Resources.PortalVerde;
            }
            else if (this.tier == 2)
            {
                CreacionTransparente.Image = Properties.Resources.PortalRojo;
            }
            else if (this.tier == 3)
            {
                CreacionTransparente.Image = Properties.Resources.Portal;
            }
            else if (this.tier == 4)
            {
                CreacionTransparente.Image = Properties.Resources.PortalAmarillo;
            }
            else
            {
                CreacionTransparente.Image = Properties.Resources.PortalMorado;
            }

            CreacionTransparente.StartAnimation();
            CreacionTransparente.Location = origenPortal;
            LunalaTransparente.BringToFront();
            LunalaTransparente.StartAnimation();
            moverPortal(CreacionTransparente, 40, DireccionCaida.Abajo, 1000, 1.25f, false);

            await Task.Delay(2000);

            MoverConEasing(LunalaTransparente, 150, Direccion.Arriba, 800);

            await Task.Delay(500);

            FadeOutBlancoTransparente.Visible = true;
            FadeOutBlancoTransparente.BringToFront();
            FadeOutBlancoTransparente.StartAnimation();



            await Task.Delay(duracionFadeOut);

            CreacionTransparente.Visible = false;
            fondoLayer.Image = Properties.Resources.FondoDestinoWormhole;
            gachaCanvas.SendToBack(fondoLayer);

            pokemonSpriteTransparente.Image = EscalarPixelArt(new Bitmap(pokemonSpriteTransparente.Image), 0.66f);
            pokemonSpriteTransparente.Visible = true;

            FadeOutBlancoTransparente.Visible = false;

            await Task.Delay(1000);
            LunalaTransparente.StopAnimation();
            MoverConEasing(LunalaTransparente, 400, Direccion.Derecha, 1000, 30);


            processSprite();
        }

        private Image ImagenPortalSegunTier(int tier)
        {
            if (tier < 15)
            {
                return Properties.Resources.PortalVerde;
            }
            else if (tier < 35)
            {
                return Properties.Resources.PortalRojo;
            }
            else if (tier < 70)
            {
                return Properties.Resources.Portal;
            }
            else if (tier < 85)
            {
                return Properties.Resources.PortalAmarillo;
            }
            else
            {
                return Properties.Resources.PortalMorado;
            }
        }

        private async Task esquivarPortales()
        {
            Point origenPortal = CreacionTransparente.Location;

            Random rnd = new Random();
            int tier = rnd.Next(0, 100);

            int lado = rnd.Next(0, 2);

            CreacionTransparente.Image = ImagenPortalSegunTier(tier);

            CreacionTransparente.StartAnimation();

            Task portalTask1 = moverPortal(CreacionTransparente, 500, DireccionCaida.Abajo, 1500, 2f);

            await Task.Delay(400);

            if (lado == 0)
            {
                MoverConEasing(LunalaTransparente, 200, Direccion.Izquierda, 250, 20);
            }
            else
            {
                MoverConEasing(LunalaTransparente, 200, Direccion.Derecha, 250, 20);
            }

            await Task.WhenAll(portalTask1, Task.Delay(1700));

            CreacionTransparente.Location = origenPortal;

            tier = rnd.Next(0, 100);

            CreacionTransparente.Image = ImagenPortalSegunTier(tier);
            CreacionTransparente.StartAnimation();

            Task portalTask2;

            if (lado == 0)
            {
                portalTask2 = moverPortal(CreacionTransparente, 550, DireccionCaida.AbajoIzquierda, 1500, 2f);
                await Task.Delay(200);
                MoverConEasing(LunalaTransparente, 200, Direccion.Derecha, 250, 20);

            }
            else
            {
                portalTask2 = moverPortal(CreacionTransparente, 550, DireccionCaida.AbajoDerecha, 1500, 2f);
                await Task.Delay(200);
                MoverConEasing(LunalaTransparente, 200, Direccion.Izquierda, 250, 20);
            }

            await Task.WhenAll(portalTask2, Task.Delay(1700));
        }





        private async void processSprite()
        {
            await Task.Delay(1000);

            RotomDexTransparente.Image = EscalarPixelArt(new Bitmap(RotomDexTransparente.Image), 3f);
            await MoverConEasing(RotomDexTransparente, 200, Direccion.Arriba, 1000);

            EfectoScanTransparente.Visible = true;
            await Task.Delay(300);
            EfectoScanTransparente.Visible = false;
            await Task.Delay(300);
            EfectoScanTransparente.Visible = true;
            await Task.Delay(600);
            EfectoScanTransparente.Visible = false;
            await Task.Delay(300);
            EfectoScanTransparente.Visible = true;

            //TEXTOS HAB, NAT e IVs
            await Task.Delay(1000);

            etiquetaHabTransparente.Text = RandomStat("Hab");
            etiquetaNatTransparente.Text = RandomStat("Nat");
            etiquetaIVsTransparente.Text = RandomStat("IVs");
            etiquetaHabTransparente.TextAlign = SKTextAlign.Left;
            etiquetaNatTransparente.TextAlign = SKTextAlign.Left;
            etiquetaIVsTransparente.TextAlign = SKTextAlign.Left;

            await mostrarEtiquetaGradualmente(etiquetaHabTransparente);
            await mostrarEtiquetaGradualmente(etiquetaNatTransparente);
            await mostrarEtiquetaGradualmente(etiquetaIVsTransparente);

            await Task.Delay(1000);


            Debug.WriteLine("Iniciando selección de Pokémon ID...");
            selectPokemonID();
            await Task.Delay(2000);

            switch (tier)
            {
                case 1:
                    pokeBallTransparente.Image = Properties.Resources.nivelball;
                    break;
                case 2:
                    pokeBallTransparente.Image = Properties.Resources.pokeball;
                    break;
                case 3:
                    pokeBallTransparente.Image = Properties.Resources.superball;
                    break;
                case 4:
                    pokeBallTransparente.Image = Properties.Resources.ultraball;
                    break;
                case 5:
                    pokeBallTransparente.Image = Properties.Resources.masterball;
                    break;
                default:
                    pokeBallTransparente.Image = Properties.Resources.masterball;
                    break;
            }
            pokeBallOriginal = new Bitmap(pokeBallTransparente.Image);
            pokeBallTransparente.Visible = true;
            await Task.Delay(500);
            timerPokeball.Start();
        }

        private async Task mostrarEtiquetaGradualmente(GachaTextLayer etiqueta)
        {
            String texto = etiqueta.Text;
            etiqueta.Text = "";
            etiqueta.BringToFront();
            etiqueta.Visible = true;
            for (int i = 0; i < texto.Length; i++)
            {
                etiqueta.Text += texto[i];
                await Task.Delay(60);
            }
        }


        private void TimerPokeball_Tick(object sender, EventArgs e)
        {
            pokeBallTransparente.Top += desplazamientoVelocidad;

            anguloPokeball += 36f;
            if (anguloPokeball >= 720f)
                anguloPokeball = 0f;

            pokeBallTransparente.Image = RotarImagen(pokeBallOriginal, anguloPokeball);

            if (pokeBallTransparente.Top > pokemonSpriteTransparente.Top + 20)
            {
                timerPokeball.Stop();
                processPokeBall();

            }

        }
        private async void processPokeBall()
        {
            await Task.Delay(500);
            switch (tier)
            {
                case 1:
                    pokeBallTransparente.Image = Properties.Resources.nivelball_abierta;
                    break;
                case 2:
                    pokeBallTransparente.Image = Properties.Resources.pokeball_abierta;
                    break;
                case 3:
                    pokeBallTransparente.Image = Properties.Resources.superball_abierta;
                    break;
                case 4:
                    pokeBallTransparente.Image = Properties.Resources.ultraball_abierta;
                    break;
                case 5:
                    pokeBallTransparente.Image = Properties.Resources.masterball_abierta;
                    break;
                default:
                    pokeBallTransparente.Image = Properties.Resources.masterball_abierta;
                    break;
            }
            await Task.Delay(500);
            FadeOutBlancoTransparente.Visible = true;
            FadeOutBlancoTransparente.BringToFront();
            FadeOutBlancoTransparente.StartAnimation();
            await Task.Delay(750);
            pokemonSpriteTransparente.Visible = false;
            pokeBallTransparente.Location = new Point(pokeBallTransparente.Location.X, pokeBallTransparente.Location.Y + 30);
            FadeOutBlancoTransparente.Visible = false;
            FadeOutBlancoTransparente.StopAnimation();
            await Task.Delay(500);
            switch (tier)
            {
                case 1:
                    pokeBallTransparente.Image = Properties.Resources.nivelball;
                    break;
                case 2:
                    pokeBallTransparente.Image = Properties.Resources.pokeball;
                    break;
                case 3:
                    pokeBallTransparente.Image = Properties.Resources.superball;
                    break;
                case 4:
                    pokeBallTransparente.Image = Properties.Resources.ultraball;
                    break;
                case 5:
                    pokeBallTransparente.Image = Properties.Resources.masterball;
                    break;
                default:
                    pokeBallTransparente.Image = Properties.Resources.pokeball;
                    break;
            }
            await Task.Delay(500);
            await SacudirPokeball();
            await Task.Delay(500);
            await SacudirPokeball();
            await Task.Delay(500);
            await SacudirPokeball();
            await Task.Delay(800);
            pokeBallTransparente.Image = OscurecerImagen(pokeBallTransparente.Image, 0.6f);

            await Task.Delay(1000);

            procesarResultado();

            TiradaFinalizada?.Invoke();

        }

        public void procesarResultado()
        {
            string ivs = etiquetaIVsTransparente.Text;
            string hab = etiquetaHabTransparente.Text;
            string nat = etiquetaNatTransparente.Text;

            int numeroIVs = int.Parse(ivs.Substring(0, 1));
            int indiceHab = Array.IndexOf(lineasHab, hab);
            int indiceNat = Array.IndexOf(lineasNat, nat);

            Debug.WriteLine("Pokemon ID: " + pokemonID);
            Debug.WriteLine("IVs: " + numeroIVs);
            Debug.WriteLine("Habilidad: " + indiceHab);
            Debug.WriteLine("Naturaleza: " + indiceNat);


            string resourceNamepk7 = "BxnnyLocke.Resources.base.pk7";
            byte[] pk7Data;
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceNamepk7))
            using (var ms = new MemoryStream())
            {
                stream.CopyTo(ms);
                pk7Data = ms.ToArray();
            }
            PK7 pokemon = new PK7(pk7Data);

            pokemon.Ability = indiceHab;
            pokemon.Nature = (Nature)indiceNat;
            pokemon.Species = (ushort)pokemonID;
            pokemon.Nickname = ((Species)pokemonID).ToString();

            Random random = new Random();
            uint pid = (uint)random.NextInt64(0, uint.MaxValue);
            pokemon.PID = pid;

            int[] indices = { 0, 1, 2, 3, 4, 5 };

            for (int i = indices.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                int tmp = indices[i];
                indices[i] = indices[j];
                indices[j] = tmp;
            }

            for (int k = 0; k <= 5; k++)
            {
                int ivValue = random.Next(0, 30);

                if (k < numeroIVs)
                {
                    ivValue = 31;
                }
                switch (indices[k])
                {
                    case 0: pokemon.IV_HP = ivValue; break;
                    case 1: pokemon.IV_ATK = ivValue; break;
                    case 2: pokemon.IV_DEF = ivValue; break;
                    case 3: pokemon.IV_SPA = ivValue; break;
                    case 4: pokemon.IV_SPD = ivValue; break;
                    case 5: pokemon.IV_SPE = ivValue; break;
                }
            }
            switch (tier)
            {
                case 1:
                    pokemon.Ball = 8;
                    break;
                case 2:
                    pokemon.Ball = 4;
                    break;
                case 3:
                    pokemon.Ball = 3;
                    break;
                case 4:
                    pokemon.Ball = 2;
                    break;
                case 5:
                    pokemon.Ball = 1;
                    break;
                case 6:
                    pokemon.Ball = 1;
                    break;
            }
            pokemon.MetDate = DateOnly.FromDateTime(DateTime.Now);

            //Forma alternativa
            if (TieneFormaAlola(pokemon.Species))
            {
                if (random.Next(100) < 50)
                {
                    pokemon.Form = 1;
                }
            }

            SAV7USUM save = Main.getSave();

            for (int i = 0; i < save.BoxesUnlocked; i++)
            {
                for (int j = 0; j < 30; j++)
                {
                    if (save.GetBoxSlotAtIndex(i, j).Species == 0)
                    {
                        save.SetBoxSlotAtIndex(pokemon, i, j);
                        Main.writeSave(save);
                        return;
                    }
                }
            }



        }

        public Bitmap RotarImagen(Bitmap bmp, float angulo)
        {
            Bitmap nuevoBmp = new Bitmap(bmp.Width, bmp.Height);
            nuevoBmp.SetResolution(bmp.HorizontalResolution, bmp.VerticalResolution);

            using (Graphics g = Graphics.FromImage(nuevoBmp))
            {
                g.TranslateTransform(bmp.Width / 2, bmp.Height / 2);
                g.RotateTransform(angulo);
                g.TranslateTransform(-bmp.Width / 2, -bmp.Height / 2);

                g.DrawImage(bmp, new Point(0, 0));
            }
            return nuevoBmp;
        }
        private async Task SacudirPokeball()
        {
            pokeBallTransparente.Image = RotarImagen(pokeBallOriginal, 30);
            await Task.Delay(150);

            pokeBallTransparente.Image = RotarImagen(pokeBallOriginal, -30);
            await Task.Delay(150);

            pokeBallTransparente.Image = RotarImagen(pokeBallOriginal, 0);
            await Task.Delay(150);
        }

        public Image OscurecerImagen(Image img, float factor)
        {
            Bitmap bmp = new Bitmap(img.Width, img.Height);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                float[][] matriz =
                {
            new float[] { factor, 0, 0, 0, 0 },
            new float[] { 0, factor, 0, 0, 0 },
            new float[] { 0, 0, factor, 0, 0 },
            new float[] { 0, 0, 0,      1, 0 },
            new float[] { 0, 0, 0,      0, 1 }
        };

                var atributos = new System.Drawing.Imaging.ImageAttributes();
                atributos.SetColorMatrix(new System.Drawing.Imaging.ColorMatrix(matriz));

                g.DrawImage(
                    img,
                    new Rectangle(0, 0, bmp.Width, bmp.Height),
                    0, 0, img.Width, img.Height,
                    GraphicsUnit.Pixel,
                    atributos
                );
            }

            return bmp;
        }


        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            gachaCanvas = new GachaCanvas { Dock = DockStyle.Fill };
            this.Controls.Add(gachaCanvas);
            gachaCanvas.BringToFront();

            fondoLayer = gachaCanvas.CreateLayer();
            fondoLayer.Location = new Point(0, 0);
            fondoLayer.Size = this.ClientSize;
            fondoLayer.Stretch = true;
            fondoLayer.Image = Properties.Resources.FondoLunaWormhole;

            LunalaTransparente = ReemplazarPorCapa(Lunala, Properties.Resources.Lunala);
            CreacionTransparente = ReemplazarPorCapa(gifCreacion, Properties.Resources.Creacion2x);
            FadeOutBlancoTransparente = ReemplazarPorCapa(FadeOutBlanco, Properties.Resources.FadeOutBlanco);
            pokemonSpriteTransparente = ReemplazarPorCapa(PokemonSprite, Properties.Resources.missingno);
            RotomDexTransparente = ReemplazarPorCapa(RotomDex, Properties.Resources.RotomDex);
            EfectoScanTransparente = ReemplazarPorCapa(EfectoScan, Properties.Resources.EfectoScan);
            pokeBallTransparente = ReemplazarPorCapa(pokeBall, Properties.Resources.pokeball);

            pokeBallTransparente.Visible = false;
            EfectoScanTransparente.Visible = false;
            pokemonSpriteTransparente.Visible = false;

            etiquetaHabTransparente = ReemplazarPorCapaTexto(etiquetaHab);
            etiquetaNatTransparente = ReemplazarPorCapaTexto(etiquetaNat);
            etiquetaIVsTransparente = ReemplazarPorCapaTexto(etiquetaIVs);

            etiquetaHabTransparente.Visible = false;
            etiquetaNatTransparente.Visible = false;
            etiquetaIVsTransparente.Visible = false;

        }

        private GachaLayer ReemplazarPorCapa(PictureBox original, Image imagenInicial)
        {
            var layer = gachaCanvas.CreateLayer();
            layer.Location = original.Location;
            layer.Size = original.Size;
            layer.Visible = original.Visible;
            if (imagenInicial != null)
                layer.Image = imagenInicial;
            original.Visible = false;
            return layer;
        }

        private GachaTextLayer ReemplazarPorCapaTexto(Label original)
        {
            var layer = gachaCanvas.CreateTextLayer();
            layer.Location = new Point(original.Location.X - 15, original.Location.Y + 20);
            layer.Size = original.Size;
            layer.Visible = original.Visible;
            layer.Text = original.Text;
            layer.TextColor = original.ForeColor;
            layer.FontFamily = original.Font.Name;
            layer.FontSize = original.Font.Size + 5;
            layer.Bold = original.Font.Bold;
            original.Visible = false;
            return layer;
        }

        public Bitmap EscalarPixelArt(Bitmap original, float factor)
        {
            int nuevoAncho = (int)(original.Width * factor);
            int nuevoAlto = (int)(original.Height * factor);

            Bitmap bmpEscalado = new Bitmap(nuevoAncho, nuevoAlto);
            bmpEscalado.SetResolution(original.HorizontalResolution, original.VerticalResolution);

            using (Graphics g = Graphics.FromImage(bmpEscalado))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;

                g.DrawImage(original,
                    new Rectangle(0, 0, nuevoAncho, nuevoAlto),
                    new Rectangle(0, 0, original.Width, original.Height),
                    GraphicsUnit.Pixel);
            }

            return bmpEscalado;
        }

        private int ObtenerDuracionTotalGif(Image gif)
        {
            FrameDimension dimension = new FrameDimension(gif.FrameDimensionsList[0]);
            int frameCount = gif.GetFrameCount(dimension);
            PropertyItem item = gif.GetPropertyItem(0x5100);

            int totalMs = 0;
            for (int i = 0; i < frameCount; i++)
            {
                int delay = BitConverter.ToInt32(item.Value, i * 4) * 10;
                totalMs += delay;
            }
            return totalMs;
        }

        private Image ObtenerUltimoFrameEstatico(Image gif)
        {
            Image copia = (Image)gif.Clone();
            FrameDimension dimension = new FrameDimension(copia.FrameDimensionsList[0]);
            int frameCount = copia.GetFrameCount(dimension);
            copia.SelectActiveFrame(dimension, frameCount - 1);
            return new Bitmap(copia);
        }

        public enum Direccion
        {
            Izquierda,
            Derecha,
            Arriba,
            Abajo
        }

        public static async Task MoverConEasing<T>(T control, int distancia, Direccion direccion, int duracionMs, float anguloGrados = 0f)
            where T : IPositionable, IRotatable
        {
            Point posicionInicial = control.Location;
            Point posicionFinal = posicionInicial;
            float rotacionOriginal = control.RotationDegrees;

            int signoRotacion = (direccion == Direccion.Derecha || direccion == Direccion.Abajo) ? 1 : -1;
            float rotacionObjetivo = anguloGrados * signoRotacion;

            switch (direccion)
            {
                case Direccion.Izquierda:
                    posicionFinal.X -= distancia;
                    break;
                case Direccion.Derecha:
                    posicionFinal.X += distancia;
                    break;
                case Direccion.Arriba:
                    posicionFinal.Y -= distancia;
                    break;
                case Direccion.Abajo:
                    posicionFinal.Y += distancia;
                    break;
            }

            int intervaloMs = 15;
            int pasos = duracionMs / intervaloMs;

            for (int i = 0; i <= pasos; i++)
            {
                double t = (double)i / pasos;

                double tSuavizado = t < 0.5 ? 4 * t * t * t : 1 - Math.Pow(-2 * t + 2, 3) / 2;

                int nuevaX = (int)(posicionInicial.X + (posicionFinal.X - posicionInicial.X) * tSuavizado);
                int nuevaY = (int)(posicionInicial.Y + (posicionFinal.Y - posicionInicial.Y) * tSuavizado);

                control.Location = new Point(nuevaX, nuevaY);

                double curvaRotacion = Math.Sin(t * Math.PI);
                control.RotationDegrees = rotacionOriginal + (float)(rotacionObjetivo * curvaRotacion);

                await Task.Delay(intervaloMs);
            }

            control.Location = posicionFinal;
            control.RotationDegrees = rotacionOriginal;
        }

        public enum DireccionCaida
        {
            Abajo,
            AbajoIzquierda,
            AbajoDerecha
        }

        public static async Task moverPortal(
            GachaLayer layer,
            int distancia,
            DireccionCaida direccion,
            int duracionMs,
            float factorEscalaFinal = 1.5f,
            bool resizeFinal = true)
        {
            const double anguloLateralGrados = 45.0;
            double anguloRad = direccion switch
            {
                DireccionCaida.AbajoIzquierda => -anguloLateralGrados * Math.PI / 180.0,
                DireccionCaida.AbajoDerecha => anguloLateralGrados * Math.PI / 180.0,
                _ => 0.0
            };

            double dirX = Math.Sin(anguloRad);
            double dirY = Math.Cos(anguloRad);

            double centroInicialX = layer.Left + layer.Width / 2.0;
            double centroInicialY = layer.Top + layer.Height / 2.0;
            double centroFinalX = centroInicialX + dirX * distancia;
            double centroFinalY = centroInicialY + dirY * distancia;

            int anchoInicial = layer.Width;
            int altoInicial = layer.Height;

            layer.Stretch = true;

            int intervaloMs = 15;
            int pasos = Math.Max(1, duracionMs / intervaloMs);

            double escalaInicial = 1.0 / (3 * factorEscalaFinal);

            for (int i = 0; i <= pasos; i++)
            {
                double t = (double)i / pasos;
                double tSuavizado = t < 0.5 ? 4 * t * t * t : 1 - Math.Pow(-2 * t + 2, 3) / 2;

                double centroX = centroInicialX + (centroFinalX - centroInicialX) * tSuavizado;
                double centroY = centroInicialY + (centroFinalY - centroInicialY) * tSuavizado;

                double escala = escalaInicial + (factorEscalaFinal - escalaInicial) * tSuavizado;
                int nuevoAncho = Math.Max(1, (int)(anchoInicial * escala));
                int nuevoAlto = Math.Max(1, (int)(altoInicial * escala));

                layer.Size = new Size(nuevoAncho, nuevoAlto);
                layer.Location = new Point(
                    (int)(centroX - nuevoAncho / 2.0),
                    (int)(centroY - nuevoAlto / 2.0));

                await Task.Delay(intervaloMs);
            }

            if (resizeFinal)
            {
                layer.Size = new Size(anchoInicial, altoInicial);
                layer.Location = new Point(
                    (int)(centroFinalX - anchoInicial / 2.0),
                    (int)(centroFinalY - altoInicial / 2.0));
            }
        }

        private String RandomStat(String tipo)
        {
            var random = new Random();
            if (tipo.Equals("IVs"))
            {
                var ivs = 1;
                var value = random.Next(0, 100);
                if (value < 35)//1 35%
                {
                    ivs = 1;
                }
                else if (value < 70)//2 35%
                {
                    ivs = 2;
                }
                else if (value < 85)//3 15%
                {
                    ivs = 3;
                }
                else if (value < 90)//4 10%
                {
                    ivs = 4;
                }
                else if (value < 97)//5 7%
                {
                    ivs = 5;
                }
                else//6 3%
                {
                    ivs = 6;
                }
                return ivs + "x31";
            }
            if (tipo.Equals("Hab"))
            {
                string resourceName = "BxnnyLocke.Resources.pokemonHabNat.habilidades.txt";
                using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
                using (StreamReader reader = new StreamReader(stream))
                {
                    lineasHab = reader.ReadToEnd().Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
                }
                var value = random.Next(1, lineasHab.Length);
                return lineasHab[value];
            }
            if (tipo.Equals("Nat"))
            {
                string resourceName = "BxnnyLocke.Resources.pokemonHabNat.naturalezas.txt";
                using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
                using (StreamReader reader = new StreamReader(stream))
                {
                    lineasNat = reader.ReadToEnd().Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
                }
                var value = random.Next(0, lineasNat.Length);
                return lineasNat[value];
            }
            return "";
        }

    }
}