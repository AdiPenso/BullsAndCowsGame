using System;
using System.Collections.Generic;

namespace Ex05_BoolPgia
{
    internal class CodeGenerator
    {
        private const int k_CodeLength = 4;
        private static readonly Random sr_Random = new Random();

        public static List<eColorOption> GenerateSecretCode()
        {
            List<eColorOption> allColorsOptions = new List<eColorOption>((eColorOption[])Enum.GetValues(typeof(eColorOption)));
            List<eColorOption> secretCode = new List<eColorOption>();

            for (int i = 0; i < k_CodeLength; i++)
            {
                int indexOfChosenColor = sr_Random.Next(allColorsOptions.Count);
                eColorOption selectedColor = allColorsOptions[indexOfChosenColor];

                secretCode.Add(selectedColor);
                allColorsOptions.RemoveAt(indexOfChosenColor); 
            }

            return secretCode;
        }
    }
}
