using Newtonsoft.Json;
using PKHeX.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BxnnyLocke
{

    public partial class VistaLogros : UserControl
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public VistaPrograma Main { get; set; }


        public static List<LogroJSON> listaLogrosJSON = new List<LogroJSON>();
        public static List<LogroComponente> listaLogrosComponentes = new List<LogroComponente>();

        public VistaLogros(VistaPrograma main)
        {
            this.Main = main;
            InitializeComponent();
            ThemeManager.ApplyHeader(header);
            ThemeManager.ApplyRecursive(content);
            ThemeManager.ApplyTableLayoutPanel(TablaLogros);

            LoadLogros();

        }

        public void LoadLogros()
        {
            // Leer JSON desde recurso incrustado
            string resourceName = "BxnnyLocke.Resources.logros.logros.json";
            string jsonString;

            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
            using (StreamReader reader = new StreamReader(stream))
            {
                jsonString = reader.ReadToEnd();
            }
            listaLogrosJSON = JsonConvert.DeserializeObject<List<LogroJSON>>(jsonString);



            Panel contentPanel = this.Controls["content"] as Panel;

            TableLayoutPanel tablaLogros = contentPanel.Controls["TablaLogros"] as TableLayoutPanel;

            for (int i = 1; i <= listaLogrosJSON.Count(); i++)
            {
                TableLayoutPanel Logro = tablaLogros.Controls["Logro" + i] as TableLayoutPanel;

                TableLayoutPanel sub1 = Logro.Controls["sub1" + i] as TableLayoutPanel;
                TableLayoutPanel sub2 = Logro.Controls["sub2" + i] as TableLayoutPanel;

                PictureBox foto = sub1.Controls["FotoLogro" + i] as PictureBox;
                Label complecion = sub1.Controls["Complecion" + i] as Label;
                Label puntos = sub1.Controls["Puntos" + i] as Label;
                Label descripcion = sub2.Controls["Descripcion" + i] as Label;
                Button boton = sub2.Controls["CompletarLogro" + i] as Button;

                if (Main.Puntos.flags_logros[i - 1] == 1)
                {
                    boton.Enabled = false;
                    boton.Text = "COMPLETADO";
                    DBUtils.uploadLogroToDB(Main.Puntos, i);
                }

                int progreso = obtenerProgresoLogro(i - 1);
                string progresoTexto = progreso.ToString();
                if (progreso > 9999)
                {
                    progresoTexto = (int)(progreso / 1000) + "k";
                }
                int totalNecesitado = listaLogrosJSON[i - 1].total_necesitado;
                string totalNecesitadoTexto = totalNecesitado.ToString();
                if (totalNecesitado > 9999)
                {
                    totalNecesitadoTexto = (int)(totalNecesitado / 1000) + "k";
                }
                complecion.Text = $"{progresoTexto}/{totalNecesitadoTexto}";

                puntos.Text = $"{listaLogrosJSON[i - 1].puntos} \npts";
                descripcion.Text = listaLogrosJSON[i - 1].descripcion;

                string nombreImagen = "icono_Logro" + i;
                Image img = (Image)Properties.Resources.ResourceManager.GetObject(nombreImagen);

                LogroComponente logroComponente = new LogroComponente();
                logroComponente.foto = foto;
                logroComponente.complecion = complecion;
                logroComponente.puntos = puntos;
                logroComponente.boton = boton;
                logroComponente.descripcion = descripcion;
                listaLogrosComponentes.Add(logroComponente);


                if (img != null)
                {
                    foto.Image = img;
                    paintPixel(foto);
                }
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

        private int obtenerProgresoLogro(int logroIndex)
        {
            SAV7USUM save = Main.getSave();

            if (listaLogrosJSON[logroIndex].desbloqueo == "medalla")
            {
                int medalla = listaLogrosJSON[logroIndex].medalla ?? 0;
                Debug.WriteLine("Comprobando cristales Z para logro");
                int[] cristalesZ = Main.getMedallasZ();
                return cristalesZ[medalla - 1];

            }
            if (listaLogrosJSON[logroIndex].desbloqueo == "surfscores")
            {
                int surfscores = listaLogrosJSON[logroIndex].surfscores ?? 0;
                int max = -1;
                for (int i = 0; i < 4; i++)
                {
                    if (save.Misc.GetSurfScore(i) >= max)
                    {
                        max= save.Misc.GetSurfScore(i);
                    }
                }
                return max;

            }
            if (listaLogrosJSON[logroIndex].desbloqueo == "zygardecells")
            {
                int zygardecells = listaLogrosJSON[logroIndex].zygardecells ?? 0;
                int count = 0;
                for (int i = 0; i < 100; i++)
                {
                    if (save.EventWork.GetZygardeCell(i) != 0)
                    {
                        count++;
                    }
                }
                return count;

            }

            if (listaLogrosJSON[logroIndex].desbloqueo == "flags")
            {
                List<int> flags = listaLogrosJSON[logroIndex].flags ?? new List<int>();
                var EventWork = save.EventWork;
                int count = 0;
                foreach (int flag in flags)
                {
                    if (EventWork.GetEventFlag(flag))
                    {

                        count++;
                    }
                }
                return count;
            }

            if (listaLogrosJSON[logroIndex].desbloqueo == "eventwork")
            {
                List<int> eventwork = listaLogrosJSON[logroIndex].eventwork ?? new List<int>();
                var EventWork = save.EventWork;
                int progress = EventWork.GetWork(eventwork[0]);
                return (int)(progress / 3);
            }

            if (listaLogrosJSON[logroIndex].desbloqueo == "stats")
            {
                List<int[]> stats = listaLogrosJSON[logroIndex].stats ?? new List<int[]>();
                var RecordBlock = save.Records;
                int progress = RecordBlock.GetRecord(stats[0][0]);
                return progress;
            }

            if (listaLogrosJSON[logroIndex].desbloqueo == "stats_as_flags")
            {
                List<int[]> stats = listaLogrosJSON[logroIndex].stats ?? new List<int[]>();
                var RecordBlock = save.Records;
                int progress = 0;
                foreach (int[] stat in stats)
                {
                    if (RecordBlock.GetRecord(stat[0]) >= stat[1])
                    {
                        progress++;
                    }
                }
                return progress;
            }

            if (listaLogrosJSON[logroIndex].desbloqueo == "speedrun")
            {
                int speedrun = listaLogrosJSON[logroIndex].speedrun ?? 0;
                var RecordBlock = save.Records;
                int time = RecordBlock.GetRecord(2);

                HallOfFame7 hall = save.EventWork.Fame;

                int count = 0;

                for (int i = 0; i < 12; i++)
                {
                    ushort species = hall.GetEntry(i);
                    if (species != 0)
                        count++;
                }
                if(count < 1)
                {
                    return 0;
                }
                if (time <= speedrun)
                {
                    return 1;
                }

                return 0;
            }

            if (listaLogrosJSON[logroIndex].desbloqueo == "inventario")
            {
                List<int> inventario = listaLogrosJSON[logroIndex].inventario ?? new List<int>();
                int count = 0;
                IReadOnlyList<InventoryPouch> bolsillos = save.Items.Inventory;
                //List<int> normalList = new List<int>(readOnlyList);
                foreach (InventoryPouch pouch in bolsillos)
                {
                    ReadOnlySpan<ushort> possibleItems = pouch.Info.GetItems(pouch.Type);
                    possibleItems.Contains((ushort)0);

                    foreach (InventoryItem item in pouch.Items)
                    {
                        if (inventario.Contains(item.Index) && item.Count > 0)
                        {
                            count++;
                        }
                    }

                }
                return count;

            }
            if (listaLogrosJSON[logroIndex].desbloqueo == "pokedex")
            {
                int pokedex = listaLogrosJSON[logroIndex].pokedex ?? 0;
                int count = 0;
                for (ushort i = 1; i <= 721; i++)
                {
                    if (save.GetCaught(i))
                    {
                        count++;
                    }
                }
                return count;

            }
            if (listaLogrosJSON[logroIndex].desbloqueo == "pokefinder")
            {
                int pokefinder = listaLogrosJSON[logroIndex].pokefinder ?? 0;
                int currentversion = save.PokeFinder.CameraVersion;
                return currentversion;

            }
            if (listaLogrosJSON[logroIndex].desbloqueo == "altomando")
            {
                int altomando = listaLogrosJSON[logroIndex].altomando ?? 0;
                HallOfFame7 hall = save.EventWork.Fame;

                int count = 0;

                for (int i = 0; i < 12; i++)
                {
                    ushort species = hall.GetEntry(i);
                    if (species != 0)
                        count=1;
                }
                var RecordBlock = save.Records;
                count+=RecordBlock.GetRecord(100);

                return count;

            }


            return 0;

        }


        private void CompletarLogro(int logroIndex)
        {
            Main.LoadPuntos();
            if (Main.Puntos.flags_logros[logroIndex - 1] == 1)
            {
                return;
            }
            LogroComponente logro = listaLogrosComponentes[logroIndex - 1];
            String textoLabel = logro.complecion.Text;
            String[] partes = textoLabel.Split('/');
            if (partes[0].Contains("k"))
            {
                partes[0] = (int.Parse(partes[0].Replace("k", "").Trim()) * 1000).ToString();
            }
            if (partes[1].Contains("k"))
            {
                partes[1] = (int.Parse(partes[1].Replace("k", "").Trim()) * 1000).ToString();
            }
            int parte1 = int.Parse(partes[0].Trim());
            int parte2 = int.Parse(partes[1].Trim());

            if (parte1 >= parte2 && Main.Puntos.flags_logros[logroIndex - 1] == 0)
            {
                int points = listaLogrosJSON[logroIndex - 1].puntos;
                int rolePoints = points;
                String rol = Main.Puntos.rol;
                switch (rol)
                {
                    case "cagoneta":
                        rolePoints = (int)(points * 0.5);
                        break;
                    case string r when r.StartsWith("tematico"):
                        rolePoints = (int)(points * 1.20);
                        break;
                    case string r when r.StartsWith("monotype"):
                        rolePoints = (int)(points * 1.35);
                        break;
                    case "eviolite":
                        rolePoints = (int)(points * 1.35);
                        break;
                    case "experto":
                        rolePoints = (int)(points * 1.5);
                        break;
                }
                Main.Puntos.puntos += rolePoints;
                Main.Puntos.flags_logros[logroIndex - 1] = 1;
                Main.SavePuntos();
                Main.UpdatePuntos();
                listaLogrosComponentes[logroIndex - 1].boton.Enabled = false;
                listaLogrosComponentes[logroIndex - 1].boton.Text = "COMPLETADO";
                DBUtils.uploadLogroToDB(Main.Puntos, logroIndex);
            }

        }


        private void CompletarLogro1_Click(object sender, EventArgs e)
        {
            CompletarLogro(1);
        }
        private void CompletarLogro2_Click(object sender, EventArgs e)
        {
            CompletarLogro(2);
        }
        private void CompletarLogro3_Click(object sender, EventArgs e)
        {
            CompletarLogro(3);
        }
        private void CompletarLogro4_Click(object sender, EventArgs e)
        {
            CompletarLogro(4);
        }
        private void CompletarLogro5_Click(object sender, EventArgs e)
        {
            CompletarLogro(5);
        }
        private void CompletarLogro6_Click(object sender, EventArgs e)
        {
            CompletarLogro(6);
        }
        private void CompletarLogro7_Click(object sender, EventArgs e)
        {
            CompletarLogro(7);
        }
        private void CompletarLogro8_Click(object sender, EventArgs e)
        {
            CompletarLogro(8);
        }
        private void CompletarLogro9_Click(object sender, EventArgs e)
        {
            CompletarLogro(9);
        }
        private void CompletarLogro10_Click(object sender, EventArgs e)
        {
            CompletarLogro(10);
        }
        private void CompletarLogro11_Click(object sender, EventArgs e)
        {
            CompletarLogro(11);
        }
        private void CompletarLogro12_Click(object sender, EventArgs e)
        {
            CompletarLogro(12);
        }
        private void CompletarLogro13_Click(object sender, EventArgs e)
        {
            CompletarLogro(13);
        }
        private void CompletarLogro14_Click(object sender, EventArgs e)
        {
            CompletarLogro(14);
        }
        private void CompletarLogro15_Click(object sender, EventArgs e)
        {
            CompletarLogro(15);
        }
        private void CompletarLogro16_Click(object sender, EventArgs e)
        {
            CompletarLogro(16);
        }
        private void CompletarLogro17_Click(object sender, EventArgs e)
        {
            CompletarLogro(17);
        }
        private void CompletarLogro18_Click(object sender, EventArgs e)
        {
            CompletarLogro(18);
        }
        private void CompletarLogro19_Click(object sender, EventArgs e)
        {
            CompletarLogro(19);
        }
        private void CompletarLogro20_Click(object sender, EventArgs e)
        {
            CompletarLogro(20);
        }
        private void CompletarLogro21_Click(object sender, EventArgs e)
        {
            CompletarLogro(21);
        }
        private void CompletarLogro22_Click(object sender, EventArgs e)
        {
            CompletarLogro(22);
        }
        private void CompletarLogro23_Click(object sender, EventArgs e)
        {
            CompletarLogro(23);
        }
        private void CompletarLogro24_Click(object sender, EventArgs e)
        {
            CompletarLogro(24);
        }
        private void CompletarLogro25_Click(object sender, EventArgs e)
        {
            CompletarLogro(25);
        }
        private void CompletarLogro26_Click(object sender, EventArgs e)
        {
            CompletarLogro(26);
        }
        private void CompletarLogro27_Click(object sender, EventArgs e)
        {
            CompletarLogro(27);
        }
        private void CompletarLogro28_Click(object sender, EventArgs e)
        {
            CompletarLogro(28);
        }
        private void CompletarLogro29_Click(object sender, EventArgs e)
        {
            CompletarLogro(29);
        }
        private void CompletarLogro30_Click(object sender, EventArgs e)
        {
            CompletarLogro(30);
        }

        private void CompletarLogro31_Click(object sender, EventArgs e)
        {
            CompletarLogro(31);
        }

        private void CompletarLogro32_Click(object sender, EventArgs e)
        {
            CompletarLogro(32);
        }

        private void CompletarLogro33_Click(object sender, EventArgs e)
        {
            CompletarLogro(33);
        }
    }

    public class LogroJSON
    {
        public string titulo { get; set; }
        public string descripcion { get; set; }
        public int total_necesitado { get; set; }
        public int puntos { get; set; }
        public string desbloqueo { get; set; }
        public int? medalla { get; set; }
        public List<int>? flags { get; set; }
        public List<int>? eventwork { get; set; }
        public List<int[]>? stats { get; set; }
        public List<int>? inventario { get; set; }
        public int? pokedex { get; set; }
        public int? altomando { get; set; }
        public int? pokefinder { get; set; }
        public int? surfscores { get; set; }
        public int? zygardecells { get; set; }
        public int? speedrun { get; set; }




    }

    public class LogroComponente
    {
        public Control foto { get; set; }
        public Control complecion { get; set; }
        public Control puntos { get; set; }
        public Control boton { get; set; }
        public Control descripcion { get; set; }
    }
}
