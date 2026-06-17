namespace WinFormsApp1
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
            labelFormula = new Label();
            labelX = new Label();
            textBoxX = new TextBox();
            labelY = new Label();
            textBoxY = new TextBox();
            buttonCalc = new Button();
            labelResult = new Label();
            labelAnswer = new Label();
            SuspendLayout();
            // 
            // labelFormula
            // 
            labelFormula.AutoSize = true;
            labelFormula.Location = new Point(60, 135);
            labelFormula.Name = "labelFormula";
            labelFormula.Size = new Size(23, 15);
            labelFormula.TabIndex = 0;
            labelFormula.Text = "x =";
            // 
            // labelX
            // 
            labelX.AutoSize = true;
            labelX.Location = new Point(263, 66);
            labelX.Name = "labelX";
            labelX.Size = new Size(88, 15);
            labelX.TabIndex = 1;
            labelX.Text = "(5 * x - 3 * y) * 2";
            labelX.Click += label2_Click;
            // 
            // textBoxX
            // 
            textBoxX.Location = new Point(89, 132);
            textBoxX.Name = "textBoxX";
            textBoxX.Size = new Size(100, 23);
            textBoxX.TabIndex = 2;
            textBoxX.Text = "0";
            // 
            // labelY
            // 
            labelY.AutoSize = true;
            labelY.Location = new Point(60, 182);
            labelY.Name = "labelY";
            labelY.Size = new Size(24, 15);
            labelY.TabIndex = 3;
            labelY.Text = "y =";
            // 
            // textBoxY
            // 
            textBoxY.Location = new Point(89, 179);
            textBoxY.Name = "textBoxY";
            textBoxY.Size = new Size(100, 23);
            textBoxY.TabIndex = 4;
            textBoxY.Text = "0";
            // 
            // buttonCalc
            // 
            buttonCalc.Location = new Point(60, 229);
            buttonCalc.Name = "buttonCalc";
            buttonCalc.Size = new Size(75, 23);
            buttonCalc.TabIndex = 5;
            buttonCalc.Text = "=";
            buttonCalc.UseVisualStyleBackColor = true;
            buttonCalc.Click += buttonCalc_Click;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(72, 280);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(63, 15);
            labelResult.TabIndex = 6;
            labelResult.Text = "Результат:";
            // 
            // labelAnswer
            // 
            labelAnswer.AutoSize = true;
            labelAnswer.Location = new Point(141, 280);
            labelAnswer.Name = "labelAnswer";
            labelAnswer.Size = new Size(13, 15);
            labelAnswer.TabIndex = 7;
            labelAnswer.Text = "0";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelAnswer);
            Controls.Add(labelResult);
            Controls.Add(buttonCalc);
            Controls.Add(textBoxY);
            Controls.Add(labelY);
            Controls.Add(textBoxX);
            Controls.Add(labelX);
            Controls.Add(labelFormula);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelFormula;
        private Label labelX;
        private TextBox textBoxX;
        private Label labelY;
        private TextBox textBoxY;
        private Button buttonCalc;
        private Label labelResult;
        private Label labelAnswer;
    }
}
