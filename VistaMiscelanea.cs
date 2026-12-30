using PKHeX.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Windows.Forms;

namespace BxnnyLocke
{
    public partial class VistaMiscelanea : UserControl
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public VistaPrograma Main { get; set; }


        string[] roles = new string[] {
            "default",
            "eviolite",
            "ludopata",
            "cagoneta",
            "experto",
            "monotype_agua",
            "monotype_normal",
            "monotype_bicho",
            "monotype_psiquico",
            "monotype_volador",
            "tematico_alto_mando",
            "tematico_villanos",
            "tematico_ash",
            "tematico_feos"
        };

        public VistaMiscelanea(VistaPrograma main)
        {
            this.Main = main;
            InitializeComponent();
            ThemeManager.ApplyHeader(header);
            ThemeManager.ApplyRecursive(content);
            ThemeManager.ApplyHeader(content, 0);

#if DEBUG
            botonDebugTiradas.Visible = true;
            botonDebugRoles.Visible = true;
#else
            botonDebugTiradas.Visible = false;
            botonDebugRoles.Visible = false;
#endif
        }

        private void botonShinyCharm_Click(object sender, EventArgs e)
        {
            if (existFlag(1))
                return;
            darItem(632, 1, true);
            createFlag(1);
        }
        private void botonMegaPiedras_Click(object sender, EventArgs e)
        {
            if (existFlag(2))
                return;
            for (int id = 656; id <= 685; id++)
            {
                darItem(id, 1, true);
            }
            for (int id = 752; id <= 764; id++)
            {
                darItem(id, 1, true);
            }
            for (int id = 767; id <= 770; id++)
            {
                darItem(id, 1, true);
            }
            createFlag(2);
        }

        private void botonCaramelos_Click(object sender, EventArgs e)
        {
            int id = 50;
            int cantidad = PedirCantidad("¿Cuántos caramelos quieres?", 1, 999, 10);

            if (cantidad > 0) // si el usuario no canceló
            {
                darItem(id, cantidad, false);
            }
        }

        private int PedirCantidad(string mensaje, int min, int max, int valorInicial)
        {
            using (Form dialogo = new Form())
            using (NumericUpDown numericUpDown = new NumericUpDown())
            using (Label label = new Label())
            using (Button botonAceptar = new Button())
            using (Button botonCancelar = new Button())
            {
                dialogo.Text = "Seleccionar cantidad";
                dialogo.StartPosition = FormStartPosition.CenterParent;
                dialogo.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialogo.MinimizeBox = false;
                dialogo.MaximizeBox = false;
                dialogo.ClientSize = new System.Drawing.Size(280, 120);

                label.Text = mensaje;
                label.SetBounds(10, 10, 260, 40);
                label.AutoSize = false;

                numericUpDown.Minimum = min;
                numericUpDown.Maximum = max;
                numericUpDown.Value = valorInicial;
                numericUpDown.SetBounds(10, 55, 260, 25);

                botonAceptar.Text = "Aceptar";
                botonAceptar.DialogResult = DialogResult.OK;
                botonAceptar.SetBounds(110, 85, 75, 25);

                botonCancelar.Text = "Cancelar";
                botonCancelar.DialogResult = DialogResult.Cancel;
                botonCancelar.SetBounds(195, 85, 75, 25);

                dialogo.Controls.Add(label);
                dialogo.Controls.Add(numericUpDown);
                dialogo.Controls.Add(botonAceptar);
                dialogo.Controls.Add(botonCancelar);

                dialogo.AcceptButton = botonAceptar;
                dialogo.CancelButton = botonCancelar;

                DialogResult resultado = dialogo.ShowDialog();

                if (resultado == DialogResult.OK)
                {
                    return (int)numericUpDown.Value;
                }

                return -1; // el usuario canceló
            }
        }

        private void botonPocionesMedalla8_Click(object sender, EventArgs e)
        {
            SAV7USUM save = Main.getSave();
            int countMedallas = 0;
            int[] cristalesZ = Main.getMedallasZ();
            for (int i = 0; i < cristalesZ.Length; i++)
            {
                if (cristalesZ[i] == 1)
                {
                    countMedallas++;
                }
            }

            if (countMedallas < 8)
                return;

            if (existFlag(3))
                return;
            int id = 25;//hiper
            darItem(id, 10, false);
            id = 27;//cura total
            darItem(id, 5, false);
            id = 23;// restau todo
            darItem(id, 1, false);

            createFlag(3);
        }

        private void botonPocionesLiga_Click(object sender, EventArgs e)
        {
            SAV7USUM save = Main.getSave();
            int countMedallas = 0;
            int[] cristalesZ = Main.getMedallasZ();
            for (int i = 0; i < cristalesZ.Length; i++)
            {
                if (cristalesZ[i] == 1)
                {
                    countMedallas++;
                }
            }

            if (countMedallas < 12)
                return;

            if (existFlag(4))
                return;
            int id = 25;//hiper
            darItem(id, 12, false);
            id = 27;//cura total
            darItem(id, 12, false);
            id = 23;
            darItem(id, 2, false);

            createFlag(4);
        }

