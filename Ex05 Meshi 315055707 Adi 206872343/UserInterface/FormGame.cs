using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Ex05_BoolPgia
{
    public partial class FormGame : Form 
    {
        private const int k_CodeLength = 4; 
        private const int k_ButtonSize = 40;
        private const int k_Spacing = 10;
        private const string k_SubmitButtonText = "-->>";
        private const string k_TitleText = "Bool Pgia";
        private FormPickAColor m_FormPickAColor;
        private readonly GameLogic r_GameLogic;
        private readonly List<Button> r_SecretCodeButtons = new List<Button>();
        private List<RowComponents> r_AllButtonsOnFormByRow = new List<RowComponents>();

        public FormGame(int i_NumberOfChances)
        {
            r_GameLogic = new GameLogic(i_NumberOfChances);
            this.Text = k_TitleText;
            this.StartPosition = FormStartPosition.Manual;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Location = calculateFormPosition();
            initializeGameBoard();
            m_FormPickAColor = new FormPickAColor(this);
        }

        private Point calculateFormPosition()
        {
            int screenWidth = Screen.PrimaryScreen.WorkingArea.Width;
            int formWidth = this.Width;
            int centerX = (screenWidth - formWidth) / 2;
            int topY = 20;

            return new Point(centerX, topY);
        }

        private void initializeGameBoard()
        {
            this.Size = new Size(380, 100 + r_GameLogic.NumOfChances * 60);
            int startX = 20;
            int startY = 20;

            initializeSecretCodeRow(startX, startY);
            startY += k_ButtonSize + 20;
            for (int rowOfGuess = 0; rowOfGuess < r_GameLogic.NumOfChances; rowOfGuess++)
            {
                r_AllButtonsOnFormByRow.Add(new RowComponents());
                initializeGuessRows(startX, startY, rowOfGuess);
                initializeSubmitButtons(startX, startY, rowOfGuess);
                initializeResultRows(startX, startY, rowOfGuess);
            }
        }

        private void initializeSecretCodeRow(int i_StartX, int i_StartY)
        {
            for (int i = 0; i < k_CodeLength; i++)
            {
                Button secretCodeButton = new Button();

                secretCodeButton.Size = new Size(k_ButtonSize, k_ButtonSize);
                secretCodeButton.Location = new Point(i_StartX + i * (k_ButtonSize + k_Spacing), i_StartY);
                secretCodeButton.BackColor = Color.Black;
                secretCodeButton.Enabled = false;
                this.Controls.Add(secretCodeButton);
                r_SecretCodeButtons.Add(secretCodeButton);
            }
        }

        private void initializeGuessRows(int i_StartX, int i_StartY, int i_RowOfGuess)
        {
            List<Button> currentGuessRow = new List<Button>();

            for (int col = 0; col < k_CodeLength; col++)
            {
                Button guessButton = new Button();

                guessButton.Size = new Size(k_ButtonSize, k_ButtonSize);
                guessButton.Location = new Point(i_StartX + col * (k_ButtonSize + k_Spacing), i_StartY + i_RowOfGuess * 50);
                guessButton.BackColor = SystemColors.ControlLight;
                guessButton.Enabled = (i_RowOfGuess == 0);
                guessButton.Tag = new Point(i_RowOfGuess, col);
                guessButton.Click += new EventHandler(guessButton_Click);
                this.Controls.Add(guessButton);
                currentGuessRow.Add(guessButton);
            }

            r_AllButtonsOnFormByRow[i_RowOfGuess].GuessButtons = currentGuessRow;
        }

        private void initializeSubmitButtons(int i_StartX, int i_StartY, int i_RowOfGuess)
        {
            Button currentSubmitButton = new Button();

            currentSubmitButton.Text = k_SubmitButtonText;
            currentSubmitButton.Size = new Size(50, k_ButtonSize);
            currentSubmitButton.Location = new Point(i_StartX + k_CodeLength * (k_ButtonSize + k_Spacing) + 10, i_StartY + i_RowOfGuess * 50);
            currentSubmitButton.Enabled = false;
            currentSubmitButton.Tag = i_RowOfGuess;
            currentSubmitButton.Click += new EventHandler(submitButton_Click);
            this.Controls.Add(currentSubmitButton);
            r_AllButtonsOnFormByRow[i_RowOfGuess].SubmitButton = currentSubmitButton;
        }

        private void initializeResultRows(int i_StartX, int i_StartY, int i_RowOfGuess)
        {
            List<Button> currentResultRow = new List<Button>();

            for (int i = 0; i < k_CodeLength; i++)
            {
                Button resultButton = new Button();

                resultButton.Size = new Size(20, 20);
                int resultRow = i / 2;
                int resultCol = i % 2;
                int resultX = i_StartX + k_CodeLength * (k_ButtonSize + k_Spacing) + 80 + (resultCol * 22);
                int resultY = i_StartY + i_RowOfGuess * 50 + (resultRow * 22);
                resultButton.Location = new Point(resultX, resultY);
                resultButton.Enabled = false;
                this.Controls.Add(resultButton);
                currentResultRow.Add(resultButton);
            }

            r_AllButtonsOnFormByRow[i_RowOfGuess].ResultButtons = currentResultRow;
        }

        private void guessButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;
            Point positionOfClickedButton = (Point)clickedButton.Tag;
            int rowOfClickedButton = positionOfClickedButton.X;

            if (m_FormPickAColor.ShowDialog() == DialogResult.OK)
            {
                Color selectedColor = m_FormPickAColor.SelectedColorOption;
                bool isColorAlreadyUsed = false;
                List<Button> guessButtonsInRow = r_AllButtonsOnFormByRow[rowOfClickedButton].GuessButtons;

                foreach (Button buttonInRow in guessButtonsInRow)
                {
                    if (buttonInRow != clickedButton && buttonInRow.BackColor == selectedColor)
                    {
                        isColorAlreadyUsed = true;
                        break;
                    }
                }

                if (isColorAlreadyUsed)
                {
                    MessageBox.Show("You can't pick the same color twice in a row!");
                    return;
                }

                clickedButton.BackColor = selectedColor;
                bool isRowComplete = true;

                foreach (Button buttonInRow in guessButtonsInRow)
                {
                    if (buttonInRow.BackColor == SystemColors.ControlLight)
                    {
                        isRowComplete = false;
                        break;
                    }
                }

                if (isRowComplete)
                {
                    r_AllButtonsOnFormByRow[rowOfClickedButton].SubmitButton.Enabled = true;
                }
            }
        }

        private void submitButton_Click(object sender, EventArgs e)
        {
            Button submitButton = sender as Button;
            int rowOfCurrentGuess = (int)submitButton.Tag;
            List<Color> selectedColors = new List<Color>();
            List<Button> guessButtonsInRow = r_AllButtonsOnFormByRow[rowOfCurrentGuess].GuessButtons;

            foreach (Button guessButton in guessButtonsInRow)
            {
                selectedColors.Add(guessButton.BackColor);
            }

            ResultOfUserGuess currentResult = r_GameLogic.EvaluateUserGuess(selectedColors);

            updateResultButtons(currentResult, rowOfCurrentGuess);         
            foreach (Button button in guessButtonsInRow)
            {
                button.Enabled = false;
            }

            submitButton.Enabled = false;
            if (!r_GameLogic.IsGameOver(rowOfCurrentGuess+1))
            {
                foreach (Button button in r_AllButtonsOnFormByRow[rowOfCurrentGuess + 1].GuessButtons)
                {
                    button.Enabled = true;
                }
            }
            else
            {
                endOfGame();
            }
            if(r_GameLogic.IsWin)
            {
                endOfGame();
                disableAllButtons();
            }
        }

        private void updateResultButtons(ResultOfUserGuess i_ResultOfUserGuess, int i_RowOfCurrentGuess)
        {
            int bulls = i_ResultOfUserGuess.Bulls;
            int hits = i_ResultOfUserGuess.Hits;
            List<Button> resultButtons = r_AllButtonsOnFormByRow[i_RowOfCurrentGuess].ResultButtons;
            int buttonIndex = 0;

            for (int i = 0; i < bulls && buttonIndex < resultButtons.Count; i++, buttonIndex++)
            {
                resultButtons[buttonIndex].BackColor = Color.Black;
            }

            for (int i = 0; i < hits && buttonIndex < resultButtons.Count; i++, buttonIndex++)
            {
                resultButtons[buttonIndex].BackColor = Color.Yellow;
            }
        }

        private void disableAllButtons()
        {
            foreach (Control control in this.Controls)
            {
                if(control is Button button)
                {
                    button.Enabled = false;
                }
            }
        }

        private void endOfGame()
        {
            int i = 0;

            foreach (Button secretCodeButton in r_SecretCodeButtons)
            {
                secretCodeButton.BackColor = enumToColor(r_GameLogic.SecretCode[i]);
                i++;
            }
        }

        private static Color enumToColor(eColorOption i_ColorOption)
        {
            return Color.FromName(i_ColorOption.ToString());
        }
    }
}


