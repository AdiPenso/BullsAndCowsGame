using System;
using System.Drawing;
using System.Windows.Forms;

namespace Ex05_BoolPgia
{
    public partial class FormPickAColor : Form
    {
        public Color SelectedColorOption { get; private set; }

        public FormPickAColor(Form i_Owner)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(i_Owner.Location.X + i_Owner.Width + 10, i_Owner.Location.Y);
        }

        private void buttonOptionColor_Click(object sender, EventArgs e)
        {
            Button currentPressedButton = sender as Button;

            SelectedColorOption = currentPressedButton.BackColor;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
