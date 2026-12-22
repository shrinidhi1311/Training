// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// PriorityQueueTests.cs
// Tests for the Custom PriorityQueue implementation.
// ------------------------------------------------------------------------------------------------

namespace A15.Tests;

#region class PriorityQueueTests ------------------------------------------------------------------
[TestClass]
public class PriorityQueueTests {
   #region Tests ----------------------------------------------------
   /// <summary>Tests whether IsEmpty tracks the queue state and Dequeue throws only when the queue is empty</summary>
   [TestMethod]
   public void TestIsEmpty () {
      var pq = new PriorityQueue<int> ();
      Assert.IsTrue (pq.IsEmpty);
      pq.Enqueue (1); pq.Enqueue (2);
      Assert.IsFalse (pq.IsEmpty);
      pq.Dequeue ();
      Assert.IsFalse (pq.IsEmpty);
      bool isThrown = false;
      for (int i = 0; i < 2; i++) {
         try {
            pq.Dequeue ();
         } catch (InvalidOperationException) {
            isThrown = true;
         }
      }
      Assert.IsTrue (isThrown);
      Assert.IsTrue (pq.IsEmpty);
   }

   /// <summary>Tests whether the smallest element is dequeued first</summary>
   [TestMethod]
   public void TestDequeue () {
      var pq = new PriorityQueue<int> ();
      foreach (var n in new[] { 5, -3, 8, 1, 5, 0, -3 }) pq.Enqueue (n);
      Assert.IsTrue (new[] { -3, -3, 0, 1, 5, 5, 8 }.SequenceEqual (RemoveAll (pq)));
   }

   /// <summary>Tests whether the queue correctly handles a large number of random elements</summary>
   [TestMethod]
   public void TestEnqueue () {
      var pq = new PriorityQueue<int> ();
      var random = new Random (200);
      var values = new List<int> ();
      for (int i = 0; i < 1000; i++) {
         int n = random.Next (-500, 500);
         values.Add (n);
         pq.Enqueue (n);
      }
      values.Sort ();
      Assert.IsTrue (values.SequenceEqual (RemoveAll (pq)));
   }

   /// <summary>Tests whether sorted order holds when Enqueue and Dequeue are interleaved</summary>
   [TestMethod]
   public void TestEnqueueDequeue () {
      var pq = new PriorityQueue<int> ();
      pq.Enqueue (10); pq.Enqueue (4);
      Assert.AreEqual (4, pq.Dequeue ());
      pq.Enqueue (1); pq.Enqueue (7);
      Assert.AreEqual (1, pq.Dequeue ());
      Assert.AreEqual (7, pq.Dequeue ());
      Assert.AreEqual (10, pq.Dequeue ());
      Assert.IsTrue (pq.IsEmpty);
   }
   #endregion

   #region Implementation -------------------------------------------
   /// <summary>Dequeues everything from the queue into a list</summary>
   /// <param name="pq">The priority queue to dequeue from</param>
   /// <returns>A list containing all elements in dequeued order</returns>
   static List<int> RemoveAll (PriorityQueue<int> pq) {
      var result = new List<int> ();
      while (!pq.IsEmpty) result.Add (pq.Dequeue ());
      return result;
   }
   #endregion
}
#endregion