using PKHeX.Core;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using static BxnnyLocke.vistaTiradaGacha;
using static Org.BouncyCastle.Asn1.Cmp.Challenge;

namespace BxnnyLocke
{
    public partial class VistaTiradaWonderTrade : UserControl
    {
        Dictionary<int, Bitmap> sprites = new Dictionary<int, Bitmap>();


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public VistaPrograma Main { get; set; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public WonderTradeEventArgs DatosWonderTrade { get; set; }

        public event Action TiradaFinalizada;

        private GachaCanvas WonderTradeCanvas;

        private PK7 resultado;

        private GachaLayer fondoLayer;
        private GachaLayer frontLayer;
        private GachaLayer CreacionTransparente;
        private GachaLayer FadeOutBlancoTransparente;
        private GachaLayer pokemonSpriteTransparente;
        private GachaLayer pokemonSpriteTransparente2;
        public VistaTiradaWonderTrade(VistaPrograma main, WonderTradeEventArgs datosWonderTrade)
        {
            InitializeComponent();
            this.Main = main;
            this.DatosWonderTrade = datosWonderTrade;
            loadSprites();

            selectResult();

            crearPortal();

        }

        private async void crearPortal()
        {
            //MOVER CON ESPIRAL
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

            pokemonSpriteTransparente.BringToFront();

            int msEspiral = 4500;

            await MoverEnEspiralConRotacionYEscala(pokemonSpriteTransparente, 340, 55, 3, msEspiral, 3000, 0.25f);   
            
            //FIN Y FADEOUT

            int duracionFadeOutBlanco = ObtenerDuracionTotalGif(Properties.Resources.FadeOutBlanco);
            FadeOutBlancoTransparente.BringToFront();
            FadeOutBlancoTransparente.Visible = true;
            FadeOutBlancoTransparente.StartAnimation();

            await Task.Delay(duracionFadeOutBlanco);

            //MOVER POR DISTINTOS FONDOS

            //Original dcha
            fondoLayer.Image = Properties.Resources.Planicie_Back;
            fondoLayer.SendToBack();

            pokemonSpriteTransparente.BringToFront();
            
            frontLayer.Image = Properties.Resources.Planicie_Front;
            frontLayer.BringToFront();

            pokemonSpriteTransparente.Size = new Size(sprites[this.DatosWonderTrade.Pokemon.Species].Width, sprites[this.DatosWonderTrade.Pokemon.Species].Height);
            pokemonSpriteTransparente.Location = new Point(-pokemonSpriteTransparente.Width, WonderTradeCanvas.Height / 2);

            FadeOutBlancoTransparente.Visible = false;
            CreacionTransparente.Visible = false;

            await Task.Delay(1000);

            await MoverConRotacion(pokemonSpriteTransparente, WonderTradeCanvas.Width + pokemonSpriteTransparente.Width, Direccion.Derecha, 1200, 3600);

            FadeOutBlancoTransparente.BringToFront();
            FadeOutBlancoTransparente.Visible = true;
            FadeOutBlancoTransparente.StartAnimation();

            await Task.Delay(duracionFadeOutBlanco);

            //Entrante izq
            fondoLayer.Image = Properties.Resources.Hielo_Back;
            frontLayer.Image = Properties.Resources.Hielo_Front;
            pokemonSpriteTransparente2.Location = new Point(WonderTradeCanvas.Width, WonderTradeCanvas.Height / 2);
            FadeOutBlancoTransparente.Visible = false;
            CreacionTransparente.Visible = false;

            await Task.Delay(1000);

            await MoverConRotacion(pokemonSpriteTransparente2, WonderTradeCanvas.Width + pokemonSpriteTransparente2.Width, Direccion.Izquierda, 1200, 3600);

            FadeOutBlancoTransparente.BringToFront();
            FadeOutBlancoTransparente.Visible = true;
            FadeOutBlancoTransparente.StartAnimation();

            await Task.Delay(duracionFadeOutBlanco);

            //Cruce izq-dcha
            fondoLayer.Image = Properties.Resources.Futuro_Back;
            frontLayer.Image = Properties.Resources.Futuro_Front;



            pokemonSpriteTransparente.Location = new Point(-pokemonSpriteTransparente.Width, WonderTradeCanvas.Height / 2 - pokemonSpriteTransparente.Height - 10);
            pokemonSpriteTransparente2.Location = new Point(WonderTradeCanvas.Width, WonderTradeCanvas.Height / 2 + 10);
            FadeOutBlancoTransparente.Visible = false;
            CreacionTransparente.Visible = false;

            await Task.Delay(1000);

            MoverConRotacion(pokemonSpriteTransparente2, (WonderTradeCanvas.Width + pokemonSpriteTransparente2.Width)/3, Direccion.Izquierda, 600, 1080);
            MoverConRotacion(pokemonSpriteTransparente, (WonderTradeCanvas.Width + pokemonSpriteTransparente.Width)/3, Direccion.Derecha, 600, 1080);

            await Task.Delay(500);

            FadeOutBlancoTransparente.BringToFront();
            FadeOutBlancoTransparente.Visible = true;
            FadeOutBlancoTransparente.StartAnimation();

            await Task.Delay(duracionFadeOutBlanco);

            //Cruce Zoom

            fondoLayer.Image = Properties.Resources.Futuro_Back_Zoom;
            frontLayer.Image = Properties.Resources.Futuro_Front_Zoom;

            pokemonSpriteTransparente.Size = new Size(pokemonSpriteTransparente.Width * 2, pokemonSpriteTransparente.Height * 2);

            Size sizePokemon2Original = pokemonSpriteTransparente2.Size;

            pokemonSpriteTransparente2.Size = new Size(pokemonSpriteTransparente2.Width * 2, pokemonSpriteTransparente2.Height * 2);

            pokemonSpriteTransparente.Location = new Point(-pokemonSpriteTransparente.Width, WonderTradeCanvas.Height / 2 - pokemonSpriteTransparente.Height - 20);
            pokemonSpriteTransparente2.Location = new Point(WonderTradeCanvas.Width, (WonderTradeCanvas.Height / 2) + 20);
            FadeOutBlancoTransparente.Visible = false;
            CreacionTransparente.Visible = false;

            await Task.Delay(1000);

            MoverConRotacion(pokemonSpriteTransparente2, WonderTradeCanvas.Width + pokemonSpriteTransparente.Width, Direccion.Izquierda, 3000, 2880);
            await MoverConRotacion(pokemonSpriteTransparente, WonderTradeCanvas.Width + pokemonSpriteTransparente.Width, Direccion.Derecha, 3000, 2880);

            FadeOutBlancoTransparente.BringToFront();
            FadeOutBlancoTransparente.Visible = true;
            FadeOutBlancoTransparente.StartAnimation();

            await Task.Delay(duracionFadeOutBlanco);

            //Fin Lab

            fondoLayer.Image = Properties.Resources.Laboratorio;
            frontLayer.Visible = false;
            CreacionTransparente.Visible = true;
            pokemonSpriteTransparente2.Size = sizePokemon2Original;
            await EscalarLayer(pokemonSpriteTransparente2, 0.25f, 1, true);
            pokemonSpriteTransparente2.BringToFront();

            pokemonSpriteTransparente2.Location = new Point(WonderTradeCanvas.Width / 2 - pokemonSpriteTransparente2.Width / 2, 190);
            FadeOutBlancoTransparente.Visible = false;


            await EscalarLayer(pokemonSpriteTransparente2, 4, 1000, true);

            await MoverConRotacion(pokemonSpriteTransparente2, 320, Direccion.Abajo, 250, 0);
            await MoverConRotacion(pokemonSpriteTransparente2, 50, Direccion.Arriba, 100, 180);
            await MoverConRotacion(pokemonSpriteTransparente2, 50, Direccion.Abajo, 100, 180);

            await Task.Delay(500);

            SAV7USUM save = Main.getSave();
            if (DatosWonderTrade.isParty)
                save.SetPartySlotAtIndex(resultado, DatosWonderTrade.Slot);
            else
            {
                save.SetBoxSlotAtIndex(resultado, DatosWonderTrade.Caja-1, DatosWonderTrade.Slot);
            }
            Main.writeSave(save);

            TiradaFinalizada?.Invoke();
        }

        public static async Task MoverEnEspiralConRotacionYEscala(
            GachaLayer layer,
            float distanciaVertical,
            float radioEspiralInicial,
            float vueltasEspiral,
            int duracionMs,
            float rotacionesSobreSiMismo = 720f,
            float escalaFinal = 0.25f,
            float factorVerticalEspiral = 1.0f, // 1 = mismo rango en X e Y; >1 = más movimiento en Y que en X
            float factorVelocidadSubida = 1.8f)
        {
            double centroInicialX = layer.Left + layer.Width / 2.0;
            double centroInicialY = layer.Top + layer.Height / 2.0;

            int anchoInicial = layer.Width;
            int altoInicial = layer.Height;
            float rotacionOriginal = layer.RotationDegrees;

            layer.Stretch = true;

            double centroEspiralX = centroInicialX;
            double centroEspiralY = centroInicialY - distanciaVertical;

            const double anguloInicioEspiral = Math.PI / 2.0;
            double offsetInicioEspiralY = radioEspiralInicial * factorVerticalEspiral; // sin(90°) * radio * factor

            double puntoInicioEspiralY = centroEspiralY + offsetInicioEspiralY;

            float distanciaFase1 = (float)(centroInicialY - puntoInicioEspiralY);
            if (distanciaFase1 < 0) distanciaFase1 = 0;

            double proporcionFase1 = distanciaVertical > 0
                ? (distanciaFase1 / distanciaVertical) / factorVelocidadSubida
                : 0;
            proporcionFase1 = Math.Clamp(proporcionFase1, 0.05, 0.95);

            int duracionFase1 = (int)(duracionMs * proporcionFase1);
            int duracionFase2 = duracionMs - duracionFase1;

            int intervaloMs = 15;
            int pasosFase1 = Math.Max(1, duracionFase1 / intervaloMs);
            int pasosFase2 = Math.Max(1, duracionFase2 / intervaloMs);

            // ===== FASE 1: subida recta hasta el punto de inicio de la espiral =====
            for (int i = 0; i <= pasosFase1; i++)
            {
                double tFase1 = (double)i / pasosFase1;
                double tSuavizadoFase1 = tFase1 * tFase1 * tFase1;
                double posY = centroInicialY - distanciaFase1 * tSuavizadoFase1;
                double posX = centroInicialX;

                AplicarTransformacion(
                    layer, posX, posY,
                    0.0, 0.0,
                    anchoInicial, altoInicial, escalaFinal, rotacionOriginal, rotacionesSobreSiMismo);

                await Task.Delay(intervaloMs);
            }

            // ===== FASE 2: espiral con centro FIJO en centroEspiral =====
            for (int i = 1; i <= pasosFase2; i++)
            {
                double tFase2 = (double)i / pasosFase2;

                double radioActual = radioEspiralInicial * (1.0 - tFase2);
                double anguloActual = anguloInicioEspiral + tFase2 * vueltasEspiral * 2.0 * Math.PI;

                double posX = centroEspiralX + Math.Cos(anguloActual) * radioActual;
                double posY = centroEspiralY + Math.Sin(anguloActual) * radioActual * factorVerticalEspiral;

                AplicarTransformacion(
                    layer, posX, posY,
                    tFase2, tFase2,
                    anchoInicial, altoInicial, escalaFinal, rotacionOriginal, rotacionesSobreSiMismo);

                await Task.Delay(intervaloMs);
            }

            layer.Size = new Size(
                Math.Max(1, (int)(anchoInicial * escalaFinal)),
                Math.Max(1, (int)(altoInicial * escalaFinal)));
            layer.Location = new Point(
                (int)(centroEspiralX - layer.Width / 2.0),
                (int)(centroEspiralY - layer.Height / 2.0));
            layer.RotationDegrees = rotacionOriginal + rotacionesSobreSiMismo;
        }

        public static async Task MoverConRotacion(
            GachaLayer layer,
            float distancia,
            Direccion direccion,
            int duracionMs,
            float rotacionesSobreSiMismo = 720f)
        {
            Point posicionInicial = layer.Location;
            Point posicionFinal = posicionInicial;
            float rotacionOriginal = layer.RotationDegrees;

            int signoRotacion = (direccion == Direccion.Derecha) ? 1 : -1;

            switch (direccion)
            {
                case Direccion.Izquierda:
                    posicionFinal.X -= (int)distancia;
                    break;
                case Direccion.Derecha:
                    posicionFinal.X += (int)distancia;
                    break;
                case Direccion.Arriba:
                    posicionFinal.Y -= (int)distancia;
                    break;
                case Direccion.Abajo:
                    posicionFinal.Y += (int)distancia;
                    break;
            }

            int intervaloMs = 15;
            int pasos = Math.Max(1, duracionMs / intervaloMs);

            for (int i = 0; i <= pasos; i++)
            {
                double t = (double)i / pasos;

                int nuevaX = (int)(posicionInicial.X + (posicionFinal.X - posicionInicial.X) * t);
                int nuevaY = (int)(posicionInicial.Y + (posicionFinal.Y - posicionInicial.Y) * t);

                layer.Location = new Point(nuevaX, nuevaY);
                layer.RotationDegrees = rotacionOriginal + signoRotacion * (float)t * rotacionesSobreSiMismo;

                await Task.Delay(intervaloMs);
            }

            layer.Location = posicionFinal;
            layer.RotationDegrees = rotacionOriginal + signoRotacion * rotacionesSobreSiMismo;
        }

        public static async Task EscalarLayer(
    GachaLayer layer,
    float escalaFinal,
    int duracionMs,
    bool mantenerCentroFijo = true)
        {
            int anchoInicial = layer.Width;
            int altoInicial = layer.Height;

            double centroX = layer.Left + layer.Width / 2.0;
            double centroY = layer.Top + layer.Height / 2.0;

            int intervaloMs = 15;
            int pasos = Math.Max(1, duracionMs / intervaloMs);

            for (int i = 0; i <= pasos; i++)
            {
                double t = (double)i / pasos;

                double escalaActual = 1.0 + (escalaFinal - 1.0) * t;

                int nuevoAncho = Math.Max(1, (int)(anchoInicial * escalaActual));
                int nuevoAlto = Math.Max(1, (int)(altoInicial * escalaActual));

                layer.Size = new Size(nuevoAncho, nuevoAlto);

                if (mantenerCentroFijo)
                {
                    layer.Location = new Point(
                        (int)(centroX - nuevoAncho / 2.0),
                        (int)(centroY - nuevoAlto / 2.0));
                }

                await Task.Delay(intervaloMs);
            }

            // Asegurar valores finales exactos
            int anchoFinal = Math.Max(1, (int)(anchoInicial * escalaFinal));
            int altoFinal = Math.Max(1, (int)(altoInicial * escalaFinal));
            layer.Size = new Size(anchoFinal, altoFinal);

            if (mantenerCentroFijo)
            {
                layer.Location = new Point(
                    (int)(centroX - anchoFinal / 2.0),
                    (int)(centroY - altoFinal / 2.0));
            }
        }

        private static void AplicarTransformacion(
            GachaLayer layer,
            double centroX,
            double centroY,
            double tEscala,
            double tRotacion,
            int anchoInicial,
            int altoInicial,
            float escalaFinal,
            float rotacionOriginal,
            float rotacionesSobreSiMismo)
        {
            double escala = 1.0 - (1.0 - escalaFinal) * tEscala;
            int nuevoAncho = Math.Max(1, (int)(anchoInicial * escala));
            int nuevoAlto = Math.Max(1, (int)(altoInicial * escala));

            layer.Size = new Size(nuevoAncho, nuevoAlto);
            layer.Location = new Point(
                (int)(centroX - nuevoAncho / 2.0),
                (int)(centroY - nuevoAlto / 2.0));

            layer.RotationDegrees = rotacionOriginal + (float)tRotacion * rotacionesSobreSiMismo;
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

        private void selectResult()
        {

            Span<byte> data = DatosWonderTrade.Pokemon.Data;
            PK7 pokemon = new PK7(data.ToArray());


            //SPECIES

            int newSpecies = PoolHelper.ObtenerSpeciesWondertrade(DatosWonderTrade.Pokemon.Species, Main.Puntos.rol);


            //HABILIDAD

            string[] lineasHab;
            string resourceNameHab = "BxnnyLocke.Resources.pokemonHabNat.habilidades.txt";
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceNameHab))
            using (StreamReader reader = new StreamReader(stream))
            {
                lineasHab = reader.ReadToEnd().Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            }
            int valueHab = new Random().Next(1, lineasHab.Length);


            //NATURALEZA

            string[] lineasNat;
            string resourceNameNat = "BxnnyLocke.Resources.pokemonHabNat.naturalezas.txt";
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceNameNat))
            using (StreamReader reader = new StreamReader(stream))
            {
                lineasNat = reader.ReadToEnd().Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            }
            int valueNat = new Random().Next(0, lineasNat.Length);




