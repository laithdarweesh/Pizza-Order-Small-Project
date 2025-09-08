using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PiTza
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }

        void UpdateSize()
        {
            UpdateTotalPrice();

            if(rbSmall.Checked)
            {
                lblSize.Text = "Small";
                return;
            }

            if(rbMedium.Checked)
            {
                lblSize.Text = "Medium";
                return;
            }

            if(rbLarge.Checked)
            {
                lblSize.Text = "Large";
                return;
            }
        }

        void UpdateCrustType()
        {
            UpdateTotalPrice();

            if(rbThinCrust.Checked)
            {
                lblCrustType.Text = "Thin Crust";
                return;
            }

            if(rbThickCrust.Checked)
            {
                lblCrustType.Text = "Thick Crust";
                return;
            }
        }

        void UpdateToppings()
        {
            UpdateTotalPrice();
            string Toppings = "";

            if(chkExtraCheese.Checked)
            {
                Toppings += "Extra Cheese";
            }

            if(chkMushrooms.Checked)
            {
                Toppings += ", Mushrooms";
            }

            if(chkTomatoes.Checked)
            {
                Toppings += ", Tomatoes";
            }

            if(chkOnion.Checked)
            {
                Toppings += ", Onion";
            }

            if(chkOlives.Checked)
            {
                Toppings += ", Olives";
            }

            if(chkGreenPappers.Checked)
            {
                Toppings += ", Green Papperes";
            }

            if(Toppings.StartsWith(","))
            {
                Toppings.Substring(1, Toppings.Length - 1).Trim();
            }

            if (Toppings == "")
            {
                lblToppings.Text = "No Toppings";
            }

            lblToppings.Text = Toppings;
        }

        void UpdateWhereToEate()
        {
            UpdateTotalPrice();

            if(rbEateIn.Checked)
            {
                lblWhereToEate.Text = "Eate In";
                return;
            }

            if(rbTakeOut.Checked)
            {
                lblWhereToEate.Text = "Take Out";
                return;
            }
        }

        void UpdateOrderSummary()
        {
            rbMedium.Checked = true;
            rbThinCrust.Checked = true;
            rbEateIn.Checked = true;


            /*UpdateSize();
            UpdateToppings();
            UpdateCrustType();
            UpdateWhereToEate();
            UpdateTotalPrice();*/
        }

        void ResetForm()
        {
            //reset groub
            gbSize.Enabled = true;
            gbCrustType.Enabled = true;
            gbToppings.Enabled = true;
            gbWhereToEate.Enabled = true;

            //reset size
            rbMedium.Checked = true;

            //reset crust type
            rbThinCrust.Checked = true;

            //reset where to eate
            rbEateIn.Checked = true;

            //reset Order Button
            btnOrderPizza.Enabled = true;

            // reset Toppings
            chkExtraCheese.Checked = false;
            chkMushrooms.Checked = false;
            chkTomatoes.Checked = false;
            chkOnion.Checked = false;
            chkOlives.Checked = false;
            chkGreenPappers.Checked = false;
        }

        float GetSelectedSizePrice()
        {
            if(rbSmall.Checked)
            {
                return Convert.ToSingle(rbSmall.Tag);
            }

            else if(rbMedium.Checked)
            {
                return Convert.ToSingle(rbMedium.Tag);
            }

            else
            {
                return Convert.ToSingle(rbLarge.Tag);
            }
        }

        float GetSelectedCrustType()
        {
            if (rbThinCrust.Checked)
                return Convert.ToSingle(rbThinCrust.Tag);

            else
                return Convert.ToSingle(rbThickCrust.Tag);
        }

        float CalculateToppingsTotalPrice()
        {
            float ToppingsTotalPrice = 0;

            if (chkExtraCheese.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chkExtraCheese.Tag);

            if (chkMushrooms.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chkMushrooms.Tag);

            if (chkTomatoes.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chkTomatoes.Tag);

            if (chkOnion.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chkOnion.Tag);
            
            if (chkOlives.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chkOlives.Tag);

            if (chkGreenPappers.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chkGreenPappers.Tag);

            return ToppingsTotalPrice;
        }

        float CalculateTotalPrice()
        {
            return GetSelectedSizePrice() + CalculateToppingsTotalPrice() + GetSelectedCrustType();
        }

        void UpdateTotalPrice()
        {
            lblTotalPrice.Text = "$" + CalculateTotalPrice().ToString();
        }

        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbMedium_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbLarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrustType();
        }

        private void rbThickCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrustType();
        }

        private void chkExtraCheese_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkGreenPappers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void rbEateIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEate();
        }

        private void rbTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEate();
        }

        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Confirm Order", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                MessageBox.Show("Order Placed Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                gbSize.Enabled = false;
                gbCrustType.Enabled = false;
                gbToppings.Enabled = false;
                gbWhereToEate.Enabled = false;
                btnOrderPizza.Enabled = false;
            }
            else
            {
                MessageBox.Show("Update your Order", "Update", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }
    }
}
