using PKHeX.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace BxnnyLocke
{
    public partial class VistaHome : UserControlBxnnyLocke
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public VistaPrograma Main { get; set; }


        [DllImport("user32.dll")]
        static extern bool HideCaret(IntPtr hWnd);

        public VistaHome(VistaPrograma main)
        {
            this.Main = main;
            InitializeComponent();
            logo.SizeMode = PictureBoxSizeMode.StretchImage;
            ThemeManager.ApplyHeader(header);
            ThemeManager.ApplyHeader(content, 0);

        }

        private void clickSugahri(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://sugahri.com/",
                UseShellExecute = true
            });
        }

        private void clickJJC(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://www.jjcollection.es/",
                UseShellExecute = true
            });
        }

        private void botonShinyCharm_Click(object sender, EventArgs e)
        {

        }
    }
}
