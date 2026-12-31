namespace PizzaOrderApp
{
    partial class PizzaOrder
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
            this.GrpSize = new System.Windows.Forms.GroupBox();
            this.XXL = new System.Windows.Forms.RadioButton();
            this.Xl = new System.Windows.Forms.RadioButton();
            this.L = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.GrpCrustType = new System.Windows.Forms.GroupBox();
            this.RadThickCrust = new System.Windows.Forms.RadioButton();
            this.RadThinCrust = new System.Windows.Forms.RadioButton();
            this.GrpToppings = new System.Windows.Forms.GroupBox();
            this.ChkGreenPeppers = new System.Windows.Forms.CheckBox();
            this.ChkOlives = new System.Windows.Forms.CheckBox();
            this.ChkBoise = new System.Windows.Forms.CheckBox();
            this.ChkTomatose = new System.Windows.Forms.CheckBox();
            this.ChkGratine = new System.Windows.Forms.CheckBox();
            this.ChkExtraChees = new System.Windows.Forms.CheckBox();
            this.GrpWhereToEat = new System.Windows.Forms.GroupBox();
            this.RadTakeOut = new System.Windows.Forms.RadioButton();
            this.RadEatIn = new System.Windows.Forms.RadioButton();
            this.ButOrderPizza = new System.Windows.Forms.Button();
            this.ButResetForm = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbPrice = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lbCrustType = new System.Windows.Forms.Label();
            this.labe = new System.Windows.Forms.Label();
            this.lbWhereToEat = new System.Windows.Forms.Label();
            this.labeee = new System.Windows.Forms.Label();
            this.lbToppings = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lbSize = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.GrpSize.SuspendLayout();
            this.GrpCrustType.SuspendLayout();
            this.GrpToppings.SuspendLayout();
            this.GrpWhereToEat.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.SuspendLayout();
            // 
            // GrpSize
            // 
            this.GrpSize.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.GrpSize.Controls.Add(this.XXL);
            this.GrpSize.Controls.Add(this.Xl);
            this.GrpSize.Controls.Add(this.L);
            this.GrpSize.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GrpSize.ForeColor = System.Drawing.Color.Red;
            this.GrpSize.Location = new System.Drawing.Point(18, 165);
            this.GrpSize.Name = "GrpSize";
            this.GrpSize.Size = new System.Drawing.Size(93, 156);
            this.GrpSize.TabIndex = 20;
            this.GrpSize.TabStop = false;
            this.GrpSize.Text = "Size";
            // 
            // XXL
            // 
            this.XXL.AutoSize = true;
            this.XXL.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.XXL.ForeColor = System.Drawing.Color.Black;
            this.XXL.Location = new System.Drawing.Point(5, 121);
            this.XXL.Name = "XXL";
            this.XXL.Size = new System.Drawing.Size(79, 29);
            this.XXL.TabIndex = 22;
            this.XXL.TabStop = true;
            this.XXL.Tag = "50";
            this.XXL.Text = "XXL";
            this.XXL.UseVisualStyleBackColor = true;
            this.XXL.CheckedChanged += new System.EventHandler(this.XXL_CheckedChanged);
            // 
            // Xl
            // 
            this.Xl.AutoSize = true;
            this.Xl.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Xl.ForeColor = System.Drawing.Color.Black;
            this.Xl.Location = new System.Drawing.Point(5, 86);
            this.Xl.Name = "Xl";
            this.Xl.Size = new System.Drawing.Size(64, 29);
            this.Xl.TabIndex = 21;
            this.Xl.TabStop = true;
            this.Xl.Tag = "30";
            this.Xl.Text = "XL";
            this.Xl.UseVisualStyleBackColor = true;
            this.Xl.CheckedChanged += new System.EventHandler(this.Xl_CheckedChanged);
            // 
            // L
            // 
            this.L.AutoSize = true;
            this.L.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.L.ForeColor = System.Drawing.Color.Black;
            this.L.Location = new System.Drawing.Point(5, 48);
            this.L.Name = "L";
            this.L.Size = new System.Drawing.Size(49, 29);
            this.L.TabIndex = 20;
            this.L.TabStop = true;
            this.L.Tag = "20";
            this.L.Text = "L";
            this.L.UseVisualStyleBackColor = true;
            this.L.CheckedChanged += new System.EventHandler(this.L_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.label1.Font = new System.Drawing.Font("Showcard Gothic", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(176, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(671, 89);
            this.label1.TabIndex = 21;
            this.label1.Text = "Make Your Pizza";
            // 
            // GrpCrustType
            // 
            this.GrpCrustType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.GrpCrustType.Controls.Add(this.RadThickCrust);
            this.GrpCrustType.Controls.Add(this.RadThinCrust);
            this.GrpCrustType.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GrpCrustType.ForeColor = System.Drawing.Color.Red;
            this.GrpCrustType.Location = new System.Drawing.Point(18, 399);
            this.GrpCrustType.Margin = new System.Windows.Forms.Padding(2);
            this.GrpCrustType.Name = "GrpCrustType";
            this.GrpCrustType.Padding = new System.Windows.Forms.Padding(2);
            this.GrpCrustType.Size = new System.Drawing.Size(147, 122);
            this.GrpCrustType.TabIndex = 22;
            this.GrpCrustType.TabStop = false;
            this.GrpCrustType.Text = "Crust Type";
            // 
            // RadThickCrust
            // 
            this.RadThickCrust.AutoSize = true;
            this.RadThickCrust.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RadThickCrust.ForeColor = System.Drawing.Color.Black;
            this.RadThickCrust.Location = new System.Drawing.Point(5, 81);
            this.RadThickCrust.Name = "RadThickCrust";
            this.RadThickCrust.Size = new System.Drawing.Size(124, 24);
            this.RadThickCrust.TabIndex = 22;
            this.RadThickCrust.TabStop = true;
            this.RadThickCrust.Tag = "5";
            this.RadThickCrust.Text = "Thick Crust";
            this.RadThickCrust.UseVisualStyleBackColor = true;
            this.RadThickCrust.CheckedChanged += new System.EventHandler(this.RadThickCrust_CheckedChanged);
            // 
            // RadThinCrust
            // 
            this.RadThinCrust.AutoSize = true;
            this.RadThinCrust.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RadThinCrust.ForeColor = System.Drawing.Color.Black;
            this.RadThinCrust.Location = new System.Drawing.Point(5, 33);
            this.RadThinCrust.Name = "RadThinCrust";
            this.RadThinCrust.Size = new System.Drawing.Size(116, 24);
            this.RadThinCrust.TabIndex = 21;
            this.RadThinCrust.TabStop = true;
            this.RadThinCrust.Tag = "0";
            this.RadThinCrust.Text = "Thin Crust";
            this.RadThinCrust.UseVisualStyleBackColor = true;
            this.RadThinCrust.CheckedChanged += new System.EventHandler(this.RadThinCrust_CheckedChanged);
            // 
            // GrpToppings
            // 
            this.GrpToppings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.GrpToppings.Controls.Add(this.ChkGreenPeppers);
            this.GrpToppings.Controls.Add(this.ChkOlives);
            this.GrpToppings.Controls.Add(this.ChkBoise);
            this.GrpToppings.Controls.Add(this.ChkTomatose);
            this.GrpToppings.Controls.Add(this.ChkGratine);
            this.GrpToppings.Controls.Add(this.ChkExtraChees);
            this.GrpToppings.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GrpToppings.ForeColor = System.Drawing.Color.Red;
            this.GrpToppings.Location = new System.Drawing.Point(202, 171);
            this.GrpToppings.Margin = new System.Windows.Forms.Padding(2);
            this.GrpToppings.Name = "GrpToppings";
            this.GrpToppings.Padding = new System.Windows.Forms.Padding(2);
            this.GrpToppings.Size = new System.Drawing.Size(326, 150);
            this.GrpToppings.TabIndex = 23;
            this.GrpToppings.TabStop = false;
            this.GrpToppings.Text = "Toppings";
            // 
            // ChkGreenPeppers
            // 
            this.ChkGreenPeppers.AutoSize = true;
            this.ChkGreenPeppers.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ChkGreenPeppers.ForeColor = System.Drawing.Color.Black;
            this.ChkGreenPeppers.Location = new System.Drawing.Point(168, 112);
            this.ChkGreenPeppers.Margin = new System.Windows.Forms.Padding(2);
            this.ChkGreenPeppers.Name = "ChkGreenPeppers";
            this.ChkGreenPeppers.Size = new System.Drawing.Size(156, 24);
            this.ChkGreenPeppers.TabIndex = 24;
            this.ChkGreenPeppers.Tag = "1";
            this.ChkGreenPeppers.Text = "Green Peppers";
            this.ChkGreenPeppers.UseVisualStyleBackColor = true;
            this.ChkGreenPeppers.CheckedChanged += new System.EventHandler(this.ChkGreenPeppers_CheckedChanged);
            // 
            // ChkOlives
            // 
            this.ChkOlives.AutoSize = true;
            this.ChkOlives.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ChkOlives.ForeColor = System.Drawing.Color.Black;
            this.ChkOlives.Location = new System.Drawing.Point(168, 74);
            this.ChkOlives.Margin = new System.Windows.Forms.Padding(2);
            this.ChkOlives.Name = "ChkOlives";
            this.ChkOlives.Size = new System.Drawing.Size(83, 24);
            this.ChkOlives.TabIndex = 4;
            this.ChkOlives.Tag = "2";
            this.ChkOlives.Text = "Olives";
            this.ChkOlives.UseVisualStyleBackColor = true;
            this.ChkOlives.CheckedChanged += new System.EventHandler(this.ChkOlives_CheckedChanged);
            // 
            // ChkBoise
            // 
            this.ChkBoise.AutoSize = true;
            this.ChkBoise.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ChkBoise.ForeColor = System.Drawing.Color.Black;
            this.ChkBoise.Location = new System.Drawing.Point(168, 35);
            this.ChkBoise.Margin = new System.Windows.Forms.Padding(2);
            this.ChkBoise.Name = "ChkBoise";
            this.ChkBoise.Size = new System.Drawing.Size(80, 24);
            this.ChkBoise.TabIndex = 3;
            this.ChkBoise.Tag = "2";
            this.ChkBoise.Text = "Boisè";
            this.ChkBoise.UseVisualStyleBackColor = true;
            this.ChkBoise.CheckedChanged += new System.EventHandler(this.ChkBoise_CheckedChanged);
            // 
            // ChkTomatose
            // 
            this.ChkTomatose.AutoSize = true;
            this.ChkTomatose.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ChkTomatose.ForeColor = System.Drawing.Color.Black;
            this.ChkTomatose.Location = new System.Drawing.Point(4, 112);
            this.ChkTomatose.Margin = new System.Windows.Forms.Padding(2);
            this.ChkTomatose.Name = "ChkTomatose";
            this.ChkTomatose.Size = new System.Drawing.Size(114, 24);
            this.ChkTomatose.TabIndex = 2;
            this.ChkTomatose.Tag = "2";
            this.ChkTomatose.Text = "Tomatose";
            this.ChkTomatose.UseVisualStyleBackColor = true;
            this.ChkTomatose.CheckedChanged += new System.EventHandler(this.ChkTomatose_CheckedChanged);
            // 
            // ChkGratine
            // 
            this.ChkGratine.AutoSize = true;
            this.ChkGratine.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ChkGratine.ForeColor = System.Drawing.Color.Black;
            this.ChkGratine.Location = new System.Drawing.Point(4, 74);
            this.ChkGratine.Margin = new System.Windows.Forms.Padding(2);
            this.ChkGratine.Name = "ChkGratine";
            this.ChkGratine.Size = new System.Drawing.Size(95, 24);
            this.ChkGratine.TabIndex = 1;
            this.ChkGratine.Tag = "4";
            this.ChkGratine.Text = "Gratine";
            this.ChkGratine.UseVisualStyleBackColor = true;
            this.ChkGratine.CheckedChanged += new System.EventHandler(this.ChkGratine_CheckedChanged);
            // 
            // ChkExtraChees
            // 
            this.ChkExtraChees.AutoSize = true;
            this.ChkExtraChees.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ChkExtraChees.ForeColor = System.Drawing.Color.Black;
            this.ChkExtraChees.Location = new System.Drawing.Point(4, 35);
            this.ChkExtraChees.Margin = new System.Windows.Forms.Padding(2);
            this.ChkExtraChees.Name = "ChkExtraChees";
            this.ChkExtraChees.Size = new System.Drawing.Size(133, 24);
            this.ChkExtraChees.TabIndex = 0;
            this.ChkExtraChees.Tag = "3";
            this.ChkExtraChees.Text = "Extra Chees";
            this.ChkExtraChees.UseVisualStyleBackColor = true;
            this.ChkExtraChees.CheckedChanged += new System.EventHandler(this.ChkExtraChees_CheckedChanged);
            // 
            // GrpWhereToEat
            // 
            this.GrpWhereToEat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.GrpWhereToEat.Controls.Add(this.RadTakeOut);
            this.GrpWhereToEat.Controls.Add(this.RadEatIn);
            this.GrpWhereToEat.Font = new System.Drawing.Font("Microsoft JhengHei UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GrpWhereToEat.ForeColor = System.Drawing.Color.Red;
            this.GrpWhereToEat.Location = new System.Drawing.Point(202, 412);
            this.GrpWhereToEat.Name = "GrpWhereToEat";
            this.GrpWhereToEat.Size = new System.Drawing.Size(280, 109);
            this.GrpWhereToEat.TabIndex = 25;
            this.GrpWhereToEat.TabStop = false;
            this.GrpWhereToEat.Text = "Where To Eat";
            // 
            // RadTakeOut
            // 
            this.RadTakeOut.AutoSize = true;
            this.RadTakeOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RadTakeOut.ForeColor = System.Drawing.Color.Black;
            this.RadTakeOut.Location = new System.Drawing.Point(156, 56);
            this.RadTakeOut.Name = "RadTakeOut";
            this.RadTakeOut.Size = new System.Drawing.Size(107, 24);
            this.RadTakeOut.TabIndex = 23;
            this.RadTakeOut.TabStop = true;
            this.RadTakeOut.Text = "Take Out";
            this.RadTakeOut.UseVisualStyleBackColor = true;
            this.RadTakeOut.CheckedChanged += new System.EventHandler(this.RadTakeOut_CheckedChanged);
            // 
            // RadEatIn
            // 
            this.RadEatIn.AutoSize = true;
            this.RadEatIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RadEatIn.ForeColor = System.Drawing.Color.Black;
            this.RadEatIn.Location = new System.Drawing.Point(6, 56);
            this.RadEatIn.Name = "RadEatIn";
            this.RadEatIn.Size = new System.Drawing.Size(81, 24);
            this.RadEatIn.TabIndex = 22;
            this.RadEatIn.TabStop = true;
            this.RadEatIn.Text = "Eat in";
            this.RadEatIn.UseVisualStyleBackColor = true;
            this.RadEatIn.CheckedChanged += new System.EventHandler(this.RadEatIn_CheckedChanged);
            // 
            // ButOrderPizza
            // 
            this.ButOrderPizza.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.ButOrderPizza.ForeColor = System.Drawing.Color.Black;
            this.ButOrderPizza.Location = new System.Drawing.Point(304, 576);
            this.ButOrderPizza.Name = "ButOrderPizza";
            this.ButOrderPizza.Size = new System.Drawing.Size(114, 38);
            this.ButOrderPizza.TabIndex = 24;
            this.ButOrderPizza.Text = "Order Pizza";
            this.ButOrderPizza.UseVisualStyleBackColor = false;
            this.ButOrderPizza.Click += new System.EventHandler(this.ButOrderPizza_Click);
            // 
            // ButResetForm
            // 
            this.ButResetForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.ButResetForm.ForeColor = System.Drawing.Color.Black;
            this.ButResetForm.Location = new System.Drawing.Point(514, 576);
            this.ButResetForm.Name = "ButResetForm";
            this.ButResetForm.Size = new System.Drawing.Size(114, 38);
            this.ButResetForm.TabIndex = 26;
            this.ButResetForm.Text = "Reset Form ";
            this.ButResetForm.UseVisualStyleBackColor = false;
            this.ButResetForm.Click += new System.EventHandler(this.ButResetForm_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Modern No. 20", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(6, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 22);
            this.label2.TabIndex = 27;
            this.label2.Text = "Size :";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.groupBox1.Controls.Add(this.lbPrice);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.lbCrustType);
            this.groupBox1.Controls.Add(this.labe);
            this.groupBox1.Controls.Add(this.lbWhereToEat);
            this.groupBox1.Controls.Add(this.labeee);
            this.groupBox1.Controls.Add(this.lbToppings);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.lbSize);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Font = new System.Drawing.Font("Segoe Print", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.Red;
            this.groupBox1.Location = new System.Drawing.Point(592, 171);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(243, 384);
            this.groupBox1.TabIndex = 28;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Order";
            // 
            // lbPrice
            // 
            this.lbPrice.AutoSize = true;
            this.lbPrice.Font = new System.Drawing.Font("Stencil", 28F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPrice.ForeColor = System.Drawing.Color.Green;
            this.lbPrice.Location = new System.Drawing.Point(46, 309);
            this.lbPrice.Name = "lbPrice";
            this.lbPrice.Size = new System.Drawing.Size(110, 67);
            this.lbPrice.TabIndex = 36;
            this.lbPrice.Text = "$ 0";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe Print", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(-1, 261);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(244, 35);
            this.label8.TabIndex = 35;
            this.label8.Text = "---- Total Price ----";
            // 
            // lbCrustType
            // 
            this.lbCrustType.AutoSize = true;
            this.lbCrustType.Font = new System.Drawing.Font("Microsoft JhengHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCrustType.ForeColor = System.Drawing.Color.Black;
            this.lbCrustType.Location = new System.Drawing.Point(115, 219);
            this.lbCrustType.Name = "lbCrustType";
            this.lbCrustType.Size = new System.Drawing.Size(99, 23);
            this.lbCrustType.TabIndex = 34;
            this.lbCrustType.Text = "Thin Crust";
            // 
            // labe
            // 
            this.labe.AutoSize = true;
            this.labe.Font = new System.Drawing.Font("Modern No. 20", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labe.ForeColor = System.Drawing.Color.Black;
            this.labe.Location = new System.Drawing.Point(6, 217);
            this.labe.Name = "labe";
            this.labe.Size = new System.Drawing.Size(118, 22);
            this.labe.TabIndex = 33;
            this.labe.Text = "Crust Type :";
            // 
            // lbWhereToEat
            // 
            this.lbWhereToEat.AutoSize = true;
            this.lbWhereToEat.Font = new System.Drawing.Font("Microsoft JhengHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbWhereToEat.ForeColor = System.Drawing.Color.Black;
            this.lbWhereToEat.Location = new System.Drawing.Point(78, 167);
            this.lbWhereToEat.Name = "lbWhereToEat";
            this.lbWhereToEat.Size = new System.Drawing.Size(59, 23);
            this.lbWhereToEat.TabIndex = 32;
            this.lbWhereToEat.Text = "Eat In";
            // 
            // labeee
            // 
            this.labeee.AutoSize = true;
            this.labeee.Font = new System.Drawing.Font("Modern No. 20", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labeee.ForeColor = System.Drawing.Color.Black;
            this.labeee.Location = new System.Drawing.Point(6, 147);
            this.labeee.Name = "labeee";
            this.labeee.Size = new System.Drawing.Size(148, 22);
            this.labeee.TabIndex = 31;
            this.labeee.Text = "Where To Eat :";
            // 
            // lbToppings
            // 
            this.lbToppings.AutoSize = true;
            this.lbToppings.Font = new System.Drawing.Font("Microsoft JhengHei", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbToppings.ForeColor = System.Drawing.Color.Black;
            this.lbToppings.Location = new System.Drawing.Point(46, 105);
            this.lbToppings.MaximumSize = new System.Drawing.Size(200, 100);
            this.lbToppings.Name = "lbToppings";
            this.lbToppings.Size = new System.Drawing.Size(108, 21);
            this.lbToppings.TabIndex = 30;
            this.lbToppings.Text = "No Toppings";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Modern No. 20", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(6, 73);
            this.label3.MaximumSize = new System.Drawing.Size(440, 50);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 22);
            this.label3.TabIndex = 29;
            this.label3.Text = "Toppings :";
            // 
            // lbSize
            // 
            this.lbSize.AutoSize = true;
            this.lbSize.Font = new System.Drawing.Font("Microsoft Tai Le", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSize.ForeColor = System.Drawing.Color.Black;
            this.lbSize.Location = new System.Drawing.Point(56, 39);
            this.lbSize.Name = "lbSize";
            this.lbSize.Size = new System.Drawing.Size(22, 26);
            this.lbSize.TabIndex = 28;
            this.lbSize.Text = "L";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::PizzaOrderApp.Properties.Resources.pizza;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(886, 674);
            this.pictureBox1.TabIndex = 29;
            this.pictureBox1.TabStop = false;
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(108, 537);
            this.numericUpDown1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.ReadOnly = true;
            this.numericUpDown1.Size = new System.Drawing.Size(120, 28);
            this.numericUpDown1.TabIndex = 30;
            this.numericUpDown1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft JhengHei", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(19, 539);
            this.label4.MaximumSize = new System.Drawing.Size(200, 100);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 21);
            this.label4.TabIndex = 31;
            this.label4.Text = "Amount";
            // 
            // PizzaOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(919, 675);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.ButResetForm);
            this.Controls.Add(this.ButOrderPizza);
            this.Controls.Add(this.GrpWhereToEat);
            this.Controls.Add(this.GrpToppings);
            this.Controls.Add(this.GrpCrustType);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.GrpSize);
            this.Controls.Add(this.pictureBox1);
            this.Font = new System.Drawing.Font("Microsoft JhengHei UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Red;
            this.Name = "PizzaOrder";
            this.Text = "Pizza Project";
            this.GrpSize.ResumeLayout(false);
            this.GrpSize.PerformLayout();
            this.GrpCrustType.ResumeLayout(false);
            this.GrpCrustType.PerformLayout();
            this.GrpToppings.ResumeLayout(false);
            this.GrpToppings.PerformLayout();
            this.GrpWhereToEat.ResumeLayout(false);
            this.GrpWhereToEat.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox GrpSize;
        private System.Windows.Forms.RadioButton XXL;
        private System.Windows.Forms.RadioButton Xl;
        private System.Windows.Forms.RadioButton L;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox GrpCrustType;
        private System.Windows.Forms.RadioButton RadThickCrust;
        private System.Windows.Forms.RadioButton RadThinCrust;
        private System.Windows.Forms.GroupBox GrpToppings;
        private System.Windows.Forms.CheckBox ChkExtraChees;
        private System.Windows.Forms.CheckBox ChkGreenPeppers;
        private System.Windows.Forms.CheckBox ChkOlives;
        private System.Windows.Forms.CheckBox ChkBoise;
        private System.Windows.Forms.CheckBox ChkTomatose;
        private System.Windows.Forms.CheckBox ChkGratine;
        private System.Windows.Forms.GroupBox GrpWhereToEat;
        private System.Windows.Forms.RadioButton RadTakeOut;
        private System.Windows.Forms.RadioButton RadEatIn;
        private System.Windows.Forms.Button ButOrderPizza;
        private System.Windows.Forms.Button ButResetForm;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lbSize;
        private System.Windows.Forms.Label lbToppings;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label labe;
        private System.Windows.Forms.Label lbWhereToEat;
        private System.Windows.Forms.Label labeee;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lbCrustType;
        private System.Windows.Forms.Label lbPrice;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Label label4;
    }
}