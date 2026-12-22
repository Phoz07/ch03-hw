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
            redLightPanel = new Panel();
            orangeLightPanel = new Panel();
            greenLightPanel = new Panel();
            counterLb = new Label();
            runBtn = new Button();
            SuspendLayout();
            // 
            // redLightPanel
            // 
            redLightPanel.BackColor = Color.Red;
            redLightPanel.Location = new Point(156, 113);
            redLightPanel.Name = "redLightPanel";
            redLightPanel.Size = new Size(50, 50);
            redLightPanel.TabIndex = 0;
            // 
            // orangeLightPanel
            // 
            orangeLightPanel.BackColor = Color.FromArgb(255, 128, 0);
            orangeLightPanel.Location = new Point(156, 200);
            orangeLightPanel.Name = "orangeLightPanel";
            orangeLightPanel.Size = new Size(50, 50);
            orangeLightPanel.TabIndex = 1;
            // 
            // greenLightPanel
            // 
            greenLightPanel.BackColor = Color.FromArgb(0, 192, 0);
            greenLightPanel.Location = new Point(156, 283);
            greenLightPanel.Name = "greenLightPanel";
            greenLightPanel.Size = new Size(50, 50);
            greenLightPanel.TabIndex = 2;
            // 
            // counterLb
            // 
            counterLb.AutoSize = true;
            counterLb.Font = new Font("Segoe UI", 24F);
            counterLb.Location = new Point(320, 175);
            counterLb.Name = "counterLb";
            counterLb.Size = new Size(54, 45);
            counterLb.TabIndex = 3;
            counterLb.Text = "60";
            // 
            // runBtn
            // 
            runBtn.Location = new Point(311, 246);
            runBtn.Name = "runBtn";
            runBtn.Size = new Size(75, 23);
            runBtn.TabIndex = 4;
            runBtn.Text = "run";
            runBtn.UseVisualStyleBackColor = true;
            runBtn.Click += runBtn_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 761);
            Controls.Add(runBtn);
            Controls.Add(counterLb);
            Controls.Add(greenLightPanel);
            Controls.Add(orangeLightPanel);
            Controls.Add(redLightPanel);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel redLightPanel;
        private Panel orangeLightPanel;
        private Panel greenLightPanel;
        private Label counterLb;
        private Button runBtn;
    }
}
