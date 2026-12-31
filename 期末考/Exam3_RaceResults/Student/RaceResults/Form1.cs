using System;
using System.IO;
using System.Windows.Forms;

namespace RaceResults
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // 儲存有效的完賽秒數，最多可存放 30 筆。
        private int[] results = new int[30];

        // 記錄目前有效成績的筆數。
        private int count;

        // 記錄讀取到的無效資料筆數。
        private int invalidCount;

        // 記錄陣列存滿時，檔案是否仍有尚未讀取的資料。
        private bool hasUnreadData;

        private void openButton_Click(object sender, EventArgs e)
        {
            // 使用者取消選檔時，保留目前的成績與畫面。
            if (openFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            // 開始讀取新檔案前，清除前一次的畫面與統計資料。
            ResetDisplay();
            count = 0;
            invalidCount = 0;
            hasUnreadData = false;

            StreamReader reader = null;
            try
            {
                reader = File.OpenText(openFileDialog.FileName);

                // 讀到檔案結尾，或有效資料已達陣列容量時停止讀取。
                while (!reader.EndOfStream && count < results.Length)
                {
                    string line = reader.ReadLine();
                    int seconds;

                    // 只有整數且範圍介於 600 到 7200 才算有效成績。
                    if (int.TryParse(line, out seconds) && seconds >= 600 && seconds <= 7200)
                    {
                        results[count] = seconds;
                        count++;
                    }
                    else
                    {
                        invalidCount++;
                    }
                }

                // 陣列已存滿且尚未到達檔案結尾，表示仍有未讀資料。
                hasUnreadData = count == results.Length && !reader.EndOfStream;
                reader.Close();
                UpdateDisplay();

                if (hasUnreadData)
                {
                    statusLabel.Text = "已存滿 30 筆，檔案尚有未讀資料。";
                    MessageBox.Show("檔案已存滿 30 筆，尚有未讀資料。", "匯入提示");
                }
            }
            catch (Exception)
            {
                // 發生讀取錯誤時關閉檔案、清除畫面並停用報表匯出。
                CloseAfterError(reader);
                ResetDisplay();
                count = 0;
                invalidCount = 0;
                hasUnreadData = false;
                MessageBox.Show("讀取檔案時發生錯誤。", "讀取錯誤");
            }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            // 使用者取消儲存時，不建立報表，也不改變目前畫面。
            if (saveFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            StreamWriter writer = null;
            try
            {
                writer = File.CreateText(saveFileDialog.FileName);

                // 先寫入報表標題與統計摘要。
                writer.WriteLine("校園路跑成績報表");
                writer.WriteLine("有效筆數：" + count);
                writer.WriteLine("無效筆數：" + invalidCount);
                writer.WriteLine("尚有未讀資料：" + (hasUnreadData ? "是" : "否"));

                int fastest = results[0];
                int slowest = results[0];
                int total = 0;
                int qualified = 0;
                int i;

                // 計算最快、最慢、總和與 30 分鐘內完賽人數。
                for (i = 0; i < count; i++)
                {
                    if (results[i] < fastest)
                    {
                        fastest = results[i];
                    }
                    if (results[i] > slowest)
                    {
                        slowest = results[i];
                    }
                    total += results[i];
                    if (results[i] <= 1800)
                    {
                        qualified++;
                    }
                }

                writer.WriteLine("最快完賽秒數：" + fastest);
                writer.WriteLine("最慢完賽秒數：" + slowest);
                writer.WriteLine("平均完賽秒數：" + ((double)total / count).ToString("F2"));
                writer.WriteLine("30 分鐘內完賽人數：" + qualified);
                writer.WriteLine();
                writer.WriteLine("序號,完賽秒數,達標狀態");

                // 依照匯入順序寫入每筆有效成績。
                for (i = 0; i < count; i++)
                {
                    string status = results[i] <= 1800 ? "達標" : "未達標";
                    writer.WriteLine((i + 1) + "," + results[i] + "," + status);
                }
                writer.Close();
            }
            catch (Exception)
            {
                // 儲存失敗時關閉檔案，並保留目前已匯入的畫面。
                CloseAfterError(writer);
                MessageBox.Show("儲存報表時發生錯誤。", "儲存錯誤");
            }
        }

        private void UpdateDisplay()
        {
            int i;

            // 將有效成績依原始順序顯示在清單中。
            for (i = 0; i < count; i++)
            {
                resultsListBox.Items.Add((i + 1) + ". " + results[i] + " 秒");
            }

            validCountLabel.Text = count.ToString();
            invalidCountLabel.Text = invalidCount.ToString();
            if (count == 0)
            {
                statusLabel.Text = "沒有有效成績。";
                return;
            }

            int fastest = results[0];
            int slowest = results[0];
            int total = 0;
            int qualified = 0;

            // 逐筆計算統計資料。
            for (i = 0; i < count; i++)
            {
                if (results[i] < fastest)
                {
                    fastest = results[i];
                }
                if (results[i] > slowest)
                {
                    slowest = results[i];
                }
                total += results[i];
                if (results[i] <= 1800)
                {
                    qualified++;
                }
            }

            fastestLabel.Text = fastest.ToString();
            slowestLabel.Text = slowest.ToString();
            averageLabel.Text = ((double)total / count).ToString("F2");
            qualifiedLabel.Text = qualified.ToString();
            statusLabel.Text = "匯入完成。";
            SetExportAvailable(true);
        }

        // 已提供，供讀取新檔案時重設畫面。
        private void ResetDisplay()
        {
            resultsListBox.Items.Clear();
            validCountLabel.Text = "—";
            invalidCountLabel.Text = "—";
            fastestLabel.Text = "—";
            slowestLabel.Text = "—";
            averageLabel.Text = "—";
            qualifiedLabel.Text = "—";
            statusLabel.Text = "";
            SetExportAvailable(false);
        }

        // 已提供，供有效筆數改變後切換儲存按鈕的狀態。
        private void SetExportAvailable(bool available)
        {
            saveButton.Enabled = available;
        }

        // 已提供。讀寫途中發生例外時，可呼叫本方法收尾。
        private void CloseAfterError(IDisposable file)
        {
            if (file != null)
            {
                try
                {
                    file.Dispose();
                }
                catch (Exception)
                {
                    // 保留原本的讀寫錯誤，由呼叫端顯示。
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
