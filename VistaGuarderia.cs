using ControlesPersonalizados;
using PKHeX.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Reflection;
using System.Text;
using System.Timers;
using System.Windows.Forms;
using static BxnnyLocke.vistaTiradaGacha;

namespace BxnnyLocke
{
    public partial class VistaGuarderia : UserControl
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]

        public VistaPrograma Main { get; set; }

        private GachaCanvas GuarderiaCanvas;

        private GachaLayer fondoLayer;
        private GachaLayer frontLayer;
        private GachaLayer dittoSpriteTransparente;
        private GachaLayer comentarioTransparente;


        public VistaGuarderia(VistaPrograma main)
        {
            this.Main = main;
            InitializeComponent();

            labelResultadosTitulo.Visible = false;
            tablaResultados.Visible = false;


            ThemeManager.ApplyHeader(header);
            ThemeManager.ApplyRecursive(content);
            ThemeManager.ApplyHeader(content, 0);

            updateTiradas();

        }

        private void botonGirar_Click(object sender, EventArgs e)
        {
            int tiradas = Main.Puntos.tiradas_guarderia;

            if (tiradas > 0)
            {
                if (PoolHelper.checkValidezEquipo(Main))
                {

                    Main.SavePuntos();
                    Main.LoadPuntos();

                    Main.Puntos.tiradas_guarderia = 0;

                    Main.SavePuntos();
                    Main.UpdatePuntos();

                    updateTiradas();

                    ejecutarAnimacion(tiradas);

                }
            }
        }

        private async void ejecutarAnimacion(int tiradas)
        {
            frontLayer.BringToFront();
            dittoSpriteTransparente.Visible = true;

            await Task.Delay(500);

            dittoSpriteTransparente.StartAnimation();

            await Mover(dittoSpriteTransparente, 90, Direccion.Abajo, 1750);

            dittoSpriteTransparente.StopAnimation();

            await Task.Delay(1000);

            comentarioTransparente.BringToFront();
            comentarioTransparente.Visible = true;

            await Task.Delay(1500);

            comentarioTransparente.Visible = false;

            await Task.Delay(1000);

            dittoSpriteTransparente.Image = Properties.Resources.ditto_walk_back;

            dittoSpriteTransparente.StartAnimation();

            await Mover(dittoSpriteTransparente, 90, Direccion.Arriba, 1750);

            dittoSpriteTransparente.StopAnimation();

            await Task.Delay(500);

            comentarioTransparente.Size = new Size(comentarioTransparente.Size.Width * 2, comentarioTransparente.Size.Height * 2);
            await Mover(comentarioTransparente, 100, Direccion.Arriba, 1);
            await Mover(comentarioTransparente, 13, Direccion.Izquierda, 1);

            comentarioTransparente.Image = Properties.Resources.comentario_corazon;
            comentarioTransparente.Visible = true;
            comentarioTransparente.StartAnimation();

            await Task.Delay(2000);

            mostrarResultados(tiradas);

        }

        private async void mostrarResultados(int tiradas)
        {
            labelResultadosTitulo.Visible = true;
            await mostrarStringPorCaracteres(labelResultadosTitulo);

            await Task.Delay(750);

            labelCantidad.Text = tiradas + "X";

            tablaResultados.Visible = true;
            pictureBoxHuevo.Image = Properties.Resources.huevo_guarderia;
            paintPixel(pictureBoxHuevo);

            for(int i= 0; i< tiradas; i++)
            {
                darHuevos();
            }
        }

        private void darHuevos()
        {


            int[] medallas = Main.getMedallasZ();
            int medallasCount = 0;

            for (int i = 0; i < medallas.Length; i++)
            {
                if (medallas[i] > 0)
                {
                    medallasCount++;
                }
            }

            int[] bstRol = PoolHelper.ObtenerBSTPorRol(Main.Puntos.rol);

            int maxBST = 0;
            int minBST = int.MaxValue;
            for (int i = 0; i < bstRol.Length; i++)
            {
                if (bstRol[i] > maxBST)
                {
                    maxBST = bstRol[i];
                }
                if (bstRol[i] < minBST)
                {
                    minBST = bstRol[i];
                }
            }

            int rangoBst = maxBST - minBST;
            int varianza = rangoBst / 12;

            int bst = Math.Min(540, (minBST + (varianza * medallasCount)));


            string resourceNamepk7 = "BxnnyLocke.Resources.base.pk7";
            byte[] pk7Data;
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceNamepk7))
            using (var ms = new MemoryStream())
            {
                stream.CopyTo(ms);
                pk7Data = ms.ToArray();
            }


            PK7 pokemon = new PK7(pk7Data);
            int pokemonID = PoolHelper.ObtenerSpeciesBSTSimilar(bst, Main.Puntos.rol, 1, 1, 100, 15);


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

            int[] IVs = new int[6];
            IVs[0] = random.Next(0, 32); // HP
            IVs[1] = random.Next(0, 32); // Attack
            IVs[2] = random.Next(0, 32); // Defense
            IVs[3] = random.Next(0, 32); // Special Attack
            IVs[4] = random.Next(0, 32); // Special Defense
            IVs[5] = random.Next(0, 32); // Speed


            pokemon.SetIVs(IVs);
            pokemon.SetEVs(new int[] { 0, 0, 0, 0, 0, 0 });
            switch (medallasCount / 3 + 1)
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
                default:
                    pokemon.Ball = 1;
                    break;
            }

            pokemon.MetDate = DateOnly.FromDateTime(DateTime.Now);

            pokemon.CurrentLevel = 1;
            pokemon.Stat_Level = 1;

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

        private async Task mostrarStringPorCaracteres(Label label)
        {
            string textoOG = label.Text;

            for (int i = 0; i < textoOG.Length; i++)
            {
                label.Text = textoOG.Substring(0, i + 1);
                await Task.Delay(50);
            }
        }

        public void updateTiradas()
        {
            labelTiradas.Text = "Tiradas: " + this.Main.Puntos.tiradas_guarderia;
        }

        public static async Task Mover(
    GachaLayer layer,
    float distancia,
    Direccion direccion,
    int duracionMs)
        {
            Point posicionInicial = layer.Location;
            Point posicionFinal = posicionInicial;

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

                await Task.Delay(intervaloMs);
            }

            layer.Location = posicionFinal;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            GuarderiaCanvas = new GachaCanvas { Dock = DockStyle.Fill };
            panelGuarderia.Controls.Add(GuarderiaCanvas);
            GuarderiaCanvas.BringToFront();

            fondoLayer = GuarderiaCanvas.CreateLayer();
            fondoLayer.Location = new Point(0, 0);
            fondoLayer.Size = GuarderiaCanvas.Size;
            fondoLayer.Stretch = true;
            fondoLayer.Image = Properties.Resources.guarderia;
            fondoLayer.SendToBack();

            frontLayer = GuarderiaCanvas.CreateLayer();
            frontLayer.Location = new Point(0, 0);
            frontLayer.Size = GuarderiaCanvas.Size;
            frontLayer.Stretch = true;
            frontLayer.Image = Properties.Resources.guarderia_front;
            frontLayer.BringToFront();


            dittoSpriteTransparente = ReemplazarPorCapa(dittoSprite, Properties.Resources.ditto_walk_front);
            dittoSpriteTransparente.Visible = false;

            comentarioTransparente = ReemplazarPorCapa(comentario, Properties.Resources.comentario_exclamacion);
            comentarioTransparente.Visible = false;
            comentarioTransparente.Stretch = true;

        }

        private GachaLayer ReemplazarPorCapa(PictureBox original, Image imagenInicial)
        {
            var layer = GuarderiaCanvas.CreateLayer();
            layer.Location = original.Location;
            layer.Size = original.Size;
            layer.Visible = original.Visible;
            if (imagenInicial != null)
                layer.Image = imagenInicial;
            original.Visible = false;
            return layer;
        }

        public void paintPixel(PictureBox pb)
        {
            if (pb == null || pb.Image == null) return;

            Image img = pb.Image;

            byte[] gifBytes;
            using (var ms = new MemoryStream())
            {
                img.Save(ms, ImageFormat.Gif);
                gifBytes = ms.ToArray();
            }

            int? loop = null;
            byte[] firma = Encoding.ASCII.GetBytes("NETSCAPE2.0");
            for (int i = 0; i < gifBytes.Length - firma.Length - 5; i++)
            {
                bool coincide = true;
                for (int j = 0; j < firma.Length; j++)
                {
                    if (gifBytes[i + j] != firma[j])
                    {
                        coincide = false;
                        break;
                    }
                }

                if (coincide)
                {
                    int offset = i + firma.Length;
                    byte subBlockSize = gifBytes[offset];
                    if (subBlockSize == 0x03)
                    {
                        loop = gifBytes[offset + 2] | (gifBytes[offset + 3] << 8);
                    }
                    break;
                }
            }

            pb.Image = null;
            pb.SizeMode = PictureBoxSizeMode.Normal;
            pb.Tag = img;

            int frameCount = img.GetFrameCount(FrameDimension.Time);
            int currentFrame = 0;
            bool loopInfinito = loop == 0;
            int loopsRestantes = loop == null ? 1 : (loop == 0 ? 0 : loop.Value);

            EventHandler frameChangedHandler = null;

            void PixelArtPaint(object sender, PaintEventArgs e)
            {
                if (sender is PictureBox p && p.Tag is Image im)
                {
                    ImageAnimator.UpdateFrames(im);

                    e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
                    e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
                    e.Graphics.SmoothingMode = SmoothingMode.None;
                    e.Graphics.DrawImage(im, new Rectangle(0, 0, p.Width, p.Height));
                }
            }

            void OnFrameChanged(object sender, EventArgs e)
            {
                if (pb.IsDisposed) return;

                currentFrame++;

                if (currentFrame >= frameCount)
                {
                    currentFrame = 0;

                    if (!loopInfinito)
                    {
                        loopsRestantes--;
                        if (loopsRestantes <= 0)
                        {
                            ImageAnimator.StopAnimate(pb.Tag as Image, frameChangedHandler);
                            return;
                        }
                    }
                }

                if (pb.InvokeRequired)
                    pb.Invoke(new Action(() => ImageAnimator.UpdateFrames(pb.Tag as Image)));
                else
                    ImageAnimator.UpdateFrames(pb.Tag as Image);

                pb.Invalidate();
            }

            frameChangedHandler = OnFrameChanged;

            pb.Paint -= PixelArtPaint;
            pb.Paint += PixelArtPaint;

            if (ImageAnimator.CanAnimate(img))
            {
                ImageAnimator.Animate(img, frameChangedHandler);
            }
        }
    }
}
