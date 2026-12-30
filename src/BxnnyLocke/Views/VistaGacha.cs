using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace BxnnyLocke
{

    public partial class VistaGacha : UserControl
    {
        int valorPocho = 100;
        int valorDecente = 225;
        int valorBueno = 300;


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public VistaPrograma Main { get; set; }


        private Button gachaSeleccionado = null;
        public event Action<int> GachaConfirmado;

        public VistaGacha(VistaPrograma main)
        {
            this.Main = main;
            InitializeComponent();
            Main.LoadPuntos();
            ThemeManager.ApplyHeader(header);
            ThemeManager.ApplyRecursive(content);
            ThemeManager.ApplyHeader(content, 0);

            if (Main.Puntos.tiradas_gratis[0] > 0)
            {
                botonPocho.Text = "GRATIS";
            }
            else
            {
                botonPocho.Text = $"{valorPocho} pts.";
            }

            if (Main.Puntos.tiradas_gratis[1] > 0)
            {
                botonDecente.Text = "GRATIS";
            }
            else
            {
                botonDecente.Text = $"{valorDecente} pts.";
            }

            if (Main.Puntos.tiradas_gratis[2] > 0)
            {
                botonBueno.Text = "GRATIS";
            }
            else
            {
                botonBueno.Text = $"{valorBueno} pts.";
            }

            paintPixel(fotoPocho);
            paintPixel(fotoDecente);
            paintPixel(fotoBueno);
            botonPocho.Click += ClickGacha;
            botonDecente.Click += ClickGacha;
            botonBueno.Click += ClickGacha;
        }

        public void updateBotones()
        {
            Main.LoadPuntos();
            if (Main.Puntos.tiradas_gratis[0] > 0)
            {
                botonPocho.Text = "GRATIS";
            }
            else
            {
                botonPocho.Text = $"{valorPocho} pts.";
            }

            if (Main.Puntos.tiradas_gratis[1] > 0)
            {
                botonDecente.Text = "GRATIS";
            }
            else
            {
                botonDecente.Text = $"{valorDecente} pts.";
            }

            if (Main.Puntos.tiradas_gratis[2] > 0)
            {
                botonBueno.Text = "GRATIS";
            }
            else
            {
                botonBueno.Text = $"{valorBueno} pts.";
            }
        }


        public void paintPixel(PictureBox pb)
        {
            if (pb == null) return;

            Image img = pb.Image;
            pb.Image = null;

            pb.SizeMode = PictureBoxSizeMode.Normal;

            pb.Paint -= PixelArtPaint;
            pb.Paint += PixelArtPaint;

            pb.Tag = img;
        }

        private void PixelArtPaint(object sender, PaintEventArgs e)
        {
            if (sender is PictureBox pb && pb.Tag is Image img)
            {
                e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
                e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
                e.Graphics.SmoothingMode = SmoothingMode.None;
                e.Graphics.DrawImage(img, new Rectangle(0, 0, pb.Width, pb.Height));
            }
        }

        private void ClickGacha(object sender, EventArgs e)
        {
            gachaSeleccionado = sender as Button;
            panelConfirmacion.Visible = true;

        }

        private void botonSi_Click(object sender, EventArgs e)
        {
            if (gachaSeleccionado != null)
            {
                if(Main.Puntos.rol == "ludopata" && Main.Puntos.tiradas_ruleta > 0)
                {
                    MessageBox.Show("No puedes usar el gacha mientras tengas tiradas de ruleta disponibles.", "Ludopata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    panelConfirmacion.Visible = false;
                    return;
                }

                if (PoolHelper.checkValidezEquipo(Main))
                {
                    switch (gachaSeleccionado)
                    {
                        case Button b when b == botonPocho:
                            GachaConfirmado?.Invoke(1);
                            break;
                        case Button b when b == botonDecente:
                            GachaConfirmado?.Invoke(2);
                            break;
                        case Button b when b == botonBueno:
                            GachaConfirmado?.Invoke(3);
                            break;
                    }
                }
            }
            // Ocultar el panel de confirmación
            panelConfirmacion.Visible = false;
        }

        private void botonNo_Click(object sender, EventArgs e)
        {
            panelConfirmacion.Visible = false;

        }
    }
}
