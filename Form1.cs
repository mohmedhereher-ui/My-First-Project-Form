using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MakeYourPizza
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        float GetSizePrice()
        {
            if (rbSmallSize.Checked)
            {
                return Convert.ToSingle(rbSmallSize.Tag);
            }
            else if (rbMediumSize.Checked)
            {
                return Convert.ToSingle(rbMediumSize.Tag);
            }
            else
            {
                return Convert.ToSingle(rbLargeSize.Tag);
            }
        }

        float GetCrustPrice()
        {
            if (rbThinCrust.Checked)
            {
                return Convert.ToSingle(rbThinCrust.Tag);
            }
            else if (rbThinkCrust.Checked)
            {
                return Convert.ToSingle(rbThinkCrust.Tag);
            }
            else
            {
                return 0;
            }
        }

        float GetToppingPrice()
        {
            float Total = 0f;
            if (chbExtraCheese.Checked)
            {
                Total += Convert.ToSingle(chbExtraCheese.Tag);
            }
            if (chbOnion.Checked)
            {
                Total += Convert.ToSingle(chbOnion.Tag);
            }
            if (chbMashroms.Checked)
            {
                Total += Convert.ToSingle(chbMashroms.Tag);
            }
            if (chbOlives.Checked)
            {
                Total += Convert.ToSingle(chbOlives.Tag);
            }
            if (chbTomatoes.Checked)
            {
                Total += Convert.ToSingle(chbTomatoes.Tag);
            }
            if (chbGreenPapers.Checked)
            {
                Total += Convert.ToSingle(chbGreenPapers.Tag);
            }
            return Total;
        }

        float GetTotalPrice()
        {
            return GetToppingPrice() + GetCrustPrice() + GetSizePrice();
        }
        //-----------------------------//
        void UpateSize()
        {
            lblPrice.Text = Convert.ToString(GetTotalPrice()) + "$";
            if (rbSmallSize.Checked)
            {
                lblRealSize.Text = "Small";
            }
            else if (rbMediumSize.Checked)
            {
                lblRealSize.Text = "Medium";
            }
            else
            {
                lblRealSize.Text = "Large";
            }
        }

        void UpdateCrust()
        {
            lblPrice.Text = Convert.ToString(GetTotalPrice()) + "$";
            if (rbThinCrust.Checked)
            {
                lblRealCrustType.Text = "Thin Crust";
            }
            else if (rbThinkCrust.Checked)
            {
                lblRealCrustType.Text = "Think Crust";
            }
        }

        void UpdateToEat()
        {
            if (rbEatIn.Checked)
            {
                lblRealWhereToEat.Text = "Eat In";
            }
            else if (rbTakeOut.Checked)
            {
                lblRealWhereToEat.Text = "Take Out";
            }
        }
        //-----------------------------//

        void UpdateTopping()
        {
            lblPrice.Text = Convert.ToString(GetTotalPrice()) + "$";
            string sTopping = "";
            if (chbExtraCheese.Checked)
            {
                sTopping += "Extra Chease";
            }
            if (chbOnion.Checked)
            {
                sTopping += ", Onion";
            }
            if (chbMashroms.Checked)
            {
                sTopping += ", Mashroms";
            }
            if (chbOlives.Checked)
            {
                sTopping += ", Olives";
            }
            if (chbTomatoes.Checked)
            {
                sTopping += ", Tomatoes";
            }
            if (chbGreenPapers.Checked)
            {
                sTopping += ", Green Paper";
            }
            if (sTopping.StartsWith(","))
            {
                lblRealTopping.Text= sTopping.Substring(1, sTopping.Length - 1).Trim();
                return;
            }
            if (sTopping == "")
            {
                lblRealTopping.Text = "No Topping";
                return;
            }
            lblRealTopping.Text = sTopping;
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToEat();
        }

        private void btnResetForm_Click(object sender, EventArgs e)
        {
            btnResetForm.Enabled = false;
            btnorderPizza.Enabled = true;
            gbTopping.Enabled = true;
            gbWhereToEat.Enabled = true;
            gbCrustType.Enabled = true;
            GrbSize.Enabled = true;
            lblRealTopping.Text = "No Topping";
            rbMediumSize.Checked = true;
            rbThinCrust.Checked = true;
            rbTakeOut.Checked = true;
            chbExtraCheese.Checked = false;
            chbOnion.Checked = false;
            chbMashroms.Checked = false;
            chbOlives.Checked = false;
            chbTomatoes.Checked = false;
            chbGreenPapers.Checked = false;
        }
        
        private void btnorderPizza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm Order","Order Pizza",MessageBoxButtons.OKCancel,MessageBoxIcon.Question,MessageBoxDefaultButton.Button1)==DialogResult.OK)
            {
                btnResetForm.Enabled = true;
                btnorderPizza.Enabled = false;
                gbTopping.Enabled = false;
                gbWhereToEat.Enabled = false;
                gbCrustType.Enabled = false;
                GrbSize.Enabled = false;
               
            }
        }

        private void rbSmallSize_CheckedChanged(object sender, EventArgs e)
        {
            UpateSize();
        }

        private void rbMediumSize_CheckedChanged(object sender, EventArgs e)
        {
            UpateSize();
        }

        private void rbLargeSize_CheckedChanged(object sender, EventArgs e)
        {
            UpateSize();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void rbThinkCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void rbTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToEat();
        }

        private void chbExtraCheese_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTopping();
        }

        private void chbOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTopping();
        }

        private void chbMashroms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTopping();
        }

        private void chbOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTopping();
        }

        private void chbTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTopping();
        }

        private void chbGreenPapers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTopping();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateTopping();
            UpateSize();
            UpdateToEat();
            UpdateCrust();
        }
    }
}
