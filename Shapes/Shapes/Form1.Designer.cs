namespace Shapes
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cubeSizeLabel = new System.Windows.Forms.Label();
            this.sphereSizeLabel = new System.Windows.Forms.Label();
            this.cubeVolLabel = new System.Windows.Forms.Label();
            this.sphereVolLabel = new System.Windows.Forms.Label();
            this.cubeAreaLabel = new System.Windows.Forms.Label();
            this.sphereAreaLabel = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.enlargeButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(51, 113);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Cube:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(51, 158);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Sphere:";
            // 
            // cubeSizeLabel
            // 
            this.cubeSizeLabel.BackColor = System.Drawing.SystemColors.Control;
            this.cubeSizeLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.cubeSizeLabel.Location = new System.Drawing.Point(141, 113);
            this.cubeSizeLabel.Name = "cubeSizeLabel";
            this.cubeSizeLabel.Size = new System.Drawing.Size(100, 23);
            this.cubeSizeLabel.TabIndex = 2;
            // 
            // sphereSizeLabel
            // 
            this.sphereSizeLabel.BackColor = System.Drawing.SystemColors.Control;
            this.sphereSizeLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.sphereSizeLabel.Location = new System.Drawing.Point(141, 151);
            this.sphereSizeLabel.Name = "sphereSizeLabel";
            this.sphereSizeLabel.Size = new System.Drawing.Size(100, 23);
            this.sphereSizeLabel.TabIndex = 3;
            this.sphereSizeLabel.Click += new System.EventHandler(this.label3_Click);
            // 
            // cubeVolLabel
            // 
            this.cubeVolLabel.BackColor = System.Drawing.SystemColors.Control;
            this.cubeVolLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.cubeVolLabel.Location = new System.Drawing.Point(247, 112);
            this.cubeVolLabel.Name = "cubeVolLabel";
            this.cubeVolLabel.Size = new System.Drawing.Size(100, 23);
            this.cubeVolLabel.TabIndex = 4;
            // 
            // sphereVolLabel
            // 
            this.sphereVolLabel.BackColor = System.Drawing.SystemColors.Control;
            this.sphereVolLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.sphereVolLabel.Location = new System.Drawing.Point(247, 151);
            this.sphereVolLabel.Name = "sphereVolLabel";
            this.sphereVolLabel.Size = new System.Drawing.Size(100, 23);
            this.sphereVolLabel.TabIndex = 5;
            // 
            // cubeAreaLabel
            // 
            this.cubeAreaLabel.BackColor = System.Drawing.SystemColors.Control;
            this.cubeAreaLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.cubeAreaLabel.Location = new System.Drawing.Point(353, 112);
            this.cubeAreaLabel.Name = "cubeAreaLabel";
            this.cubeAreaLabel.Size = new System.Drawing.Size(100, 23);
            this.cubeAreaLabel.TabIndex = 6;
            this.cubeAreaLabel.Click += new System.EventHandler(this.label6_Click);
            // 
            // sphereAreaLabel
            // 
            this.sphereAreaLabel.BackColor = System.Drawing.SystemColors.Control;
            this.sphereAreaLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.sphereAreaLabel.Location = new System.Drawing.Point(353, 151);
            this.sphereAreaLabel.Name = "sphereAreaLabel";
            this.sphereAreaLabel.Size = new System.Drawing.Size(100, 23);
            this.sphereAreaLabel.TabIndex = 7;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(165, 82);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(33, 16);
            this.label8.TabIndex = 8;
            this.label8.Text = "Size";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(273, 82);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(53, 16);
            this.label9.TabIndex = 9;
            this.label9.Text = "Volume";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(359, 82);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(85, 16);
            this.label10.TabIndex = 10;
            this.label10.Text = "Surface Area";
            // 
            // enlargeButton
            // 
            this.enlargeButton.Location = new System.Drawing.Point(535, 112);
            this.enlargeButton.Name = "enlargeButton";
            this.enlargeButton.Size = new System.Drawing.Size(146, 44);
            this.enlargeButton.TabIndex = 12;
            this.enlargeButton.Text = "Enlarge 10%";
            this.enlargeButton.UseVisualStyleBackColor = true;
            this.enlargeButton.Click += new System.EventHandler(this.enlargeButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(744, 275);
            this.Controls.Add(this.enlargeButton);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.sphereAreaLabel);
            this.Controls.Add(this.cubeAreaLabel);
            this.Controls.Add(this.sphereVolLabel);
            this.Controls.Add(this.cubeVolLabel);
            this.Controls.Add(this.sphereSizeLabel);
            this.Controls.Add(this.cubeSizeLabel);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label cubeSizeLabel;
        private System.Windows.Forms.Label sphereSizeLabel;
        private System.Windows.Forms.Label cubeVolLabel;
        private System.Windows.Forms.Label sphereVolLabel;
        private System.Windows.Forms.Label cubeAreaLabel;
        private System.Windows.Forms.Label sphereAreaLabel;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button enlargeButton;
    }
}

