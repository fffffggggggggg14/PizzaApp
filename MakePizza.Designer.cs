namespace PizzaApp
{
    partial class MakePizza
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MakePizza));
            this.GroupBoxSize = new System.Windows.Forms.GroupBox();
            this.RadioButtonSmall = new System.Windows.Forms.RadioButton();
            this.RadioButtonLarg = new System.Windows.Forms.RadioButton();
            this.RadioButtonMeduim = new System.Windows.Forms.RadioButton();
            this.GroupBoxCrustType = new System.Windows.Forms.GroupBox();
            this.RadioButtonThinCrust = new System.Windows.Forms.RadioButton();
            this.RradioButtonThinkCrust = new System.Windows.Forms.RadioButton();
            this.GroupBoxToppings = new System.Windows.Forms.GroupBox();
            this.CheckBoxGreanPeppers = new System.Windows.Forms.CheckBox();
            this.CheckBoxExtraChees = new System.Windows.Forms.CheckBox();
            this.CheckBoxOlives = new System.Windows.Forms.CheckBox();
            this.CheckBoxMushrooms = new System.Windows.Forms.CheckBox();
            this.CheckBoxOnion = new System.Windows.Forms.CheckBox();
            this.CheckBoxTomatoes = new System.Windows.Forms.CheckBox();
            this.GroupBoxWhereToEat = new System.Windows.Forms.GroupBox();
            this.RadioButtonEatIn = new System.Windows.Forms.RadioButton();
            this.RadioButtonTakeOut = new System.Windows.Forms.RadioButton();
            this.labelTitle = new System.Windows.Forms.Label();
            this.GroupBoxOrderSummary = new System.Windows.Forms.GroupBox();
            this.LabelValueToppings = new System.Windows.Forms.Label();
            this.LabelValueTotalPrice = new System.Windows.Forms.Label();
            this.LabelTotalPrice = new System.Windows.Forms.Label();
            this.LabelValueWhereToEat = new System.Windows.Forms.Label();
            this.LabelWhereToEat = new System.Windows.Forms.Label();
            this.LabelValueCrustType = new System.Windows.Forms.Label();
            this.LabelCrustType = new System.Windows.Forms.Label();
            this.LabelToppings = new System.Windows.Forms.Label();
            this.LabelValueSize = new System.Windows.Forms.Label();
            this.LabelSize = new System.Windows.Forms.Label();
            this.ButtonEditForm = new System.Windows.Forms.Button();
            this.ButtonOrderPizza = new System.Windows.Forms.Button();
            this.ButtonClose = new System.Windows.Forms.Button();
            this.ButtonResetForm = new System.Windows.Forms.Button();
            this.NumericUpDownNumber = new System.Windows.Forms.NumericUpDown();
            this.LabelNumber = new System.Windows.Forms.Label();
            this.GroupBoxSize.SuspendLayout();
            this.GroupBoxCrustType.SuspendLayout();
            this.GroupBoxToppings.SuspendLayout();
            this.GroupBoxWhereToEat.SuspendLayout();
            this.GroupBoxOrderSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumericUpDownNumber)).BeginInit();
            this.SuspendLayout();
            // 
            // GroupBoxSize
            // 
            this.GroupBoxSize.Controls.Add(this.RadioButtonSmall);
            this.GroupBoxSize.Controls.Add(this.RadioButtonLarg);
            this.GroupBoxSize.Controls.Add(this.RadioButtonMeduim);
            this.GroupBoxSize.Font = new System.Drawing.Font("Snap ITC", 15F);
            this.GroupBoxSize.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.GroupBoxSize.Location = new System.Drawing.Point(26, 173);
            this.GroupBoxSize.Name = "GroupBoxSize";
            this.GroupBoxSize.Size = new System.Drawing.Size(136, 166);
            this.GroupBoxSize.TabIndex = 0;
            this.GroupBoxSize.TabStop = false;
            this.GroupBoxSize.Text = "Size";
            // 
            // RadioButtonSmall
            // 
            this.RadioButtonSmall.AutoSize = true;
            this.RadioButtonSmall.Checked = true;
            this.RadioButtonSmall.Font = new System.Drawing.Font("Snap ITC", 10F);
            this.RadioButtonSmall.ForeColor = System.Drawing.SystemColors.ControlText;
            this.RadioButtonSmall.Location = new System.Drawing.Point(25, 28);
            this.RadioButtonSmall.Name = "RadioButtonSmall";
            this.RadioButtonSmall.Size = new System.Drawing.Size(69, 22);
            this.RadioButtonSmall.TabIndex = 1;
            this.RadioButtonSmall.TabStop = true;
            this.RadioButtonSmall.Tag = "20";
            this.RadioButtonSmall.Text = "Small";
            this.RadioButtonSmall.UseVisualStyleBackColor = true;
            this.RadioButtonSmall.CheckedChanged += new System.EventHandler(this.RadioButtonSmall_CheckedChanged);
            // 
            // RadioButtonLarg
            // 
            this.RadioButtonLarg.AutoSize = true;
            this.RadioButtonLarg.Font = new System.Drawing.Font("Snap ITC", 10F);
            this.RadioButtonLarg.ForeColor = System.Drawing.SystemColors.ControlText;
            this.RadioButtonLarg.Location = new System.Drawing.Point(25, 116);
            this.RadioButtonLarg.Name = "RadioButtonLarg";
            this.RadioButtonLarg.Size = new System.Drawing.Size(62, 22);
            this.RadioButtonLarg.TabIndex = 3;
            this.RadioButtonLarg.Tag = "40";
            this.RadioButtonLarg.Text = "Larg";
            this.RadioButtonLarg.UseVisualStyleBackColor = true;
            this.RadioButtonLarg.CheckedChanged += new System.EventHandler(this.RadioButtonLarg_CheckedChanged);
            // 
            // RadioButtonMeduim
            // 
            this.RadioButtonMeduim.AutoSize = true;
            this.RadioButtonMeduim.Font = new System.Drawing.Font("Snap ITC", 10F);
            this.RadioButtonMeduim.ForeColor = System.Drawing.SystemColors.ControlText;
            this.RadioButtonMeduim.Location = new System.Drawing.Point(25, 72);
            this.RadioButtonMeduim.Name = "RadioButtonMeduim";
            this.RadioButtonMeduim.Size = new System.Drawing.Size(86, 22);
            this.RadioButtonMeduim.TabIndex = 2;
            this.RadioButtonMeduim.Tag = "30";
            this.RadioButtonMeduim.Text = "Meduim";
            this.RadioButtonMeduim.UseVisualStyleBackColor = true;
            this.RadioButtonMeduim.CheckedChanged += new System.EventHandler(this.RadioButtonMeduim_CheckedChanged);
            // 
            // GroupBoxCrustType
            // 
            this.GroupBoxCrustType.Controls.Add(this.RadioButtonThinCrust);
            this.GroupBoxCrustType.Controls.Add(this.RradioButtonThinkCrust);
            this.GroupBoxCrustType.Font = new System.Drawing.Font("Snap ITC", 15F);
            this.GroupBoxCrustType.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.GroupBoxCrustType.Location = new System.Drawing.Point(26, 390);
            this.GroupBoxCrustType.Name = "GroupBoxCrustType";
            this.GroupBoxCrustType.Size = new System.Drawing.Size(165, 144);
            this.GroupBoxCrustType.TabIndex = 1;
            this.GroupBoxCrustType.TabStop = false;
            this.GroupBoxCrustType.Text = "Crust Type";
            // 
            // RadioButtonThinCrust
            // 
            this.RadioButtonThinCrust.AutoSize = true;
            this.RadioButtonThinCrust.Checked = true;
            this.RadioButtonThinCrust.Font = new System.Drawing.Font("Snap ITC", 10F);
            this.RadioButtonThinCrust.ForeColor = System.Drawing.SystemColors.ControlText;
            this.RadioButtonThinCrust.Location = new System.Drawing.Point(22, 39);
            this.RadioButtonThinCrust.Name = "RadioButtonThinCrust";
            this.RadioButtonThinCrust.Size = new System.Drawing.Size(112, 22);
            this.RadioButtonThinCrust.TabIndex = 1;
            this.RadioButtonThinCrust.TabStop = true;
            this.RadioButtonThinCrust.Tag = "15";
            this.RadioButtonThinCrust.Text = "Thin Crust";
            this.RadioButtonThinCrust.UseVisualStyleBackColor = true;
            this.RadioButtonThinCrust.CheckedChanged += new System.EventHandler(this.RadioButtonThinCrust_CheckedChanged);
            // 
            // RradioButtonThinkCrust
            // 
            this.RradioButtonThinkCrust.AutoSize = true;
            this.RradioButtonThinkCrust.Font = new System.Drawing.Font("Snap ITC", 10F);
            this.RradioButtonThinkCrust.ForeColor = System.Drawing.SystemColors.ControlText;
            this.RradioButtonThinkCrust.Location = new System.Drawing.Point(22, 83);
            this.RradioButtonThinkCrust.Name = "RradioButtonThinkCrust";
            this.RradioButtonThinkCrust.Size = new System.Drawing.Size(121, 22);
            this.RradioButtonThinkCrust.TabIndex = 2;
            this.RradioButtonThinkCrust.Tag = "0";
            this.RradioButtonThinkCrust.Text = "Think Crust";
            this.RradioButtonThinkCrust.UseVisualStyleBackColor = true;
            this.RradioButtonThinkCrust.CheckedChanged += new System.EventHandler(this.RradioButtonThinkCrust_CheckedChanged);
            // 
            // GroupBoxToppings
            // 
            this.GroupBoxToppings.BackColor = System.Drawing.SystemColors.Control;
            this.GroupBoxToppings.Controls.Add(this.CheckBoxGreanPeppers);
            this.GroupBoxToppings.Controls.Add(this.CheckBoxExtraChees);
            this.GroupBoxToppings.Controls.Add(this.CheckBoxOlives);
            this.GroupBoxToppings.Controls.Add(this.CheckBoxMushrooms);
            this.GroupBoxToppings.Controls.Add(this.CheckBoxOnion);
            this.GroupBoxToppings.Controls.Add(this.CheckBoxTomatoes);
            this.GroupBoxToppings.Font = new System.Drawing.Font("Snap ITC", 15F);
            this.GroupBoxToppings.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.GroupBoxToppings.Location = new System.Drawing.Point(253, 173);
            this.GroupBoxToppings.Name = "GroupBoxToppings";
            this.GroupBoxToppings.Size = new System.Drawing.Size(317, 182);
            this.GroupBoxToppings.TabIndex = 2;
            this.GroupBoxToppings.TabStop = false;
            this.GroupBoxToppings.Text = "Toppings";
            // 
            // CheckBoxGreanPeppers
            // 
            this.CheckBoxGreanPeppers.AutoSize = true;
            this.CheckBoxGreanPeppers.Font = new System.Drawing.Font("Snap ITC", 10F);
            this.CheckBoxGreanPeppers.ForeColor = System.Drawing.SystemColors.ControlText;
            this.CheckBoxGreanPeppers.Location = new System.Drawing.Point(154, 124);
            this.CheckBoxGreanPeppers.Name = "CheckBoxGreanPeppers";
            this.CheckBoxGreanPeppers.Size = new System.Drawing.Size(144, 22);
            this.CheckBoxGreanPeppers.TabIndex = 8;
            this.CheckBoxGreanPeppers.Tag = "5";
            this.CheckBoxGreanPeppers.Text = "Grean Peppers";
            this.CheckBoxGreanPeppers.UseVisualStyleBackColor = true;
            this.CheckBoxGreanPeppers.CheckedChanged += new System.EventHandler(this.CheckBoxGreanPeppers_CheckedChanged);
            // 
            // CheckBoxExtraChees
            // 
            this.CheckBoxExtraChees.AutoSize = true;
            this.CheckBoxExtraChees.Font = new System.Drawing.Font("Snap ITC", 10F);
            this.CheckBoxExtraChees.ForeColor = System.Drawing.SystemColors.ControlText;
            this.CheckBoxExtraChees.Location = new System.Drawing.Point(19, 36);
            this.CheckBoxExtraChees.Name = "CheckBoxExtraChees";
            this.CheckBoxExtraChees.Size = new System.Drawing.Size(128, 22);
            this.CheckBoxExtraChees.TabIndex = 3;
            this.CheckBoxExtraChees.Tag = "5";
            this.CheckBoxExtraChees.Text = "Extra Chees";
            this.CheckBoxExtraChees.UseVisualStyleBackColor = true;
            this.CheckBoxExtraChees.CheckedChanged += new System.EventHandler(this.CheckBoxExtraChees_CheckedChanged);
            // 
            // CheckBoxOlives
            // 
            this.CheckBoxOlives.AutoSize = true;
            this.CheckBoxOlives.Font = new System.Drawing.Font("Snap ITC", 10F);
            this.CheckBoxOlives.ForeColor = System.Drawing.SystemColors.ControlText;
            this.CheckBoxOlives.Location = new System.Drawing.Point(154, 81);
            this.CheckBoxOlives.Name = "CheckBoxOlives";
            this.CheckBoxOlives.Size = new System.Drawing.Size(78, 22);
            this.CheckBoxOlives.TabIndex = 7;
            this.CheckBoxOlives.Tag = "5";
            this.CheckBoxOlives.Text = "Olives";
            this.CheckBoxOlives.UseVisualStyleBackColor = true;
            this.CheckBoxOlives.CheckedChanged += new System.EventHandler(this.CheckBoxOlives_CheckedChanged);
            // 
            // CheckBoxMushrooms
            // 
            this.CheckBoxMushrooms.AutoSize = true;
            this.CheckBoxMushrooms.Font = new System.Drawing.Font("Snap ITC", 10F);
            this.CheckBoxMushrooms.ForeColor = System.Drawing.SystemColors.ControlText;
            this.CheckBoxMushrooms.Location = new System.Drawing.Point(19, 81);
            this.CheckBoxMushrooms.Name = "CheckBoxMushrooms";
            this.CheckBoxMushrooms.Size = new System.Drawing.Size(114, 22);
            this.CheckBoxMushrooms.TabIndex = 4;
            this.CheckBoxMushrooms.Tag = "5";
            this.CheckBoxMushrooms.Text = "Mushrooms";
            this.CheckBoxMushrooms.UseVisualStyleBackColor = true;
            this.CheckBoxMushrooms.CheckedChanged += new System.EventHandler(this.CheckBoxMushrooms_CheckedChanged);
            // 
            // CheckBoxOnion
            // 
            this.CheckBoxOnion.AutoSize = true;
            this.CheckBoxOnion.Font = new System.Drawing.Font("Snap ITC", 10F);
            this.CheckBoxOnion.ForeColor = System.Drawing.SystemColors.ControlText;
            this.CheckBoxOnion.Location = new System.Drawing.Point(154, 37);
            this.CheckBoxOnion.Name = "CheckBoxOnion";
            this.CheckBoxOnion.Size = new System.Drawing.Size(71, 22);
            this.CheckBoxOnion.TabIndex = 6;
            this.CheckBoxOnion.Tag = "5";
            this.CheckBoxOnion.Text = "Onion";
            this.CheckBoxOnion.UseVisualStyleBackColor = true;
            this.CheckBoxOnion.CheckedChanged += new System.EventHandler(this.CheckBoxOnion_CheckedChanged);
            // 
            // CheckBoxTomatoes
            // 
            this.CheckBoxTomatoes.AutoSize = true;
            this.CheckBoxTomatoes.Font = new System.Drawing.Font("Snap ITC", 10F);
            this.CheckBoxTomatoes.ForeColor = System.Drawing.SystemColors.ControlText;
            this.CheckBoxTomatoes.Location = new System.Drawing.Point(19, 124);
            this.CheckBoxTomatoes.Name = "CheckBoxTomatoes";
            this.CheckBoxTomatoes.Size = new System.Drawing.Size(101, 22);
            this.CheckBoxTomatoes.TabIndex = 5;
            this.CheckBoxTomatoes.Tag = "5";
            this.CheckBoxTomatoes.Text = "Tomatoes";
            this.CheckBoxTomatoes.UseVisualStyleBackColor = true;
            this.CheckBoxTomatoes.CheckedChanged += new System.EventHandler(this.CheckBoxTomatoes_CheckedChanged);
            // 
            // GroupBoxWhereToEat
            // 
            this.GroupBoxWhereToEat.Controls.Add(this.RadioButtonEatIn);
            this.GroupBoxWhereToEat.Controls.Add(this.RadioButtonTakeOut);
            this.GroupBoxWhereToEat.Font = new System.Drawing.Font("Snap ITC", 15F);
            this.GroupBoxWhereToEat.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.GroupBoxWhereToEat.Location = new System.Drawing.Point(253, 390);
            this.GroupBoxWhereToEat.Name = "GroupBoxWhereToEat";
            this.GroupBoxWhereToEat.Size = new System.Drawing.Size(251, 94);
            this.GroupBoxWhereToEat.TabIndex = 3;
            this.GroupBoxWhereToEat.TabStop = false;
            this.GroupBoxWhereToEat.Text = "Where To Eat";
            // 
            // RadioButtonEatIn
            // 
            this.RadioButtonEatIn.AutoSize = true;
            this.RadioButtonEatIn.Checked = true;
            this.RadioButtonEatIn.Font = new System.Drawing.Font("Snap ITC", 10F);
            this.RadioButtonEatIn.ForeColor = System.Drawing.SystemColors.ControlText;
            this.RadioButtonEatIn.Location = new System.Drawing.Point(22, 36);
            this.RadioButtonEatIn.Name = "RadioButtonEatIn";
            this.RadioButtonEatIn.Size = new System.Drawing.Size(78, 22);
            this.RadioButtonEatIn.TabIndex = 1;
            this.RadioButtonEatIn.TabStop = true;
            this.RadioButtonEatIn.Tag = "2";
            this.RadioButtonEatIn.Text = "Eat In";
            this.RadioButtonEatIn.UseVisualStyleBackColor = true;
            this.RadioButtonEatIn.CheckedChanged += new System.EventHandler(this.RadioButtonEatIn_CheckedChanged);
            // 
            // RadioButtonTakeOut
            // 
            this.RadioButtonTakeOut.AutoSize = true;
            this.RadioButtonTakeOut.Font = new System.Drawing.Font("Snap ITC", 10F);
            this.RadioButtonTakeOut.ForeColor = System.Drawing.SystemColors.ControlText;
            this.RadioButtonTakeOut.Location = new System.Drawing.Point(130, 36);
            this.RadioButtonTakeOut.Name = "RadioButtonTakeOut";
            this.RadioButtonTakeOut.Size = new System.Drawing.Size(99, 22);
            this.RadioButtonTakeOut.TabIndex = 2;
            this.RadioButtonTakeOut.Tag = "0";
            this.RadioButtonTakeOut.Text = "Take Out";
            this.RadioButtonTakeOut.UseVisualStyleBackColor = true;
            this.RadioButtonTakeOut.CheckedChanged += new System.EventHandler(this.RadioButtonTakeOut_CheckedChanged);
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Algerian", 40F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.Maroon;
            this.labelTitle.Location = new System.Drawing.Point(242, 58);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(532, 60);
            this.labelTitle.TabIndex = 4;
            this.labelTitle.Text = "MAKE YOUR POZZA";
            // 
            // GroupBoxOrderSummary
            // 
            this.GroupBoxOrderSummary.BackColor = System.Drawing.SystemColors.Control;
            this.GroupBoxOrderSummary.Controls.Add(this.LabelValueToppings);
            this.GroupBoxOrderSummary.Controls.Add(this.LabelValueTotalPrice);
            this.GroupBoxOrderSummary.Controls.Add(this.LabelTotalPrice);
            this.GroupBoxOrderSummary.Controls.Add(this.LabelValueWhereToEat);
            this.GroupBoxOrderSummary.Controls.Add(this.LabelWhereToEat);
            this.GroupBoxOrderSummary.Controls.Add(this.LabelValueCrustType);
            this.GroupBoxOrderSummary.Controls.Add(this.LabelCrustType);
            this.GroupBoxOrderSummary.Controls.Add(this.LabelToppings);
            this.GroupBoxOrderSummary.Controls.Add(this.LabelValueSize);
            this.GroupBoxOrderSummary.Controls.Add(this.LabelSize);
            this.GroupBoxOrderSummary.Font = new System.Drawing.Font("Snap ITC", 15F);
            this.GroupBoxOrderSummary.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.GroupBoxOrderSummary.Location = new System.Drawing.Point(830, 173);
            this.GroupBoxOrderSummary.Name = "GroupBoxOrderSummary";
            this.GroupBoxOrderSummary.Size = new System.Drawing.Size(329, 361);
            this.GroupBoxOrderSummary.TabIndex = 5;
            this.GroupBoxOrderSummary.TabStop = false;
            this.GroupBoxOrderSummary.Text = "Order Summary";
            // 
            // LabelValueToppings
            // 
            this.LabelValueToppings.AutoSize = true;
            this.LabelValueToppings.Font = new System.Drawing.Font("Snap ITC", 8F);
            this.LabelValueToppings.ForeColor = System.Drawing.SystemColors.ControlText;
            this.LabelValueToppings.Location = new System.Drawing.Point(65, 116);
            this.LabelValueToppings.Name = "LabelValueToppings";
            this.LabelValueToppings.Size = new System.Drawing.Size(84, 15);
            this.LabelValueToppings.TabIndex = 15;
            this.LabelValueToppings.Text = "No Toppings";
            // 
            // LabelValueTotalPrice
            // 
            this.LabelValueTotalPrice.AutoSize = true;
            this.LabelValueTotalPrice.Font = new System.Drawing.Font("Snap ITC", 20F);
            this.LabelValueTotalPrice.ForeColor = System.Drawing.Color.ForestGreen;
            this.LabelValueTotalPrice.Location = new System.Drawing.Point(199, 281);
            this.LabelValueTotalPrice.Name = "LabelValueTotalPrice";
            this.LabelValueTotalPrice.Size = new System.Drawing.Size(65, 35);
            this.LabelValueTotalPrice.TabIndex = 14;
            this.LabelValueTotalPrice.Text = "-----";
            // 
            // LabelTotalPrice
            // 
            this.LabelTotalPrice.AutoSize = true;
            this.LabelTotalPrice.Font = new System.Drawing.Font("Snap ITC", 12F, System.Drawing.FontStyle.Bold);
            this.LabelTotalPrice.ForeColor = System.Drawing.Color.Brown;
            this.LabelTotalPrice.Location = new System.Drawing.Point(64, 259);
            this.LabelTotalPrice.Name = "LabelTotalPrice";
            this.LabelTotalPrice.Size = new System.Drawing.Size(131, 22);
            this.LabelTotalPrice.TabIndex = 13;
            this.LabelTotalPrice.Text = "Total Price:";
            // 
            // LabelValueWhereToEat
            // 
            this.LabelValueWhereToEat.AutoSize = true;
            this.LabelValueWhereToEat.Font = new System.Drawing.Font("Snap ITC", 12F);
            this.LabelValueWhereToEat.ForeColor = System.Drawing.SystemColors.ControlText;
            this.LabelValueWhereToEat.Location = new System.Drawing.Point(224, 211);
            this.LabelValueWhereToEat.Name = "LabelValueWhereToEat";
            this.LabelValueWhereToEat.Size = new System.Drawing.Size(40, 22);
            this.LabelValueWhereToEat.TabIndex = 12;
            this.LabelValueWhereToEat.Text = "-----";
            // 
            // LabelWhereToEat
            // 
            this.LabelWhereToEat.AutoSize = true;
            this.LabelWhereToEat.Font = new System.Drawing.Font("Snap ITC", 12F, System.Drawing.FontStyle.Bold);
            this.LabelWhereToEat.ForeColor = System.Drawing.Color.Brown;
            this.LabelWhereToEat.Location = new System.Drawing.Point(64, 211);
            this.LabelWhereToEat.Name = "LabelWhereToEat";
            this.LabelWhereToEat.Size = new System.Drawing.Size(154, 22);
            this.LabelWhereToEat.TabIndex = 11;
            this.LabelWhereToEat.Text = "Where To Eat:";
            // 
            // LabelValueCrustType
            // 
            this.LabelValueCrustType.AutoSize = true;
            this.LabelValueCrustType.Font = new System.Drawing.Font("Snap ITC", 12F);
            this.LabelValueCrustType.ForeColor = System.Drawing.SystemColors.ControlText;
            this.LabelValueCrustType.Location = new System.Drawing.Point(200, 165);
            this.LabelValueCrustType.Name = "LabelValueCrustType";
            this.LabelValueCrustType.Size = new System.Drawing.Size(40, 22);
            this.LabelValueCrustType.TabIndex = 10;
            this.LabelValueCrustType.Text = "-----";
            // 
            // LabelCrustType
            // 
            this.LabelCrustType.AutoSize = true;
            this.LabelCrustType.Font = new System.Drawing.Font("Snap ITC", 12F, System.Drawing.FontStyle.Bold);
            this.LabelCrustType.ForeColor = System.Drawing.Color.Brown;
            this.LabelCrustType.Location = new System.Drawing.Point(64, 164);
            this.LabelCrustType.Name = "LabelCrustType";
            this.LabelCrustType.Size = new System.Drawing.Size(130, 22);
            this.LabelCrustType.TabIndex = 9;
            this.LabelCrustType.Text = "Crust Type:";
            // 
            // LabelToppings
            // 
            this.LabelToppings.AutoSize = true;
            this.LabelToppings.Font = new System.Drawing.Font("Snap ITC", 12F, System.Drawing.FontStyle.Bold);
            this.LabelToppings.ForeColor = System.Drawing.Color.Brown;
            this.LabelToppings.Location = new System.Drawing.Point(64, 85);
            this.LabelToppings.Name = "LabelToppings";
            this.LabelToppings.Size = new System.Drawing.Size(105, 22);
            this.LabelToppings.TabIndex = 8;
            this.LabelToppings.Text = "Toppings:";
            // 
            // LabelValueSize
            // 
            this.LabelValueSize.AutoSize = true;
            this.LabelValueSize.Font = new System.Drawing.Font("Snap ITC", 12F);
            this.LabelValueSize.ForeColor = System.Drawing.SystemColors.ControlText;
            this.LabelValueSize.Location = new System.Drawing.Point(131, 46);
            this.LabelValueSize.Name = "LabelValueSize";
            this.LabelValueSize.Size = new System.Drawing.Size(40, 22);
            this.LabelValueSize.TabIndex = 7;
            this.LabelValueSize.Text = "-----";
            // 
            // LabelSize
            // 
            this.LabelSize.AutoSize = true;
            this.LabelSize.Font = new System.Drawing.Font("Snap ITC", 12F, System.Drawing.FontStyle.Bold);
            this.LabelSize.ForeColor = System.Drawing.Color.Brown;
            this.LabelSize.Location = new System.Drawing.Point(64, 45);
            this.LabelSize.Name = "LabelSize";
            this.LabelSize.Size = new System.Drawing.Size(61, 22);
            this.LabelSize.TabIndex = 6;
            this.LabelSize.Text = "Size:";
            // 
            // ButtonEditForm
            // 
            this.ButtonEditForm.BackColor = System.Drawing.Color.DarkCyan;
            this.ButtonEditForm.Enabled = false;
            this.ButtonEditForm.Font = new System.Drawing.Font("Snap ITC", 10F);
            this.ButtonEditForm.Location = new System.Drawing.Point(330, 564);
            this.ButtonEditForm.Name = "ButtonEditForm";
            this.ButtonEditForm.Size = new System.Drawing.Size(154, 49);
            this.ButtonEditForm.TabIndex = 7;
            this.ButtonEditForm.Text = "Edit Form";
            this.ButtonEditForm.UseVisualStyleBackColor = false;
            this.ButtonEditForm.Click += new System.EventHandler(this.ButtonEditForm_Click);
            // 
            // ButtonOrderPizza
            // 
            this.ButtonOrderPizza.BackColor = System.Drawing.Color.ForestGreen;
            this.ButtonOrderPizza.Font = new System.Drawing.Font("Snap ITC", 10F);
            this.ButtonOrderPizza.Location = new System.Drawing.Point(128, 564);
            this.ButtonOrderPizza.Name = "ButtonOrderPizza";
            this.ButtonOrderPizza.Size = new System.Drawing.Size(154, 49);
            this.ButtonOrderPizza.TabIndex = 6;
            this.ButtonOrderPizza.Text = "Order Pizza";
            this.ButtonOrderPizza.UseVisualStyleBackColor = false;
            this.ButtonOrderPizza.Click += new System.EventHandler(this.ButtonOrderPizza_Click);
            // 
            // ButtonClose
            // 
            this.ButtonClose.BackColor = System.Drawing.Color.DarkRed;
            this.ButtonClose.Font = new System.Drawing.Font("Snap ITC", 10F);
            this.ButtonClose.Location = new System.Drawing.Point(734, 564);
            this.ButtonClose.Name = "ButtonClose";
            this.ButtonClose.Size = new System.Drawing.Size(154, 49);
            this.ButtonClose.TabIndex = 9;
            this.ButtonClose.Text = "Close";
            this.ButtonClose.UseVisualStyleBackColor = false;
            this.ButtonClose.Click += new System.EventHandler(this.ButtonClose_Click);
            // 
            // ButtonResetForm
            // 
            this.ButtonResetForm.BackColor = System.Drawing.Color.Yellow;
            this.ButtonResetForm.Font = new System.Drawing.Font("Snap ITC", 10F);
            this.ButtonResetForm.Location = new System.Drawing.Point(532, 564);
            this.ButtonResetForm.Name = "ButtonResetForm";
            this.ButtonResetForm.Size = new System.Drawing.Size(154, 49);
            this.ButtonResetForm.TabIndex = 8;
            this.ButtonResetForm.Text = "Reset Form";
            this.ButtonResetForm.UseVisualStyleBackColor = false;
            this.ButtonResetForm.Click += new System.EventHandler(this.ButtonResetForm_Click);
            // 
            // NumericUpDownNumber
            // 
            this.NumericUpDownNumber.Font = new System.Drawing.Font("Snap ITC", 20F);
            this.NumericUpDownNumber.Location = new System.Drawing.Point(616, 336);
            this.NumericUpDownNumber.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NumericUpDownNumber.Name = "NumericUpDownNumber";
            this.NumericUpDownNumber.Size = new System.Drawing.Size(120, 42);
            this.NumericUpDownNumber.TabIndex = 16;
            this.NumericUpDownNumber.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NumericUpDownNumber.ValueChanged += new System.EventHandler(this.NumericUpDownNumber_ValueChanged);
            // 
            // LabelNumber
            // 
            this.LabelNumber.AutoSize = true;
            this.LabelNumber.Font = new System.Drawing.Font("Tahoma", 25F);
            this.LabelNumber.Location = new System.Drawing.Point(618, 292);
            this.LabelNumber.Name = "LabelNumber";
            this.LabelNumber.Size = new System.Drawing.Size(138, 41);
            this.LabelNumber.TabIndex = 17;
            this.LabelNumber.Text = "Number";
            // 
            // MakePizza
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1184, 671);
            this.Controls.Add(this.LabelNumber);
            this.Controls.Add(this.NumericUpDownNumber);
            this.Controls.Add(this.ButtonResetForm);
            this.Controls.Add(this.ButtonClose);
            this.Controls.Add(this.ButtonOrderPizza);
            this.Controls.Add(this.ButtonEditForm);
            this.Controls.Add(this.GroupBoxOrderSummary);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.GroupBoxWhereToEat);
            this.Controls.Add(this.GroupBoxToppings);
            this.Controls.Add(this.GroupBoxCrustType);
            this.Controls.Add(this.GroupBoxSize);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MakePizza";
            this.Text = "Pizza";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.GroupBoxSize.ResumeLayout(false);
            this.GroupBoxSize.PerformLayout();
            this.GroupBoxCrustType.ResumeLayout(false);
            this.GroupBoxCrustType.PerformLayout();
            this.GroupBoxToppings.ResumeLayout(false);
            this.GroupBoxToppings.PerformLayout();
            this.GroupBoxWhereToEat.ResumeLayout(false);
            this.GroupBoxWhereToEat.PerformLayout();
            this.GroupBoxOrderSummary.ResumeLayout(false);
            this.GroupBoxOrderSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumericUpDownNumber)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox GroupBoxSize;
        private System.Windows.Forms.RadioButton RadioButtonSmall;
        private System.Windows.Forms.RadioButton RadioButtonLarg;
        private System.Windows.Forms.RadioButton RadioButtonMeduim;
        private System.Windows.Forms.GroupBox GroupBoxCrustType;
        private System.Windows.Forms.RadioButton RadioButtonThinCrust;
        private System.Windows.Forms.RadioButton RradioButtonThinkCrust;
        private System.Windows.Forms.GroupBox GroupBoxToppings;
        private System.Windows.Forms.CheckBox CheckBoxExtraChees;
        private System.Windows.Forms.CheckBox CheckBoxMushrooms;
        private System.Windows.Forms.CheckBox CheckBoxTomatoes;
        private System.Windows.Forms.CheckBox CheckBoxOnion;
        private System.Windows.Forms.CheckBox CheckBoxOlives;
        private System.Windows.Forms.CheckBox CheckBoxGreanPeppers;
        private System.Windows.Forms.GroupBox GroupBoxWhereToEat;
        private System.Windows.Forms.RadioButton RadioButtonEatIn;
        private System.Windows.Forms.RadioButton RadioButtonTakeOut;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.GroupBox GroupBoxOrderSummary;
        private System.Windows.Forms.Label LabelSize;
        private System.Windows.Forms.Label LabelValueSize;
        private System.Windows.Forms.Label LabelToppings;
        private System.Windows.Forms.Label LabelCrustType;
        private System.Windows.Forms.Label LabelValueCrustType;
        private System.Windows.Forms.Label LabelValueWhereToEat;
        private System.Windows.Forms.Label LabelWhereToEat;
        private System.Windows.Forms.Label LabelTotalPrice;
        private System.Windows.Forms.Label LabelValueTotalPrice;
        private System.Windows.Forms.Label LabelValueToppings;
        private System.Windows.Forms.Button ButtonEditForm;
        private System.Windows.Forms.Button ButtonOrderPizza;
        private System.Windows.Forms.Button ButtonClose;
        private System.Windows.Forms.Button ButtonResetForm;
        private System.Windows.Forms.NumericUpDown NumericUpDownNumber;
        private System.Windows.Forms.Label LabelNumber;
    }
}

