// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// Finds anagrams in a word list and sorts them by the number of words in each group.
// ------------------------------------------------------------------------------------------------

#region class Program -----------------------------------------------------------------------------
class Program {
   #region Methods --------------------------------------------------
   /// <summary>Groups words into anagrams and sorts the groups by their count in descending order</summary>
   static void Main () {
      File.WriteAllLines ("anagrams.txt", File.ReadAllLines ("words.txt")
         .GroupBy (w => string.Concat (w.Order ()))
         .Where (g => g.Count () > 1)
         .OrderByDescending (g => g.Count ())
         .Select (g => $"{g.Count ()} {string.Join (" ", g)}"));
   }
   #endregion
}
#endregion