            //ASIGNACION DE VALORES

            pokemon.Ability = valueHab;
            pokemon.Nature = (Nature)valueNat;
            pokemon.Species = (ushort)newSpecies;
            pokemon.Nickname = ((Species)newSpecies).ToString();

            Random random = new Random();
            uint pid = (uint)random.NextInt64(0, uint.MaxValue);
            pokemon.PID = pid;

            pokemon.MetDate = DateOnly.FromDateTime(DateTime.Now);

            int[] IVs = new int[6];
            IVs[0] = random.Next(0, 32); // HP
            IVs[1] = random.Next(0, 32); // Attack
            IVs[2] = random.Next(0, 32); // Defense
            IVs[3] = random.Next(0, 32); // Special Attack
            IVs[4] = random.Next(0, 32); // Special Defense
            IVs[5] = random.Next(0, 32); // Speed


            pokemon.SetIVs(IVs);
            pokemon.SetEVs(new int[] { 0, 0, 0, 0, 0, 0 });

            pokemon.Move1 = 0;
            pokemon.Move2 = 0;
            pokemon.Move3 = 0;
            pokemon.Move4 = 0;


            pokemon.CurrentLevel = 1;
            pokemon.Stat_Level = 1;

            resultado = pokemon;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            WonderTradeCanvas = new GachaCanvas { Dock = DockStyle.Fill };
            this.Controls.Add(WonderTradeCanvas);
            WonderTradeCanvas.BringToFront();

