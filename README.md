Bulls and Cows Game – Windows Forms

An implementation of the classic Bulls and Cows (Mastermind) game, developed as part of an academic assignment in Object-Oriented Programming with .NET and C#.

🎯 Goals
- Develop a Windows Forms application using controls, events, and forms.
- Practice event-driven programming with multiple windows.
- Implement the game logic of Bulls and Cows with a graphical user interface.

🕹️ How the Game Works
1. At the start, the user chooses the maximum number of guesses.
2. The top row represents the secret sequence chosen by the computer (revealed only at the end).
3. In each row, the user selects colors for 4 buttons:
   - Clicking a button opens a color picker window with 8 different colors.
   - Once all 4 buttons are colored, the arrow button on the right becomes enabled.
   - Clicking the arrow button submits the guess.
4. The result of the guess is shown on the right:
   - ⚫ Black – Bull (correct color in the correct position).
   - 🟡 Yellow – Cow (correct color in the wrong position).
5. The game continues until the sequence is guessed or the maximum number of guesses is reached.
6. At the end, the correct sequence is revealed in the top row.

🛠️ Technologies
- C#  
- Windows Forms (WinForms)  
- Event-driven programming  
- Use of the `BackColor` property for button color selection  

 ▶️ How to Run
1. Open the project in Visual Studio (2022 or compatible version).  
2. Ensure the solution file (`.sln`) is loaded.  
3. Press Start (F5) to run.  
4. The main game window will appear.  
