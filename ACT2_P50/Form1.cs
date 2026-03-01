using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ACT2_P50
{
    public partial class Form1 : Form
    {
        double UnitLc, UnitLb;
        public Form1()
        {
            InitializeComponent();
            double Lfee, TTfee, TMfee, CLfee, EBfee, TTnOFee;

            double.TryParse(BookletFee.Text, out EBfee);
            double.TryParse(CiscoLabFee.Text, out CLfee);
            double.TryParse(TotalMFee.Text, out TMfee);
            double.TryParse(TotalTuitionFee.Text, out TTfee);
            double.TryParse(LabFee.Text, out Lfee);

            TTnOFee = EBfee + CLfee + TMfee + TTfee + Lfee;
            TotalAll.Text = TTnOFee.ToString();

            //bottome half


            TotalTuitionFee2.Text = TTfee.ToString();
            TotalMFee2.Text = TMfee.ToString();
            ComLabFee.Text = Lfee.ToString();
            CiscoLabFee2.Text = CLfee.ToString();
            BookFee.Text = EBfee.ToString();
            TotalOtherFee.Text = TotalMFee2.Text + ComLabFee.Text + CiscoLabFee2.Text;
            Totalunits.Text = Unit_Lex.Text + Unit_Lab.Text + CredUnit.Text;
            TotalTnF.Text = TotalOtherFee.Text + TotalTuitionFee2.Text + TotalMFee2.Text;

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Reset_Click(object sender, EventArgs e)
        {
            BookletFee.Clear();
            CiscoLabFee.Clear();
            TotalMFee.Clear();
            TotalTuitionFee.Clear();
            LabFee.Clear();
            TotalAll.Clear();

            TotalTuitionFee2.Clear();
            TotalMFee2.Clear();
            ComLabFee.Clear();
            CiscoLabFee2.Clear();
            BookFee.Clear();
            TotalOtherFee.Clear();
            Totalunits.Clear();
            Unit_Lex.Clear();
            Unit_Lab.Clear();
            TotalTnF.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog findDialog = new OpenFileDialog())
            {
                findDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

                DialogResult result = findDialog.ShowDialog();
                if (result == DialogResult.OK)
                {
                    pictureBox1.Image = Image.FromFile(findDialog.FileName);
                }
            }
        }

        private void Submit_Click(object sender, EventArgs e)
        {
            double Cnumber, Ccode, Cdesc, Tme, Dy,Cred;

            double.TryParse(Course_Number.Text, out Cnumber);
            double.TryParse(Course_Code.Text, out Ccode);
            double.TryParse(Course_Dec.Text, out Cdesc);
            double.TryParse(CredUnit.Text, out Cred);
            double.TryParse(Unit_Lex.Text, out UnitLc);
            double.TryParse(Unit_Lab.Text, out UnitLb);
            double.TryParse(Ti.Text, out Tme);
            double.TryParse(Da.Text, out Dy);

            listBox1.Items.Add(Cnumber);
            listBox2.Items.Add(Ccode);
            listBox3.Items.Add(Cdesc);
            listBox4.Items.Add(UnitLc);
            listBox5.Items.Add(UnitLb);
            listBox6.Items.Add(Cred);
            listBox7.Items.Add(Tme);
            listBox8.Items.Add(Dy);






        }
    }
}
