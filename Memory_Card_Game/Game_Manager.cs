using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Memory_Card_Game
{
    internal class Game_Manager
    {
        public int Clicks = 0;
        public bool Game_Won_State = false;
        public List<Card> selected_card = new List<Card>();
        public List<Card> Checked_Card = new List<Card>();
        public bool IsChecking = false;
        public Game_Manager() 
        {
        }

        public int[] Give_Random_ID_to_Cards(int[] Cards_IDs_list)
        {
            Random rnd = new Random();

            for (int i = Cards_IDs_list.Length - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);

                int temp = Cards_IDs_list[i];
                Cards_IDs_list[i] = Cards_IDs_list[j];
                Cards_IDs_list[j] = temp;
            }

            return Cards_IDs_list;
        }

        public int Clicks_Counter()
        {
            return Clicks++;
        }

        public void Game_State(int Count_of_Cards)
        {
            if (Checked_Card.Count >= Count_of_Cards)
            {
                Game_Won_State = true;
            }
        }

        public void Check_pair(Card card)
        {

            if (selected_card.Count >= 2)
            {
                IsChecking = true;

                if (selected_card[0].Card_ID_internal != selected_card[1].Card_ID_internal)
                {

                    Thread.Sleep(1000);
                    selected_card[0].Hide_Card();
                    selected_card[1].Hide_Card();

                    selected_card[0].Checked_State = false;
                    selected_card[1].Checked_State = false;
                    IsChecking = false;
                    selected_card.Clear();

                }
                else
                {
                    Checked_Card.Add(selected_card[0]);
                    Checked_Card.Add(selected_card[1]);
                    IsChecking = false;
                    selected_card.Clear();
                }
            }
        }
    }
}
