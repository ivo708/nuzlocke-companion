
namespace BxnnyLocke
{
    partial class VistaGacha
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
            panelConfirmacion = new Panel();
            botonSi = new Button();
            botonNo = new Button();
            textoSeguro = new Label();
            tablaBanners = new TableLayoutPanel();
            fotoDecente = new PictureBox();
            fotoPocho = new PictureBox();
            textoBueno = new Label();
            textoDecente = new Label();
            textoPocho = new Label();
            botonPocho = new Button();
            botonDecente = new Button();
            botonBueno = new Button();
            fotoBueno = new PictureBox();
            textoBanners = new Label();
            header = new Panel();
            labelHome = new Label();
            content.SuspendLayout();
            panelConfirmacion.SuspendLayout();
            tablaBanners.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)fotoDecente).BeginInit();
            ((System.ComponentModel.ISupportInitialize)fotoPocho).BeginInit();
            ((System.ComponentModel.ISupportInitialize)fotoBueno).BeginInit();
            header.SuspendLayout();
            SuspendLayout();
            // 
            // content
            // 
            content.BackColor = Color.Transparent;
            content.Controls.Add(panelConfirmacion);
            content.Controls.Add(tablaBanners);
            content.Controls.Add(textoBanners);
            content.Dock = DockStyle.Fill;
            content.Location = new Point(0, 69);
            content.Name = "content";
            content.Size = new Size(584, 531);
            content.TabIndex = 1;
            // 
            // panelConfirmacion
            // 
            panelConfirmacion.Controls.Add(botonSi);
            panelConfirmacion.Controls.Add(botonNo);
            panelConfirmacion.Controls.Add(textoSeguro);
            panelConfirmacion.Dock = DockStyle.Bottom;
            panelConfirmacion.Location = new Point(0, 410);
            panelConfirmacion.Name = "panelConfirmacion";
            panelConfirmacion.Size = new Size(584, 121);
            panelConfirmacion.TabIndex = 3;
            panelConfirmacion.Visible = false;
            // 
            // botonSi
            // 
            botonSi.Location = new Point(197, 78);
            botonSi.Name = "botonSi";
            botonSi.Size = new Size(75, 38);
            botonSi.TabIndex = 2;
            botonSi.Text = "Si";
            botonSi.UseVisualStyleBackColor = true;
            botonSi.Click += botonSi_Click;
            // 
            // botonNo
            // 
            botonNo.Location = new Point(310, 78);
            botonNo.Name = "botonNo";
            botonNo.Size = new Size(75, 38);
            botonNo.TabIndex = 1;
            botonNo.Text = "No";
            botonNo.UseVisualStyleBackColor = true;
            botonNo.Click += botonNo_Click;
            // 
            // textoSeguro
            // 
            textoSeguro.AutoSize = true;
            textoSeguro.Font = new Font("Power Red and Blue", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textoSeguro.ForeColor = Color.White;
            textoSeguro.Location = new Point(220, 22);
            textoSeguro.Name = "textoSeguro";
            textoSeguro.Size = new Size(142, 38);
            textoSeguro.TabIndex = 0;
            textoSeguro.Text = "¿Seguro?";
            // 
            // tablaBanners
            // 
            tablaBanners.BackColor = Color.Transparent;
            tablaBanners.ColumnCount = 3;
            tablaBanners.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tablaBanners.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tablaBanners.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tablaBanners.Controls.Add(fotoDecente, 1, 1);
            tablaBanners.Controls.Add(fotoPocho, 0, 1);
            tablaBanners.Controls.Add(textoBueno, 2, 0);
            tablaBanners.Controls.Add(textoDecente, 1, 0);
            tablaBanners.Controls.Add(textoPocho, 0, 0);
            tablaBanners.Controls.Add(botonPocho, 0, 2);
            tablaBanners.Controls.Add(botonDecente, 1, 2);
            tablaBanners.Controls.Add(botonBueno, 2, 2);
            tablaBanners.Controls.Add(fotoBueno, 2, 1);
            tablaBanners.Dock = DockStyle.Top;
            tablaBanners.Location = new Point(0, 69);
            tablaBanners.Name = "tablaBanners";
            tablaBanners.RowCount = 3;
            tablaBanners.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tablaBanners.RowStyles.Add(new RowStyle(SizeType.Absolute, 190F));
            tablaBanners.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tablaBanners.Size = new Size(584, 304);
            tablaBanners.TabIndex = 2;
            // 
            // fotoDecente
            // 
            fotoDecente.BackColor = Color.Transparent;
            fotoDecente.Dock = DockStyle.Fill;
            fotoDecente.Image = Properties.Resources.gacha_decente;
            fotoDecente.Location = new Point(197, 82);
            fotoDecente.Name = "fotoDecente";
            fotoDecente.Size = new Size(188, 184);
            fotoDecente.TabIndex = 10;
            fotoDecente.TabStop = false;
            // 
            // fotoPocho
            // 
            fotoPocho.BackColor = Color.Transparent;
            fotoPocho.Dock = DockStyle.Fill;
            fotoPocho.Image = Properties.Resources.gacha_pocho;
            fotoPocho.Location = new Point(3, 82);
            fotoPocho.Name = "fotoPocho";
            fotoPocho.Size = new Size(188, 184);
            fotoPocho.TabIndex = 9;
            fotoPocho.TabStop = false;
            // 
            // textoBueno
            // 
            textoBueno.BackColor = Color.Transparent;
            textoBueno.Dock = DockStyle.Top;
            textoBueno.Font = new Font("Power Red and Blue Intl", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textoBueno.ForeColor = Color.White;
            textoBueno.Location = new Point(391, 15);
            textoBueno.Margin = new Padding(3, 15, 3, 0);
            textoBueno.Name = "textoBueno";
            textoBueno.Size = new Size(190, 50);
            textoBueno.TabIndex = 5;
            textoBueno.Text = "BUENO";
            textoBueno.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textoDecente
            // 
            textoDecente.BackColor = Color.Transparent;
            textoDecente.Dock = DockStyle.Top;
            textoDecente.Font = new Font("Power Red and Blue Intl", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textoDecente.ForeColor = Color.White;
            textoDecente.Location = new Point(197, 15);
            textoDecente.Margin = new Padding(3, 15, 3, 0);
            textoDecente.Name = "textoDecente";
            textoDecente.Size = new Size(188, 50);
            textoDecente.TabIndex = 4;
            textoDecente.Text = "DECENTE";
            textoDecente.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textoPocho
            // 
            textoPocho.BackColor = Color.Transparent;
            textoPocho.Dock = DockStyle.Top;
            textoPocho.Font = new Font("Power Red and Blue Intl", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textoPocho.ForeColor = Color.White;
            textoPocho.Location = new Point(3, 15);
            textoPocho.Margin = new Padding(3, 15, 3, 0);
            textoPocho.Name = "textoPocho";
            textoPocho.Size = new Size(188, 50);
            textoPocho.TabIndex = 3;
            textoPocho.Text = "POCHO";
            textoPocho.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // botonPocho
            // 
            botonPocho.Dock = DockStyle.Fill;
            botonPocho.Location = new Point(3, 272);
            botonPocho.Name = "botonPocho";
            botonPocho.Size = new Size(188, 29);
            botonPocho.TabIndex = 0;
            botonPocho.Text = "25 Pts.";
            botonPocho.UseVisualStyleBackColor = true;
            // 
            // botonDecente
            // 
            botonDecente.Dock = DockStyle.Fill;
            botonDecente.Location = new Point(197, 272);
            botonDecente.Name = "botonDecente";
            botonDecente.Size = new Size(188, 29);
            botonDecente.TabIndex = 1;
            botonDecente.Text = "50 Pts.";
            botonDecente.UseVisualStyleBackColor = true;
            // 
            // botonBueno
            // 
            botonBueno.Dock = DockStyle.Fill;
            botonBueno.Location = new Point(391, 272);
            botonBueno.Name = "botonBueno";
            botonBueno.Size = new Size(190, 29);
            botonBueno.TabIndex = 2;
            botonBueno.Text = "100 Pts.";
            botonBueno.UseVisualStyleBackColor = true;
            // 
            // fotoBueno
            // 
            fotoBueno.BackColor = Color.Transparent;
            fotoBueno.Dock = DockStyle.Fill;
            fotoBueno.Image = Properties.Resources.gacha_bueno;
            fotoBueno.Location = new Point(391, 82);
            fotoBueno.Name = "fotoBueno";
            fotoBueno.Size = new Size(190, 184);
            fotoBueno.TabIndex = 8;
            fotoBueno.TabStop = false;
            // 
            // textoBanners
            // 
            textoBanners.BackColor = Color.Transparent;
            textoBanners.Dock = DockStyle.Top;
            textoBanners.Font = new Font("Power Red and Blue Intl", 30F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textoBanners.ForeColor = Color.White;
            textoBanners.Location = new Point(0, 0);
            textoBanners.Name = "textoBanners";
            textoBanners.Padding = new Padding(0, 20, 0, 0);
            textoBanners.Size = new Size(584, 69);
            textoBanners.TabIndex = 1;
            textoBanners.Text = "BANNERS";
            textoBanners.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // header
            // 
            header.BackColor = Color.Transparent;
            header.Controls.Add(labelHome);
            header.Dock = DockStyle.Top;
            header.Location = new Point(0, 0);
            header.Name = "header";
            header.Padding = new Padding(20, 20, 20, 30);
            header.Size = new Size(584, 69);
            header.TabIndex = 4;
            // 
            // labelHome
            // 
            labelHome.Anchor = AnchorStyles.Left;
            labelHome.AutoSize = true;
            labelHome.Font = new Font("Segoe UI Semibold", 30F, FontStyle.Bold | FontStyle.Italic);
            labelHome.ForeColor = SystemColors.ControlLightLight;
            labelHome.Location = new Point(23, 8);
            labelHome.Name = "labelHome";
            labelHome.Size = new Size(159, 54);
            labelHome.TabIndex = 5;
            labelHome.Text = "GACHA";
            // 
            // VistaGacha
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(content);
            Controls.Add(header);
            Name = "VistaGacha";
            Size = new Size(584, 600);
            content.ResumeLayout(false);
            panelConfirmacion.ResumeLayout(false);
            panelConfirmacion.PerformLayout();
            tablaBanners.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)fotoDecente).EndInit();
            ((System.ComponentModel.ISupportInitialize)fotoPocho).EndInit();
            ((System.ComponentModel.ISupportInitialize)fotoBueno).EndInit();
            header.ResumeLayout(false);
            header.PerformLayout();
            ResumeLayout(false);
        }

        private void textoSeguro_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Panel content;
        private Label textoBanners;
        private TableLayoutPanel tablaBanners;
        private Label textoPocho;
        private Button botonPocho;
        private Button botonDecente;
        private Button botonBueno;
        private PictureBox fotoDecente;
        private PictureBox fotoPocho;
        private Label textoBueno;
        private Label textoDecente;
        private PictureBox fotoBueno;
        private Panel panelConfirmacion;
        private Button botonSi;
        private Button botonNo;
        private Label textoSeguro;
        private Panel header;
        private Label labelHome;
    }
}