        private void botonPocionesLiga2_Click(object sender, EventArgs e)
        {
            SAV7USUM save = Main.getSave();
            HallOfFame7 hall = save.EventWork.Fame;

            int hof_count = 0;

            for (int i = 0; i < 12; i++)
            {
                ushort species = hall.GetEntry(i);
                if (species != 0)
                    hof_count = 1;
            }
            var RecordBlock = save.Records;
            hof_count += RecordBlock.GetRecord(100);

            if (hof_count < 1)
            {
                return;
            }

            if (existFlag(5))
                return;
            int id = 25;//hiper
            darItem(id, 12, false);
            id = 27;//cura total
            darItem(id, 12, false);
            id = 23;
            darItem(id, 2, false);

            createFlag(5);
        }

        private void botonEscamas_Click(object sender, EventArgs e)
        {
            int id = 93;
            int cantidad = PedirCantidad("¿Cuántas escamas quieres?", 1, 999, 10);

            if (cantidad > 0) // si el usuario no canceló
            {
                darItem(id, cantidad, false);
            }
        }

        public bool existFlag(int flag)
        {
            string baseDir = VistaPrograma.baseDir;
            string flagsPath = baseDir + "\\Emulador\\user\\rtp\\p\\misc_" + flag + ".bin";

            return System.IO.File.Exists(flagsPath);
        }

        public bool createFlag(int flag)
        {
            string baseDir = VistaPrograma.baseDir;
            string flagsPath = baseDir + "\\Emulador\\user\\rtp\\p\\misc_" + flag + ".bin";
            try
            {
                using (System.IO.FileStream fs = System.IO.File.Create(flagsPath)) ;
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error creating flag file: " + ex.Message);
                return false;
            }
        }

        public void darItem(int id, int qty, bool onlyOne)
        {

            SAV7USUM save = Main.getSave();
            bool inserted = false;
            IReadOnlyList<InventoryPouch> bolsillosRO = save.Items.Inventory;
            List<InventoryPouch> bolsillos = bolsillosRO.ToList();

            foreach (InventoryPouch pouch in bolsillos)
            {
                ReadOnlySpan<ushort> possibleItems = pouch.Info.GetItems(pouch.Type);
                if (possibleItems.Contains((ushort)id))
                {
                    if (onlyOne)
                    {
                        InventoryItem[] items = pouch.Items;
                        foreach (InventoryItem item in items)
                        {
                            if (item.Index == (ushort)id && item.Count != 0)
                            {
                                return;
                            }
                        }
                    }
                    Debug.WriteLine("Bolsillo encontrado: " + pouch.Type);
                    pouch.GiveItem(save, (ushort)id, qty);
                    inserted = true;
                    break;
                }
            }

            if (!inserted)
                return;

            IReadOnlyList<InventoryPouch> bolsillosROFinales = bolsillos;
            save.Items.Inventory = bolsillosROFinales;

            Main.writeSave(save);
        }

        private void botonDebugTiradas_Click(object sender, EventArgs e)
        {
            Main.SavePuntos();
            Main.LoadPuntos();

            Main.Puntos.tiradas_gratis[0] += 1;
            Main.Puntos.tiradas_gratis[1] += 1;
            Main.Puntos.tiradas_gratis[2] += 1;
            Main.Puntos.tiradas_ruleta += 1;
            Main.Puntos.tiradas_guarderia += 1;
            Main.Puntos.tiradas_wondertrade += 1;

            Main.SavePuntos();
            Main.UpdatePuntos();
        }

        private void botonDebugRoles_Click(object sender, EventArgs e)
        {
            Main.SavePuntos();
            Main.LoadPuntos();

            int currentRoleIndex = Array.IndexOf(roles, Main.Puntos.rol);
            int nextRoleIndex = (currentRoleIndex + 1) % roles.Length;
            Main.Puntos.rol = roles[nextRoleIndex];
            Debug.WriteLine("Rol cambiado a: " + Main.Puntos.rol);

            Main.SavePuntos();
            Main.UpdatePuntos();
        }

        private void botonRewards_Click(object sender, EventArgs e)
        {
            RewardProgram.ComprobarRecompensas(Main);
        }

        private void botonResetRol_Click(object sender, EventArgs e)
        {
            Main.SavePuntos();
            Main.LoadPuntos();
            Main.Puntos.rol = "default";
            Main.SavePuntos();
            Main.UpdatePuntos();

            string? exePath = Environment.ProcessPath;
            Process.Start(new ProcessStartInfo
            {
                FileName = exePath,
                UseShellExecute = true
            });

            Environment.Exit(0);
        }
    }
}
