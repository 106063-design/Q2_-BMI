using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Q2_計算BMI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                // 1. 宣告變數
                double height = 0.0;
                double weight = 0.0;
                double bmi = 0.0;
                string resultText = "";

                // 2. 獲取並驗證輸入
                if (!double.TryParse(textBox1.Text, out height) || !double.TryParse(textBox2.Text, out weight))
                {
                    // 錯誤處理：如果輸入不是有效的數字
                    MessageBox.Show("請輸入有效的身高和體重數值。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 簡單的輸入檢查
                if (height <= 0 || weight <= 0)
                {
                    MessageBox.Show("身高和體重必須大於零。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }


                // 3. 處理身高單位轉換 (將公分轉換為公尺)
                // 截圖顯示有 radioButton1 (公分) 和 radioButton2 (公尺)

                // 判斷是否選中了「公分」選項 (假設 radioButton1 是公分)
                if (radioButton1.Checked)
                {
                    // 如果輸入的是「公分」，則除以 100 轉換為「公尺」
                    height = height / 100.0;
                }
                // 如果選中 radioButton2 (公尺)，則 height 已經是公尺，無需轉換。
                // 如果兩個都沒選，可以考慮給出提示或預設一個單位。


                // 4. 計算 BMI
                // BMI = 體重(公斤) / 身高(公尺)^2
                bmi = weight / (height * height);


                // 5. 判斷 BMI 等級
                string bmiCategory = "";

                /* * 體重過輕: BMI < 18.5
                 * 健康體重: 18.5 <= BMI < 24
                 * 體重過重: 24 <= BMI < 27
                 * 肥胖:      BMI >= 27
                 */

                if (bmi >= 27)
                {
                    bmiCategory = "肥胖";
                }
                else if (bmi >= 24) // 24 <= BMI < 27
                {
                    bmiCategory = "體重過重";
                }
                else if (bmi >= 18.5) // 18.5 <= BMI < 24
                {
                    bmiCategory = "健康體重";
                }
                else // BMI < 18.5
                {
                    bmiCategory = "體重過輕";
                }


                // 6. 顯示結果 (四捨五入到小數點後兩位)
                // 使用 Math.Round 進行四捨五入
                double roundedBmi = Math.Round(bmi, 2);

                // 組合最終顯示的文字
                resultText = $"BMI值: {roundedBmi.ToString()} ({bmiCategory})";

                // 假設你用一個名為 label4 的 Label 來顯示結果
                // 你需要將你的結果標籤的 Name 屬性設置為 label4
                label2.Text = resultText;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
