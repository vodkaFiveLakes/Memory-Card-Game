using System;
using System.Threading;
using System.Windows.Forms;

namespace Memory_Card_Game
{
    public partial class Field_Four_on_Four : Form
    {
        int seconds = 0, minutes = 0;

        int[] Cards_IDs_list = { 1, 1, 2, 2, 3, 3, 4, 4, 5, 5, 6, 6, 7, 7, 8, 8 };
        Game_Manager game_manager = new Game_Manager();
        Card card1, card2, card3, card4, card5, card6, card7, card8, card9, card10, card11, card12, card13, card14, card15, card16;
        Main_Menu menu = new Main_Menu();
        bool Dont_Close = false;

        public Field_Four_on_Four(Main_Menu menu)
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
        }

        private void Field_Four_on_Four_Load(object sender, EventArgs e)
        {
            Card_Hide.Start();
            win_Check.Start();
        }


        private void Field_Four_on_Four_VisibleChanged(object sender, EventArgs e)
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

        private void win_Check_Tick(object sender, EventArgs e)
        {
            game_manager.Game_State(16);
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
