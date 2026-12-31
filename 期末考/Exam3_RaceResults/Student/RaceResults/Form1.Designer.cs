using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace RaceResults
{
    partial class Form1
    {
        private IContainer components;
        private Label titleLabel;
        private Label instructionsLabel;
        private Button openButton;
        private Button saveButton;
        private Label statusLabel;
        private Label listCaptionLabel;
        private ListBox resultsListBox;
        private GroupBox statisticsGroupBox;
        private Label validCountCaptionLabel;
        private Label validCountLabel;
        private Label invalidCountCaptionLabel;
        private Label invalidCountLabel;
        private Label fastestCaptionLabel;
        private Label fastestLabel;
        private Label slowestCaptionLabel;
        private Label slowestLabel;
        private Label averageCaptionLabel;
        private Label averageLabel;
        private Label qualifiedCaptionLabel;
        private Label qualifiedLabel;
        private OpenFileDialog openFileDialog;
        private SaveFileDialog saveFileDialog;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            openFileDialog = new OpenFileDialog();
            saveFileDialog = new SaveFileDialog();
            titleLabel = new Label();
            instructionsLabel = new Label();
            openButton = new Button();
            saveButton = new Button();
            statusLabel = new Label();
            listCaptionLabel = new Label();
            resultsListBox = new ListBox();
            statisticsGroupBox = new GroupBox();
            validCountCaptionLabel = new Label();
            validCountLabel = new Label();
            invalidCountCaptionLabel = new Label();
            invalidCountLabel = new Label();
            fastestCaptionLabel = new Label();
            fastestLabel = new Label();
            slowestCaptionLabel = new Label();
            slowestLabel = new Label();
            averageCaptionLabel = new Label();
            averageLabel = new Label();
            qualifiedCaptionLabel = new Label();
            qualifiedLabel = new Label();
            statisticsGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // openFileDialog
            // 
            openFileDialog.Filter = "文字檔 (*.txt)|*.txt";
            openFileDialog.RestoreDirectory = true;
            openFileDialog.Title = "開啟路跑成績檔";
            // 
            // saveFileDialog
            // 
            saveFileDialog.DefaultExt = "txt";
            saveFileDialog.FileName = "RaceReport.txt";
            saveFileDialog.Filter = "文字檔 (*.txt)|*.txt";
            saveFileDialog.RestoreDirectory = true;
            saveFileDialog.Title = "儲存路跑成績報表";
            // 
            // titleLabel
            // 
            titleLabel.Font = new Font("Microsoft JhengHei UI", 22F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(24, 63, 67);
            titleLabel.Location = new Point(25, 18);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(666, 43);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "校園路跑成績分析";
            // 
            // instructionsLabel
            // 
            instructionsLabel.ForeColor = Color.FromArgb(60, 80, 90);
            instructionsLabel.Location = new Point(25, 66);
            instructionsLabel.Name = "instructionsLabel";
            instructionsLabel.Size = new Size(666, 27);
            instructionsLabel.TabIndex = 1;
            instructionsLabel.Text = "每行一筆完賽秒數，1800 秒內完賽即達標。";
            // 
            // openButton
            // 
            openButton.BackColor = Color.FromArgb(20, 102, 91);
            openButton.FlatAppearance.BorderSize = 0;
            openButton.FlatStyle = FlatStyle.Flat;
            openButton.ForeColor = Color.White;
            openButton.Location = new Point(25, 103);
            openButton.Name = "openButton";
            openButton.Size = new Size(149, 38);
            openButton.TabIndex = 0;
            openButton.Text = "開啟成績檔";
            openButton.UseVisualStyleBackColor = false;
            openButton.Click += openButton_Click;
            // 
            // saveButton
            // 
            saveButton.Enabled = false;
            saveButton.Location = new Point(187, 103);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(149, 38);
            saveButton.TabIndex = 1;
            saveButton.Text = "儲存報表";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;
            // 
            // statusLabel
            // 
            statusLabel.ForeColor = Color.FromArgb(30, 82, 76);
            statusLabel.Location = new Point(25, 151);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(666, 32);
            statusLabel.TabIndex = 2;
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // listCaptionLabel
            // 
            listCaptionLabel.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold);
            listCaptionLabel.Location = new Point(25, 190);
            listCaptionLabel.Name = "listCaptionLabel";
            listCaptionLabel.Size = new Size(310, 30);
            listCaptionLabel.TabIndex = 3;
            listCaptionLabel.Text = "有效完賽成績";
            listCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // resultsListBox
            // 
            resultsListBox.AccessibleName = "有效完賽成績";
            resultsListBox.BackColor = Color.White;
            resultsListBox.ForeColor = Color.FromArgb(25, 47, 58);
            resultsListBox.FormattingEnabled = true;
            resultsListBox.IntegralHeight = false;
            resultsListBox.ItemHeight = 28;
            resultsListBox.Location = new Point(25, 223);
            resultsListBox.Name = "resultsListBox";
            resultsListBox.Size = new Size(311, 251);
            resultsListBox.TabIndex = 2;
            // 
            // statisticsGroupBox
            // 
            statisticsGroupBox.Controls.Add(validCountCaptionLabel);
            statisticsGroupBox.Controls.Add(validCountLabel);
            statisticsGroupBox.Controls.Add(invalidCountCaptionLabel);
            statisticsGroupBox.Controls.Add(invalidCountLabel);
            statisticsGroupBox.Controls.Add(fastestCaptionLabel);
            statisticsGroupBox.Controls.Add(fastestLabel);
            statisticsGroupBox.Controls.Add(slowestCaptionLabel);
            statisticsGroupBox.Controls.Add(slowestLabel);
            statisticsGroupBox.Controls.Add(averageCaptionLabel);
            statisticsGroupBox.Controls.Add(averageLabel);
            statisticsGroupBox.Controls.Add(qualifiedCaptionLabel);
            statisticsGroupBox.Controls.Add(qualifiedLabel);
            statisticsGroupBox.Location = new Point(355, 193);
            statisticsGroupBox.Name = "statisticsGroupBox";
            statisticsGroupBox.Size = new Size(336, 281);
            statisticsGroupBox.TabIndex = 4;
            statisticsGroupBox.TabStop = false;
            statisticsGroupBox.Text = "統計摘要";
            // 
            // validCountCaptionLabel
            // 
            validCountCaptionLabel.Location = new Point(18, 30);
            validCountCaptionLabel.Name = "validCountCaptionLabel";
            validCountCaptionLabel.Size = new Size(198, 29);
            validCountCaptionLabel.TabIndex = 0;
            validCountCaptionLabel.Text = "有效筆數";
            validCountCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // validCountLabel
            // 
            validCountLabel.Location = new Point(218, 30);
            validCountLabel.Name = "validCountLabel";
            validCountLabel.Size = new Size(99, 29);
            validCountLabel.TabIndex = 1;
            validCountLabel.Text = "—";
            validCountLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // invalidCountCaptionLabel
            // 
            invalidCountCaptionLabel.Location = new Point(18, 68);
            invalidCountCaptionLabel.Name = "invalidCountCaptionLabel";
            invalidCountCaptionLabel.Size = new Size(198, 29);
            invalidCountCaptionLabel.TabIndex = 2;
            invalidCountCaptionLabel.Text = "無效筆數";
            invalidCountCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // invalidCountLabel
            // 
            invalidCountLabel.Location = new Point(218, 68);
            invalidCountLabel.Name = "invalidCountLabel";
            invalidCountLabel.Size = new Size(99, 29);
            invalidCountLabel.TabIndex = 3;
            invalidCountLabel.Text = "—";
            invalidCountLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // fastestCaptionLabel
            // 
            fastestCaptionLabel.Location = new Point(18, 106);
            fastestCaptionLabel.Name = "fastestCaptionLabel";
            fastestCaptionLabel.Size = new Size(198, 29);
            fastestCaptionLabel.TabIndex = 4;
            fastestCaptionLabel.Text = "最快完賽秒數";
            fastestCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // fastestLabel
            // 
            fastestLabel.Location = new Point(218, 106);
            fastestLabel.Name = "fastestLabel";
            fastestLabel.Size = new Size(99, 29);
            fastestLabel.TabIndex = 5;
            fastestLabel.Text = "—";
            fastestLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // slowestCaptionLabel
            // 
            slowestCaptionLabel.Location = new Point(18, 144);
            slowestCaptionLabel.Name = "slowestCaptionLabel";
            slowestCaptionLabel.Size = new Size(198, 29);
            slowestCaptionLabel.TabIndex = 6;
            slowestCaptionLabel.Text = "最慢完賽秒數";
            slowestCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // slowestLabel
            // 
            slowestLabel.Location = new Point(218, 144);
            slowestLabel.Name = "slowestLabel";
            slowestLabel.Size = new Size(99, 29);
            slowestLabel.TabIndex = 7;
            slowestLabel.Text = "—";
            slowestLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // averageCaptionLabel
            // 
            averageCaptionLabel.Location = new Point(18, 182);
            averageCaptionLabel.Name = "averageCaptionLabel";
            averageCaptionLabel.Size = new Size(198, 29);
            averageCaptionLabel.TabIndex = 8;
            averageCaptionLabel.Text = "平均完賽秒數";
            averageCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // averageLabel
            // 
            averageLabel.Location = new Point(218, 182);
            averageLabel.Name = "averageLabel";
            averageLabel.Size = new Size(99, 29);
            averageLabel.TabIndex = 9;
            averageLabel.Text = "—";
            averageLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // qualifiedCaptionLabel
            // 
            qualifiedCaptionLabel.Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold);
            qualifiedCaptionLabel.ForeColor = Color.FromArgb(20, 102, 91);
            qualifiedCaptionLabel.Location = new Point(18, 226);
            qualifiedCaptionLabel.Name = "qualifiedCaptionLabel";
            qualifiedCaptionLabel.Size = new Size(198, 32);
            qualifiedCaptionLabel.TabIndex = 10;
            qualifiedCaptionLabel.Text = "30 分鐘內完賽人數";
            qualifiedCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // qualifiedLabel
            // 
            qualifiedLabel.Font = new Font("Microsoft JhengHei UI", 15F, FontStyle.Bold);
            qualifiedLabel.ForeColor = Color.FromArgb(20, 102, 91);
            qualifiedLabel.Location = new Point(218, 226);
            qualifiedLabel.Name = "qualifiedLabel";
            qualifiedLabel.Size = new Size(99, 32);
            qualifiedLabel.TabIndex = 11;
            qualifiedLabel.Text = "—";
            qualifiedLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(247, 251, 250);
            ClientSize = new Size(716, 505);
            Controls.Add(titleLabel);
            Controls.Add(instructionsLabel);
            Controls.Add(openButton);
            Controls.Add(saveButton);
            Controls.Add(statusLabel);
            Controls.Add(listCaptionLabel);
            Controls.Add(resultsListBox);
            Controls.Add(statisticsGroupBox);
            Font = new Font("Microsoft JhengHei UI", 11F);
            ForeColor = Color.FromArgb(25, 47, 58);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "校園路跑成績分析";
            Load += Form1_Load;
            statisticsGroupBox.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
