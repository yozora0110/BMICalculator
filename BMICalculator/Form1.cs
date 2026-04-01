using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BMICalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.AcceptButton = btnCalc;
            txtHeight.TabIndex = 0;
            txtWeight.TabIndex = 1;
            btnCalc.TabIndex = 2;
            btnClear.TabIndex = 3;
        }

        

        

        // 這是「清除」按鈕的功能 (加分用)
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtHeight.Clear();
            txtWeight.Clear();
            lblResult.Text = "等待計算...";
            lblResult.BackColor = SystemColors.Control;
            lblResult.ForeColor = Color.Black;
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            if (!Double.TryParse(this.txtHeight.Text, out double height) || height <= 0 ||
                !Double.TryParse(this.txtWeight.Text, out double weight) || weight <= 0)
            {
                MessageBox.Show("請輸入正確的身高(cm)與體重(kg)數字！", "提醒");
                return;
            }

            // BMI 計算公式 (公分轉公尺)
            double heightInMeters = height / 100.0;
            double bmi = Math.Round(weight / (heightInMeters * heightInMeters), 2);

            // 標準分類判斷
            string category = "";
            Color themeColor = Color.Gray;

            if (bmi < 18.5)
            {
                category = "過輕";
                themeColor = Color.DodgerBlue;
            }
            else if (bmi >= 18.5 && bmi < 24)
            {
                category = "正常";
                themeColor = Color.DarkGreen;
            }
            else if (bmi >= 24 && bmi < 27)
            {
                category = "過重";
                themeColor = Color.Orange;
            }
            else
            {
                category = "肥胖";
                themeColor = Color.Firebrick;
            }

            // 顯示結果
            lblResult.BackColor = themeColor;
            lblResult.ForeColor = Color.White;
            lblResult.Text = $"{bmi} ({category})";
        }
    }



}

