namespace ReCality
{
    partial class recality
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(recality));
            button1 = new Button();
            button2 = new Button();
            textBox1 = new TextBox();
            button3 = new Button();
            button4 = new Button();
            labelStatus = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            labelPath = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.Chartreuse;
            button1.Font = new Font("Impact", 18.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ControlText;
            button1.Location = new Point(138, 55);
            button1.Name = "button1";
            button1.Size = new Size(259, 172);
            button1.TabIndex = 0;
            button1.Text = "START";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Red;
            button2.Font = new Font("Impact", 18.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.ForeColor = SystemColors.ControlLightLight;
            button2.Location = new Point(403, 55);
            button2.Name = "button2";
            button2.Size = new Size(259, 172);
            button2.TabIndex = 1;
            button2.Text = "STOP";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.Cyan;
            textBox1.Font = new Font("Magneto", 18.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(203, 12);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(394, 38);
            textBox1.TabIndex = 2;
            textBox1.Text = "ReCality - Screen Recorder";
            // 
            // button3
            // 
            button3.BackColor = Color.Gold;
            button3.Font = new Font("Impact", 18.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.Location = new Point(138, 233);
            button3.Name = "button3";
            button3.Size = new Size(259, 170);
            button3.TabIndex = 3;
            button3.Text = "PATH OF CLIP";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.DarkViolet;
            button4.Font = new Font("Impact", 18.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button4.ForeColor = SystemColors.ControlLightLight;
            button4.Location = new Point(403, 233);
            button4.Name = "button4";
            button4.Size = new Size(259, 172);
            button4.TabIndex = 4;
            button4.Text = "CLIP";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.BackColor = Color.Transparent;
            labelStatus.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelStatus.ForeColor = Color.Turquoise;
            labelStatus.Location = new Point(635, 422);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(126, 19);
            labelStatus.TabIndex = 5;
            labelStatus.Text = "Status: Ready";
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // labelPath
            // 
            labelPath.AutoSize = true;
            labelPath.BackColor = SystemColors.ActiveCaptionText;
            labelPath.ForeColor = Color.Gray;
            labelPath.Location = new Point(138, 406);
            labelPath.Name = "labelPath";
            labelPath.Size = new Size(38, 15);
            labelPath.TabIndex = 6;
            labelPath.Text = "label1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(800, 450);
            Controls.Add(labelPath);
            Controls.Add(labelStatus);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(textBox1);
            Controls.Add(button2);
            Controls.Add(button1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "ReCality";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private TextBox textBox1;
        private Button button3;
        private Button button4;
        private Label labelStatus;
        private System.Windows.Forms.Timer timer1;
        private Label labelPath;
    }
}
