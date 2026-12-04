using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROJECT_1_Grade_Calculator
{
    internal class GradeLevels
    {
        

            // Data Members
            private string mGrade1;
            private string mGrade2;
            private string mGrade3;

            private int mMark1;
            private int mMark2;
            private int mMark3;

            private int mTotal;
            private double mAverage;

            // Default Constructor
            public GradeLevels()
            {
                mGrade1 = "";
                mGrade2 = "";
                mGrade3 = "";

                mMark1 = 0;
                mMark2 = 0;
                mMark3 = 0;

                mTotal = 0;
                mAverage = 0.00;
            }

            // Three-Parameter Constructor
            public GradeLevels(int mark1, int mark2, int mark3)
            {
                mGrade1 = "";
                mGrade2 = "";
                mGrade3 = "";

                mMark1 = mark1;
                mMark2 = mark2;
                mMark3 = mark3;

                mTotal = mark1 + mark2 + mark3;
                mAverage = mTotal / 3.0;
            }

            // Eight-Parameter Constructor
            public GradeLevels(string grade1, string grade2,
                string grade3, int mark1, int mark2,
                int mark3, int total, double average)
            {
                mGrade1 = grade1;
                mGrade2 = grade2;
                mGrade3 = grade3;

                mMark1 = mark1;
                mMark2 = mark2;
                mMark3 = mark3;

                mTotal = total;
                mAverage = average;
            }

            // Properties
            public string Grade1
            {
                get { return mGrade1; }
                set { mGrade1 = value; }
            }

            public string Grade2
            {
                get { return mGrade2; }
                set { mGrade2 = value; }
            }

            public string Grade3
            {
                get { return mGrade3; }
                set { mGrade3 = value; }
            }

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
                get
                {
                    mTotal = mMark1 + mMark2 + mMark3;
                    return mTotal;
                }
            }

            public double Average
            {
                get
                {
                    mAverage = Total / 3.0;
                    return mAverage;
                }
            }

            // Determine Grade 1
            public string DetermineGrade()
            {
                if (mMark1 >= 80)
                    return "A";
                else if (mMark1 >= 70)
                    return "B";
                else if (mMark1 >= 60)
                    return "C";
                else if (mMark1 >= 50)
                    return "D";
                else
                    return "F";
            }

            // Determine Grade 2
            public string DetermineGradeL()
            {
                if (mMark2 >= 80)
                    return "A";
                else if (mMark2 >= 70)
                    return "B";
                else if (mMark2 >= 60)
                    return "C";
                else if (mMark2 >= 50)
                    return "D";
                else
                    return "F";
            }

            // Determine Grade 3
            public string DetermineGradeLevels()
            {
                if (mMark3 >= 80)
                    return "A";
                else if (mMark3 >= 70)
                    return "B";
                else if (mMark3 >= 60)
                    return "C";
                else if (mMark3 >= 50)
                    return "D";
                else
                    return "F";
            }

            // Determine Overall Results
            public string DetermineResults()
            {
                if (Average >= 75)
                {
                    return "Pass with distinction";
                }
                else if (Average >= 50)
                {
                    return "Pass";
                }
                else
                {
                    return "Fail";
                }
            }
        }
    }

