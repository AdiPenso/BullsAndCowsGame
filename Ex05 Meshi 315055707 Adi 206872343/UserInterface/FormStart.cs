using System;
using System.Windows.Forms;

namespace Ex05_BoolPgia
{
    public partial class FormStart : Form
    {
        private int m_NumOfChances = 4;

        public FormStart()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        public int NumOfChances
        {
            get { return m_NumOfChances; }
        }

        private void buttonChances_Click(object sender, EventArgs e)
        {
            m_NumOfChances++;
            if (m_NumOfChances > GameLogic.MaxNumOfChances)
            {
                m_NumOfChances = GameLogic.MinNumOfChances;
            }

            buttonChances.Text = $"Number of chances: {m_NumOfChances}";
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
