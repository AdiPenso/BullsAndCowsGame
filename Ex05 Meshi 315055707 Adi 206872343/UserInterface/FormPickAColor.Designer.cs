namespace Ex05_BoolPgia
{
    partial class FormPickAColor
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.puprleButton = new System.Windows.Forms.Button();
            this.whiteButton = new System.Windows.Forms.Button();
            this.brownButton = new System.Windows.Forms.Button();
            this.yellowButton = new System.Windows.Forms.Button();
            this.blueButton = new System.Windows.Forms.Button();
            this.turquoiseButton = new System.Windows.Forms.Button();
            this.greenButton = new System.Windows.Forms.Button();
            this.redButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // puprleButton
            // 
            this.puprleButton.BackColor = System.Drawing.Color.Purple;
            this.puprleButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.puprleButton.Location = new System.Drawing.Point(7, 3);
            this.puprleButton.Name = "puprleButton";
            this.puprleButton.Size = new System.Drawing.Size(50, 49);
            this.puprleButton.TabIndex = 0;
            this.puprleButton.UseVisualStyleBackColor = false;
            this.puprleButton.Click += new System.EventHandler(this.buttonOptionColor_Click);
            // 
            // whiteButton
            // 
            this.whiteButton.BackColor = System.Drawing.Color.GhostWhite;
            this.whiteButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.whiteButton.Location = new System.Drawing.Point(192, 58);
            this.whiteButton.Name = "whiteButton";
            this.whiteButton.Size = new System.Drawing.Size(50, 49);
            this.whiteButton.TabIndex = 1;
            this.whiteButton.UseVisualStyleBackColor = false;
            this.whiteButton.Click += new System.EventHandler(this.buttonOptionColor_Click);
            // 
            // brownButton
            // 
            this.brownButton.BackColor = System.Drawing.Color.DarkRed;
            this.brownButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.brownButton.Location = new System.Drawing.Point(130, 58);
            this.brownButton.Name = "brownButton";
            this.brownButton.Size = new System.Drawing.Size(50, 49);
            this.brownButton.TabIndex = 2;
            this.brownButton.UseVisualStyleBackColor = false;
            this.brownButton.Click += new System.EventHandler(this.buttonOptionColor_Click);
            // 
            // yellowButton
            // 
            this.yellowButton.BackColor = System.Drawing.Color.Yellow;
            this.yellowButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.yellowButton.Location = new System.Drawing.Point(69, 58);
            this.yellowButton.Name = "yellowButton";
            this.yellowButton.Size = new System.Drawing.Size(50, 49);
            this.yellowButton.TabIndex = 3;
            this.yellowButton.UseVisualStyleBackColor = false;
            this.yellowButton.Click += new System.EventHandler(this.buttonOptionColor_Click);
            // 
            // blueButton
            // 
            this.blueButton.BackColor = System.Drawing.Color.MediumBlue;
            this.blueButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.blueButton.Location = new System.Drawing.Point(9, 58);
            this.blueButton.Name = "blueButton";
            this.blueButton.Size = new System.Drawing.Size(50, 49);
            this.blueButton.TabIndex = 4;
            this.blueButton.UseVisualStyleBackColor = false;
            this.blueButton.Click += new System.EventHandler(this.buttonOptionColor_Click);
            // 
            // turquoiseButton
            // 
            this.turquoiseButton.BackColor = System.Drawing.Color.Cyan;
            this.turquoiseButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.turquoiseButton.Location = new System.Drawing.Point(192, 3);
            this.turquoiseButton.Name = "turquoiseButton";
            this.turquoiseButton.Size = new System.Drawing.Size(50, 49);
            this.turquoiseButton.TabIndex = 5;
            this.turquoiseButton.UseVisualStyleBackColor = false;
            this.turquoiseButton.Click += new System.EventHandler(this.buttonOptionColor_Click);
            // 
            // greenButton
            // 
            this.greenButton.BackColor = System.Drawing.Color.Lime;
            this.greenButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.greenButton.Location = new System.Drawing.Point(130, 3);
            this.greenButton.Name = "greenButton";
            this.greenButton.Size = new System.Drawing.Size(50, 49);
            this.greenButton.TabIndex = 6;
            this.greenButton.UseVisualStyleBackColor = false;
            this.greenButton.Click += new System.EventHandler(this.buttonOptionColor_Click);
            // 
            // redButton
            // 
            this.redButton.BackColor = System.Drawing.Color.Red;
            this.redButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.redButton.Location = new System.Drawing.Point(69, 3);
            this.redButton.Name = "redButton";
            this.redButton.Size = new System.Drawing.Size(50, 49);
            this.redButton.TabIndex = 7;
            this.redButton.UseVisualStyleBackColor = false;
            this.redButton.Click += new System.EventHandler(this.buttonOptionColor_Click);
            // 
            // FormPickAColor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(254, 115);
            this.Controls.Add(this.redButton);
            this.Controls.Add(this.greenButton);
            this.Controls.Add(this.turquoiseButton);
            this.Controls.Add(this.blueButton);
            this.Controls.Add(this.yellowButton);
            this.Controls.Add(this.brownButton);
            this.Controls.Add(this.whiteButton);
            this.Controls.Add(this.puprleButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormPickAColor";
            this.Text = "Pick A Color:";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button puprleButton;
        private System.Windows.Forms.Button whiteButton;
        private System.Windows.Forms.Button brownButton;
        private System.Windows.Forms.Button yellowButton;
        private System.Windows.Forms.Button blueButton;
        private System.Windows.Forms.Button turquoiseButton;
        private System.Windows.Forms.Button greenButton;
        private System.Windows.Forms.Button redButton;
    }
}