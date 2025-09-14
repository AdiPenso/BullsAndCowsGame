using System.Windows.Forms;

namespace Ex05_BoolPgia
{
    internal class UserInterfaceManager
    {
        private FormStart m_FormStart;
        private FormGame m_FormGame;

        public UserInterfaceManager()
        {
            m_FormStart = new FormStart();
        }

        public void RunBoolPgiaGame()
        {
            if (m_FormStart.ShowDialog() == DialogResult.OK)
            {
                m_FormGame = new FormGame(m_FormStart.NumOfChances);
                m_FormGame.ShowDialog();
            }
        }
    }
}
