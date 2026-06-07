using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Memory_Card_Game
{
    public partial class Field_Six_on_Six : Form
    {
        int seconds = 0, minutes = 0;

        int[] Cards_IDs_list = { 1, 1, 2, 2, 3, 3, 4, 4, 5, 5, 6, 6, 7, 7, 8, 8, 9, 9, 10, 10, 11, 11, 12, 12, 13, 13, 14, 14, 15, 15, 16, 16, 17, 17, 18, 18 };
        Game_Manager game_manager = new Game_Manager();
        Card card1, card2, card3, card4, card5, card6, card7, card8, card9, card10, card11, card12, card13, card14, card15, card16,
            card17, card18, card19, card20, card21, card22, card23, card24, card25, card26, card27, card28, card29, card30, card31, card32,
            card33, card34, card35, card36;
        Main_Menu menu = new Main_Menu();
        bool Dont_Close = false;

        public Field_Six_on_Six(Main_Menu menu)
        {
            InitializeComponent();
            menu.Hide();
            Cards_IDs_list = game_manager.Give_Random_ID_to_Cards(Cards_IDs_list);
            card1 = new Card(Cards_IDs_list[0], Card1);
            card2 = new Card(Cards_IDs_list[1], Card2);
            card3 = new Card(Cards_IDs_list[2], Card3);
            card4 = new Card(Cards_IDs_list[3], Card4);
            card5 = new Card(Cards_IDs_list[4], Card5);
            card6 = new Card(Cards_IDs_list[5], Card6);
            card7 = new Card(Cards_IDs_list[6], Card7);
            card8 = new Card(Cards_IDs_list[7], Card8);
            card9 = new Card(Cards_IDs_list[8], Card9);
            card10 = new Card(Cards_IDs_list[9], Card10);
            card11 = new Card(Cards_IDs_list[10], Card11);
            card12 = new Card(Cards_IDs_list[11], Card12);
            card13 = new Card(Cards_IDs_list[12], Card13);
            card14 = new Card(Cards_IDs_list[13], Card14);
            card15 = new Card(Cards_IDs_list[14], Card15);
            card16 = new Card(Cards_IDs_list[15], Card16);
            card17 = new Card(Cards_IDs_list[16], Card17);
            card18 = new Card(Cards_IDs_list[17], Card18);
            card19 = new Card(Cards_IDs_list[18], Card19);
            card20 = new Card(Cards_IDs_list[19], Card20);
            card21 = new Card(Cards_IDs_list[20], Card21);
            card22 = new Card(Cards_IDs_list[21], Card22);
            card23 = new Card(Cards_IDs_list[22], Card23);
            card24 = new Card(Cards_IDs_list[23], Card24);
            card25 = new Card(Cards_IDs_list[24], Card25);
            card26 = new Card(Cards_IDs_list[25], Card26);
            card27 = new Card(Cards_IDs_list[26], Card27);
            card28 = new Card(Cards_IDs_list[27], Card28);
            card29 = new Card(Cards_IDs_list[28], Card29);
            card30 = new Card(Cards_IDs_list[29], Card30);
            card31 = new Card(Cards_IDs_list[30], Card31);
            card32 = new Card(Cards_IDs_list[31], Card32);
            card33 = new Card(Cards_IDs_list[32], Card33);
            card34 = new Card(Cards_IDs_list[33], Card34);
            card35 = new Card(Cards_IDs_list[34], Card35);
            card36 = new Card(Cards_IDs_list[35], Card36);
        }

        private void Field_Six_on_Six_Load(object sender, EventArgs e)
        {
            Card_Hide.Start();
            win_Check.Start();
        }

        private void Field_Six_on_Six_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible == false && menu.Visible == false && Dont_Close == false)
                Environment.Exit(0);
        }

        void Card_iteraction(Card card_method)
        {
            if (game_manager.IsChecking == false)
            {
                card_method.Show_Card(game_manager);
                Clicks_count.Text = Convert.ToString(game_manager.Clicks);

                if (card_method.Checked_State == false)
                {
                    game_manager.selected_card.Add(card_method);
                    card_method.Checked_State = true;
                }
            }
        }

        private void Card1_Click(object sender, EventArgs e)
        {
            Card_iteraction(card1);
        }

        private void Card2_Click(object sender, EventArgs e)
        {
            Card_iteraction(card2);
        }

        private void Card3_Click(object sender, EventArgs e)
        {
            Card_iteraction(card3);
        }

        private void Card4_Click(object sender, EventArgs e)
        {
            Card_iteraction(card4);
        }

        private void Card5_Click(object sender, EventArgs e)
        {
            Card_iteraction(card5);
        }

        private void Card6_Click(object sender, EventArgs e)
        {
            Card_iteraction(card6);
        }

        private void Card7_Click(object sender, EventArgs e)
        {
            Card_iteraction(card7);
        }

        private void Card8_Click(object sender, EventArgs e)
        {
            Card_iteraction(card8);
        }

        private void Card9_Click(object sender, EventArgs e)
        {
            Card_iteraction(card9);
        }

        private void Card10_Click(object sender, EventArgs e)
        {
            Card_iteraction(card10);
        }

        private void Card11_Click(object sender, EventArgs e)
        {
            Card_iteraction(card11);
        }

        private void Card12_Click(object sender, EventArgs e)
        {
            Card_iteraction(card12);
        }

        private void Card13_Click(object sender, EventArgs e)
        {
            Card_iteraction(card13);
        }

        private void Card14_Click(object sender, EventArgs e)
        {
            Card_iteraction(card14);
        }

        private void Card15_Click(object sender, EventArgs e)
        {
            Card_iteraction(card15);
        }

        private void Card16_Click(object sender, EventArgs e)
        {
            Card_iteraction(card16);
        }

        private void Card17_Click(object sender, EventArgs e)
        {
            Card_iteraction(card17);
        }

        private void Card18_Click(object sender, EventArgs e)
        {
            Card_iteraction(card18);
        }

        private void Card19_Click(object sender, EventArgs e)
        {
            Card_iteraction(card19);
        }

        private void Card20_Click(object sender, EventArgs e)
        {
            Card_iteraction(card20);
        }

        private void Card21_Click(object sender, EventArgs e)
        {
            Card_iteraction(card21);
        }

        private void Card22_Click(object sender, EventArgs e)
        {
            Card_iteraction(card22);
        }

        private void Card23_Click(object sender, EventArgs e)
        {
            Card_iteraction(card23);
        }

        private void Card24_Click(object sender, EventArgs e)
        {
            Card_iteraction(card24);
        }

        private void Card25_Click(object sender, EventArgs e)
        {
            Card_iteraction(card25);
        }

        private void Card26_Click(object sender, EventArgs e)
        {
            Card_iteraction(card26);
        }

        private void Card27_Click(object sender, EventArgs e)
        {
            Card_iteraction(card27);
        }

        private void Card28_Click(object sender, EventArgs e)
        {
            Card_iteraction(card28);
        }

        private void Card29_Click(object sender, EventArgs e)
        {
            Card_iteraction(card29);
        }

        private void Card30_Click(object sender, EventArgs e)
        {
            Card_iteraction(card30);
        }

        private void Card31_Click(object sender, EventArgs e)
        {
            Card_iteraction(card31);
        }

        private void Card32_Click(object sender, EventArgs e)
        {
            Card_iteraction(card32);
        }

        private void Card33_Click(object sender, EventArgs e)
        {
            Card_iteraction(card33);
        }

        private void Card34_Click(object sender, EventArgs e)
        {
            Card_iteraction(card34);
        }

        private void Card35_Click(object sender, EventArgs e)
        {
            Card_iteraction(card35);
        }

        private void Card36_Click(object sender, EventArgs e)
        {
            Card_iteraction(card36);
        }

        private void win_Check_Tick(object sender, EventArgs e)
        {
            game_manager.Game_State(36);
            game_manager.Check_pair(card1);
            game_manager.Check_pair(card2);
            game_manager.Check_pair(card3);
            game_manager.Check_pair(card4);
            game_manager.Check_pair(card5);
            game_manager.Check_pair(card6);
            game_manager.Check_pair(card7);
            game_manager.Check_pair(card8);
            game_manager.Check_pair(card9);
            game_manager.Check_pair(card10);
            game_manager.Check_pair(card11);
            game_manager.Check_pair(card12);
            game_manager.Check_pair(card13);
            game_manager.Check_pair(card14);
            game_manager.Check_pair(card15);
            game_manager.Check_pair(card16);
            game_manager.Check_pair(card17);
            game_manager.Check_pair(card18);
            game_manager.Check_pair(card19);
            game_manager.Check_pair(card20);
            game_manager.Check_pair(card21);
            game_manager.Check_pair(card22);
            game_manager.Check_pair(card23);
            game_manager.Check_pair(card24);
            game_manager.Check_pair(card25);
            game_manager.Check_pair(card26);
            game_manager.Check_pair(card27);
            game_manager.Check_pair(card28);
            game_manager.Check_pair(card29);
            game_manager.Check_pair(card30);
            game_manager.Check_pair(card31);
            game_manager.Check_pair(card32);
            game_manager.Check_pair(card33);
            game_manager.Check_pair(card34);
            game_manager.Check_pair(card35);
            game_manager.Check_pair(card36);

            if (game_manager.Game_Won_State == true)
            {
                timer1.Stop();
                win_Check.Stop();
                Dont_Close = true;
                DialogResult dialog = MessageBox.Show($"Поздравляем вы победили\nВы потратили: {minutes} минут:{seconds} секунд и {game_manager.Clicks} ходов", "Сообщение о победе", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (dialog == DialogResult.OK)
                {
                    this.Hide();
                    menu.Show();
                }
            }
        }

        private void Card_Hide_Tick(object sender, EventArgs e)
        {
            card1.Hide_Card();
            card2.Hide_Card();
            card3.Hide_Card();
            card4.Hide_Card();
            card5.Hide_Card();
            card6.Hide_Card();
            card7.Hide_Card();
            card8.Hide_Card();
            card9.Hide_Card();
            card10.Hide_Card();
            card11.Hide_Card();
            card12.Hide_Card();
            card13.Hide_Card();
            card14.Hide_Card();
            card15.Hide_Card();
            card16.Hide_Card();
            card17.Hide_Card();
            card18.Hide_Card();
            card19.Hide_Card();
            card20.Hide_Card();
            card21.Hide_Card();
            card22.Hide_Card();
            card23.Hide_Card();
            card24.Hide_Card();
            card25.Hide_Card();
            card26.Hide_Card();
            card27.Hide_Card();
            card28.Hide_Card();
            card29.Hide_Card();
            card30.Hide_Card();
            card31.Hide_Card();
            card32.Hide_Card();
            card33.Hide_Card();
            card34.Hide_Card();
            card35.Hide_Card();
            card36.Hide_Card();

            Card_Hide.Stop();
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            seconds++;
            Seconds.Text = Convert.ToString(seconds);

            if (seconds >= 60)
            {
                seconds = 0;
                Seconds.Text = Convert.ToString(seconds);
                minutes++;
                Minutes.Text = Convert.ToString(minutes);
                if (minutes >= 60)
                {
                    minutes = 0;
                    Minutes.Text = Convert.ToString(minutes);
                }
            }
        }
    }
}
