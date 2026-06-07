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
    public partial class Field_Ten_on_Ten : Form
    {
        int seconds = 0, minutes = 0;

        int[] Cards_IDs_list = { 1, 1, 2, 2, 3, 3, 4, 4, 5, 5, 6, 6, 7, 7, 8, 8, 9, 9, 10, 10, 11, 11, 12, 12, 13, 13, 14, 14, 15, 15,
                                 16, 16, 17, 17, 18, 18, 19, 19, 20, 20, 21, 21, 22, 22, 23, 23, 24, 24, 25, 25, 26, 26, 27, 27, 28, 28,
                                 29, 29, 30, 30, 31, 31, 32, 32, 33, 33, 34, 34, 35, 35, 36, 36, 37, 37, 38, 38, 39, 39, 40, 40, 41, 41,
                                 42, 42, 43, 43, 44, 44, 45, 45, 46, 46, 47, 47, 48, 48, 49, 49, 50, 50};
        Game_Manager game_manager = new Game_Manager();
        Card card1, card2, card3, card4, card5, card6, card7, card8, card9, card10, card11, card12, card13, card14, card15, card16,
            card17, card18, card19, card20, card21, card22, card23, card24, card25, card26, card27, card28, card29, card30, card31, card32,
            card33, card34, card35, card36, card37, card38, card39, card40, card41, card42, card43, card44, card45, card46, card47, card48,
            card49, card50, card51, card52, card53, card54, card55, card56, card57, card58, card59, card60, card61, card62, card63, card64,
            card65, card66, card67, card68, card69, card70, card71, card72, card73, card74, card75, card76, card77, card78, card79, card80,
            card81, card82, card83, card84, card85, card86, card87, card88, card89, card90, card91, card92, card93, card94, card95, card96,
            card97, card98, card99, card100;

        Main_Menu menu = new Main_Menu();
        bool Dont_Close = false;

        public Field_Ten_on_Ten(Main_Menu menu)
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
            card37 = new Card(Cards_IDs_list[36], Card37);
            card38 = new Card(Cards_IDs_list[37], Card38);
            card39 = new Card(Cards_IDs_list[38], Card39);
            card40 = new Card(Cards_IDs_list[39], Card40);
            card41 = new Card(Cards_IDs_list[40], Card41);
            card42 = new Card(Cards_IDs_list[41], Card42);
            card43 = new Card(Cards_IDs_list[42], Card43);
            card44 = new Card(Cards_IDs_list[43], Card44);
            card45 = new Card(Cards_IDs_list[44], Card45);
            card46 = new Card(Cards_IDs_list[45], Card46);
            card47 = new Card(Cards_IDs_list[46], Card47);
            card48 = new Card(Cards_IDs_list[47], Card48);
            card49 = new Card(Cards_IDs_list[48], Card49);
            card50 = new Card(Cards_IDs_list[49], Card50);
            card51 = new Card(Cards_IDs_list[50], Card51);
            card52 = new Card(Cards_IDs_list[51], Card52);
            card53 = new Card(Cards_IDs_list[52], Card53);
            card54 = new Card(Cards_IDs_list[53], Card54);
            card55 = new Card(Cards_IDs_list[54], Card55);
            card56 = new Card(Cards_IDs_list[55], Card56);
            card57 = new Card(Cards_IDs_list[56], Card57);
            card58 = new Card(Cards_IDs_list[57], Card58);
            card59 = new Card(Cards_IDs_list[58], Card59);
            card60 = new Card(Cards_IDs_list[59], Card60);
            card61 = new Card(Cards_IDs_list[60], Card61);
            card62 = new Card(Cards_IDs_list[61], Card62);
            card63 = new Card(Cards_IDs_list[62], Card63);
            card64 = new Card(Cards_IDs_list[63], Card64);
            card65 = new Card(Cards_IDs_list[64], Card65);
            card66 = new Card(Cards_IDs_list[65], Card66);
            card67 = new Card(Cards_IDs_list[66], Card67);
            card68 = new Card(Cards_IDs_list[67], Card68);
            card69 = new Card(Cards_IDs_list[68], Card69);
            card70 = new Card(Cards_IDs_list[69], Card70);
            card71 = new Card(Cards_IDs_list[70], Card71);
            card72 = new Card(Cards_IDs_list[71], Card72);
            card73 = new Card(Cards_IDs_list[72], Card73);
            card74 = new Card(Cards_IDs_list[73], Card74);
            card75 = new Card(Cards_IDs_list[74], Card75);
            card76 = new Card(Cards_IDs_list[75], Card76);
            card77 = new Card(Cards_IDs_list[76], Card77);
            card78 = new Card(Cards_IDs_list[77], Card78);
            card79 = new Card(Cards_IDs_list[78], Card79);
            card80 = new Card(Cards_IDs_list[79], Card80);
            card81 = new Card(Cards_IDs_list[80], Card81);
            card82 = new Card(Cards_IDs_list[81], Card82);
            card83 = new Card(Cards_IDs_list[82], Card83);
            card84 = new Card(Cards_IDs_list[83], Card84);
            card85 = new Card(Cards_IDs_list[84], Card85);
            card86 = new Card(Cards_IDs_list[85], Card86);
            card87 = new Card(Cards_IDs_list[86], Card87);
            card88 = new Card(Cards_IDs_list[87], Card88);
            card89 = new Card(Cards_IDs_list[88], Card89);
            card90 = new Card(Cards_IDs_list[89], Card90);
            card91 = new Card(Cards_IDs_list[90], Card91);
            card92 = new Card(Cards_IDs_list[91], Card92);
            card93 = new Card(Cards_IDs_list[92], Card93);
            card94 = new Card(Cards_IDs_list[93], Card94);
            card95 = new Card(Cards_IDs_list[94], Card95);
            card96 = new Card(Cards_IDs_list[95], Card96);
            card97 = new Card(Cards_IDs_list[96], Card97);
            card98 = new Card(Cards_IDs_list[97], Card98);
            card99 = new Card(Cards_IDs_list[98], Card99);
            card100 = new Card(Cards_IDs_list[99], Card100);
        }

        private void Field_Ten_on_Ten_Load(object sender, EventArgs e)
        {
            Card_Hide.Start();
            win_Check.Start();
        }

        private void Field_Ten_on_Ten_VisibleChanged(object sender, EventArgs e)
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

        private void Card37_Click(object sender, EventArgs e)
        {
            Card_iteraction(card37);
        }

        private void Card38_Click(object sender, EventArgs e)
        {
            Card_iteraction(card38);
        }

        private void Card39_Click(object sender, EventArgs e)
        {
            Card_iteraction(card39);
        }

        private void Card40_Click(object sender, EventArgs e)
        {
            Card_iteraction(card40);
        }

        private void Card41_Click(object sender, EventArgs e)
        {
            Card_iteraction(card41);
        }

        private void Card42_Click(object sender, EventArgs e)
        {
            Card_iteraction(card42);
        }

        private void Card43_Click(object sender, EventArgs e)
        {
            Card_iteraction(card43);
        }

        private void Card44_Click(object sender, EventArgs e)
        {
            Card_iteraction(card44);
        }

        private void Card45_Click(object sender, EventArgs e)
        {
            Card_iteraction(card45);
        }

        private void Card46_Click(object sender, EventArgs e)
        {
            Card_iteraction(card46);
        }

        private void Card47_Click(object sender, EventArgs e)
        {
            Card_iteraction(card47);
        }

        private void Card48_Click(object sender, EventArgs e)
        {
            Card_iteraction(card48);
        }

        private void Card49_Click(object sender, EventArgs e)
        {
            Card_iteraction(card49);
        }

        private void Card50_Click(object sender, EventArgs e)
        {
            Card_iteraction(card50);
        }

        private void Card51_Click(object sender, EventArgs e)
        {
            Card_iteraction(card51);
        }

        private void Card52_Click(object sender, EventArgs e)
        {
            Card_iteraction(card52);
        }

        private void Card53_Click(object sender, EventArgs e)
        {
            Card_iteraction(card53);
        }

        private void Card54_Click(object sender, EventArgs e)
        {
            Card_iteraction(card54);
        }

        private void Card55_Click(object sender, EventArgs e)
        {
            Card_iteraction(card55);
        }

        private void Card56_Click(object sender, EventArgs e)
        {
            Card_iteraction(card56);
        }

        private void Card57_Click(object sender, EventArgs e)
        {
            Card_iteraction(card57);
        }

        private void Card58_Click(object sender, EventArgs e)
        {
            Card_iteraction(card58);
        }

        private void Card59_Click(object sender, EventArgs e)
        {
            Card_iteraction(card59);
        }

        private void Card60_Click(object sender, EventArgs e)
        {
            Card_iteraction(card60);
        }

        private void Card61_Click(object sender, EventArgs e)
        {
            Card_iteraction(card61);
        }

        private void Card62_Click(object sender, EventArgs e)
        {
            Card_iteraction(card62);
        }

        private void Card63_Click(object sender, EventArgs e)
        {
            Card_iteraction(card63);
        }

        private void Card64_Click(object sender, EventArgs e)
        {
            Card_iteraction(card64);
        }

        private void Card65_Click(object sender, EventArgs e)
        {
            Card_iteraction(card65);
        }

        private void Card66_Click(object sender, EventArgs e)
        {
            Card_iteraction(card66);
        }

        private void Card67_Click(object sender, EventArgs e)
        {
            Card_iteraction(card67);
        }

        private void Card68_Click(object sender, EventArgs e)
        {
            Card_iteraction(card68);
        }

        private void Card69_Click(object sender, EventArgs e)
        {
            Card_iteraction(card69);
        }

        private void Card70_Click(object sender, EventArgs e)
        {
            Card_iteraction(card70);
        }

        private void Card71_Click(object sender, EventArgs e)
        {
            Card_iteraction(card71);
        }

        private void Card72_Click(object sender, EventArgs e)
        {
            Card_iteraction(card72);
        }

        private void Card73_Click(object sender, EventArgs e)
        {
            Card_iteraction(card73);
        }

        private void Card74_Click(object sender, EventArgs e)
        {
            Card_iteraction(card74);
        }

        private void Card75_Click(object sender, EventArgs e)
        {
            Card_iteraction(card75);
        }

        private void Card76_Click(object sender, EventArgs e)
        {
            Card_iteraction(card76);
        }

        private void Card77_Click(object sender, EventArgs e)
        {
            Card_iteraction(card77);
        }

        private void Card78_Click(object sender, EventArgs e)
        {
            Card_iteraction(card78);
        }

        private void Card79_Click(object sender, EventArgs e)
        {
            Card_iteraction(card79);
        }

        private void Card80_Click(object sender, EventArgs e)
        {
            Card_iteraction(card80);
        }

        private void Card81_Click(object sender, EventArgs e)
        {
            Card_iteraction(card81);
        }

        private void Card82_Click(object sender, EventArgs e)
        {
            Card_iteraction(card82);
        }

        private void Card83_Click(object sender, EventArgs e)
        {
            Card_iteraction(card83);
        }

        private void Card84_Click(object sender, EventArgs e)
        {
            Card_iteraction(card84);
        }

        private void Card85_Click(object sender, EventArgs e)
        {
            Card_iteraction(card85);
        }

        private void Card86_Click(object sender, EventArgs e)
        {
            Card_iteraction(card86);
        }

        private void Card87_Click(object sender, EventArgs e)
        {
            Card_iteraction(card87);
        }

        private void Card88_Click(object sender, EventArgs e)
        {
            Card_iteraction(card88);
        }

        private void Card89_Click(object sender, EventArgs e)
        {
            Card_iteraction(card89);
        }

        private void Card90_Click(object sender, EventArgs e)
        {
            Card_iteraction(card90);
        }

        private void Card91_Click(object sender, EventArgs e)
        {
            Card_iteraction(card91);
        }

        private void Card92_Click(object sender, EventArgs e)
        {
            Card_iteraction(card92);
        }

        private void Card93_Click(object sender, EventArgs e)
        {
            Card_iteraction(card93);
        }

        private void Card94_Click(object sender, EventArgs e)
        {
            Card_iteraction(card94);
        }

        private void Card95_Click(object sender, EventArgs e)
        {
            Card_iteraction(card95);
        }

        private void Card96_Click(object sender, EventArgs e)
        {
            Card_iteraction(card96);
        }

        private void Card97_Click(object sender, EventArgs e)
        {
            Card_iteraction(card97);
        }

        private void Card98_Click(object sender, EventArgs e)
        {
            Card_iteraction(card98);
        }

        private void Card99_Click(object sender, EventArgs e)
        {
            Card_iteraction(card99);
        }

        private void Card100_Click(object sender, EventArgs e)
        {
            Card_iteraction(card100);
        }

        private void win_Check_Tick(object sender, EventArgs e)
        {
            game_manager.Game_State(100);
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
            game_manager.Check_pair(card37);
            game_manager.Check_pair(card38);
            game_manager.Check_pair(card39);
            game_manager.Check_pair(card40);
            game_manager.Check_pair(card41);
            game_manager.Check_pair(card42);
            game_manager.Check_pair(card43);
            game_manager.Check_pair(card44);
            game_manager.Check_pair(card45);
            game_manager.Check_pair(card46);
            game_manager.Check_pair(card47);
            game_manager.Check_pair(card48);
            game_manager.Check_pair(card49);
            game_manager.Check_pair(card50);
            game_manager.Check_pair(card51);
            game_manager.Check_pair(card52);
            game_manager.Check_pair(card53);
            game_manager.Check_pair(card54);
            game_manager.Check_pair(card55);
            game_manager.Check_pair(card56);
            game_manager.Check_pair(card57);
            game_manager.Check_pair(card58);
            game_manager.Check_pair(card59);
            game_manager.Check_pair(card60);
            game_manager.Check_pair(card61);
            game_manager.Check_pair(card62);
            game_manager.Check_pair(card63);
            game_manager.Check_pair(card64);
            game_manager.Check_pair(card65);
            game_manager.Check_pair(card66);
            game_manager.Check_pair(card67);
            game_manager.Check_pair(card68);
            game_manager.Check_pair(card69);
            game_manager.Check_pair(card70);
            game_manager.Check_pair(card71);
            game_manager.Check_pair(card72);
            game_manager.Check_pair(card73);
            game_manager.Check_pair(card74);
            game_manager.Check_pair(card75);
            game_manager.Check_pair(card76);
            game_manager.Check_pair(card77);
            game_manager.Check_pair(card78);
            game_manager.Check_pair(card79);
            game_manager.Check_pair(card80);
            game_manager.Check_pair(card81);
            game_manager.Check_pair(card82);
            game_manager.Check_pair(card83);
            game_manager.Check_pair(card84);
            game_manager.Check_pair(card85);
            game_manager.Check_pair(card86);
            game_manager.Check_pair(card87);
            game_manager.Check_pair(card88);
            game_manager.Check_pair(card89);
            game_manager.Check_pair(card90);
            game_manager.Check_pair(card91);
            game_manager.Check_pair(card92);
            game_manager.Check_pair(card93);
            game_manager.Check_pair(card94);
            game_manager.Check_pair(card95);
            game_manager.Check_pair(card96);
            game_manager.Check_pair(card97);
            game_manager.Check_pair(card98);
            game_manager.Check_pair(card99);
            game_manager.Check_pair(card100);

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
            card37.Hide_Card();
            card38.Hide_Card();
            card39.Hide_Card();
            card40.Hide_Card();
            card41.Hide_Card();
            card42.Hide_Card();
            card43.Hide_Card();
            card44.Hide_Card();
            card45.Hide_Card();
            card46.Hide_Card();
            card47.Hide_Card();
            card48.Hide_Card();
            card49.Hide_Card();
            card50.Hide_Card();
            card51.Hide_Card();
            card52.Hide_Card();
            card53.Hide_Card();
            card54.Hide_Card();
            card55.Hide_Card();
            card56.Hide_Card();
            card57.Hide_Card();
            card58.Hide_Card();
            card59.Hide_Card();
            card60.Hide_Card();
            card61.Hide_Card();
            card62.Hide_Card();
            card63.Hide_Card();
            card64.Hide_Card();
            card65.Hide_Card();
            card66.Hide_Card();
            card67.Hide_Card();
            card68.Hide_Card();
            card69.Hide_Card();
            card70.Hide_Card();
            card71.Hide_Card();
            card72.Hide_Card();
            card73.Hide_Card();
            card74.Hide_Card();
            card75.Hide_Card();
            card76.Hide_Card();
            card77.Hide_Card();
            card78.Hide_Card();
            card79.Hide_Card();
            card80.Hide_Card();
            card81.Hide_Card();
            card82.Hide_Card();
            card83.Hide_Card();
            card84.Hide_Card();
            card85.Hide_Card();
            card86.Hide_Card();
            card87.Hide_Card();
            card88.Hide_Card();
            card89.Hide_Card();
            card90.Hide_Card();
            card91.Hide_Card();
            card92.Hide_Card();
            card93.Hide_Card();
            card94.Hide_Card();
            card95.Hide_Card();
            card96.Hide_Card();
            card97.Hide_Card();
            card98.Hide_Card();
            card99.Hide_Card();
            card100.Hide_Card();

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