            fondoLayer = WonderTradeCanvas.CreateLayer();
            fondoLayer.Location = new Point(0, 0);
            fondoLayer.Size = this.ClientSize;
            fondoLayer.Stretch = true;
            fondoLayer.Image = Properties.Resources.Laboratorio;
            fondoLayer.SendToBack();

            frontLayer = WonderTradeCanvas.CreateLayer();
            frontLayer.Location = new Point(0, 0);
            frontLayer.Size = this.ClientSize;
            frontLayer.Stretch = true;


            CreacionTransparente = ReemplazarPorCapa(gifCreacion, Properties.Resources.Creacion2x);
            FadeOutBlancoTransparente = ReemplazarPorCapa(FadeOutBlanco, Properties.Resources.FadeOutBlanco);
            pokemonSpriteTransparente = ReemplazarPorCapa(PokemonSprite, sprites[this.DatosWonderTrade.Pokemon.Species]);
            pokemonSpriteTransparente.Size = new Size(sprites[this.DatosWonderTrade.Pokemon.Species].Width, sprites[this.DatosWonderTrade.Pokemon.Species].Height);
            pokemonSpriteTransparente.Location = new Point(WonderTradeCanvas.Width / 2 - pokemonSpriteTransparente.Width / 2, pokemonSpriteTransparente.Location.Y);

            int species2 = resultado.Species;

            pokemonSpriteTransparente2 = ReemplazarPorCapa(PokemonSprite2, sprites[species2]);
            pokemonSpriteTransparente2.Size = new Size(sprites[species2].Width, sprites[species2].Height);
            pokemonSpriteTransparente2.Location = new Point(WonderTradeCanvas.Width + pokemonSpriteTransparente2.Width, WonderTradeCanvas.Height / 2 - pokemonSpriteTransparente2.Height / 2);
            pokemonSpriteTransparente2.Stretch = true;

        }

        private GachaLayer ReemplazarPorCapa(PictureBox original, Image imagenInicial)
        {
            var layer = WonderTradeCanvas.CreateLayer();
            layer.Location = original.Location;
            layer.Size = original.Size;
            layer.Visible = original.Visible;
            if (imagenInicial != null)
                layer.Image = imagenInicial;
            original.Visible = false;
            return layer;
        }

    }
}
