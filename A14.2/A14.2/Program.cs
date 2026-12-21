
// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// Wordle.cs
// Implements the Wordle word-guessing game
// ------------------------------------------------------------------------------------------------
using System.Reflection;
using System.Text;
using static System.Console;
using static System.ConsoleColor;

namespace WordleGame;

#region Class Wordle ------------------------------------------------------------------------------
public class Wordle {
   #region Constructor ----------------------------------------------
   /// <summary>Initializes the dictionary and selects or assigns the secret word</summary>
   public Wordle (string? secret = null) {
      mDict = LoadStrings ("dict-5.txt");
      mPuzzle=LoadStrings("puzzle-5.txt");
      mWord = secret?.ToUpper () ?? SelectWord (mPuzzle);
   }
   #endregion

   #region Properties -----------------------------------------------
   // The game is over when the user has guessed the word or used all the tries
   bool GameOver => mSucceeded || mFailed;

   // The final message (shown on the console and saved in the text file)
   string ResultText => mSucceeded ? $"You found the word in {mY} tries" : $"Sorry - the word was {mWord}";
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Runs the game: draw the board, read one key and update the state, until over</summary>
   public void Run () {
      ClearScreen ();
      DisplayBoard ();
      while (!GameOver) {
         UpdateGameState (ReadKey (true));
         DisplayBoard ();
      }
      PrintResult ();
   }

   /// <summary>Updates the game state based on the key the user pressed</summary>
   public void UpdateGameState (ConsoleKeyInfo info) {
      mBadWord = null;
      if (info.Key is ConsoleKey.LeftArrow or ConsoleKey.Backspace && mX > 0) {
         // Backspace / left: erase the last typed letter
         Set (--mX, mY, ' ');
         return;
      }
      if (info.Key is ConsoleKey.Enter && mX == LETTERS) {
         if (!mDict.Contains (mGuess[mY])) {
            mBadWord = mGuess[mY];
            return;
         }
         mX = 0;
         if (mGuess[mY++] == mWord) mSucceeded = true;
         else if (mY == TRIES) mFailed = true;
         return;
      }
      char ch = char.ToUpper (info.KeyChar);
      if (ch is >= 'A' and <= 'Z' && mX < LETTERS) {
         // Letter: add it to the word being typed
         Set (mX++, mY, ch);
         return;
      }

      // Sets a particular character of a particular guess
      void Set (int x, int y, char ch) {
         var array = mGuess[y].ToCharArray ();
         array[x] = ch;
         mGuess[y] = new string (array);
      }
   }

   /// <summary>Displays the game board, keyboard and invalid-word message</summary>
   public void DisplayBoard () {
      for (int y = 0; y < TRIES; y++)
         for (int x = 0; x < LETTERS; x++) {
            char ch = mGuess[y][x];
            ConsoleColor color = Gray;
            if (y < mY) {
               color = DarkGray;
               if (mWord[x] == ch) color = Green;
               else if (mWord.Contains (ch)) color = Blue;
            }
            if (ch == ' ') ch = DOT;
            if (x == mX && y == mY) ch = CIRCLE;
            Put (x * 3 + mGridX, y * 2 + GRIDY, color, ch);
         }
      Put (mKeyboardX, KEYBOARDY - 2, DarkGray, new string ('_', 31));
      string recent = mY == 0 ? new string (' ', LETTERS) : mGuess[mY - 1];
      for (int i = 0; i < 26; i++) {
         char ch = (char)('A' + i);
         ConsoleColor color = White;
         if (mGuess.Take (mY).Any (a => a.Contains (ch))) color = DarkGray;
         if (recent.Contains (ch) && mWord.Contains (ch)) {
            color = Blue;
            if (recent.IndexOf (ch) == mWord.IndexOf (ch)) color = Green;
         }
         Put (i % KEYSPERROW * 5 + mKeyboardX, i / KEYSPERROW + KEYBOARDY, color, ch);
      }
      string error = mBadWord != null ? $"{mBadWord} is not a word" : new string (' ', 20);
      Put (WindowWidth / 2 - 10, RESULTY + 1, Yellow, error);
   }

