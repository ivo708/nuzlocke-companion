using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PKHeX.Core;

namespace BxnnyLocke
{
    public partial class VistaPokePaste : UserControl
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public VistaPrograma Main { get; set; }


        public VistaPokePaste(VistaPrograma main)
        {
            this.Main = main;
            InitializeComponent();
            ThemeManager.ApplyHeader(header);
            ThemeManager.ApplyRecursive(content);
            ThemeManager.ApplyTextBox(PokePaste);
            ThemeManager.ApplyHeader(content, 0);

            SAV7USUM save = Main.getSave();
            PokePaste.Text = ExportShowdownText(save, save => save.PartyData);

        }

        private static string ExportShowdownText(SaveFile sav, Func<SaveFile, IEnumerable<PKM>> fetch)
        {
            var list = fetch(sav);
            var programLanguage = LanguageID.Spanish;
            BattleTemplateSettings settingsExport = new();
            var settings = settingsExport.Export.GetSettings(programLanguage, sav.Context);
            var result = ShowdownParsing.GetShowdownSets(list, Environment.NewLine + Environment.NewLine, settings);
            if (string.IsNullOrWhiteSpace(result))
                return "NO SE HAN ENCONTRADO POKEMON";

            return result;
        }

        private void Copiar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(PokePaste.Text))
            {
                Clipboard.SetText(PokePaste.Text);
            }
        }
    }
}
