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
/// <typeparam name="T">Type of the values stored in the queue</typeparam>
public class PriorityQueue<T> where T : IComparable<T> {
   #region Properties -----------------------------------------------
   /// <summary>Returns the number of elements in the queue</summary>
   public int Count => mItems.Count;

   /// <summary>Returns true if the queue has no elements</summary>
   public bool IsEmpty => Count == 0;
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Adds a value to the queue</summary>
   /// <param name="value">The value to add</param>
   public void Enqueue (T value) {
      mItems.Add (value);
      SiftUp (Count - 1);
   }

   /// <summary>Removes and returns the smallest value</summary>
   /// <returns>The smallest value in the queue</returns>
   /// <exception cref="InvalidOperationException">Thrown when the queue is empty</exception>
   public T Dequeue () {
      if (IsEmpty) throw new InvalidOperationException ("Priority queue is empty.");
      T smallest = mItems[0];
      mItems[0] = mItems[Count - 1];
      mItems.RemoveAt (Count - 1);
      SiftDown (0);
      return smallest;
   }
   #endregion

   #region Implementation -------------------------------------------
   /// <summary>Moves the item at index i up while it is smaller than its parent</summary>
   /// <param name="i">The index of the item to sift up</param>
   void SiftUp (int i) {
      while (i > 0) {
         int parent = (i - 1) / 2;
         if (mItems[i].CompareTo (mItems[parent]) >= 0) break;
         Swap (i, parent);
         i = parent;
      }
   }

   /// <summary>Moves the item at index i down until neither child is smaller</summary>
   /// <param name="i">The index of the item to sift down</param>
   void SiftDown (int i) {
      while (true) {
         int parent = i, leftChild = 2 * i + 1, rightChild = 2 * i + 2;
         if (leftChild < Count && mItems[leftChild].CompareTo (mItems[parent]) < 0) parent = leftChild;
         if (rightChild < Count && mItems[rightChild].CompareTo (mItems[parent]) < 0) parent = rightChild;
         if (parent == i) break;
         Swap (i, parent);
         i = parent;
      }
   }

   /// <summary>Swaps two elements in the heap</summary>
   /// <param name="a">Index of the first element</param>
   /// <param name="b">Index of the second element</param>
   void Swap (int a, int b) => (mItems[a], mItems[b]) = (mItems[b], mItems[a]);
   #endregion

   #region Private Data ---------------------------------------------
   readonly List<T> mItems = [];
   #endregion
}
#endregion