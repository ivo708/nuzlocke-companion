using Newtonsoft.Json;
using PKHeX.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BxnnyLocke
{
    public partial class VistaTienda : UserControl
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public VistaPrograma Main { get; set; }

        public static List<ItemTienda> listaItems= new List<ItemTienda>();
        public static String[] nombresItems;



        public VistaTienda(VistaPrograma main)
        {
            this.Main = main;
            InitializeComponent();
            ThemeManager.ApplyHeader(header);
            loadShopItems();
            ThemeManager.ApplyRecursive(content);
            ThemeManager.ApplyTableLayoutPanel(tablaTienda);

        }

        private void loadShopItems()
        {

            string resourceName = "BxnnyLocke.Resources.tienda.items.json";
            string jsonString;
            string itemNamesString;

            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
            using (StreamReader reader = new StreamReader(stream))
            {
                jsonString = reader.ReadToEnd();
            }
            listaItems = JsonConvert.DeserializeObject<List<ItemTienda>>(jsonString);

            resourceName = "BxnnyLocke.Resources.tienda.nombres_items.txt";

            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
            using (StreamReader reader = new StreamReader(stream))
            {
                itemNamesString = reader.ReadToEnd();
            }

            nombresItems = itemNamesString.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            //Crear filas de la tabla
            int rows = ((int)Math.Ceiling(listaItems.Count / 6.0))-1;
            for(int i = 0; i < rows; i++)
            {
                tablaTienda.RowCount++;
                tablaTienda.RowStyles.Add(new RowStyle(SizeType.Absolute, 150F));
            }

            //Cargar items
            for (int i = 0; i < listaItems.Count; i++)
            {
                int row = i / 6;
                int col = i % 6;
                tablaTienda.Controls.Add(CrearItemControl(i), col, row);
            }


        }
        private Control CrearItemControl(int index)
        {
            var tabla = new TableLayoutPanel
            {
                ColumnCount = 1,
                RowCount = 3,
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowOnly,
                Margin = new Padding(3),
                Padding = Padding.Empty
            };

            // Filas EXACTAS como el diseñador
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Absolute, 49F));
            tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // FOTO
            var foto = new PictureBox
            {
                Name = "FotoItem"+index,
                Size = new Size(50, 50),
                Location = new Point(13, 3),
                Anchor = AnchorStyles.Top,
                Margin = new Padding(3),
                Padding = Padding.Empty,
                SizeMode = PictureBoxSizeMode.Normal
            };

            string nombreImagen = "bitem_" + listaItems[index].id;
            Image img = (Image)Properties.Resources.ResourceManager.GetObject(nombreImagen);
            foto.Image = img;
            paintPixel(foto);


            // LABEL
            var label = new Label
            {
                Name = "Label"+index,
                Dock = DockStyle.Fill,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.White,
                Margin = new Padding(3, 0, 3, 0),
                Padding = Padding.Empty,
                Text = "ITEM"
            };
            
            string nombreItemFinal = nombresItems[listaItems[index].id];
            if (nombreItemFinal.Length>15)
            {
                int spaceIndex = nombresItems[listaItems[index].id].LastIndexOf(' ');
                if (spaceIndex == -1)
                {
                    nombreItemFinal= nombresItems[listaItems[index].id].Substring(0, 15) + "\n" + nombresItems[listaItems[index].id].Substring(15);
                }
                else
                {
                    nombreItemFinal= nombreItemFinal.Replace(" ", "\n");
                }
            }

            label.Text = nombreItemFinal;

            int precioItem = listaItems[index].precio;
            if (listaItems[index].id == 538 && Main.Puntos.rol == "eviolite")
            {
                precioItem = precioItem / 2;
            }

            // BOTÓN
            var boton = new System.Windows.Forms.Button
            {
                Name = "Boton" + index,
                Dock = DockStyle.Fill,
                UseVisualStyleBackColor = true,
                Margin = new Padding(3),
                MaximumSize = new Size(80, 50),
                Padding = Padding.Empty,
                Text = precioItem + " pts."
            };

            boton.Click += (s, e) => comprarItem(index);

            tabla.Controls.Add(foto, 0, 0);
            tabla.Controls.Add(label, 0, 1);
            tabla.Controls.Add(boton, 0, 2);

            return tabla;
        }

        public void comprarItem(int index)
        {
            Main.LoadPuntos();
            Main.UpdatePuntos();
            int precioItem = listaItems[index].precio;
            if (listaItems[index].id == 538 && Main.Puntos.rol == "eviolite")
            {
                precioItem = precioItem / 2;
            }
            if (Main.Puntos.puntos < precioItem && precioItem != 0)
                return;

            SAV7USUM save = Main.getSave();
            bool inserted = false;
            IReadOnlyList<InventoryPouch> bolsillosRO = save.Items.Inventory;
            List<InventoryPouch> bolsillos = bolsillosRO.ToList();

            foreach (InventoryPouch pouch in bolsillos)
            {
                ReadOnlySpan<ushort> possibleItems = pouch.Info.GetItems(pouch.Type);

                if (possibleItems.Contains((ushort)listaItems[index].id))
                {
                    Debug.WriteLine("Bolsillo encontrado: " + pouch.Type);
                    pouch.GiveItem(save, (ushort)listaItems[index].id, 1);
                    inserted = true;
                    break;
                }
            }

            if (!inserted)
                return;

            IReadOnlyList<InventoryPouch> bolsillosROFinales = bolsillos;
            save.Items.Inventory = bolsillosROFinales;

            Main.writeSave(save);
            Main.LoadPuntos();
            Main.UpdatePuntos();
            Main.Puntos.puntos -= precioItem;
            Main.UpdatePuntos();
            Main.SavePuntos();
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

        private void content_Paint(object sender, PaintEventArgs e)
        {

        }
    }



    public class ItemTienda
    {
        public int id { get; set; }
        public int precio { get; set; }
    }
}
