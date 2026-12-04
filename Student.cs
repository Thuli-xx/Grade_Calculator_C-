using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROJECT_1_Grade_Calculator
{
    internal class Student
    {
        //Data Members
        private int mMark1;
        private int mMark2;
        private int mMark3;
        private int mTotal;
        private double mAverage;

        public Student()
        {
            mMark1 = 0;
            mMark2 = 0;
            mMark3 = 0;
            mTotal = 0;
            mAverage = 0.00;
        }
        //Constructors
        public Student(int mark1, int mark2, int mark3, int total, double average)
        {

            mMark1 = mark1;
            mMark2 = mark2;
            mMark3 = mark3;
            mTotal = total;
            mAverage = average;

        }

        

        // Properties
        public int Mark1
        {
            get { return mMark1; }
            set { mMark1 = value; }
        }

        public int Mark2
        {
            get { return mMark2; }
            set { mMark2 = value; }
        }

        public int Mark3
        {
            get { return mMark3; }
            set { mMark3 = value; }
        }


        public int Total
        {
            get { return mMark1 + mMark2 + mMark3; }
        }


        public double Average
        {
            get { return Total / 3; }
        }

        //Method to state whether its a pass or fail or pass with distinction
        public string DetermineResults()
        {
            if (mAverage >= 50)
            {
                return "Pass"
                
            }

            if (mAverage >= 75)
            {
                return "Pass with distiction";

            }

            else
            {
                return "Fail";
            }
        }






    }
     
     

}


 