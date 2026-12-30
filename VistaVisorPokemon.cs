using Google.Protobuf.WellKnownTypes;
using PKHeX.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using static Org.BouncyCastle.Asn1.Cmp.Challenge;

namespace BxnnyLocke
{
    public partial class VistaVisorPokemon : UserControl
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public VistaPrograma Main { get; set; }



        [Browsable(false)]

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int CajaActual { get; set; }


        [Browsable(false)]

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SlotActual { get; set; }


        [Browsable(false)]

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool isParty { get; set; }


        [Browsable(false)]

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public PKM CurrentPokemon { get; set; }

        string[] habilidades;
        string[] naturalezas;


        public event Action<WonderTradeEventArgs> WonderTradeConfirmado;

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

        public VistaVisorPokemon(VistaPrograma main)
        {
            this.Main = main;
            this.CajaActual = 1;
            InitializeComponent();
            botonWonderTrade.Text = "Tiradas: " + Main.Puntos.tiradas_wondertrade;
            ThemeManager.ApplyHeader(header);
            ThemeManager.ApplyRecursive(content);
            ThemeManager.ApplyTableLayoutPanel(tablaCaja);
            ThemeManager.ApplyTableLayoutPanel(tablaEquipo);
            ThemeManager.ApplyHeader(content, 0);

            loadHabilidadesNaturalezas();

            botonPluma.Font = new Font("Segoe UI", 6, FontStyle.Bold);

            SAV7USUM save = Main.getSave();


            cargarEquipo();
            for (int i = 0; i < save.BoxSlotCount; i++)
            {
                int row = i / 6;
                int col = i % 6;
                tablaCaja.Controls.Add(CrearControl(i), col, row);
            }
            cargarCaja(CajaActual);
        }

        public void actualizarTiradas()
        {
            Main.LoadPuntos();
            int tiradas = Main.Puntos.tiradas_wondertrade;
            botonWonderTrade.Text = "Tiradas: " + tiradas;
        }

        public void cargarEquipo()
        {
            SAV7USUM save = Main.getSave();
            tablaEquipo.Controls.Clear();
            for (int i = 0; i < 6; i++)
            {
                PKM pokemon = save.GetPartySlotAtIndex(i);

                int row = i / 2;
                int col = i % 2;
                tablaEquipo.Controls.Add(CrearPokemonControl(pokemon, i), col, row);
            }
        }
        private void cajaMenos_Click(object sender, EventArgs e)
        {
            SAV7USUM save = Main.getSave();
            if (CajaActual == 1)
            {
                CajaActual = save.BoxesUnlocked;
            }
            else
            {
                CajaActual--;
            }
            Debug.WriteLine("CajaAtcual: " + CajaActual);
            cargarCaja(CajaActual);
            labelCaja.Text = "Caja " + CajaActual;
        }

        private void cajaMas_Click(object sender, EventArgs e)
        {
            SAV7USUM save = Main.getSave();
            if (CajaActual == save.BoxesUnlocked)
            {
                CajaActual = 1;
            }
            else
            {
                CajaActual++;
            }
            Debug.WriteLine("CajaActual: " + CajaActual);

            cargarCaja(CajaActual);
            labelCaja.Text = "Caja " + CajaActual;
        }

        public void cargarCaja(int caja)
        {
            Debug.WriteLine("Cargando caja: " + caja);
            SAV7USUM save = Main.getSave();
            for (int i = 0; i < save.BoxSlotCount; i++)
            {
                PKM pokemon = save.GetBoxSlotAtIndex(caja - 1, i);
                int slotIndex = i;
                int row = i / 6;
                int col = i % 6;
                PictureBox foto = tablaCaja.Controls["FotoPokemonCaja" + i] as PictureBox;
                string nombreImagen = "sprite_" + pokemon.Species;
                if (EspeciesConFormaAlola.Contains(pokemon.Species) && pokemon.Form == 1)
                {
                    nombreImagen += "_alola";
                }
                Image img = (Image)Properties.Resources.ResourceManager.GetObject(nombreImagen);
                foto.Image = img;
                paintPixel(foto);

                foto.Click += (s, e) =>
                {
                    isParty = false;
                    SlotActual = slotIndex;
                    cargarStats(pokemon);
                };
            }
        }

        private Control CrearControl(int i)
        {
            var foto = new PictureBox
            {
                Name = "FotoPokemonCaja" + i,
                Dock = DockStyle.Fill
            };
            return foto;
        }

