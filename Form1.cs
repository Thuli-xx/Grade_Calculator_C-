using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROJECT_1_Grade_Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            
            nudMark1.ValueChanged += CalculateGrades;
            nudMark2.ValueChanged += CalculateGrades;
            nudMark3.ValueChanged += CalculateGrades;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lblT_Click(object sender, EventArgs e)
        {
            int Total;
            Total = Convert.ToInt32(lblFinal.Text);
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            int Total = 0;
            double Average = 0.00;


            int Mark1 = Convert.ToInt32(nudMark1.Value);
            int Mark2 = Convert.ToInt32(nudMark2.Value);
            int Mark3 = Convert.ToInt32(nudMark3.Value);


            Total = Mark1 + Mark2 + Mark3;
            Average = Total / 3;

            GradeLevels studentGrades = new GradeLevels(Mark1, Mark2, Mark3);

            lblFinal.Text = Total.ToString("0");
            lblAve.Text = Average.ToString("0.00");



            lblGrade1.Text = studentGrades.DetermineGrade();
            lblGrade2.Text = studentGrades.DetermineGradeL();
            lblGrade3.Text = studentGrades.DetermineGradeLevels();

            lblStatus.Text = studentGrades.DetermineResults();



        }

        private void lblAve_Click(object sender, EventArgs e)
        {
            double Average;
            Average = Convert.ToDouble(lblAve.Text);
        }

        private void lblGrade1_Click(object sender, EventArgs e)
        {
            string Grade1;
            Grade1 = Convert.ToString(lblGrade1.Text);
        }

        private void lblGrade2_Click(object sender, EventArgs e)
        {
            string Grade2;
            Grade2 = Convert.ToString(lblGrade2.Text);
        }

        private void lblGrade3_Click(object sender, EventArgs e)
        {
            string Grade3;
            Grade3 = Convert.ToString(lblGrade3.Text);
        }

        private void lblFinal_Click(object sender, EventArgs e)
        {
            int Total;
            Total = Convert.ToInt32(lblFinal.Text);
        }

        private void lblStatus_Click(object sender, EventArgs e)
        {
            string status;
            status = Convert.ToString(lblStatus.Text);
        }
    }
}

