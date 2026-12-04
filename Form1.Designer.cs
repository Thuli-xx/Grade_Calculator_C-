namespace PROJECT_1_Grade_Calculator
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
            this.lblMark1 = new System.Windows.Forms.Label();
            this.lblMark2 = new System.Windows.Forms.Label();
            this.lblMark3 = new System.Windows.Forms.Label();
            this.lblAverage = new System.Windows.Forms.Label();
            this.lblGrade = new System.Windows.Forms.Label();
            this.nudMark1 = new System.Windows.Forms.NumericUpDown();
            this.nudMark2 = new System.Windows.Forms.NumericUpDown();
            this.nudMark3 = new System.Windows.Forms.NumericUpDown();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.lblGrade1 = new System.Windows.Forms.Label();
            this.grpGradeLevel = new System.Windows.Forms.GroupBox();
            this.lblA = new System.Windows.Forms.Label();
            this.lblB = new System.Windows.Forms.Label();
            this.lblC = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.lblF = new System.Windows.Forms.Label();
            this.lblDistinction = new System.Windows.Forms.Label();
            this.lblGrade2 = new System.Windows.Forms.Label();
            this.lblAve = new System.Windows.Forms.Label();
            this.lblGrade3 = new System.Windows.Forms.Label();
            this.lblTT = new System.Windows.Forms.Label();
            this.lblFinal = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudMark1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMark2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMark3)).BeginInit();
            this.grpGradeLevel.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblMark1
            // 
            this.lblMark1.AutoSize = true;
            this.lblMark1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMark1.Location = new System.Drawing.Point(42, 49);
            this.lblMark1.Name = "lblMark1";
            this.lblMark1.Size = new System.Drawing.Size(91, 29);
            this.lblMark1.TabIndex = 0;
            this.lblMark1.Text = "Mark 1";
            // 
            // lblMark2
            // 
            this.lblMark2.AutoSize = true;
            this.lblMark2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMark2.Location = new System.Drawing.Point(42, 104);
            this.lblMark2.Name = "lblMark2";
            this.lblMark2.Size = new System.Drawing.Size(91, 29);
            this.lblMark2.TabIndex = 1;
            this.lblMark2.Text = "Mark 2";
            this.lblMark2.Click += new System.EventHandler(this.label2_Click);
            // 
            // lblMark3
            // 
            this.lblMark3.AutoSize = true;
            this.lblMark3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMark3.Location = new System.Drawing.Point(42, 166);
            this.lblMark3.Name = "lblMark3";
            this.lblMark3.Size = new System.Drawing.Size(91, 29);
            this.lblMark3.TabIndex = 2;
            this.lblMark3.Text = "Mark 3";
            // 
            // lblAverage
            // 
            this.lblAverage.AutoSize = true;
            this.lblAverage.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAverage.Location = new System.Drawing.Point(42, 287);
            this.lblAverage.Name = "lblAverage";
            this.lblAverage.Size = new System.Drawing.Size(109, 29);
            this.lblAverage.TabIndex = 4;
            this.lblAverage.Text = "Average";
            // 
            // lblGrade
            // 
            this.lblGrade.AutoSize = true;
            this.lblGrade.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGrade.Location = new System.Drawing.Point(388, 9);
            this.lblGrade.Name = "lblGrade";
            this.lblGrade.Size = new System.Drawing.Size(85, 29);
            this.lblGrade.TabIndex = 5;
            this.lblGrade.Text = "Grade";
            // 
            // nudMark1
            // 
            this.nudMark1.Location = new System.Drawing.Point(187, 42);
            this.nudMark1.Name = "nudMark1";
            this.nudMark1.Size = new System.Drawing.Size(120, 26);
            this.nudMark1.TabIndex = 6;
            // 
            // nudMark2
            // 
            this.nudMark2.Location = new System.Drawing.Point(187, 98);
            this.nudMark2.Name = "nudMark2";
            this.nudMark2.Size = new System.Drawing.Size(120, 26);
            this.nudMark2.TabIndex = 7;
            // 
            // nudMark3
            // 
            this.nudMark3.Location = new System.Drawing.Point(187, 160);
            this.nudMark3.Name = "nudMark3";
            this.nudMark3.Size = new System.Drawing.Size(120, 26);
            this.nudMark3.TabIndex = 8;
            // 
            // btnCalculate
            // 
            this.btnCalculate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalculate.Location = new System.Drawing.Point(117, 372);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(172, 38);
            this.btnCalculate.TabIndex = 11;
            this.btnCalculate.Text = "Calculate";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(642, 98);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(0, 20);
            this.label7.TabIndex = 12;
            // 
            // lblGrade1
            // 
            this.lblGrade1.AutoSize = true;
            this.lblGrade1.Location = new System.Drawing.Point(403, 48);
            this.lblGrade1.Name = "lblGrade1";
            this.lblGrade1.Size = new System.Drawing.Size(51, 20);
            this.lblGrade1.TabIndex = 13;
            this.lblGrade1.Text = "label8";
            this.lblGrade1.Click += new System.EventHandler(this.lblGrade1_Click);
            // 
            // grpGradeLevel
            // 
            this.grpGradeLevel.Controls.Add(this.lblDistinction);
            this.grpGradeLevel.Controls.Add(this.lblF);
            this.grpGradeLevel.Controls.Add(this.label12);
            this.grpGradeLevel.Controls.Add(this.lblC);
            this.grpGradeLevel.Controls.Add(this.lblB);
            this.grpGradeLevel.Controls.Add(this.lblA);
            this.grpGradeLevel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpGradeLevel.Location = new System.Drawing.Point(777, 300);
            this.grpGradeLevel.Name = "grpGradeLevel";
            this.grpGradeLevel.Size = new System.Drawing.Size(343, 223);
            this.grpGradeLevel.TabIndex = 14;
            this.grpGradeLevel.TabStop = false;
            this.grpGradeLevel.Text = "Grade Level";
            // 
            // lblA
            // 
            this.lblA.AutoSize = true;
            this.lblA.Location = new System.Drawing.Point(6, 38);
            this.lblA.Name = "lblA";
            this.lblA.Size = new System.Drawing.Size(94, 29);
            this.lblA.TabIndex = 0;
            this.lblA.Text = "A >=80";
            // 
            // lblB
            // 
            this.lblB.AutoSize = true;
            this.lblB.Location = new System.Drawing.Point(6, 67);
            this.lblB.Name = "lblB";
            this.lblB.Size = new System.Drawing.Size(95, 29);
            this.lblB.TabIndex = 1;
            this.lblB.Text = "B >=70";
            // 
            // lblC
            // 
            this.lblC.AutoSize = true;
            this.lblC.Location = new System.Drawing.Point(6, 96);
            this.lblC.Name = "lblC";
            this.lblC.Size = new System.Drawing.Size(96, 29);
            this.lblC.TabIndex = 2;
            this.lblC.Text = "C >=60";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(6, 125);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(96, 29);
            this.label12.TabIndex = 3;
            this.label12.Text = "D >=50";
            // 
            // lblF
            // 
            this.lblF.AutoSize = true;
            this.lblF.Location = new System.Drawing.Point(6, 154);
            this.lblF.Name = "lblF";
            this.lblF.Size = new System.Drawing.Size(94, 29);
            this.lblF.TabIndex = 4;
            this.lblF.Text = "F >=50";
            // 
            // lblDistinction
            // 
            this.lblDistinction.AutoSize = true;
            this.lblDistinction.Location = new System.Drawing.Point(6, 183);
            this.lblDistinction.Name = "lblDistinction";
            this.lblDistinction.Size = new System.Drawing.Size(299, 29);
            this.lblDistinction.TabIndex = 5;
            this.lblDistinction.Text = "75+ Pass with distictions";
            // 
            // lblGrade2
            // 
            this.lblGrade2.AutoSize = true;
            this.lblGrade2.Location = new System.Drawing.Point(403, 100);
            this.lblGrade2.Name = "lblGrade2";
            this.lblGrade2.Size = new System.Drawing.Size(51, 20);
            this.lblGrade2.TabIndex = 15;
            this.lblGrade2.Text = "label1";
            this.lblGrade2.Click += new System.EventHandler(this.lblGrade2_Click);
            // 
            // lblAve
            // 
            this.lblAve.AutoSize = true;
            this.lblAve.Location = new System.Drawing.Point(196, 287);
            this.lblAve.Name = "lblAve";
            this.lblAve.Size = new System.Drawing.Size(51, 20);
            this.lblAve.TabIndex = 17;
            this.lblAve.Text = "label1";
            this.lblAve.Click += new System.EventHandler(this.lblAve_Click);
            // 
            // lblGrade3
            // 
            this.lblGrade3.AutoSize = true;
            this.lblGrade3.Location = new System.Drawing.Point(403, 162);
            this.lblGrade3.Name = "lblGrade3";
            this.lblGrade3.Size = new System.Drawing.Size(51, 20);
            this.lblGrade3.TabIndex = 18;
            this.lblGrade3.Text = "label1";
            this.lblGrade3.Click += new System.EventHandler(this.lblGrade3_Click);
            // 
            // lblTT
            // 
            this.lblTT.AutoSize = true;
            this.lblTT.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTT.Location = new System.Drawing.Point(42, 227);
            this.lblTT.Name = "lblTT";
            this.lblTT.Size = new System.Drawing.Size(73, 29);
            this.lblTT.TabIndex = 19;
            this.lblTT.Text = "Total";
            // 
            // lblFinal
            // 
            this.lblFinal.AutoSize = true;
            this.lblFinal.Location = new System.Drawing.Point(195, 227);
            this.lblFinal.Name = "lblFinal";
            this.lblFinal.Size = new System.Drawing.Size(51, 20);
            this.lblFinal.TabIndex = 20;
            this.lblFinal.Text = "label2";
            this.lblFinal.Click += new System.EventHandler(this.lblFinal_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(358, 287);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(51, 20);
            this.lblStatus.TabIndex = 21;
            this.lblStatus.Text = "label1";
            this.lblStatus.Click += new System.EventHandler(this.lblStatus_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1182, 535);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblFinal);
            this.Controls.Add(this.lblTT);
            this.Controls.Add(this.lblGrade3);
            this.Controls.Add(this.lblAve);
            this.Controls.Add(this.lblGrade2);
            this.Controls.Add(this.grpGradeLevel);
            this.Controls.Add(this.lblGrade1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.nudMark3);
            this.Controls.Add(this.nudMark2);
            this.Controls.Add(this.nudMark1);
            this.Controls.Add(this.lblGrade);
            this.Controls.Add(this.lblAverage);
            this.Controls.Add(this.lblMark3);
            this.Controls.Add(this.lblMark2);
            this.Controls.Add(this.lblMark1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.nudMark1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMark2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMark3)).EndInit();
            this.grpGradeLevel.ResumeLayout(false);
            this.grpGradeLevel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMark1;
        private System.Windows.Forms.Label lblMark2;
        private System.Windows.Forms.Label lblMark3;
        private System.Windows.Forms.Label lblAverage;
        private System.Windows.Forms.Label lblGrade;
        private System.Windows.Forms.NumericUpDown nudMark1;
        private System.Windows.Forms.NumericUpDown nudMark2;
        private System.Windows.Forms.NumericUpDown nudMark3;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblGrade1;
        private System.Windows.Forms.GroupBox grpGradeLevel;
        private System.Windows.Forms.Label lblDistinction;
        private System.Windows.Forms.Label lblF;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lblC;
        private System.Windows.Forms.Label lblB;
        private System.Windows.Forms.Label lblA;
        private System.Windows.Forms.Label lblGrade2;
        private System.Windows.Forms.Label lblAve;
        private System.Windows.Forms.Label lblGrade3;
        private System.Windows.Forms.Label lblTT;
        private System.Windows.Forms.Label lblFinal;
        private System.Windows.Forms.Label lblStatus;
    }
}

