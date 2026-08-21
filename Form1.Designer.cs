namespace MakeYourPizza
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.Head = new System.Windows.Forms.Label();
            this.GrbSize = new System.Windows.Forms.GroupBox();
            this.rbMediumSize = new System.Windows.Forms.RadioButton();
            this.rbLargeSize = new System.Windows.Forms.RadioButton();
            this.rbSmallSize = new System.Windows.Forms.RadioButton();
            this.gbCrustType = new System.Windows.Forms.GroupBox();
            this.rbThinkCrust = new System.Windows.Forms.RadioButton();
            this.rbThinCrust = new System.Windows.Forms.RadioButton();
            this.btnResetForm = new System.Windows.Forms.Button();
            this.btnorderPizza = new System.Windows.Forms.Button();
            this.gbTopping = new System.Windows.Forms.GroupBox();
            this.chbOlives = new System.Windows.Forms.CheckBox();
            this.chbGreenPapers = new System.Windows.Forms.CheckBox();
            this.chbOnion = new System.Windows.Forms.CheckBox();
            this.chbMashroms = new System.Windows.Forms.CheckBox();
            this.chbTomatoes = new System.Windows.Forms.CheckBox();
            this.chbExtraCheese = new System.Windows.Forms.CheckBox();
            this.gbWhereToEat = new System.Windows.Forms.GroupBox();
            this.rbEatIn = new System.Windows.Forms.RadioButton();
            this.rbTakeOut = new System.Windows.Forms.RadioButton();
            this.gbPrice = new System.Windows.Forms.GroupBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.gbOrderSummary = new System.Windows.Forms.GroupBox();
            this.lblRealWhereToEat = new System.Windows.Forms.Label();
            this.lblWhereToEat = new System.Windows.Forms.Label();
            this.lblRealCrustType = new System.Windows.Forms.Label();
            this.lblCrustType = new System.Windows.Forms.Label();
            this.lblRealTopping = new System.Windows.Forms.Label();
            this.lblTopping = new System.Windows.Forms.Label();
            this.lblRealSize = new System.Windows.Forms.Label();
            this.lblSize = new System.Windows.Forms.Label();
            this.GrbSize.SuspendLayout();
            this.gbCrustType.SuspendLayout();
            this.gbTopping.SuspendLayout();
            this.gbWhereToEat.SuspendLayout();
            this.gbPrice.SuspendLayout();
            this.gbOrderSummary.SuspendLayout();
            this.SuspendLayout();
            // 
            // Head
            // 
            this.Head.AutoSize = true;
            this.Head.Font = new System.Drawing.Font("Bell MT", 48F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Head.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.Head.Location = new System.Drawing.Point(310, 9);
            this.Head.Name = "Head";
            this.Head.Size = new System.Drawing.Size(593, 91);
            this.Head.TabIndex = 0;
            this.Head.Text = "Make Your Pizza";
            // 
            // GrbSize
            // 
            this.GrbSize.BackColor = System.Drawing.Color.BlanchedAlmond;
            this.GrbSize.Controls.Add(this.rbMediumSize);
            this.GrbSize.Controls.Add(this.rbLargeSize);
            this.GrbSize.Controls.Add(this.rbSmallSize);
            this.GrbSize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.GrbSize.Font = new System.Drawing.Font("Bell MT", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GrbSize.Location = new System.Drawing.Point(45, 138);
            this.GrbSize.Name = "GrbSize";
            this.GrbSize.Size = new System.Drawing.Size(229, 225);
            this.GrbSize.TabIndex = 1;
            this.GrbSize.TabStop = false;
            this.GrbSize.Text = "Size";
            // 
            // rbMediumSize
            // 
            this.rbMediumSize.AutoSize = true;
            this.rbMediumSize.Checked = true;
            this.rbMediumSize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbMediumSize.FlatAppearance.CheckedBackColor = System.Drawing.Color.Blue;
            this.rbMediumSize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.rbMediumSize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.CornflowerBlue;
            this.rbMediumSize.Font = new System.Drawing.Font("Tahoma", 12F);
            this.rbMediumSize.Location = new System.Drawing.Point(57, 94);
            this.rbMediumSize.Name = "rbMediumSize";
            this.rbMediumSize.Size = new System.Drawing.Size(101, 28);
            this.rbMediumSize.TabIndex = 1;
            this.rbMediumSize.TabStop = true;
            this.rbMediumSize.Tag = "30";
            this.rbMediumSize.Text = "Medium";
            this.rbMediumSize.UseVisualStyleBackColor = true;
            this.rbMediumSize.CheckedChanged += new System.EventHandler(this.rbMediumSize_CheckedChanged);
            // 
            // rbLargeSize
            // 
            this.rbLargeSize.AutoSize = true;
            this.rbLargeSize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbLargeSize.FlatAppearance.CheckedBackColor = System.Drawing.Color.Blue;
            this.rbLargeSize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.rbLargeSize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.CornflowerBlue;
            this.rbLargeSize.Font = new System.Drawing.Font("Tahoma", 12F);
            this.rbLargeSize.Location = new System.Drawing.Point(57, 152);
            this.rbLargeSize.Name = "rbLargeSize";
            this.rbLargeSize.Size = new System.Drawing.Size(81, 28);
            this.rbLargeSize.TabIndex = 3;
            this.rbLargeSize.Tag = "40";
            this.rbLargeSize.Text = "Large";
            this.rbLargeSize.UseVisualStyleBackColor = true;
            this.rbLargeSize.CheckedChanged += new System.EventHandler(this.rbLargeSize_CheckedChanged);
            // 
            // rbSmallSize
            // 
            this.rbSmallSize.AutoSize = true;
            this.rbSmallSize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbSmallSize.FlatAppearance.CheckedBackColor = System.Drawing.Color.Blue;
            this.rbSmallSize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.rbSmallSize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.CornflowerBlue;
            this.rbSmallSize.Font = new System.Drawing.Font("Tahoma", 12F);
            this.rbSmallSize.Location = new System.Drawing.Point(57, 44);
            this.rbSmallSize.Name = "rbSmallSize";
            this.rbSmallSize.Size = new System.Drawing.Size(80, 28);
            this.rbSmallSize.TabIndex = 50;
            this.rbSmallSize.Tag = "20";
            this.rbSmallSize.Text = "Small";
            this.rbSmallSize.UseVisualStyleBackColor = true;
            this.rbSmallSize.CheckedChanged += new System.EventHandler(this.rbSmallSize_CheckedChanged);
            // 
            // gbCrustType
            // 
            this.gbCrustType.BackColor = System.Drawing.Color.BlanchedAlmond;
            this.gbCrustType.Controls.Add(this.rbThinkCrust);
            this.gbCrustType.Controls.Add(this.rbThinCrust);
            this.gbCrustType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gbCrustType.Font = new System.Drawing.Font("Bell MT", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbCrustType.Location = new System.Drawing.Point(45, 430);
            this.gbCrustType.Name = "gbCrustType";
            this.gbCrustType.Size = new System.Drawing.Size(229, 192);
            this.gbCrustType.TabIndex = 2;
            this.gbCrustType.TabStop = false;
            this.gbCrustType.Text = "Crust Type";
            // 
            // rbThinkCrust
            // 
            this.rbThinkCrust.AutoSize = true;
            this.rbThinkCrust.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbThinkCrust.FlatAppearance.CheckedBackColor = System.Drawing.Color.Blue;
            this.rbThinkCrust.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.rbThinkCrust.FlatAppearance.MouseOverBackColor = System.Drawing.Color.CornflowerBlue;
            this.rbThinkCrust.Font = new System.Drawing.Font("Tahoma", 12F);
            this.rbThinkCrust.Location = new System.Drawing.Point(39, 132);
            this.rbThinkCrust.Name = "rbThinkCrust";
            this.rbThinkCrust.Size = new System.Drawing.Size(132, 28);
            this.rbThinkCrust.TabIndex = 5;
            this.rbThinkCrust.Tag = "10";
            this.rbThinkCrust.Text = "Think Crust";
            this.rbThinkCrust.UseVisualStyleBackColor = true;
            this.rbThinkCrust.CheckedChanged += new System.EventHandler(this.rbThinkCrust_CheckedChanged);
            // 
            // rbThinCrust
            // 
            this.rbThinCrust.AutoSize = true;
            this.rbThinCrust.Checked = true;
            this.rbThinCrust.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbThinCrust.FlatAppearance.CheckedBackColor = System.Drawing.Color.Blue;
            this.rbThinCrust.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.rbThinCrust.FlatAppearance.MouseOverBackColor = System.Drawing.Color.CornflowerBlue;
            this.rbThinCrust.Font = new System.Drawing.Font("Tahoma", 12F);
            this.rbThinCrust.Location = new System.Drawing.Point(39, 65);
            this.rbThinCrust.Name = "rbThinCrust";
            this.rbThinCrust.Size = new System.Drawing.Size(122, 28);
            this.rbThinCrust.TabIndex = 4;
            this.rbThinCrust.TabStop = true;
            this.rbThinCrust.Tag = "0";
            this.rbThinCrust.Text = "Thin Crust";
            this.rbThinCrust.UseVisualStyleBackColor = true;
            this.rbThinCrust.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // btnResetForm
            // 
            this.btnResetForm.BackColor = System.Drawing.Color.BlanchedAlmond;
            this.btnResetForm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetForm.Enabled = false;
            this.btnResetForm.FlatAppearance.BorderSize = 2;
            this.btnResetForm.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.btnResetForm.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.btnResetForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetForm.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetForm.Location = new System.Drawing.Point(624, 654);
            this.btnResetForm.Name = "btnResetForm";
            this.btnResetForm.Size = new System.Drawing.Size(122, 43);
            this.btnResetForm.TabIndex = 14;
            this.btnResetForm.Text = "Reset Form";
            this.btnResetForm.UseVisualStyleBackColor = false;
            this.btnResetForm.Click += new System.EventHandler(this.btnResetForm_Click);
            // 
            // btnorderPizza
            // 
            this.btnorderPizza.BackColor = System.Drawing.Color.BlanchedAlmond;
            this.btnorderPizza.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnorderPizza.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnorderPizza.FlatAppearance.BorderSize = 2;
            this.btnorderPizza.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnorderPizza.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnorderPizza.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnorderPizza.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnorderPizza.Location = new System.Drawing.Point(376, 654);
            this.btnorderPizza.Name = "btnorderPizza";
            this.btnorderPizza.Size = new System.Drawing.Size(122, 43);
            this.btnorderPizza.TabIndex = 15;
            this.btnorderPizza.Text = "Order Pizza";
            this.btnorderPizza.UseVisualStyleBackColor = false;
            this.btnorderPizza.Click += new System.EventHandler(this.btnorderPizza_Click);
            // 
            // gbTopping
            // 
            this.gbTopping.BackColor = System.Drawing.Color.BlanchedAlmond;
            this.gbTopping.Controls.Add(this.chbOlives);
            this.gbTopping.Controls.Add(this.chbGreenPapers);
            this.gbTopping.Controls.Add(this.chbOnion);
            this.gbTopping.Controls.Add(this.chbMashroms);
            this.gbTopping.Controls.Add(this.chbTomatoes);
            this.gbTopping.Controls.Add(this.chbExtraCheese);
            this.gbTopping.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gbTopping.Font = new System.Drawing.Font("Bell MT", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbTopping.Location = new System.Drawing.Point(360, 138);
            this.gbTopping.Name = "gbTopping";
            this.gbTopping.Size = new System.Drawing.Size(432, 200);
            this.gbTopping.TabIndex = 7;
            this.gbTopping.TabStop = false;
            this.gbTopping.Text = "Toppings";
            // 
            // chbOlives
            // 
            this.chbOlives.AutoSize = true;
            this.chbOlives.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.chbOlives.Location = new System.Drawing.Point(227, 98);
            this.chbOlives.Name = "chbOlives";
            this.chbOlives.Size = new System.Drawing.Size(89, 29);
            this.chbOlives.TabIndex = 10;
            this.chbOlives.Tag = "5";
            this.chbOlives.Text = "Olives";
            this.chbOlives.UseVisualStyleBackColor = true;
            this.chbOlives.CheckedChanged += new System.EventHandler(this.chbOlives_CheckedChanged);
            // 
            // chbGreenPapers
            // 
            this.chbGreenPapers.AutoSize = true;
            this.chbGreenPapers.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.chbGreenPapers.Location = new System.Drawing.Point(227, 151);
            this.chbGreenPapers.Name = "chbGreenPapers";
            this.chbGreenPapers.Size = new System.Drawing.Size(155, 29);
            this.chbGreenPapers.TabIndex = 11;
            this.chbGreenPapers.Tag = "5";
            this.chbGreenPapers.Text = "Green Papers";
            this.chbGreenPapers.UseVisualStyleBackColor = true;
            this.chbGreenPapers.CheckedChanged += new System.EventHandler(this.chbGreenPapers_CheckedChanged);
            // 
            // chbOnion
            // 
            this.chbOnion.AutoSize = true;
            this.chbOnion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.chbOnion.Location = new System.Drawing.Point(227, 45);
            this.chbOnion.Name = "chbOnion";
            this.chbOnion.Size = new System.Drawing.Size(87, 29);
            this.chbOnion.TabIndex = 9;
            this.chbOnion.Tag = "5";
            this.chbOnion.Text = "Onion";
            this.chbOnion.UseVisualStyleBackColor = true;
            this.chbOnion.CheckedChanged += new System.EventHandler(this.chbOnion_CheckedChanged);
            // 
            // chbMashroms
            // 
            this.chbMashroms.AutoSize = true;
            this.chbMashroms.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.chbMashroms.Location = new System.Drawing.Point(30, 98);
            this.chbMashroms.Name = "chbMashroms";
            this.chbMashroms.Size = new System.Drawing.Size(137, 29);
            this.chbMashroms.TabIndex = 7;
            this.chbMashroms.Tag = "5";
            this.chbMashroms.Text = "Mashrooms";
            this.chbMashroms.UseVisualStyleBackColor = true;
            this.chbMashroms.CheckedChanged += new System.EventHandler(this.chbMashroms_CheckedChanged);
            // 
            // chbTomatoes
            // 
            this.chbTomatoes.AutoSize = true;
            this.chbTomatoes.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.chbTomatoes.Location = new System.Drawing.Point(30, 151);
            this.chbTomatoes.Name = "chbTomatoes";
            this.chbTomatoes.Size = new System.Drawing.Size(122, 29);
            this.chbTomatoes.TabIndex = 8;
            this.chbTomatoes.Tag = "5";
            this.chbTomatoes.Text = "Tomatoes";
            this.chbTomatoes.UseVisualStyleBackColor = true;
            this.chbTomatoes.CheckedChanged += new System.EventHandler(this.chbTomatoes_CheckedChanged);
            // 
            // chbExtraCheese
            // 
            this.chbExtraCheese.AutoSize = true;
            this.chbExtraCheese.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.chbExtraCheese.Location = new System.Drawing.Point(30, 45);
            this.chbExtraCheese.Name = "chbExtraCheese";
            this.chbExtraCheese.Size = new System.Drawing.Size(153, 29);
            this.chbExtraCheese.TabIndex = 6;
            this.chbExtraCheese.Tag = "5";
            this.chbExtraCheese.Text = "Extra Cheese";
            this.chbExtraCheese.UseVisualStyleBackColor = true;
            this.chbExtraCheese.CheckedChanged += new System.EventHandler(this.chbExtraCheese_CheckedChanged);
            // 
            // gbWhereToEat
            // 
            this.gbWhereToEat.BackColor = System.Drawing.Color.BlanchedAlmond;
            this.gbWhereToEat.Controls.Add(this.rbEatIn);
            this.gbWhereToEat.Controls.Add(this.rbTakeOut);
            this.gbWhereToEat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gbWhereToEat.Font = new System.Drawing.Font("Bell MT", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbWhereToEat.Location = new System.Drawing.Point(376, 522);
            this.gbWhereToEat.Name = "gbWhereToEat";
            this.gbWhereToEat.Size = new System.Drawing.Size(311, 100);
            this.gbWhereToEat.TabIndex = 10;
            this.gbWhereToEat.TabStop = false;
            this.gbWhereToEat.Text = "Where To Eat";
            // 
            // rbEatIn
            // 
            this.rbEatIn.AutoSize = true;
            this.rbEatIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbEatIn.FlatAppearance.CheckedBackColor = System.Drawing.Color.Blue;
            this.rbEatIn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.rbEatIn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.CornflowerBlue;
            this.rbEatIn.Font = new System.Drawing.Font("Tahoma", 12F);
            this.rbEatIn.Location = new System.Drawing.Point(19, 47);
            this.rbEatIn.Name = "rbEatIn";
            this.rbEatIn.Size = new System.Drawing.Size(84, 28);
            this.rbEatIn.TabIndex = 12;
            this.rbEatIn.Tag = "";
            this.rbEatIn.Text = "Eat In";
            this.rbEatIn.UseVisualStyleBackColor = true;
            this.rbEatIn.CheckedChanged += new System.EventHandler(this.radioButton3_CheckedChanged);
            // 
            // rbTakeOut
            // 
            this.rbTakeOut.AutoSize = true;
            this.rbTakeOut.Checked = true;
            this.rbTakeOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbTakeOut.FlatAppearance.CheckedBackColor = System.Drawing.Color.Blue;
            this.rbTakeOut.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.rbTakeOut.FlatAppearance.MouseOverBackColor = System.Drawing.Color.CornflowerBlue;
            this.rbTakeOut.Font = new System.Drawing.Font("Tahoma", 12F);
            this.rbTakeOut.Location = new System.Drawing.Point(176, 47);
            this.rbTakeOut.Name = "rbTakeOut";
            this.rbTakeOut.Size = new System.Drawing.Size(113, 28);
            this.rbTakeOut.TabIndex = 13;
            this.rbTakeOut.TabStop = true;
            this.rbTakeOut.Tag = "";
            this.rbTakeOut.Text = "Take Out";
            this.rbTakeOut.UseVisualStyleBackColor = true;
            this.rbTakeOut.CheckedChanged += new System.EventHandler(this.rbTakeOut_CheckedChanged);
            // 
            // gbPrice
            // 
            this.gbPrice.BackColor = System.Drawing.Color.BlanchedAlmond;
            this.gbPrice.Controls.Add(this.lblPrice);
            this.gbPrice.Font = new System.Drawing.Font("Bell MT", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbPrice.Location = new System.Drawing.Point(861, 581);
            this.gbPrice.Name = "gbPrice";
            this.gbPrice.Size = new System.Drawing.Size(250, 122);
            this.gbPrice.TabIndex = 11;
            this.gbPrice.TabStop = false;
            this.gbPrice.Text = "Total Price :";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblPrice.Location = new System.Drawing.Point(106, 34);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(96, 69);
            this.lblPrice.TabIndex = 8;
            this.lblPrice.Tag = "";
            this.lblPrice.Text = "0$";
            // 
            // gbOrderSummary
            // 
            this.gbOrderSummary.BackColor = System.Drawing.Color.BlanchedAlmond;
            this.gbOrderSummary.Controls.Add(this.lblRealWhereToEat);
            this.gbOrderSummary.Controls.Add(this.lblWhereToEat);
            this.gbOrderSummary.Controls.Add(this.lblRealCrustType);
            this.gbOrderSummary.Controls.Add(this.lblCrustType);
            this.gbOrderSummary.Controls.Add(this.lblRealTopping);
            this.gbOrderSummary.Controls.Add(this.lblTopping);
            this.gbOrderSummary.Controls.Add(this.lblRealSize);
            this.gbOrderSummary.Controls.Add(this.lblSize);
            this.gbOrderSummary.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gbOrderSummary.Font = new System.Drawing.Font("Bell MT", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbOrderSummary.Location = new System.Drawing.Point(819, 138);
            this.gbOrderSummary.Name = "gbOrderSummary";
            this.gbOrderSummary.Size = new System.Drawing.Size(344, 385);
            this.gbOrderSummary.TabIndex = 11;
            this.gbOrderSummary.TabStop = false;
            this.gbOrderSummary.Text = "Order Summary";
            // 
            // lblRealWhereToEat
            // 
            this.lblRealWhereToEat.AutoSize = true;
            this.lblRealWhereToEat.Font = new System.Drawing.Font("Bell MT", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRealWhereToEat.ForeColor = System.Drawing.Color.Black;
            this.lblRealWhereToEat.Location = new System.Drawing.Point(199, 333);
            this.lblRealWhereToEat.Name = "lblRealWhereToEat";
            this.lblRealWhereToEat.Size = new System.Drawing.Size(133, 34);
            this.lblRealWhereToEat.TabIndex = 16;
            this.lblRealWhereToEat.Text = "Take Out";
            // 
            // lblWhereToEat
            // 
            this.lblWhereToEat.AutoSize = true;
            this.lblWhereToEat.Font = new System.Drawing.Font("Bell MT", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWhereToEat.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblWhereToEat.Location = new System.Drawing.Point(7, 333);
            this.lblWhereToEat.Name = "lblWhereToEat";
            this.lblWhereToEat.Size = new System.Drawing.Size(219, 34);
            this.lblWhereToEat.TabIndex = 15;
            this.lblWhereToEat.Text = "Where To Eat : ";
            // 
            // lblRealCrustType
            // 
            this.lblRealCrustType.AutoSize = true;
            this.lblRealCrustType.Font = new System.Drawing.Font("Bell MT", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRealCrustType.ForeColor = System.Drawing.Color.Black;
            this.lblRealCrustType.Location = new System.Drawing.Point(170, 267);
            this.lblRealCrustType.Name = "lblRealCrustType";
            this.lblRealCrustType.Size = new System.Drawing.Size(153, 34);
            this.lblRealCrustType.TabIndex = 14;
            this.lblRealCrustType.Text = "Thin Crust";
            // 
            // lblCrustType
            // 
            this.lblCrustType.AutoSize = true;
            this.lblCrustType.Font = new System.Drawing.Font("Bell MT", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCrustType.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblCrustType.Location = new System.Drawing.Point(7, 267);
            this.lblCrustType.Name = "lblCrustType";
            this.lblCrustType.Size = new System.Drawing.Size(179, 34);
            this.lblCrustType.TabIndex = 13;
            this.lblCrustType.Text = "Crust Type : ";
            // 
            // lblRealTopping
            // 
            this.lblRealTopping.Font = new System.Drawing.Font("Bell MT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRealTopping.ForeColor = System.Drawing.Color.Black;
            this.lblRealTopping.Location = new System.Drawing.Point(37, 173);
            this.lblRealTopping.Name = "lblRealTopping";
            this.lblRealTopping.Size = new System.Drawing.Size(255, 94);
            this.lblRealTopping.TabIndex = 12;
            this.lblRealTopping.Text = "No Topping";
            // 
            // lblTopping
            // 
            this.lblTopping.AutoSize = true;
            this.lblTopping.Font = new System.Drawing.Font("Bell MT", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTopping.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblTopping.Location = new System.Drawing.Point(11, 118);
            this.lblTopping.Name = "lblTopping";
            this.lblTopping.Size = new System.Drawing.Size(172, 37);
            this.lblTopping.TabIndex = 11;
            this.lblTopping.Text = "Toppings : ";
            // 
            // lblRealSize
            // 
            this.lblRealSize.AutoSize = true;
            this.lblRealSize.Font = new System.Drawing.Font("Bell MT", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRealSize.ForeColor = System.Drawing.Color.Black;
            this.lblRealSize.Location = new System.Drawing.Point(106, 56);
            this.lblRealSize.Name = "lblRealSize";
            this.lblRealSize.Size = new System.Drawing.Size(131, 37);
            this.lblRealSize.TabIndex = 10;
            this.lblRealSize.Text = "Medium";
            // 
            // lblSize
            // 
            this.lblSize.AutoSize = true;
            this.lblSize.Font = new System.Drawing.Font("Bell MT", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSize.ForeColor = System.Drawing.SystemColors.Desktop;
            this.lblSize.Location = new System.Drawing.Point(13, 56);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(87, 37);
            this.lblSize.TabIndex = 9;
            this.lblSize.Text = "Size :";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.BlanchedAlmond;
            this.ClientSize = new System.Drawing.Size(1260, 735);
            this.Controls.Add(this.gbOrderSummary);
            this.Controls.Add(this.gbPrice);
            this.Controls.Add(this.gbWhereToEat);
            this.Controls.Add(this.gbTopping);
            this.Controls.Add(this.btnorderPizza);
            this.Controls.Add(this.btnResetForm);
            this.Controls.Add(this.gbCrustType);
            this.Controls.Add(this.GrbSize);
            this.Controls.Add(this.Head);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Order Pizza";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.GrbSize.ResumeLayout(false);
            this.GrbSize.PerformLayout();
            this.gbCrustType.ResumeLayout(false);
            this.gbCrustType.PerformLayout();
            this.gbTopping.ResumeLayout(false);
            this.gbTopping.PerformLayout();
            this.gbWhereToEat.ResumeLayout(false);
            this.gbWhereToEat.PerformLayout();
            this.gbPrice.ResumeLayout(false);
            this.gbPrice.PerformLayout();
            this.gbOrderSummary.ResumeLayout(false);
            this.gbOrderSummary.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Head;
        private System.Windows.Forms.GroupBox GrbSize;
        private System.Windows.Forms.RadioButton rbMediumSize;
        private System.Windows.Forms.RadioButton rbLargeSize;
        private System.Windows.Forms.RadioButton rbSmallSize;
        private System.Windows.Forms.GroupBox gbCrustType;
        private System.Windows.Forms.RadioButton rbThinkCrust;
        private System.Windows.Forms.RadioButton rbThinCrust;
        private System.Windows.Forms.Button btnResetForm;
        private System.Windows.Forms.Button btnorderPizza;
        private System.Windows.Forms.GroupBox gbTopping;
        private System.Windows.Forms.CheckBox chbMashroms;
        private System.Windows.Forms.CheckBox chbTomatoes;
        private System.Windows.Forms.CheckBox chbExtraCheese;
        private System.Windows.Forms.CheckBox chbOlives;
        private System.Windows.Forms.CheckBox chbGreenPapers;
        private System.Windows.Forms.CheckBox chbOnion;
        private System.Windows.Forms.GroupBox gbWhereToEat;
        private System.Windows.Forms.RadioButton rbEatIn;
        private System.Windows.Forms.RadioButton rbTakeOut;
        private System.Windows.Forms.GroupBox gbPrice;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.GroupBox gbOrderSummary;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.Label lblRealTopping;
        private System.Windows.Forms.Label lblTopping;
        private System.Windows.Forms.Label lblRealSize;
        private System.Windows.Forms.Label lblRealCrustType;
        private System.Windows.Forms.Label lblCrustType;
        private System.Windows.Forms.Label lblRealWhereToEat;
        private System.Windows.Forms.Label lblWhereToEat;
    }
}

