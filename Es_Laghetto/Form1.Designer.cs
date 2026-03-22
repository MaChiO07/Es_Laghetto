namespace Es_Laghetto
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            BtnModalitaRiempi = new Button();
            pictureBox1 = new PictureBox();
            BtnReset = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // BtnModalitaRiempi
            // 
            BtnModalitaRiempi.Location = new Point(12, 19);
            BtnModalitaRiempi.Name = "BtnModalitaRiempi";
            BtnModalitaRiempi.Size = new Size(117, 57);
            BtnModalitaRiempi.TabIndex = 0;
            BtnModalitaRiempi.Text = "Riempi";
            BtnModalitaRiempi.UseVisualStyleBackColor = true;
            BtnModalitaRiempi.Click += BtnModalitaRiempi_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(135, 19);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1072, 599);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.MouseClick += pictureBox1_MouseClick;
            pictureBox1.MouseDown += pictureBox1_MouseDown;
            pictureBox1.MouseMove += pictureBox1_MouseMove;
            pictureBox1.MouseUp += pictureBox1_MouseUp;
            // 
            // BtnReset
            // 
            BtnReset.Location = new Point(12, 82);
            BtnReset.Name = "BtnReset";
            BtnReset.Size = new Size(117, 53);
            BtnReset.TabIndex = 2;
            BtnReset.Text = "Clear";
            BtnReset.UseVisualStyleBackColor = true;
            BtnReset.Click += BtnReset_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1336, 665);
            Controls.Add(BtnReset);
            Controls.Add(pictureBox1);
            Controls.Add(BtnModalitaRiempi);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button BtnModalitaRiempi;
        private PictureBox pictureBox1;
        private Button BtnReset;
    }
}
