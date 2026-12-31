using System.Windows.Forms;

namespace PrintShop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, System.EventArgs e)
        {
        }

        private void calculateButton_Click(object sender, System.EventArgs e)
        {
            // 讀取張數，並確認輸入內容是 1 到 100 之間的整數。
            int copies;

            if (!int.TryParse(copiesTextBox.Text, out copies) || copies < 1 || copies > 100)
            {
                // 輸入無效時顯示錯誤訊息，並清除上一次的計算結果。
                errorLabel.Text = "請輸入 1 到 100 之間的整數。";
                unitPriceLabel.Text = "—";
                bindingFeeLabel.Text = "—";
                totalLabel.Text = "—";
                return;
            }

            int unitPrice;

            // 黑白列印在 30 張以上享有每張 1 元的優惠，彩色列印每張 5 元。
            if (blackAndWhiteRadioButton.Checked)
            {
                if (copies < 30)
                {
                    unitPrice = 2;
                }
                else
                {
                    unitPrice = 1;
                }
            }
            else
            {
                unitPrice = 5;
            }

            int bindingFee;

            // 勾選裝訂時，每筆加收 10 元。
            if (bindingCheckBox.Checked)
            {
                bindingFee = 10;
            }
            else
            {
                bindingFee = 0;
            }

            // 計算應付金額，並將結果顯示在表單上。
            int total = copies * unitPrice + bindingFee;

            errorLabel.Text = "";
            unitPriceLabel.Text = unitPrice.ToString() + " 元";
            bindingFeeLabel.Text = bindingFee.ToString() + " 元";
            totalLabel.Text = total.ToString() + " 元";
        }

        private void clearButton_Click(object sender, System.EventArgs e)
        {
            // 清空輸入內容，並恢復表單的初始狀態。
            copiesTextBox.Text = "";
            blackAndWhiteRadioButton.Checked = true;
            colorRadioButton.Checked = false;
            bindingCheckBox.Checked = false;
            errorLabel.Text = "";
            unitPriceLabel.Text = "—";
            bindingFeeLabel.Text = "—";
            totalLabel.Text = "—";
        }
    }
}
