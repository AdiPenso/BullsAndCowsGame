using System.Collections.Generic;
using System.Windows.Forms;

namespace Ex05_BoolPgia
{
    public class RowComponents
    {
        private List<Button> m_GuessButtons = new List<Button>();
        private Button m_SubmitButton;
        private List<Button> m_ResultButtons = new List<Button>();

        public List<Button> GuessButtons 
        {
            get { return m_GuessButtons; }
            set { m_GuessButtons = value; }
        }

        public Button SubmitButton
        {
            get { return m_SubmitButton; }
            set { m_SubmitButton = value; }
        }

        public List<Button> ResultButtons
        {
            get { return m_ResultButtons; }
            set { m_ResultButtons = value; }
        }
    }
}

