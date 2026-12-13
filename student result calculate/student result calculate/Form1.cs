using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Drawing.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace student_result_calculate
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btncalculate_Click(object sender, EventArgs e)
        {
            //creating variables
            string names;
            double programing, Database, Networking;

            //reading names

            names = txtstudentname.Text.Trim();
            if (names.Any(char.IsDigit))
            {
                MessageBox.Show("you can accept only by letter");
            }
            if(!char.IsUpper(names[0])) 
          
            //cheking validation
            if (names == "")
            {
                MessageBox.Show("please insert full name");
                return;
            }
            try
            {
                //reading other input =database

                programing = double.Parse(txtprograming.Text);
                Database = double.Parse(txtdatabase.Text);
                Networking= double.Parse(txtnetworking.Text);

                //cheking validation marks
                if (validatemarks(programing, Database, Networking)) 
                {
                    MessageBox.Show("marks waa inay udhaxeyan  ");
                    return;
                }
                double sums=sum(programing, Database, Networking);
                lbltotal.Text = sums.ToString();
                //calculate the average
                double avg=average(sums);
                lblaverage.Text = avg.ToString();
                string grades=Grades (avg);
                lblgrade.Text = grades.ToString();

      


            }
            catch
            {
                MessageBox.Show("ex.message");
                MessageBox.Show("marks waxa laga rabaa double");
            }
        }

        //creating method

        //validation method =checking (marks>0<100)
        public bool validatemarks(double p, double d, double n)
        {
            //making decion
            if (p > 0 || p < 100 || d > 0 || d > 100 ||  n> 0 || n > 100)

                   {
                return false;
            }
            return true;
        }
        //creating function using sum of marks

        public double sum(double p, double d, double n)
        {
            double sum = p +d+n;
            return sum;

        }   
        //Create function of calculate
     

        public double average(double total)
        {
            double average=total/3 ;
            return average;
        }
        //calculate the grade 
        public string Grades(double grades)
        {
            if(grades >=99)
            {
                return "A";
            }
            else if(grades >=80)
            {
                return "B";
            }
            return "fail";
        }
    }
}
