using System.Collections.Generic;
using System.Drawing;

namespace Ex05_BoolPgia
{
    internal class GameLogic
    {
        private const int k_MaxNumOfChances = 10;
        private const int k_MinNumOfChances = 4;
        private readonly List<eColorOption> r_SecretCode;
        private readonly int r_NumOfChances;
        private bool m_IsWin = false;

        public GameLogic(int i_NumOfChances)
        {
            r_NumOfChances = i_NumOfChances;
            r_SecretCode = CodeGenerator.GenerateSecretCode();
        }

        public bool IsWin
        {
            get { return m_IsWin; }
        }

        public static int MaxNumOfChances
        {
            get { return k_MaxNumOfChances; }
        }

        public static int MinNumOfChances
        {
            get { return k_MinNumOfChances; }
        }

        public List<eColorOption> SecretCode
        {
            get { return r_SecretCode; }
        }

        public int NumOfChances
        {
            get { return r_NumOfChances; }
        }

        public bool IsGameOver(int i_RowOfCurrentGuess)
        {
            return (r_NumOfChances == i_RowOfCurrentGuess);
        }

        public ResultOfUserGuess EvaluateUserGuess(List<Color> i_UserGuess)
        {
            ResultOfUserGuess currentResult = ResultOfUserGuess.CompareGuessAndGenerateResult(i_UserGuess, r_SecretCode);

            m_IsWin = currentResult.Bulls == r_SecretCode.Count;  
            return (currentResult);
        }
    }
}
