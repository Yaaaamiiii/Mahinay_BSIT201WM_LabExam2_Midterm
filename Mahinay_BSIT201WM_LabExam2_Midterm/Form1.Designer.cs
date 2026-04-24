namespace Mahinay_BSIT201WM_LabExam2_Midterm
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
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Text = "Lee Foods Inc. - Point of Sale";

            // Group Box for Item Selection
            System.Windows.Forms.GroupBox itemGroupBox = new System.Windows.Forms.GroupBox();
            itemGroupBox.Text = "Select Item";
            itemGroupBox.Location = new System.Drawing.Point(20, 20);
            itemGroupBox.Size = new System.Drawing.Size(750, 300);

            // PictureBox controls for items
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.pictureBox7 = new System.Windows.Forms.PictureBox();
            this.pictureBox8 = new System.Windows.Forms.PictureBox();
            this.pictureBox9 = new System.Windows.Forms.PictureBox();
            this.pictureBox10 = new System.Windows.Forms.PictureBox();
            this.pictureBox11 = new System.Windows.Forms.PictureBox();
            this.pictureBox12 = new System.Windows.Forms.PictureBox();
            this.pictureBox13 = new System.Windows.Forms.PictureBox();
            this.pictureBox14 = new System.Windows.Forms.PictureBox();
            this.pictureBox15 = new System.Windows.Forms.PictureBox();
            this.pictureBox16 = new System.Windows.Forms.PictureBox();
            this.pictureBox17 = new System.Windows.Forms.PictureBox();
            this.pictureBox18 = new System.Windows.Forms.PictureBox();
            this.pictureBox19 = new System.Windows.Forms.PictureBox();
            this.pictureBox20 = new System.Windows.Forms.PictureBox();

            // Setup PictureBoxes in grid (5 columns, 4 rows)
            System.Windows.Forms.PictureBox[] pictureBoxes = { pictureBox1, pictureBox2, pictureBox3, pictureBox4, pictureBox5,
                                                                pictureBox6, pictureBox7, pictureBox8, pictureBox9, pictureBox10,
                                                                pictureBox11, pictureBox12, pictureBox13, pictureBox14, pictureBox15,
                                                                pictureBox16, pictureBox17, pictureBox18, pictureBox19, pictureBox20 };

            int col = 0;
            int row = 0;
            foreach (var pb in pictureBoxes)
            {
                ((System.ComponentModel.ISupportInitialize)pb).BeginInit();
                pb.Size = new System.Drawing.Size(140, 60);
                pb.Location = new System.Drawing.Point(10 + (col * 150), 20 + (row * 70));
                pb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                pb.Cursor = System.Windows.Forms.Cursors.Hand;
                itemGroupBox.Controls.Add(pb);
                ((System.ComponentModel.ISupportInitialize)pb).EndInit();

                col++;
                if (col >= 5)
                {
                    col = 0;
                    row++;
                }
            }

            this.Controls.Add(itemGroupBox);

            // Group Box for Discount Options
            System.Windows.Forms.GroupBox discountGroupBox = new System.Windows.Forms.GroupBox();
            discountGroupBox.Text = "Discount Options";
            discountGroupBox.Location = new System.Drawing.Point(20, 330);
            discountGroupBox.Size = new System.Drawing.Size(750, 150);

            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton3 = new System.Windows.Forms.RadioButton();
            this.radioButton4 = new System.Windows.Forms.RadioButton();

            this.radioButton1.Text = "No Discount";
            this.radioButton1.Location = new System.Drawing.Point(20, 30);
            this.radioButton1.Size = new System.Drawing.Size(120, 20);
            this.radioButton1.Checked = true;

            this.radioButton2.Text = "Discount Card (30%)";
            this.radioButton2.Location = new System.Drawing.Point(20, 60);
            this.radioButton2.Size = new System.Drawing.Size(150, 20);

            this.radioButton3.Text = "Employee (15%)";
            this.radioButton3.Location = new System.Drawing.Point(20, 90);
            this.radioButton3.Size = new System.Drawing.Size(150, 20);

            this.radioButton4.Text = "Senior Citizen (30%)";
            this.radioButton4.Location = new System.Drawing.Point(20, 120);
            this.radioButton4.Size = new System.Drawing.Size(150, 20);

            discountGroupBox.Controls.Add(this.radioButton1);
            discountGroupBox.Controls.Add(this.radioButton2);
            discountGroupBox.Controls.Add(this.radioButton3);
            discountGroupBox.Controls.Add(this.radioButton4);

            this.Controls.Add(discountGroupBox);

            // Group Box for Summary
            System.Windows.Forms.GroupBox summaryGroupBox = new System.Windows.Forms.GroupBox();
            summaryGroupBox.Text = "Transaction Summary";
            summaryGroupBox.Location = new System.Drawing.Point(800, 20);
            summaryGroupBox.Size = new System.Drawing.Size(170, 200);

            System.Windows.Forms.Label cashLabel = new System.Windows.Forms.Label();
            cashLabel.Text = "Cash Rendered:";
            cashLabel.Location = new System.Drawing.Point(10, 30);
            cashLabel.Size = new System.Drawing.Size(90, 20);

            this.cashRenderedTextBox = new System.Windows.Forms.TextBox();
            this.cashRenderedTextBox.Location = new System.Drawing.Point(10, 50);
            this.cashRenderedTextBox.Size = new System.Drawing.Size(140, 20);
            this.cashRenderedTextBox.ReadOnly = true;

            System.Windows.Forms.Label changeLabel = new System.Windows.Forms.Label();
            changeLabel.Text = "Change:";
            changeLabel.Location = new System.Drawing.Point(10, 80);
            changeLabel.Size = new System.Drawing.Size(50, 20);

            this.changeTextBox = new System.Windows.Forms.TextBox();
            this.changeTextBox.Location = new System.Drawing.Point(10, 100);
            this.changeTextBox.Size = new System.Drawing.Size(140, 20);
            this.changeTextBox.ReadOnly = true;

            summaryGroupBox.Controls.Add(cashLabel);
            summaryGroupBox.Controls.Add(this.cashRenderedTextBox);
            summaryGroupBox.Controls.Add(changeLabel);
            summaryGroupBox.Controls.Add(this.changeTextBox);

            this.Controls.Add(summaryGroupBox);

            // Input Fields
            System.Windows.Forms.Label quantityLabel = new System.Windows.Forms.Label();
            quantityLabel.Text = "Quantity:";
            quantityLabel.Location = new System.Drawing.Point(800, 240);
            quantityLabel.Size = new System.Drawing.Size(70, 20);

            this.quantityTextBox = new System.Windows.Forms.TextBox();
            this.quantityTextBox.Location = new System.Drawing.Point(800, 260);
            this.quantityTextBox.Size = new System.Drawing.Size(170, 20);

            System.Windows.Forms.Label priceLabel = new System.Windows.Forms.Label();
            priceLabel.Text = "Price:";
            priceLabel.Location = new System.Drawing.Point(800, 290);
            priceLabel.Size = new System.Drawing.Size(50, 20);

            this.priceTextBox = new System.Windows.Forms.TextBox();
            this.priceTextBox.Location = new System.Drawing.Point(800, 310);
            this.priceTextBox.Size = new System.Drawing.Size(170, 20);
            this.priceTextBox.ReadOnly = true;

            this.Controls.Add(quantityLabel);
            this.Controls.Add(this.quantityTextBox);
            this.Controls.Add(priceLabel);
            this.Controls.Add(this.priceTextBox);

            // Item Name
            System.Windows.Forms.Label itemNameLabel = new System.Windows.Forms.Label();
            itemNameLabel.Text = "Item:";
            itemNameLabel.Location = new System.Drawing.Point(800, 340);
            itemNameLabel.Size = new System.Drawing.Size(50, 20);

            this.itemNameTextBox = new System.Windows.Forms.TextBox();
            this.itemNameTextBox.Location = new System.Drawing.Point(800, 360);
            this.itemNameTextBox.Size = new System.Drawing.Size(170, 20);
            this.itemNameTextBox.ReadOnly = true;

            this.Controls.Add(itemNameLabel);
            this.Controls.Add(this.itemNameTextBox);

            // Discount Display
            System.Windows.Forms.Label discountLabel = new System.Windows.Forms.Label();
            discountLabel.Text = "Discount Amount:";
            discountLabel.Location = new System.Drawing.Point(800, 390);
            discountLabel.Size = new System.Drawing.Size(100, 20);

            this.discountTextBox = new System.Windows.Forms.TextBox();
            this.discountTextBox.Location = new System.Drawing.Point(800, 410);
            this.discountTextBox.Size = new System.Drawing.Size(170, 20);
            this.discountTextBox.ReadOnly = true;

            this.Controls.Add(discountLabel);
            this.Controls.Add(this.discountTextBox);

            // Discounted Amount
            System.Windows.Forms.Label discountedLabel = new System.Windows.Forms.Label();
            discountedLabel.Text = "Discounted Amount:";
            discountedLabel.Location = new System.Drawing.Point(800, 440);
            discountedLabel.Size = new System.Drawing.Size(120, 20);

            this.discountedTextBox = new System.Windows.Forms.TextBox();
            this.discountedTextBox.Location = new System.Drawing.Point(800, 460);
            this.discountedTextBox.Size = new System.Drawing.Size(170, 20);
            this.discountedTextBox.ReadOnly = true;

            this.Controls.Add(discountedLabel);
            this.Controls.Add(this.discountedTextBox);

            // DataGridView for transactions
            this.transactionDataGridView = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)this.transactionDataGridView).BeginInit();
            this.transactionDataGridView.Location = new System.Drawing.Point(20, 500);
            this.transactionDataGridView.Size = new System.Drawing.Size(950, 170);
            this.transactionDataGridView.ColumnCount = 5;
            this.transactionDataGridView.Columns[0].Name = "Item";
            this.transactionDataGridView.Columns[1].Name = "Quantity";
            this.transactionDataGridView.Columns[2].Name = "Price";
            this.transactionDataGridView.Columns[3].Name = "Discount";
            this.transactionDataGridView.Columns[4].Name = "Total";
            ((System.ComponentModel.ISupportInitialize)this.transactionDataGridView).EndInit();

            this.Controls.Add(this.transactionDataGridView);
        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.PictureBox pictureBox6;
        private System.Windows.Forms.PictureBox pictureBox7;
        private System.Windows.Forms.PictureBox pictureBox8;
        private System.Windows.Forms.PictureBox pictureBox9;
        private System.Windows.Forms.PictureBox pictureBox10;
        private System.Windows.Forms.PictureBox pictureBox11;
        private System.Windows.Forms.PictureBox pictureBox12;
        private System.Windows.Forms.PictureBox pictureBox13;
        private System.Windows.Forms.PictureBox pictureBox14;
        private System.Windows.Forms.PictureBox pictureBox15;
        private System.Windows.Forms.PictureBox pictureBox16;
        private System.Windows.Forms.PictureBox pictureBox17;
        private System.Windows.Forms.PictureBox pictureBox18;
        private System.Windows.Forms.PictureBox pictureBox19;
        private System.Windows.Forms.PictureBox pictureBox20;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton3;
        private System.Windows.Forms.RadioButton radioButton4;
        private System.Windows.Forms.TextBox cashRenderedTextBox;
        private System.Windows.Forms.TextBox changeTextBox;
        private System.Windows.Forms.TextBox quantityTextBox;
        private System.Windows.Forms.TextBox priceTextBox;
        private System.Windows.Forms.TextBox itemNameTextBox;
        private System.Windows.Forms.TextBox discountTextBox;
        private System.Windows.Forms.TextBox discountedTextBox;
        private System.Windows.Forms.DataGridView transactionDataGridView;
    }
}

