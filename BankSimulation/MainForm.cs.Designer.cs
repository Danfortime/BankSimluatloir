namespace BankSimulation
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
            btnGenerate = new Button();
            btnStep = new Button();
            btnCalculate = new Button();
            txtOutput = new TextBox();
            SuspendLayout();
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(651, 93);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(90, 28);
            btnGenerate.TabIndex = 0;
            btnGenerate.Text = "Создать клиентов";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += this.btnGenerate_Click_2;
            // 
            // btnStep
            // 
            btnStep.Location = new Point(639, 164);
            btnStep.Name = "btnStep";
            btnStep.Size = new Size(90, 28);
            btnStep.TabIndex = 1;
            btnStep.Text = "Шаг";
            btnStep.UseVisualStyleBackColor = true;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(639, 235);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(90, 28);
            btnCalculate.TabIndex = 2;
            btnCalculate.Text = "Расчет статистики";
            btnCalculate.UseVisualStyleBackColor = true;
            // 
            // txtOutput
            // 
            txtOutput.Location = new Point(609, 293);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.ScrollBars = ScrollBars.Vertical;
            txtOutput.Size = new Size(120, 31);
            txtOutput.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtOutput);
            Controls.Add(btnCalculate);
            Controls.Add(btnStep);
            Controls.Add(btnGenerate);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGenerate;
        private Button btnStep;
        private Button btnCalculate;
        private TextBox txtOutput;
    }
}
