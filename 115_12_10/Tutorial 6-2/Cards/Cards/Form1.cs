using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cards
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void showCardButton_Click(object sender, EventArgs e)
        {
           if(cardListBox.SelectedIndex !=-1)
            {
                ShowCard(cardListBox.SelectedItem.ToString());
            }
           else
            {

                MessageBox.Show("請選擇一張牌", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ShowCard(string cardname)
        {
            switch (cardname)
            {
                case "黑桃 A":
                    // Show the Ace of Spades picture.
                    ShowAceSpades();
                    break;
                case "紅心 10":
                    // Show the Ten of Hearts picture.
                    ShowTenHearts();
                    break;
                case "梅花 K":
                    // Show the King of Clubs picture.
                    ShowKingClubs();
                    break;
                default:
                    MessageBox.Show("未知的牌。", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }
        
        private void ShowAceSpades()
        {
            // Load the Ace of Spades image from resources.
          
            aceSpadesPictureBox.Visible = true;
            tenHeartsPictureBox.Visible = false;
            kingClubsPictureBox.Visible = false;
        }
        private void ShowTenHearts()
        {
            // Load the Ten of Hearts image from resources.
            aceSpadesPictureBox.Visible = false;
            tenHeartsPictureBox.Visible = true;
            kingClubsPictureBox.Visible = false;
        }
        private void ShowKingClubs()    
            {
            // Load the King of Clubs image from resources.
            aceSpadesPictureBox.Visible = false;
            tenHeartsPictureBox.Visible = false;
            kingClubsPictureBox.Visible = true;
        }



        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }

        private void tenHeartsPictureBox_Click(object sender, EventArgs e)
        {

        }
    }
}
