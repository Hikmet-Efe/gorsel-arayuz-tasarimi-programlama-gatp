using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AfetKoordinasyon
{
    partial class FrmHakkinda
    {
        /// <summary>
        /// Tasarımcı bileşen konteyneri.
        /// </summary>
        private IContainer components = null;

        /// <summary>
        /// Kullanılan kaynakları temizler.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new Container();

            this.pnlUst = new Panel();
            this.lblBaslik = new Label();
            this.pnlGovde = new Panel();
            this.lblDers = new Label();
            this.lblSurum = new Label();
            this.lblGrupBaslik = new Label();
            this.lblGrupUyeleri = new Label();
            this.lblVeritabaniYolu = new Label();
            this.pnlAlt = new Panel();
            this.btnTamam = new Button();
            this.toolTip1 = new ToolTip(this.components);

            this.pnlUst.SuspendLayout();
            this.pnlGovde.SuspendLayout();
            this.pnlAlt.SuspendLayout();
            this.SuspendLayout();

            // 
            // toolTip1
            // 
            this.toolTip1.AutoPopDelay = 5000;
            this.toolTip1.InitialDelay = 500;
            this.toolTip1.IsBalloon = true;
            this.toolTip1.ReshowDelay = 200;
            this.toolTip1.ShowAlways = true;
            this.toolTip1.ToolTipIcon = ToolTipIcon.Info;
            this.toolTip1.ToolTipTitle = "İpucu";

            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = Color.FromArgb(24, 58, 97);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Dock = DockStyle.Top;
            this.pnlUst.Location = new Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Padding = new Padding(16, 14, 16, 10);
            this.pnlUst.Size = new Size(480, 64);
            this.pnlUst.TabIndex = 0;

            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = false;
            this.lblBaslik.Dock = DockStyle.Fill;
            this.lblBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblBaslik.ForeColor = Color.White;
            this.lblBaslik.Location = new Point(16, 14);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new Size(448, 40);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Afet ve Acil Durum Koordinasyon Sistemi";
            this.lblBaslik.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // pnlGovde
            // 
            this.pnlGovde.BackColor = Color.White;
            this.pnlGovde.Controls.Add(this.lblVeritabaniYolu);
            this.pnlGovde.Controls.Add(this.lblGrupUyeleri);
            this.pnlGovde.Controls.Add(this.lblGrupBaslik);
            this.pnlGovde.Controls.Add(this.lblSurum);
            this.pnlGovde.Controls.Add(this.lblDers);
            this.pnlGovde.Dock = DockStyle.Fill;
            this.pnlGovde.Location = new Point(0, 64);
            this.pnlGovde.Name = "pnlGovde";
            this.pnlGovde.Padding = new Padding(16);
            this.pnlGovde.Size = new Size(560, 266);
            this.pnlGovde.TabIndex = 1;

            // 
            // lblDers
            // 
            this.lblDers.AutoSize = false;
            this.lblDers.Dock = DockStyle.Top;
            this.lblDers.Location = new Point(16, 16);
            this.lblDers.Name = "lblDers";
            this.lblDers.Size = new Size(528, 46);
            this.lblDers.TabIndex = 0;
            this.lblDers.Text = "Görsel Arayüz Tasarımı ve Programlama (YBS 3. Sınıf)";

            // 
            // lblSurum
            // 
            this.lblSurum.AutoSize = false;
            this.lblSurum.Dock = DockStyle.Top;
            this.lblSurum.ForeColor = Color.DimGray;
            this.lblSurum.Location = new Point(16, 62);
            this.lblSurum.Name = "lblSurum";
            this.lblSurum.Size = new Size(528, 28);
            this.lblSurum.TabIndex = 1;
            this.lblSurum.Text = "Sürüm: v1.3 (Hafta 1–13 Final Sürümü)";

            // 
            // lblGrupBaslik
            // 
            this.lblGrupBaslik.AutoSize = false;
            this.lblGrupBaslik.Dock = DockStyle.Top;
            this.lblGrupBaslik.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblGrupBaslik.Location = new Point(16, 90);
            this.lblGrupBaslik.Name = "lblGrupBaslik";
            this.lblGrupBaslik.Padding = new Padding(0, 8, 0, 0);
            this.lblGrupBaslik.Size = new Size(528, 30);
            this.lblGrupBaslik.TabIndex = 2;
            this.lblGrupBaslik.Text = "Proje Ekibi:";

            // 
            // lblGrupUyeleri
            // 
            this.lblGrupUyeleri.AutoSize = false;
            this.lblGrupUyeleri.Dock = DockStyle.Top;
            this.lblGrupUyeleri.Location = new Point(16, 120);
            this.lblGrupUyeleri.Name = "lblGrupUyeleri";
            this.lblGrupUyeleri.Padding = new Padding(12, 4, 0, 4);
            this.lblGrupUyeleri.Size = new Size(528, 82);
            this.lblGrupUyeleri.TabIndex = 3;
            this.lblGrupUyeleri.Text = "Hamdi Gökmen Solak\r\nAbdulbaki Bozbek\r\nHikmet Mete Efe";

            // 
            // lblVeritabaniYolu
            // 
            this.lblVeritabaniYolu.AutoSize = false;
            this.lblVeritabaniYolu.Dock = DockStyle.Fill;
            this.lblVeritabaniYolu.ForeColor = Color.DimGray;
            this.lblVeritabaniYolu.Location = new Point(16, 202);
            this.lblVeritabaniYolu.Name = "lblVeritabaniYolu";
            this.lblVeritabaniYolu.Padding = new Padding(0, 6, 0, 0);
            this.lblVeritabaniYolu.Size = new Size(528, 48);
            this.lblVeritabaniYolu.TabIndex = 4;
            this.lblVeritabaniYolu.Text = "";

            // 
            // pnlAlt
            // 
            this.pnlAlt.BackColor = Color.FromArgb(245, 247, 250);
            this.pnlAlt.Controls.Add(this.btnTamam);
            this.pnlAlt.Dock = DockStyle.Bottom;
            this.pnlAlt.Location = new Point(0, 330);
            this.pnlAlt.Name = "pnlAlt";
            this.pnlAlt.Padding = new Padding(10);
            this.pnlAlt.Size = new Size(560, 50);
            this.pnlAlt.TabIndex = 2;

            // 
            // btnTamam (Kodsuz DialogResult.OK)
            // 
            this.btnTamam.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnTamam.DialogResult = DialogResult.OK;
            this.btnTamam.Location = new Point(452, 10);
            this.btnTamam.Name = "btnTamam";
            this.btnTamam.Size = new Size(96, 30);
            this.btnTamam.TabIndex = 0;
            this.btnTamam.Text = "&Tamam";
            this.toolTip1.SetToolTip(this.btnTamam, "Pencereyi kapatır (Enter / Esc).");
            this.btnTamam.UseVisualStyleBackColor = true;

            // 
            // FrmHakkinda
            // Dock Z-sırası: Fill (pnlGovde) -> Bottom (pnlAlt) -> Top (pnlUst)
            // 
            this.AcceptButton = this.btnTamam;
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = Color.White;
            this.CancelButton = this.btnTamam;
            this.ClientSize = new Size(560, 380);
            this.Controls.Add(this.pnlGovde);
            this.Controls.Add(this.pnlAlt);
            this.Controls.Add(this.pnlUst);
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmHakkinda";
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Hakkında";
            this.Load += new EventHandler(this.FrmHakkinda_Load);

            this.pnlUst.ResumeLayout(false);
            this.pnlGovde.ResumeLayout(false);
            this.pnlGovde.PerformLayout();
            this.pnlAlt.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst;
        private Label lblBaslik;
        private Panel pnlGovde;
        private Label lblDers;
        private Label lblSurum;
        private Label lblGrupBaslik;
        private Label lblGrupUyeleri;
        private Label lblVeritabaniYolu;
        private Panel pnlAlt;
        private Button btnTamam;
        private ToolTip toolTip1;
    }
}