   // Appends the board to a text file with color annotations: {x} green, [x] blue, (x) dark gray
   public void SaveBoard (string file) {
      StringBuilder sb = new ();
      for (int y = 0; y < TRIES; y++) {
         sb.Append ("   ");
         for (int x = 0; x < LETTERS; x++) {
            char ch = mGuess[y][x];
            ConsoleColor color = Gray;
            if (y < mY) {
               color = DarkGray;
               if (mWord[x] == ch) color = Green;
               else if (mWord.Contains (ch)) color = Blue;
            }
            if (ch == ' ') ch = DOT;
            if (x == mX && y == mY) ch = CIRCLE;
            sb.Append (Annotate (ch == CIRCLE ? '*' : ch == DOT ? '.' : ch, color));
         }
         sb.AppendLine ();
      }
      sb.AppendLine (new string ('-', 21));
      string recent = mY == 0 ? new string (' ', LETTERS) : mGuess[mY - 1];
      for (int i = 0; i < 26; i++) {
         char ch = (char)('A' + i);
         ConsoleColor color = White;
         if (mGuess.Take (mY).Any (a => a.Contains (ch))) color = DarkGray;
         if (recent.Contains (ch) && mWord.Contains (ch)) {
            color = Blue;
            if (recent.IndexOf (ch) == mWord.IndexOf (ch)) color = Green;
         }
         sb.Append (Annotate (ch, color));
         if (i % KEYSPERROW == KEYSPERROW - 1 || i == 25) sb.AppendLine ();
      }
      sb.AppendLine (mBadWord != null ? $"{mBadWord} is not a word" : "");
      sb.AppendLine (GameOver ? ResultText : "");
      sb.AppendLine ();
      File.AppendAllText (file, sb.ToString ());
   }
   #endregion

   #region Implementation -------------------------------------------
   // Sets up suitable colors and clears the screen
   void ClearScreen () {
      BackgroundColor = Black;
      Clear ();
      mGridX = WindowWidth / 2 - 7;
      mKeyboardX = WindowWidth / 2 - 16;
      CursorVisible = false;
      OutputEncoding = Encoding.Unicode;
   }

   // Picks a secret word at random from the puzzle words
   string SelectWord (string[] puzzle) => puzzle[new Random ().Next (puzzle.Length)];

   // Wraps a character in the text annotation for its color
   static string Annotate (char ch, ConsoleColor color) => color switch {
      Green => $"{{{ch}}}",
      Blue => $"[{ch}]",
      DarkGray => $"({ch})",
      _ => $" {ch} ",
   };

   // Prints the final result
   void PrintResult () {
      Put (mKeyboardX, RESULTY, DarkGray, new string ('_', 31));
      if (mSucceeded) Put (WindowWidth / 2 - 15, RESULTY + 2, Green, ResultText);
      else Put (WindowWidth / 2 - 13, RESULTY + 2, Yellow, ResultText);
      Put (WindowWidth / 2 - 11, RESULTY + 4, White, "Press any key to quit");
      ReadKey ();
      WriteLine ();
   }

   // Writes the data at the given position in the given color
   void Put (int x, int y, ConsoleColor color, object data) {
      CursorLeft = x; CursorTop = y; ForegroundColor = color;
      Write (data);
      ResetColor ();
   }

   // Helper routine to load strings from a assembly-manifest resource file
   string[] LoadStrings (string file) {
      using var stream = Assembly.GetExecutingAssembly ().GetManifestResourceStream ($"WordleGame.Data.{file}")
         ?? throw new FileNotFoundException ("Resource file not found");
      using var reader = new StreamReader (stream);
      return reader.ReadToEnd ().Split ('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
   }
   #endregion

   #region Constants ------------------------------------------------
   const int TRIES = 6;
   const int LETTERS = 5;
   const int KEYSPERROW = 7;
   const int GRIDY = 1;                      // Top row of the grid
   const int KEYBOARDY = 14;                 // Top row of the keyboard
   const int RESULTY = 18;                   // Row of the result message
   const char DOT = '\u00b7';                // An empty cell
   const char CIRCLE = '\u25cc';             // The next letter position
   #endregion

   #region Private Data ---------------------------------------------
   readonly string[] mDict;                  // The dictionary of all possible words
   readonly string[] mPuzzle;                // The list of possible secret words
   readonly string mWord;                    // The secret word
   readonly string[] mGuess = Enumerable.Repeat (new string (' ', LETTERS), TRIES).ToArray ();
   int mY;                                   // The word we're typing into now
   int mX;                                   // The letter within that word we're typing in
   string? mBadWord;                         // Set if the user typed a word not in the dictionary
   bool mSucceeded;                          // User succeeded in guessing the word
   bool mFailed;                             // User failed to guess the word
   int mGridX = 3;                           // Left column of the grid (centered on the window)
   int mKeyboardX = 3;                       // Left column of the keyboard (centered on the window)
   #endregion
}
#endregion

#region Class Program -----------------------------------------------------------------------------
class Program {
   static void Main () => new Wordle ().Run ();
}
#endregion