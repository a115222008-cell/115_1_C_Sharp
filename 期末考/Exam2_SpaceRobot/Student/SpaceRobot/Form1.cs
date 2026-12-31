using System;
using System.Windows.Forms;

namespace SpaceRobot
{
    public partial class Form1 : Form
    {
        // 遊戲目前的能量、水晶數量與掃描器充能狀態。
        private int energy = 12;
        private int crystals = 0;
        private bool scannerCharged = false;
        private Random random = new Random();

        public Form1()
        {
            InitializeComponent();
            UpdateStatus();
        }

        private void safeButton_Click(object sender, EventArgs e)
        {
            // 代號 1 代表安全路線。
            PlayTurn(1);
        }

        private void challengeButton_Click(object sender, EventArgs e)
        {
            // 代號 2 代表挑戰路線。
            PlayTurn(2);
        }

        private void PlayTurn(int route)
        {
            // 記錄回合開始時的充能狀態，挑戰路線的消耗與獎勵都依此判斷。
            bool wasCharged = scannerCharged;
            int cost = 2;

            if (route == 2)
            {
                // 已充能的挑戰路線消耗 3 點，未充能時消耗 4 點。
                if (wasCharged)
                {
                    cost = 3;
                }
                else
                {
                    cost = 4;
                }
            }

            if (energy < cost)
            {
                // 能量不足時不扣除能量、不擲骰，也不改變圖片與充能狀態。
                messageLabel.Text = "能量不足，無法走這條路線。";
                return;
            }

            int roll = 0;
            if (route == 2)
            {
                // 只有成功執行挑戰路線時才擲六面骰。
                roll = random.Next(1, 7);
            }

            // 先計算本回合獎勵，再透過 ref 參數更新表單中的數值。
            int reward = GetReward(route, wasCharged, roll);
            ApplyTurn(cost, reward, ref energy, ref crystals);

            if (route == 1)
            {
                // 安全路線會取得水晶並使掃描器充能。
                scannerCharged = true;
                readyPictureBox.Visible = false;
                safePictureBox.Visible = true;
                challengePictureBox.Visible = false;
                messageLabel.Text = "走安全路線，獲得 4 顆水晶。";
            }
            else
            {
                // 挑戰路線結束後掃描器會變成未充能。
                scannerCharged = false;
                readyPictureBox.Visible = false;
                safePictureBox.Visible = false;
                challengePictureBox.Visible = true;
                messageLabel.Text = "擲出 " + roll + " 點，獲得 " + reward + " 顆水晶。";
            }

            UpdateStatus();

            // 先檢查是否達到水晶目標，再檢查能量是否已不足以走安全路線。
            if (crystals >= 44)
            {
                messageLabel.Text += " 過關！";
                SetRouteButtonsEnabled(false);
            }
            else if (energy < 2)
            {
                messageLabel.Text += " 能量不足，闖關失敗。";
                SetRouteButtonsEnabled(false);
            }
        }

        private int GetReward(int route, bool wasCharged, int roll)
        {
            // 安全路線固定取得 4 顆水晶，不需要骰子點數。
            if (route == 1)
            {
                return 4;
            }

            // 挑戰路線的基礎獎勵取決於回合開始時是否已充能。
            int reward;
            if (wasCharged)
            {
                reward = 18;
            }
            else
            {
                reward = 9;
            }

            if (roll <= 2)
            {
                // 骰子點數 1～2 時減少 3 顆水晶。
                reward -= 3;
            }
            else if (roll == 6)
            {
                // 骰子點數 6 時增加 4 顆水晶。
                reward += 4;
            }

            return reward;
        }

        private void ApplyTurn(int cost, int reward, ref int energy, ref int crystals)
        {
            // 使用 ref 直接更新傳入的能量與水晶欄位。
            energy -= cost;
            crystals += reward;
        }

        // 專案提供這個方法來顯示目前的能量、水晶及掃描器狀態。
        private void UpdateStatus()
        {
            energyLabel.Text = energy.ToString();
            crystalsLabel.Text = crystals.ToString();
            if (scannerCharged)
            {
                scannerLabel.Text = "掃描器：已充能";
            }
            else
            {
                scannerLabel.Text = "掃描器：未充能";
            }
        }

        // 專案提供這個方法來切換兩個路線按鈕的可用狀態。
        private void SetRouteButtonsEnabled(bool enabled)
        {
            safeButton.Enabled = enabled;
            challengeButton.Enabled = enabled;
        }

        private void restartButton_Click(object sender, EventArgs e)
        {
            // 將遊戲資料恢復為初始狀態。
            energy = 12;
            crystals = 0;
            scannerCharged = false;
            readyPictureBox.Visible = true;
            safePictureBox.Visible = false;
            challengePictureBox.Visible = false;
            messageLabel.Text = "請選擇一條路線。";
            // 更新畫面上的數值，並重新啟用兩條路線按鈕。
            UpdateStatus();
            SetRouteButtonsEnabled(true);
        }
    }
}
