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
    public partial class Main_Menu : Form
    {
        public Main_Menu()
        {
            InitializeComponent();
        }

        private void Field_Four_on_Four_Click(object sender, EventArgs e)
        {

        }

        private void Field_Four_on_Four_Button_Click(object sender, EventArgs e)
        {
            Field_Four_on_Four field_Four_On_Four_form = new Field_Four_on_Four(this);
            field_Four_On_Four_form.ShowDialog();

        }

        private void Field_Six_on_Six_Button_Click(object sender, EventArgs e)
        {
            Field_Six_on_Six field_Six_On_Six = new Field_Six_on_Six(this);
            field_Six_On_Six.ShowDialog();
        }

        private void Field_Ten_on_Ten_Button_Click(object sender, EventArgs e)
        {
            Field_Ten_on_Ten field_Ten_On_Ten = new Field_Ten_on_Ten(this);
            field_Ten_On_Ten.ShowDialog();
        }
    }
}
