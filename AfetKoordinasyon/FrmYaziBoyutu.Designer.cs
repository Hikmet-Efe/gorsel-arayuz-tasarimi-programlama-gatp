using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AfetKoordinasyon
{
    partial class FrmYaziBoyutu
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

            this.lblBoyut = new Label();
            this.nudBoyut = new NumericUpDown();
            this.lblOnizleme = new Label();
            this.btnTamam = new Button();
            this.btnIptal = new Button();
            this.toolTip1 = new ToolTip(this.components);

            ((ISupportInitialize)(this.nudBoyut)).BeginInit();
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
            // lblBoyut
            // 
            this.lblBoyut.AutoSize = true;
            this.lblBoyut.Location = new Point(20, 22);
            this.lblBoyut.Name = "lblBoyut";
            this.lblBoyut.Size = new Size(185, 17);
            this.lblBoyut.TabIndex = 0;
            this.lblBoyut.Text = "Uygulama yazı boyutu (pt):";

            // 
            // nudBoyut (Hafta 8: Modifiers = Public -> FrmAna doğrudan okuyabilir)
            // 
            this.nudBoyut.DecimalPlaces = 1;
            this.nudBoyut.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this.nudBoyut.Location = new Point(220, 19);
            this.nudBoyut.Maximum = new decimal(new int[] { 14, 0, 0, 0 });
            this.nudBoyut.Minimum = new decimal(new int[] { 8, 0, 0, 0 });
            this.nudBoyut.Name = "nudBoyut";
            this.nudBoyut.Size = new Size(100, 25);
            this.nudBoyut.TabIndex = 1;
            this.nudBoyut.Value = new decimal(new int[] { 95, 0, 0, 65536 });
            this.toolTip1.SetToolTip(this.nudBoyut, "8,0 ile 14,0 pt arasında yazı boyutu seçin.");
            this.nudBoyut.ValueChanged += new EventHandler(this.nudBoyut_ValueChanged);

            // 
            // lblOnizleme
            // 
            this.lblOnizleme.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblOnizleme.AutoSize = false;
            this.lblOnizleme.BackColor = Color.White;
            this.lblOnizleme.BorderStyle = BorderStyle.FixedSingle;
            this.lblOnizleme.ForeColor = Color.DimGray;
            this.lblOnizleme.Location = new Point(20, 58);
            this.lblOnizleme.Name = "lblOnizleme";
            this.lblOnizleme.Padding = new Padding(8, 0, 8, 0);
            this.lblOnizleme.Size = new Size(340, 48);
            this.lblOnizleme.TabIndex = 2;
            this.lblOnizleme.Text = "Önizleme: Afet Koordinasyon";
            this.lblOnizleme.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // btnTamam (Hafta 8: Kodsuz DialogResult.OK)
            // 
            this.btnTamam.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.btnTamam.DialogResult = DialogResult.OK;
            this.btnTamam.Location = new Point(168, 126);
            this.btnTamam.Name = "btnTamam";
            this.btnTamam.Size = new Size(92, 32);
            this.btnTamam.TabIndex = 3;
            this.btnTamam.Text = "&Tamam";
            this.toolTip1.SetToolTip(this.btnTamam, "Seçilen yazı boyutunu uygular (Enter).");
            this.btnTamam.UseVisualStyleBackColor = true;

            // 
            // btnIptal (Hafta 8: Kodsuz DialogResult.Cancel)
            // 
            this.btnIptal.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.btnIptal.DialogResult = DialogResult.Cancel;
            this.btnIptal.Location = new Point(268, 126);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new Size(92, 32);
            this.btnIptal.TabIndex = 4;
            this.btnIptal.Text = "&İptal";
            this.toolTip1.SetToolTip(this.btnIptal, "Değişiklik yapmadan kapatır (Esc).");
            this.btnIptal.UseVisualStyleBackColor = true;

            // 
            // FrmYaziBoyutu
            // 
            this.AcceptButton = this.btnTamam;
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.CancelButton = this.btnIptal;
            this.ClientSize = new Size(380, 174);
            this.Controls.Add(this.btnIptal);
            this.Controls.Add(this.btnTamam);
            this.Controls.Add(this.lblOnizleme);
            this.Controls.Add(this.nudBoyut);
            this.Controls.Add(this.lblBoyut);
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmYaziBoyutu";
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Yazı Boyutu";

            ((ISupportInitialize)(this.nudBoyut)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label lblBoyut;
        public NumericUpDown nudBoyut;
        private Label lblOnizleme;
        private Button btnTamam;
        private Button btnIptal;
        private ToolTip toolTip1;
    }
}
