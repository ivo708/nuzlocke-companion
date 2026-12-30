namespace BxnnyLocke
{
    partial class VistaHome
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            content = new Panel();
            logoJJC = new PictureBox();
            logoSugahri = new PictureBox();
            sponsoredBy = new Label();
            logo = new PictureBox();
            header = new Panel();
            labelHome = new Label();
            content.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)logoJJC).BeginInit();
            ((System.ComponentModel.ISupportInitialize)logoSugahri).BeginInit();
            ((System.ComponentModel.ISupportInitialize)logo).BeginInit();
            header.SuspendLayout();
            SuspendLayout();
            // 
            // content
            // 
            content.Controls.Add(logoJJC);
            content.Controls.Add(logoSugahri);
            content.Controls.Add(sponsoredBy);
            content.Controls.Add(logo);
            content.Dock = DockStyle.Fill;
            content.Location = new Point(0, 69);
            content.Name = "content";
            content.Size = new Size(590, 531);
            content.TabIndex = 0;
            // 
            // logoJJC
            // 
            logoJJC.Image = Properties.Resources.logoJJC;
            logoJJC.Location = new Point(326, 326);
            logoJJC.Name = "logoJJC";
            logoJJC.Size = new Size(221, 186);
            logoJJC.TabIndex = 4;
            logoJJC.TabStop = false;
            logoJJC.Click += clickJJC;
            // 
            // logoSugahri
            // 
            logoSugahri.Image = Properties.Resources.logoSugahri;
            logoSugahri.Location = new Point(30, 334);
            logoSugahri.Name = "logoSugahri";
            logoSugahri.Size = new Size(251, 165);
            logoSugahri.TabIndex = 3;
            logoSugahri.TabStop = false;
            logoSugahri.Click += clickSugahri;
            // 
            // sponsoredBy
            // 
            sponsoredBy.AutoSize = true;
            sponsoredBy.Font = new Font("Power Red and Blue", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            sponsoredBy.ForeColor = Color.White;
            sponsoredBy.Location = new Point(206, 282);
            sponsoredBy.Name = "sponsoredBy";
            sponsoredBy.Size = new Size(183, 35);
            sponsoredBy.TabIndex = 2;
            sponsoredBy.Text = "Sponsored By:";
            // 
            // logo
            // 
            logo.Image = Properties.Resources.logo_suelto;
            logo.Location = new Point(80, 24);
            logo.Name = "logo";
            logo.Padding = new Padding(0, 0, 0, 30);
            logo.Size = new Size(449, 249);
            logo.SizeMode = PictureBoxSizeMode.StretchImage;
            logo.TabIndex = 2;
            logo.TabStop = false;
            // 
            // header
            // 
            header.Controls.Add(labelHome);
            header.Dock = DockStyle.Top;
            header.Location = new Point(0, 0);
            header.Name = "header";
            header.Padding = new Padding(20, 20, 20, 30);
            header.Size = new Size(590, 69);
            header.TabIndex = 1;
            // 
            // labelHome
            // 
            labelHome.Anchor = AnchorStyles.Left;
            labelHome.AutoSize = true;
            labelHome.Font = new Font("Segoe UI Semibold", 30F, FontStyle.Bold | FontStyle.Italic);
            labelHome.ForeColor = SystemColors.ControlLightLight;
            labelHome.Location = new Point(23, 8);
            labelHome.Name = "labelHome";
            labelHome.Size = new Size(137, 54);
            labelHome.TabIndex = 5;
            labelHome.Text = "HOME";
            // 
            // VistaHome
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(content);
            Controls.Add(header);
            Name = "VistaHome";
            Size = new Size(590, 600);
            content.ResumeLayout(false);
            content.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)logoJJC).EndInit();
            ((System.ComponentModel.ISupportInitialize)logoSugahri).EndInit();
            ((System.ComponentModel.ISupportInitialize)logo).EndInit();
            header.ResumeLayout(false);
            header.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel content;
        private Panel header;
        private PictureBox logo;
        private PictureBox logoSugahri;
        private Label sponsoredBy;
        private PictureBox logoJJC;
        private Label labelHome;
    }
}
