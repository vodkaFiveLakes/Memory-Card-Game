using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace Memory_Card_Game
{
    internal class Card
    {
        public int Card_ID_internal;
        PictureBox Card_Color_internal;
        public bool Show_state = true;
        public bool Checked_State = false;

        public Card(int Card_ID, PictureBox Card_Color)
        {
            Card_ID_internal = Card_ID;
            Card_Color_internal = Card_Color;
            Set_Color();
        }

        void Set_Color()
        {
            switch (Card_ID_internal)
            {
                case 1:
                    Card_Color_internal.Image = Properties.Resources.green;
                    break;

                case 2:
                    Card_Color_internal.Image = Properties.Resources.red;
                    break;

                case 3:
                    Card_Color_internal.Image = Properties.Resources.orange;
                    break;

                case 4:
                    Card_Color_internal.Image = Properties.Resources.Lime;
                    break;

                case 5:
                    Card_Color_internal.Image = Properties.Resources.beige;
                    break;

                case 6:
                    Card_Color_internal.Image = Properties.Resources.Blue;
                    break;

                case 7:
                    Card_Color_internal.Image = Properties.Resources.Dark_Blue;
                    break;

                case 8:
                    Card_Color_internal.Image = Properties.Resources.Dark_red;
                    break;

                case 9:
                    Card_Color_internal.Image = Properties.Resources.Bright_Blue;
                    break;

                case 10:
                    Card_Color_internal.Image = Properties.Resources.Bright_pink;
                    break;

                case 11:
                    Card_Color_internal.Image = Properties.Resources.Bright_Yellow;
                    break;

                case 12:
                    Card_Color_internal.Image = Properties.Resources.Dark_perple;
                    break;

                case 13:
                    Card_Color_internal.Image = Properties.Resources.Little_dark_perple;
                    break;

                case 14:
                    Card_Color_internal.Image = Properties.Resources.More_Dark_blue;
                    break;

                case 15:
                    Card_Color_internal.Image = Properties.Resources.perple;
                    break;

                case 16:
                    Card_Color_internal.Image = Properties.Resources.pink;
                    break;

                case 17:
                    Card_Color_internal.Image = Properties.Resources.Swamp;
                    break;

                case 18:
                    Card_Color_internal.Image = Properties.Resources.Very_Pink;
                    break;
                // */
                case 19:
                    Card_Color_internal.Image = Properties.Resources.Aliy;
                    break;
                case 20:
                    Card_Color_internal.Image = Properties.Resources.Amarantoviy;
                    break;
                case 21:
                    Card_Color_internal.Image = Properties.Resources.Ametisoviy;
                    break;
                case 22:
                    Card_Color_internal.Image = Properties.Resources.Begebiy;
                    break;
                case 23:
                    Card_Color_internal.Image = Properties.Resources.Biruzoviy;
                    break;
                case 24:
                    Card_Color_internal.Image = Properties.Resources.Borodoviy;
                    break;
                case 25:
                    Card_Color_internal.Image = Properties.Resources.Brozoviy;
                    break;
                case 26:
                    Card_Color_internal.Image = Properties.Resources.Cobalt;
                    break;
                case 27:
                    Card_Color_internal.Image = Properties.Resources.Gochichniy;
                    break;
                case 28:
                    Card_Color_internal.Image = Properties.Resources.Gold;
                    break;
                case 29:
                    Card_Color_internal.Image = Properties.Resources.Granatoviy;
                    break;
                case 30:
                    Card_Color_internal.Image = Properties.Resources.GrifelnoSeriy;
                    break;
                case 31:
                    Card_Color_internal.Image = Properties.Resources.Indigo;
                    break;
                case 32:
                    Card_Color_internal.Image = Properties.Resources.Indigo_Dark;
                    break;
                case 33:
                    Card_Color_internal.Image = Properties.Resources.Izumrud;
                    break;
                case 34:
                    Card_Color_internal.Image = Properties.Resources.Kanarechniy;
                    break;
                case 35:
                    Card_Color_internal.Image = Properties.Resources.Karminiy;
                    break;
                case 36:
                    Card_Color_internal.Image = Properties.Resources.Koraloviy;
                    break;
                case 37:
                    Card_Color_internal.Image = Properties.Resources.Kremoviy;
                    break;
                case 38:
                    Card_Color_internal.Image = Properties.Resources.Lavandoviy;
                    break;
                case 39:
                    Card_Color_internal.Image = Properties.Resources.Lazarus;
                    break;
                case 40:
                    Card_Color_internal.Image = Properties.Resources.Liloviy;
                    break;
                case 41:
                    Card_Color_internal.Image = Properties.Resources.Limon;
                    break;
                case 42:
                    Card_Color_internal.Image = Properties.Resources.Magneta;
                    break;
                case 43:
                    Card_Color_internal.Image = Properties.Resources.Malinoviy;
                    break;
                case 44:
                    Card_Color_internal.Image = Properties.Resources.Mandarinoviy;
                    break;
                case 45:
                    Card_Color_internal.Image = Properties.Resources.Medniy;
                    break;
                case 46:
                    Card_Color_internal.Image = Properties.Resources.MorskoyVody;
                    break;
                case 47:
                    Card_Color_internal.Image = Properties.Resources.Myatniy;
                    break;
                case 48:
                    Card_Color_internal.Image = Properties.Resources.Oil;
                    break;
                case 49:
                    Card_Color_internal.Image = Properties.Resources.Olivkoviy;
                    break;
                case 50:
                    Card_Color_internal.Image = Properties.Resources.Orhideya;
                    break;
            }
        }

        public void Show_Card(Game_Manager gm)
        {
            if (Show_state == false)
            {
                gm.Clicks_Counter();
            }

            Show_state = true;

            if (Show_state == true)
            {
                Set_Color();
            }
        }

        public void Hide_Card()
        {
            Show_state = false;
            if (Show_state == false)
            {
                Card_Color_internal.Image = Properties.Resources.Card_Closed;
            }
        }
    }
}