        private Control CrearPokemonControl(PKM pokemon, int slot)
        {
            var foto = new PictureBox
            {
                Name = "FotoPokemon",
                Dock = DockStyle.Fill
            };

            string nombreImagen = "sprite_" + pokemon.Species;
            Image img = (Image)Properties.Resources.ResourceManager.GetObject(nombreImagen);
            foto.Image = img;
            paintPixel(foto);

            foto.Click += (s, e) =>
            {
                isParty = true;
                SlotActual = slot;
                cargarStats(pokemon);
            };
            return foto;
        }

        private void cargarStats(PKM pokemon)
        {
            string nombreImagen = "sprite_" + pokemon.Species;
            Image img = (Image)Properties.Resources.ResourceManager.GetObject(nombreImagen);
            fotoPokemon.Image = img;
            paintPixel(fotoPokemon);
            string stringIVs = "IVs\n";
            stringIVs += "HP: " + pokemon.IV_HP + "\n";
            stringIVs += "ATK: " + pokemon.IV_ATK + "\n";
            stringIVs += "DEF: " + pokemon.IV_DEF + "\n";
            stringIVs += "SPA: " + pokemon.IV_SPA + "\n";
            stringIVs += "SPD: " + pokemon.IV_SPD + "\n";
            stringIVs += "SPE: " + pokemon.IV_SPE;
            labelIVs.Text = stringIVs;

            string stringEVs = "EVs\n";
            stringEVs += "HP: " + pokemon.EV_HP + "\n";
            stringEVs += "ATK: " + pokemon.EV_ATK + "\n";
            stringEVs += "DEF: " + pokemon.EV_DEF + "\n";
            stringEVs += "SPA: " + pokemon.EV_SPA + "\n";
            stringEVs += "SPD: " + pokemon.EV_SPD + "\n";
            stringEVs += "SPE: " + pokemon.EV_SPE;
            labelEVs.Text = stringEVs;

            string stringStats = "Stats\n";
            stringStats += "HP: " + pokemon.Stat_HPMax + "\n";
            stringStats += "ATK: " + pokemon.Stat_ATK + "\n";
            stringStats += "DEF: " + pokemon.Stat_DEF + "\n";
            stringStats += "SPA: " + pokemon.Stat_SPA + "\n";
            stringStats += "SPD: " + pokemon.Stat_SPD + "\n";
            stringStats += "SPE: " + pokemon.Stat_SPE;
            labelStats.Text = stringStats;



            string stringHabNat = "Habilidad\n";
            stringHabNat += habilidades[pokemon.Ability] + "\n\n";
            stringHabNat += "Naturaleza\n";
            stringHabNat += naturalezas[(int)pokemon.Nature] + "\n\n";

            labelHabNat.Text = stringHabNat;

            labelNombreMote.Text = Util.GetSpeciesList("es")[pokemon.Species] + "/" + pokemon.Nickname;
            CurrentPokemon = pokemon;
            botonPluma.Visible = true;
            tablaMasEVs.Visible = true;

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

        private void loadHabilidadesNaturalezas()
        {
            string resourceName = "BxnnyLocke.Resources.pokemonHabNat.habilidades.txt";
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
            using (StreamReader reader = new StreamReader(stream))
            {
                habilidades = reader.ReadToEnd().Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            }

            resourceName = "BxnnyLocke.Resources.pokemonHabNat.naturalezas.txt";
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
            using (StreamReader reader = new StreamReader(stream))
            {
                naturalezas = reader.ReadToEnd().Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            }

        }
        private void botonPluma_Click(object sender, EventArgs e)
        {
            if (botonPluma.Text.Equals("✒"))
            {
                TextBox txt = new TextBox();

                txt.Text = CurrentPokemon.Nickname;
                txt.Location = labelNombreMote.Location;
                txt.Size = labelNombreMote.Size;
                txt.Font = labelNombreMote.Font;

                // Opcional
                txt.Name = "textBoxNombreMote";
                txt.BorderStyle = BorderStyle.FixedSingle;

                // Agregar al mismo contenedor del Label
                labelNombreMote.Parent.Controls.Add(txt);
                labelNombreMote.Visible = false;
                txt.Focus();
                txt.SelectAll();
                botonPluma.Text = "✔";
            }
            else
            {
                Control ctrl = labelNombreMote.Parent.Controls["textBoxNombreMote"];
                if (ctrl is TextBox txt)
                {
                    if (txt.Text.Length > 12)
                    {
                        txt.Text = "Mote demasiado largo";
                        return;
                    }
                    SAV7USUM save = Main.getSave();
                    if (isParty)
                    {
                        PKM pokemonNuevo = save.GetPartySlotAtIndex(SlotActual);
                        if (txt.Text.Length == 0)
                        {
                            pokemonNuevo.Nickname = Util.GetSpeciesList("es")[pokemonNuevo.Species];
                            pokemonNuevo.IsNicknamed = false;

                        }
                        else
                        {
                            pokemonNuevo.Nickname = txt.Text;
                        }
                        save.SetPartySlotAtIndex(pokemonNuevo, SlotActual);
                        Main.writeSave(save);
                        labelNombreMote.Text = Util.GetSpeciesList("es")[pokemonNuevo.Species] + "/" + pokemonNuevo.Nickname;
                        cargarEquipo();

                    }
                    else
                    {
                        PKM pokemonNuevo = save.GetBoxSlotAtIndex(CajaActual - 1, SlotActual);
                        if (txt.Text.Length == 0)
                        {
                            pokemonNuevo.Nickname = Util.GetSpeciesList("es")[pokemonNuevo.Species];
                            pokemonNuevo.IsNicknamed = false;

                        }
                        else
                        {
                            pokemonNuevo.Nickname = txt.Text;
                        }
                        save.SetBoxSlotAtIndex(pokemonNuevo, CajaActual - 1, SlotActual);
                        Debug.WriteLine("MoteNuevo: " + pokemonNuevo.Nickname);
                        Main.writeSave(save);
                        save = Main.getSave();
                        pokemonNuevo = save.GetBoxSlotAtIndex(CajaActual - 1, SlotActual);

                        labelNombreMote.Text = Util.GetSpeciesList("es")[pokemonNuevo.Species] + "/" + pokemonNuevo.Nickname;
                        cargarCaja(CajaActual);
                        Debug.WriteLine("CajaActual al cambiar de mote: " + CajaActual);


                    }
                    txt.Dispose();
                }

                labelNombreMote.Visible = true;
                botonPluma.Text = "✒";
            }
        }

        private void masEVsCurrentPK(int EV)
        {
            //3 => pk.IV_SPE = value,
            //4 => pk.IV_SPA = value,
            //5 => pk.IV_SPD = value,
            PKM pokemon;
            SAV7USUM save = Main.getSave();
            if (isParty)
            {
                PKM pokemonNuevo = save.GetPartySlotAtIndex(SlotActual);
                if (pokemonNuevo.EVTotal > 506)
                {
                    return;
                }

                var ev_valor = pokemonNuevo.GetEV(EV);

                if(ev_valor > 248)
                {
                    return;
                }

                ev_valor += 4;
                pokemonNuevo.SetEV(EV, ev_valor);
                var status = pokemonNuevo.Status_Condition;
                var currHP = pokemonNuevo.Stat_HPCurrent;
                pokemonNuevo.ResetPartyStats();
                pokemonNuevo.Status_Condition = status;
                pokemonNuevo.Stat_HPCurrent = Math.Min(currHP, pokemonNuevo.Stat_HPMax);

                save.SetPartySlotAtIndex(pokemonNuevo, SlotActual);
                pokemon = pokemonNuevo;
                Main.writeSave(save);
                cargarEquipo();


            }
            else
            {
                PKM pokemonNuevo = save.GetBoxSlotAtIndex(CajaActual - 1, SlotActual);
                if (pokemonNuevo.EVTotal > 506)
                {
                    return;
                }

                var ev_valor = pokemonNuevo.GetEV(EV);

                if (ev_valor > 248)
                {
                    return;
                }

                ev_valor += 4;
                pokemonNuevo.SetEV(EV, ev_valor);

                save.SetBoxSlotAtIndex(pokemonNuevo, CajaActual - 1, SlotActual);
                pokemon = pokemonNuevo;
                Main.writeSave(save);
                cargarCaja(CajaActual);
            }

            string stringEVs = "EVs\n";
            stringEVs += "HP: " + pokemon.EV_HP + "\n";
            stringEVs += "ATK: " + pokemon.EV_ATK + "\n";
            stringEVs += "DEF: " + pokemon.EV_DEF + "\n";
            stringEVs += "SPA: " + pokemon.EV_SPA + "\n";
            stringEVs += "SPD: " + pokemon.EV_SPD + "\n";
            stringEVs += "SPE: " + pokemon.EV_SPE;
            labelEVs.Text = stringEVs;

            string stringStats = "Stats\n";
            stringStats += "HP: " + pokemon.Stat_HPMax + "\n";
            stringStats += "ATK: " + pokemon.Stat_ATK + "\n";
            stringStats += "DEF: " + pokemon.Stat_DEF + "\n";
            stringStats += "SPA: " + pokemon.Stat_SPA + "\n";
            stringStats += "SPD: " + pokemon.Stat_SPD + "\n";
            stringStats += "SPE: " + pokemon.Stat_SPE;
            labelStats.Text = stringStats;

        }

        private void botonWonderTrade_Click(object sender, EventArgs e)
        {
            Main.LoadPuntos();
            int tiradas = Main.Puntos.tiradas_wondertrade;
            if (tiradas <= 0 || CurrentPokemon == null)
            {
                return;
            }

            string textoOriginalLabel = labelWonderTrade.Text;
            labelWonderTrade.Text = "¿Seguro?";

            Control padre = botonWonderTrade.Parent;
            Point ubicacion = botonWonderTrade.Location;
            Size tamano = botonWonderTrade.Size;

            botonWonderTrade.Visible = false;

            TableLayoutPanel panelConfirmacion = new TableLayoutPanel();
            panelConfirmacion.Name = "panelConfirmacionWonderTrade";
            panelConfirmacion.Location = ubicacion;
            panelConfirmacion.Size = tamano;
            panelConfirmacion.ColumnCount = 2;
            panelConfirmacion.RowCount = 1;
            panelConfirmacion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panelConfirmacion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            Button botonSi = new Button { Text = "SI", Dock = DockStyle.Fill };
            Button botonNo = new Button { Text = "NO", Dock = DockStyle.Fill };

            foreach (var boton in new[] { botonSi, botonNo })
            {
                boton.FlatStyle = botonWonderTrade.FlatStyle;
                boton.BackColor = botonWonderTrade.BackColor;
                boton.ForeColor = botonWonderTrade.ForeColor;
                boton.Font = botonWonderTrade.Font;
                boton.UseVisualStyleBackColor = botonWonderTrade.UseVisualStyleBackColor;
                if (botonWonderTrade.FlatStyle == FlatStyle.Flat)
                    boton.FlatAppearance.BorderSize = botonWonderTrade.FlatAppearance.BorderSize;
            }

            botonNo.Click += (s, ev) =>
            {
                padre.Controls.Remove(panelConfirmacion);
                botonWonderTrade.Visible = true;
                botonWonderTrade.Text = "Tiradas: " + tiradas;
                labelWonderTrade.Text = textoOriginalLabel;
            };

            botonSi.Click += (s, ev) =>
            {
                if (CurrentPokemon.Species == (ushort)Species.Shedinja)
                {
                    padre.Controls.Remove(panelConfirmacion);
                    botonWonderTrade.Visible = true;
                    botonWonderTrade.Text = "Tiradas: " + tiradas;
                    labelWonderTrade.Text = textoOriginalLabel;
                    return;
                }
                padre.Controls.Remove(panelConfirmacion);

                botonWonderTrade.Visible = true;
                labelWonderTrade.Text = textoOriginalLabel;

                WonderTradeConfirmado?.Invoke(new WonderTradeEventArgs
                {
                    Pokemon = CurrentPokemon,
                    isParty = isParty,
                    Caja = CajaActual,
                    Slot = SlotActual
                });

            };

            panelConfirmacion.Controls.Add(botonSi, 0, 0);
            panelConfirmacion.Controls.Add(botonNo, 1, 0);

            padre.Controls.Add(panelConfirmacion);
        }

        private void botonMasEVs1_Click(object sender, EventArgs e)
        {
            masEVsCurrentPK(0);
        }

        private void botonMasEVs2_Click(object sender, EventArgs e)
        {
            masEVsCurrentPK(1);
        }

        private void botonMasEVs3_Click(object sender, EventArgs e)
        {
            masEVsCurrentPK(2);
        }

        private void botonMasEVs4_Click(object sender, EventArgs e)
        {
            masEVsCurrentPK(4);
        }

        private void botonMasEVs5_Click(object sender, EventArgs e)
        {
            masEVsCurrentPK(5);
        }

        private void botonMasEVs6_Click(object sender, EventArgs e)
        {
            masEVsCurrentPK(3);
        }
    }

    public class WonderTradeEventArgs : EventArgs
    {
        public PKM Pokemon { get; set; }
        public bool isParty { get; set; }
        public int Caja { get; set; }
        public int Slot { get; set; }
    }
}
