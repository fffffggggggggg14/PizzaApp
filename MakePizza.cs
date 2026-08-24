using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PizzaApp
{
    public partial class MakePizza : Form
    {
        public MakePizza()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ResetForm();
        }


        private void UpdateSize() {
            if (RadioButtonSmall.Checked)
            {
                LabelValueSize.Text = "Small";
            }
            else if (RadioButtonMeduim.Checked)
            {
                LabelValueSize.Text = "Meduim";
            }
            else if (RadioButtonLarg.Checked)
            {
                LabelValueSize.Text = "Larg";
            }
        }

        private void UpdateCrustType() {
            if (RadioButtonThinCrust.Checked) {
                LabelValueCrustType.Text = "Thin Crust";
            }
            else if (RradioButtonThinkCrust.Checked) {
                LabelValueCrustType.Text = "Think Crust";
            }
        }
        private void UpdateWhereToEat() {

            if (RadioButtonEatIn.Checked) {
                LabelValueWhereToEat.Text = "Eat In";
            }
            else if (RadioButtonTakeOut.Checked) {
                LabelValueWhereToEat.Text = "Take Out";
            }
        }

        private string FormatTextWithLineBreak(string text, char separator, int breakAtIndex, string comma = ", ") {
            string strResult = "";
            text = text.Substring(0, text.Length - 1);
            string[] arrStr = text.Split(separator);

            for (int i = 0; i < arrStr.Length; i++) {
                if (i == breakAtIndex)
                {
                    strResult += "\n";
                }
                strResult += arrStr[i];
                if (i != arrStr.Length - 1) {
                    strResult += comma;
                }

            }

            return strResult;
        }

        private void UpdateToppings() {
            string strToppings = "";

            if (CheckBoxExtraChees.Checked) {
                strToppings += "Extra Chees,";
            }
            if (CheckBoxMushrooms.Checked) {
                strToppings += "Mushrooms,";
            }
            if (CheckBoxTomatoes.Checked)
            {
                strToppings += "Tomatoes,";
            }
            if (CheckBoxOnion.Checked)
            {
                strToppings += "Onion,";
            }
            if (CheckBoxOlives.Checked)
            {
                strToppings += "Olives,";
            }
            if (CheckBoxGreanPeppers.Checked)
            {
                strToppings += "Grean Peppers,";
            }

            if (strToppings == "") {
                LabelValueToppings.Text = "No Toppings";
            }
            else { 
                LabelValueToppings.Text = FormatTextWithLineBreak(strToppings, ',', 3, " - ");
            }
        }

        private float UpdatePriceSize() {
            // Size
            if (RadioButtonSmall.Checked)
            {
                return Convert.ToSingle(RadioButtonSmall.Tag);
            }
            else if (RadioButtonMeduim.Checked)
            {
                return Convert.ToSingle(RadioButtonMeduim.Tag);
            }
            else if (RadioButtonLarg.Checked)
            {
                return Convert.ToSingle(RadioButtonLarg.Tag);
            }

            return 0;
        }

        private float UpdatePriceCrustType() {
            // Crust Type
            if (RadioButtonThinCrust.Checked)
            {
                return Convert.ToSingle(RadioButtonThinCrust.Tag);
            }
            else if (RradioButtonThinkCrust.Checked)
            {
                return Convert.ToSingle(RradioButtonThinkCrust.Tag);
            }

            return 0;

        }

        private float UpdatePriceWhereToEat() {
            // Where To Eat
            if (RadioButtonEatIn.Checked)
            {
                return Convert.ToSingle(RadioButtonEatIn.Tag);
            }
            else if (RadioButtonTakeOut.Checked)
            {
                return Convert.ToSingle(RadioButtonTakeOut.Tag);
            }

            return 0;
        }

        private float UpdatePriceToppings() {
            float TotalPriceTopping = 0;

            // Toppings
            if (CheckBoxExtraChees.Checked)
            {
                TotalPriceTopping += Convert.ToSingle(CheckBoxExtraChees.Tag);
            }
            if (CheckBoxMushrooms.Checked)
            {
                TotalPriceTopping += Convert.ToSingle(CheckBoxMushrooms.Tag);
            }
            if (CheckBoxTomatoes.Checked)
            {
                TotalPriceTopping += Convert.ToSingle(CheckBoxTomatoes.Tag);
            }
            if (CheckBoxOnion.Checked)
            {
                TotalPriceTopping += Convert.ToSingle(CheckBoxOnion.Tag);
            }
            if (CheckBoxOlives.Checked)
            {
                TotalPriceTopping += Convert.ToSingle(CheckBoxOlives.Tag);
            }
            if (CheckBoxGreanPeppers.Checked)
            {
                TotalPriceTopping += Convert.ToSingle(CheckBoxGreanPeppers.Tag);
            }

            return TotalPriceTopping;

        }

        private float CalculatingTheTotalPrice() {
            return (UpdatePriceSize() + UpdatePriceCrustType() + UpdatePriceWhereToEat() + UpdatePriceToppings()) * Convert.ToSingle(NumericUpDownNumber.Value);
        }


        private void UpdateTotalprice() {
            LabelValueTotalPrice.Text = "$" + CalculatingTheTotalPrice();
        }
        
        private void NumericUpDownNumber_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotalprice();
        }

        private void RadioButtonSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
            UpdateTotalprice();
        }

        private void RadioButtonMeduim_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
            UpdateTotalprice();
        }

        private void RadioButtonLarg_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
            UpdateTotalprice();
        }

        private void RadioButtonThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrustType();
            UpdateTotalprice();
        }

        private void RradioButtonThinkCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrustType();
            UpdateTotalprice();
        }

        private void RadioButtonEatIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
            UpdateTotalprice();
        }

        private void RadioButtonTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
            UpdateTotalprice();
        }

        private void CheckBoxExtraChees_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
            UpdateTotalprice();
        }

        private void CheckBoxMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
            UpdateTotalprice();
        }

        private void CheckBoxTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
            UpdateTotalprice();
        }

        private void CheckBoxOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
            UpdateTotalprice();
        }

        private void CheckBoxOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
            UpdateTotalprice();
        }

        private void CheckBoxGreanPeppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
            UpdateTotalprice();
        }

        private void FreezeForm() {
            GroupBoxSize.Enabled = false;
            GroupBoxCrustType.Enabled = false;
            GroupBoxToppings.Enabled = false;
            GroupBoxWhereToEat.Enabled = false;
            ButtonOrderPizza.Enabled = false;
            LabelNumber.Enabled = false;
            NumericUpDownNumber.Enabled = false;
            ButtonEditForm.Enabled = true;
        }
        private void ButtonOrderPizza_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Confirm Order", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
            if (result == DialogResult.OK) {
                MessageBox.Show("Order Placed Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                FreezeForm();
            }
        }

        private void ButtonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ResetSize() {
            // ResetSize
            RadioButtonSmall.Checked = true;
            UpdateSize();
            UpdateTotalprice();
        }

        private void ResetTypeCrust() {
            RadioButtonThinCrust.Checked = true;
            UpdateCrustType();
            UpdateTotalprice();
        }

        private void ResetWhereToEat() {
            RadioButtonEatIn.Checked = true;
            UpdateWhereToEat();
            UpdateTotalprice();
        }

        private void ResetToppings() {
            CheckBoxExtraChees.Checked = false;
            CheckBoxMushrooms.Checked = false;
            CheckBoxTomatoes.Checked = false;
            CheckBoxOnion.Checked = false;
            CheckBoxOlives.Checked = false;
            CheckBoxGreanPeppers.Checked = false;

            UpdateToppings();
            UpdateTotalprice();

            LabelValueToppings.Text = "No Toppings";

        }

        private void EditForm() {
            GroupBoxSize.Enabled = true;
            GroupBoxCrustType.Enabled = true;
            GroupBoxToppings.Enabled = true;
            GroupBoxWhereToEat.Enabled = true;
            ButtonOrderPizza.Enabled = true;
            LabelNumber.Enabled = true;
            NumericUpDownNumber.Enabled = true;
            ButtonEditForm.Enabled = false;

        }

        private void ButtonEditForm_Click(object sender, EventArgs e)
        {
            EditForm();
        }

        private void ResetNumericUpDownNumber() {
            NumericUpDownNumber.Value = 1;
        }
        private void ResetForm(){
            ResetSize();
            ResetTypeCrust();
            ResetWhereToEat();
            ResetToppings();
            ResetNumericUpDownNumber();
        }
        private void ButtonResetForm_Click(object sender, EventArgs e)
        {
            EditForm();
            ResetForm();
        }


    }
}






// fffggggg