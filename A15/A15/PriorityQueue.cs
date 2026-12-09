// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// PriorityQueue.cs
// Custom implementation of a priority queue.
// ------------------------------------------------------------------------------------------------

namespace A15;

#region class PriorityQueue -----------------------------------------------------------------------
/// <summary>Priority queue where the smallest value is dequeued first</summary>
public class PriorityQueue<T> where T : IComparable<T> {
   #region Properties -----------------------------------------------
   /// <summary>Returns true if the queue has no elements</summary>
   public bool IsEmpty => mItems.Count == 0;
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Adds a value to the queue</summary>
   public void Enqueue (T value) {
      mItems.Add (value);
      SiftUp (mItems.Count - 1);
   }

   /// <summary>Removes and returns the smallest value</summary>
   public T Dequeue () {
      if (IsEmpty) throw new InvalidOperationException ("Priority queue is empty.");
      T smallest = mItems[0];
      mItems[0] = mItems[^1];
      mItems.RemoveAt (mItems.Count - 1);
      SiftDown (0);
      return smallest;
   }
   #endregion

   #region Implementation -------------------------------------------
   // Moves the item at index i up while it is smaller than its parent
   void SiftUp (int i) {
      while (i > 0) {
         int parent = (i - 1) / 2;
         if (mItems[i].CompareTo (mItems[parent]) >= 0) break;
         Swap (i, parent);
         i = parent;
      }
   }

   // Moves the item at index i down until neither child is smaller
   void SiftDown (int i) {
      while (true) {
         int small = i, left = 2 * i + 1, right = 2 * i + 2;
         if (left < mItems.Count && mItems[left].CompareTo (mItems[small]) < 0) small = left;
         if (right < mItems.Count && mItems[right].CompareTo (mItems[small]) < 0) small = right;
         if (small == i) break;
         Swap (i, small);
         i = small;
      }
   }

   // Swaps the elements at the given two indices
   void Swap (int a, int b) => (mItems[a], mItems[b]) = (mItems[b], mItems[a]);
   #endregion

   #region Private Data ---------------------------------------------
   readonly List<T> mItems = [];
   #endregion
}
#endregion