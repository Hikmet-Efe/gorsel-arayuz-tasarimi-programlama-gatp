using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AfetKoordinasyon
{
    partial class FrmKullanimKilavuzu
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
            this.txtKilavuz = new TextBox();
            this.pnlAlt = new Panel();
            this.btnKapat = new Button();
            this.toolTip1 = new ToolTip(this.components);

            this.pnlUst.SuspendLayout();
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
            this.pnlUst.Padding = new Padding(14, 12, 14, 10);
            this.pnlUst.Size = new Size(580, 52);
            this.pnlUst.TabIndex = 0;

            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = false;
            this.lblBaslik.Dock = DockStyle.Fill;
            this.lblBaslik.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblBaslik.ForeColor = Color.White;
            this.lblBaslik.Location = new Point(14, 12);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new Size(552, 30);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Kullanım Kılavuzu ve Klavye Kısayolları";
            this.lblBaslik.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // txtKilavuz
            // 
            this.txtKilavuz.BackColor = Color.White;
            this.txtKilavuz.BorderStyle = BorderStyle.None;
            this.txtKilavuz.Dock = DockStyle.Fill;
            this.txtKilavuz.Location = new Point(0, 52);
            this.txtKilavuz.Multiline = true;
            this.txtKilavuz.Name = "txtKilavuz";
            this.txtKilavuz.ReadOnly = true;
            this.txtKilavuz.ScrollBars = ScrollBars.Vertical;
            this.txtKilavuz.Size = new Size(580, 378);
            this.txtKilavuz.TabIndex = 1;

            // 
            // pnlAlt
            // 
            this.pnlAlt.BackColor = Color.FromArgb(245, 247, 250);
            this.pnlAlt.Controls.Add(this.btnKapat);
            this.pnlAlt.Dock = DockStyle.Bottom;
            this.pnlAlt.Location = new Point(0, 430);
            this.pnlAlt.Name = "pnlAlt";
            this.pnlAlt.Padding = new Padding(10);
            this.pnlAlt.Size = new Size(580, 50);
            this.pnlAlt.TabIndex = 2;

            // 
            // btnKapat
            // 
            this.btnKapat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnKapat.Location = new Point(472, 10);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new Size(96, 30);
            this.btnKapat.TabIndex = 0;
            this.btnKapat.Text = "&Kapat";
            this.toolTip1.SetToolTip(this.btnKapat, "Kullanım kılavuzu penceresini kapatır (Esc).");
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.Click += new EventHandler(this.btnKapat_Click);

            // 
            // FrmKullanimKilavuzu
            // Dock Z-sırası: Fill (txtKilavuz) -> Bottom (pnlAlt) -> Top (pnlUst)
            // 
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.White;
            this.CancelButton = this.btnKapat;
            this.ClientSize = new Size(580, 480);
            this.Controls.Add(this.txtKilavuz);
            this.Controls.Add(this.pnlAlt);
            this.Controls.Add(this.pnlUst);
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.MinimumSize = new Size(460, 360);
            this.Name = "FrmKullanimKilavuzu";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Kullanım Kılavuzu ve Kısayollar";
            this.Load += new EventHandler(this.FrmKullanimKilavuzu_Load);
            this.Shown += new EventHandler(this.FrmKullanimKilavuzu_Shown);

            this.pnlUst.ResumeLayout(false);
            this.pnlAlt.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Panel pnlUst;
        private Label lblBaslik;
        private TextBox txtKilavuz;
        private Panel pnlAlt;
        private Button btnKapat;
        private ToolTip toolTip1;
    }
}
