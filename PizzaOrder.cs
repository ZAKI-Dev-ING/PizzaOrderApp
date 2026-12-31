using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace PizzaOrderApp
{
    
    public partial class PizzaOrder : Form
    {
       
        public PizzaOrder()
        {
            InitializeComponent();
        }

       
        float GetPrice_Size()
        {
           
            if (L.Checked)
            {
                return Convert.ToSingle (L.Tag);
            }
            if (Xl.Checked)
            {
                return Convert.ToSingle(Xl.Tag);
           

            }
            if (XXL.Checked)
            {
                return Convert.ToSingle(XXL.Tag);
            }
            return Convert.ToSingle(L.Tag);

        }

        float GetPrice_CrustType()
        {
            if (RadThinCrust.Checked)
            {
                return Convert.ToSingle(RadThinCrust.Tag);
            }
            if (RadThickCrust.Checked)
            {
                return Convert.ToSingle(RadThickCrust.Tag);
            }

            return Convert.ToSingle(RadThinCrust.Tag);

        }

        float GetPrice_Toppings()
        {
            float price = 0;
            if (ChkExtraChees.Checked)
            {
                price+= Convert.ToSingle(ChkExtraChees.Tag);
            }
            if (ChkBoise.Checked)
            {
                price += Convert.ToSingle(ChkBoise.Tag);
            }
            if (ChkGratine.Checked)
            {
                price += Convert.ToSingle(ChkGratine.Tag);
            }
            if (ChkTomatose.Checked)
            {
                price += Convert.ToSingle(ChkTomatose.Tag);
            }
            if (ChkOlives.Checked)
            {
                price += Convert.ToSingle(ChkOlives.Tag);
            }
            if (ChkGreenPeppers.Checked)
            {
                price += Convert.ToSingle(ChkGreenPeppers.Tag);
            }

            return price;


        }

        float GetNumberAmount()
        {
           
            return (float)numericUpDown1.Value;
        }
        float CalculatePrice()
        {
            return GetPrice_Size() + GetPrice_CrustType() + GetPrice_Toppings();
        }
            
        void UpdateTotalPrice()
        {
            lbPrice.Text="$"+CalculatePrice()* GetNumberAmount();
        }
        void UpdateSize()
        {
            UpdateTotalPrice();
            if (L.Checked)
            {
                lbSize.Text = "L";
            }
            if (Xl.Checked)
            {
                lbSize.Text = "XL";

            }
            if (XXL.Checked)
            {
                lbSize.Text = "XXL";
            }
        }
        void UpdateCrustType()
        {
            UpdateTotalPrice();
            if(RadThinCrust.Checked)
            {
                lbCrustType.Text = "Thin Crust";
            }
            else
            {
                lbCrustType.Text = "Thick Crust";
            }

        }

      
        void UpdateToppings()
        {
            UpdateTotalPrice();
            string Text = "";
            if (ChkExtraChees.Checked)
            {
                Text += "ExtraChees";
            }
            if (ChkBoise.Checked)
            {
                Text += ",Boisè";
            }
            if (ChkGratine.Checked)
            {
                Text += ",Gratinè";
            }
            if (ChkTomatose.Checked)
            {
                Text += ",Tomatose";
            }
            if (ChkOlives.Checked)
            {
                Text += ",Olives";
            }
            if (ChkGreenPeppers.Checked)
            {
                Text += ",GreenPeppers";
            }
            if (Text.StartsWith(","))
            {
                Text = Text.Substring(1, Text.Length - 1).Trim();
            }
            if (Text=="")
            {
                Text = "No Toppings";
               
            }
            lbToppings.Text = Text;





        }

        void UpdateWhereToEat()
        {
            if(RadEatIn.Checked)
            {
                lbWhereToEat.Text = "Eat In";
            }
            else
            {
                lbWhereToEat.Text = "Take Out";
            }
        }

        private void ButOrderPizza_Click(object sender, EventArgs e)
        {
           if (MessageBox.Show("Confirm Order ", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) == DialogResult.OK)
            {
                MessageBox.Show("Order Placed Successfully", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                GrpCrustType.Enabled = false;
                GrpToppings.Enabled = false;
                GrpWhereToEat.Enabled = false;
                GrpSize.Enabled = false;
            }
        }

        private void L_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void Xl_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void XXL_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void RadThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrustType();
        }

        private void RadThickCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrustType();
        }

        private void ChkExtraChees_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void ChkGratine_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void ChkTomatose_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void ChkBoise_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void ChkOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void ChkGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void RadEatIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void RadTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }
        private void ResetRadioButtons(GroupBox groupBox)
        {
            foreach (Control control in groupBox.Controls)
            {
                if (control is RadioButton radioButton)
                {
                    radioButton.Checked = false;
                }
            }
        }
        private void ResetCheckBoxes(GroupBox groupBox)
        {
            foreach (Control control in groupBox.Controls)
            {
                if (control is CheckBox checkBox)
                {
                    checkBox.Checked = false;
                }
            }
        }
        private void ButResetForm_Click(object sender, EventArgs e)
        {
            GroupBox[] radioGroups = { GrpSize, GrpCrustType, GrpWhereToEat };
            GrpCrustType.Enabled = true;
            GrpToppings.Enabled = true;
            GrpWhereToEat.Enabled = true;
            GrpSize.Enabled = true;
            foreach (GroupBox groupBox in radioGroups)
            {
                groupBox.Enabled = true;
                ResetRadioButtons(groupBox);
            }
            GrpToppings.Enabled = true;
            ResetCheckBoxes(GrpToppings);
            numericUpDown1.Value = 1;
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotalPrice();
        }
    }
}
