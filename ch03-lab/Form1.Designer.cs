namespace ch03_lab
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            redLightPanel = new Panel();
            orangeLightPanel = new Panel();
            greenLightPanel = new Panel();
            counterLb = new Label();
            runBtn = new Button();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // redLightPanel
            // 
            redLightPanel.BackColor = Color.Red;
            redLightPanel.Location = new Point(624, 92);
            redLightPanel.Name = "redLightPanel";
            redLightPanel.Size = new Size(50, 50);
            redLightPanel.TabIndex = 0;
            // 
            // orangeLightPanel
            // 
            orangeLightPanel.BackColor = Color.FromArgb(255, 128, 0);
            orangeLightPanel.Location = new Point(624, 179);
            orangeLightPanel.Name = "orangeLightPanel";
            orangeLightPanel.Size = new Size(50, 50);
            orangeLightPanel.TabIndex = 1;
            // 
            // greenLightPanel
            // 
            greenLightPanel.BackColor = Color.FromArgb(0, 192, 0);
            greenLightPanel.Location = new Point(624, 262);
            greenLightPanel.Name = "greenLightPanel";
            greenLightPanel.Size = new Size(50, 50);
            greenLightPanel.TabIndex = 2;
            // 
            // counterLb
            // 
            counterLb.AutoSize = true;
            counterLb.Font = new Font("Segoe UI", 24F);
            counterLb.Location = new Point(761, 156);
            counterLb.Name = "counterLb";
            counterLb.Size = new Size(54, 45);
            counterLb.TabIndex = 3;
            counterLb.Text = "60";
            // 
            // runBtn
            // 
            runBtn.Location = new Point(752, 227);
            runBtn.Name = "runBtn";
            runBtn.Size = new Size(75, 23);
            runBtn.TabIndex = 4;
            runBtn.Text = "run";
            runBtn.UseVisualStyleBackColor = true;
            runBtn.Click += runBtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 426);
            label1.Name = "label1";
            label1.Size = new Size(347, 60);
            label1.TabIndex = 5;
            label1.Text = "Name: Sakditad Pinkaew\r\nStudent ID: 67070174\r\nGithub Repository: https://github.com/Phoz07/ch03-hw";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(462, 394);
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1003, 761);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(runBtn);
            Controls.Add(counterLb);
            Controls.Add(greenLightPanel);
            Controls.Add(orangeLightPanel);
            Controls.Add(redLightPanel);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel redLightPanel;
        private Panel orangeLightPanel;
        private Panel greenLightPanel;
        private Label counterLb;
        private Button runBtn;
        private Label label1;
        private PictureBox pictureBox1;
    }
}
