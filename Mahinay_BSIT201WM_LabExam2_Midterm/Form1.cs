using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mahinay_BSIT201WM_LabExam2_Midterm
{
    public partial class Form1 : Form
    {
        private double totalItems = 0;
        private double totalDiscountAmount = 0;
        private double totalSales = 0;
        private int currentSelectedIndex = -1;

        private string[] itemNames = { "Adobo", "Fried Fish", "Grilled Pork", "Lumpia", "Sinigang",
                                       "Kare-Kare", "Tinola", "Bistek", "Caldereta", "Lapu-Lapu",
                                       "Chicken BBQ", "Fried Chicken", "Spring Roll", "Egg Roll", "Pancit",
                                       "Fried Rice", "Shrimp Tempura", "Fish Cake", "Pork Sisig", "Tapa" };
        private double[] prices = { 89.50, 99.00, 190.50, 121.50, 599.50,
                                    91.50, 81.50, 71.50, 211.50, 576.00,
                                    199.50, 99.00, 190.50, 121.50, 599.50,
                                    91.50, 81.50, 71.50, 211.50, 576.00 };

        public Form1()
        {
            InitializeComponent();
            SetupPictureBoxes();
            AttachEventHandlers();
        }

        private void SetupPictureBoxes()
        {
            System.Windows.Forms.PictureBox[] pictureBoxes = { pictureBox1, pictureBox2, pictureBox3, pictureBox4, pictureBox5,
                                                                pictureBox6, pictureBox7, pictureBox8, pictureBox9, pictureBox10,
                                                                pictureBox11, pictureBox12, pictureBox13, pictureBox14, pictureBox15,
                                                                pictureBox16, pictureBox17, pictureBox18, pictureBox19, pictureBox20 };

            for (int i = 0; i < pictureBoxes.Length; i++)
            {
                pictureBoxes[i].BackColor = System.Drawing.Color.LightGray;
                pictureBoxes[i].Tag = i;
                pictureBoxes[i].Click += PictureBox_Click_Handler;

                System.Windows.Forms.Label label = new System.Windows.Forms.Label();
                label.Text = itemNames[i] + "\n₱" + prices[i].ToString("F2");
                label.Dock = System.Windows.Forms.DockStyle.Fill;
                label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                label.Font = new System.Drawing.Font("Arial", 7, System.Drawing.FontStyle.Bold);
                label.AutoSize = false;
                pictureBoxes[i].Controls.Add(label);
            }
        }

        private void AttachEventHandlers()
        {
            quantityTextBox.KeyPress += quantityTextBox_KeyPress;
            radioButton1.CheckedChanged += radioButton1_CheckedChanged;
            radioButton2.CheckedChanged += radioButton2_CheckedChanged;
            radioButton3.CheckedChanged += radioButton3_CheckedChanged;
            radioButton4.CheckedChanged += radioButton4_CheckedChanged;
        }

        private void PictureBox_Click_Handler(object sender, EventArgs e)
        {
            System.Windows.Forms.PictureBox pb = sender as System.Windows.Forms.PictureBox;
            if (pb != null && pb.Tag != null)
            {
                int index = (int)pb.Tag;
                RecordItemSelection(index);
            }
        }

        private void RecordItemSelection(int index)
        {
            currentSelectedIndex = index;

            itemNameTextBox.Text = itemNames[index];
            priceTextBox.Text = prices[index].ToString("F2");
            quantityTextBox.Clear();
            quantityTextBox.Focus();

            HighlightSelectedBox(index);
        }

        private void HighlightSelectedBox(int index)
        {
            System.Windows.Forms.PictureBox[] pictureBoxes = { pictureBox1, pictureBox2, pictureBox3, pictureBox4, pictureBox5,
                                                                pictureBox6, pictureBox7, pictureBox8, pictureBox9, pictureBox10,
                                                                pictureBox11, pictureBox12, pictureBox13, pictureBox14, pictureBox15,
                                                                pictureBox16, pictureBox17, pictureBox18, pictureBox19, pictureBox20 };

            for (int i = 0; i < pictureBoxes.Length; i++)
            {
                if (i == index)
                {
                    pictureBoxes[i].BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
                    pictureBoxes[i].BackColor = System.Drawing.Color.Yellow;
                }
                else
                {
                    pictureBoxes[i].BorderStyle = System.Windows.Forms.BorderStyle.None;
                    pictureBoxes[i].BackColor = System.Drawing.Color.LightGray;
                }
            }
        }

        private void quantity_price_Convert()
        {
            try
            {
                if (int.TryParse(quantityTextBox.Text, out int qty) && qty > 0)
                {
                    if (double.TryParse(priceTextBox.Text, out double price))
                    {
                        // Valid input
                    }
                    else
                    {
                        MessageBox.Show("Invalid data input in price");
                        quantityTextBox.Clear();
                        quantityTextBox.Focus();
                    }
                }
                else
                {
                    MessageBox.Show("Invalid data input in quantity");
                    quantityTextBox.Clear();
                    quantityTextBox.Focus();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Invalid data input in quantity");
                quantityTextBox.Clear();
                quantityTextBox.Focus();
            }
        }

        private void computation_Formula_and_DisplayData()
        {
            if (!int.TryParse(quantityTextBox.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Invalid data input in quantity");
                quantityTextBox.Clear();
                quantityTextBox.Focus();
                return;
            }

            if (!double.TryParse(priceTextBox.Text, out double price))
            {
                MessageBox.Show("Invalid data input in price");
                quantityTextBox.Clear();
                quantityTextBox.Focus();
                return;
            }

            double discount_amt = 0;

            if (radioButton1.Checked)
            {
                discount_amt = (qty * price) * 0;
            }
            else if (radioButton2.Checked)
            {
                discount_amt = (qty * price) * 0.30;
            }
            else if (radioButton3.Checked)
            {
                discount_amt = (qty * price) * 0.15;
            }
            else if (radioButton4.Checked)
            {
                discount_amt = (qty * price) * 0.30;
            }

            double discountedAmount = (qty * price) - discount_amt;

            discountTextBox.Text = discount_amt.ToString("F2");
            discountedTextBox.Text = discountedAmount.ToString("F2");

            // Update totals
            totalItems += qty;
            totalDiscountAmount += discount_amt;
            totalSales += discountedAmount;

            // Add to DataGridView
            transactionDataGridView.Rows.Add(
                itemNameTextBox.Text,
                qty,
                price.ToString("F2"),
                discount_amt.ToString("F2"),
                discountedAmount.ToString("F2")
            );

            // Display totals
            UpdateTotalsDisplay();

            // Clear inputs for next transaction
            quantityTextBox.Clear();
            itemNameTextBox.Clear();
            priceTextBox.Clear();
            discountTextBox.Clear();
            discountedTextBox.Clear();
            radioButton1.Checked = true;

            // Reset highlight
            ResetBoxHighlight();
            quantityTextBox.Focus();
        }

        private void ResetBoxHighlight()
        {
            System.Windows.Forms.PictureBox[] pictureBoxes = { pictureBox1, pictureBox2, pictureBox3, pictureBox4, pictureBox5,
                                                                pictureBox6, pictureBox7, pictureBox8, pictureBox9, pictureBox10,
                                                                pictureBox11, pictureBox12, pictureBox13, pictureBox14, pictureBox15,
                                                                pictureBox16, pictureBox17, pictureBox18, pictureBox19, pictureBox20 };

            foreach (var pb in pictureBoxes)
            {
                pb.BorderStyle = System.Windows.Forms.BorderStyle.None;
                pb.BackColor = System.Drawing.Color.LightGray;
            }
        }

        private void UpdateTotalsDisplay()
        {
            cashRenderedTextBox.Text = totalSales.ToString("F2");
            changeTextBox.Text = totalDiscountAmount.ToString("F2");
        }

        private void quantityTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                quantity_price_Convert();
                computation_Formula_and_DisplayData();
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked && !string.IsNullOrEmpty(quantityTextBox.Text) && !string.IsNullOrEmpty(priceTextBox.Text))
            {
                UpdateDiscountDisplay();
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked && !string.IsNullOrEmpty(quantityTextBox.Text) && !string.IsNullOrEmpty(priceTextBox.Text))
            {
                UpdateDiscountDisplay();
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton3.Checked && !string.IsNullOrEmpty(quantityTextBox.Text) && !string.IsNullOrEmpty(priceTextBox.Text))
            {
                UpdateDiscountDisplay();
            }
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton4.Checked && !string.IsNullOrEmpty(quantityTextBox.Text) && !string.IsNullOrEmpty(priceTextBox.Text))
            {
                UpdateDiscountDisplay();
            }
        }

        private void UpdateDiscountDisplay()
        {
            if (!int.TryParse(quantityTextBox.Text, out int qty) || !double.TryParse(priceTextBox.Text, out double price))
                return;

            double discount_amt = 0;

            if (radioButton1.Checked)
            {
                discount_amt = (qty * price) * 0;
            }
            else if (radioButton2.Checked)
            {
                discount_amt = (qty * price) * 0.30;
            }
            else if (radioButton3.Checked)
            {
                discount_amt = (qty * price) * 0.15;
            }
            else if (radioButton4.Checked)
            {
                discount_amt = (qty * price) * 0.30;
            }

            double discountedAmount = (qty * price) - discount_amt;

            discountTextBox.Text = discount_amt.ToString("F2");
            discountedTextBox.Text = discountedAmount.ToString("F2");
        }
    }
}
