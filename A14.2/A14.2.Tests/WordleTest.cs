// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// WordleTests.cs
// Tests Wordle by simulating key presses and comparing the saved boards with reference files
// ------------------------------------------------------------------------------------------------
using System.Diagnostics;
using WordleGame;

namespace A14._2;

#region Class WordleTests -------------------------------------------------------------------------
/// <summary>Tests Wordle by simulating key presses and comparing the saved boards with reference files</summary>
[TestClass]
public class WordleTests {
   #region Tests ----------------------------------------------------
   /// <summary>Tests backspace erasing the last typed letter</summary>
   [TestMethod] public void Test1 () => Play ("HOUSE<<<<<WATER\n", "WATER", 1);

   /// <summary>Tests left arrow erasing the last typed letter</summary>
   [TestMethod] public void Test2 () => Play ("HOUSE[[[[[WATER\n", "WATER", 2);

   /// <summary>Tests that Enter on an incomplete word is ignored</summary>
   [TestMethod] public void Test3 () => Play ("LIG\nHT\n", "PLANT", 3);

   /// <summary>Tests that an invalid word is rejected and can be retyped</summary>
   [TestMethod] public void Test4 () => Play ("QQQQQ\n<<<<<HOUSE\n", "PLANT", 4);

   /// <summary>Tests the success message when the correct word is guessed</summary>
   [TestMethod] public void Test5 () => Play ("HOUSE\nLIGHT\nWATER\nPLANT\n", "PLANT", 5);

   /// <summary>Tests the failure message after six incorrect guesses</summary>
   [TestMethod] public void Test6 () => Play ("HOUSE\nLIGHT\nCHAIR\nBEACH\nSMILE\nFIELD\n", "PLANT", 6);
   #endregion

   #region Implementation -------------------------------------------
   /// <summary>Compares two text files and opens WinMerge when they differ</summary>
   static bool CheckTextFilesEqual (string expected, string actual) {
      if (File.ReadAllText (expected) == File.ReadAllText (actual)) return true;
      var p = Process.Start (@"C:\Program Files\WinMerge\WinMergeU.exe", $"\"{expected}\" \"{actual}\"");
      p.WaitForExit ();
      return false;
   }

   // Simulates key presses and compares the resulting boards with the reference file
   void Play (string keys, string secret, int n) {
      string output = $"Test{n}-OUTPUT.txt";
      string reference = Path.Combine (mReferenceDir, $"Test{n}.txt");
      File.Delete (output);
      var game = new Wordle (secret);
      game.SaveBoard (output);
      foreach (char ch in keys) {
         // '\n' = Enter, '<' = Backspace, '[' = LeftArrow, anything else is a letter
         var (keyChar, key) = ch switch {
            '\n' => ('\r', ConsoleKey.Enter),
            '<' => ('\b', ConsoleKey.Backspace),
            '[' => ('\0', ConsoleKey.LeftArrow),
            _ => (ch, ConsoleKey.NoName)
         };
         game.UpdateGameState (new ConsoleKeyInfo (keyChar, key, false, false, false));
         game.SaveBoard (output);
      }
      Assert.IsTrue (CheckTextFilesEqual (reference, output), $"Test{n} does not match");
   }
   #endregion

   #region Private Data ---------------------------------------------
   string mReferenceDir = Path.GetFullPath (@"..\..\..\..\A14.2.Tests\Reference\", AppContext.BaseDirectory);
   #endregion
}
#endregion