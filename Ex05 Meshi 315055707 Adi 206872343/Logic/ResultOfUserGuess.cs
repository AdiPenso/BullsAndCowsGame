using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Ex05_BoolPgia
{
    internal class ResultOfUserGuess
    {
        private const int k_AmountOfLettersInCode = 4;

        public int Bulls { get; }

        public int Hits { get; }

        public ResultOfUserGuess(int i_Bulls, int i_Hits)
        {
            Bulls = i_Bulls;
            Hits = i_Hits;
        }

        private static eColorOption ColorToEnum(Color i_Color)
        {
            return (eColorOption)Enum.Parse(typeof(eColorOption), i_Color.Name);
        }

        public static ResultOfUserGuess CompareGuessAndGenerateResult(List<Color> i_GuessColors, List<eColorOption> i_SecretCode)
        {
            int counterOfBulls = 0;
            int counterOfHits = 0;
            List<eColorOption> guessAsEnums = i_GuessColors
                .Select(color => ColorToEnum(color))
                .ToList();

            for (int i = 0; i < k_AmountOfLettersInCode; i++)
            {
                int positionInSecretCode = i_SecretCode.IndexOf(guessAsEnums[i]);

                if (positionInSecretCode == i)
                {
                    counterOfBulls++;
                }
                else if (positionInSecretCode != -1)
                {
                    counterOfHits++;
                }
            }

            return new ResultOfUserGuess(counterOfBulls, counterOfHits);
        }
    }
}
