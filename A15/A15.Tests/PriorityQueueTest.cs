// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinees at Metamation, Batch - July 2026.
// Copyright (c) TRUMPF Metamation India.
// ------------------------------------------------------------------------------------------------
// PriorityQueueTests.cs
// Tests for the Custom PriorityQueue implementation.
// ------------------------------------------------------------------------------------------------

namespace A15.Tests;

#region Class PriorityQueueTests ------------------------------------------------------------------
[TestClass]
public class PriorityQueueTests {
   #region Tests ----------------------------------------------------
   /// <summary>Tests whether IsEmpty tracks the queue state and Dequeue throws only when the queue is empty</summary>
   [TestMethod]
   public void TestIsEmpty () {
      var pq = new PriorityQueue<int> ();
      Assert.IsTrue (pq.IsEmpty);
      foreach (var n in new[] { 1, 2 }) pq.Enqueue (n);
      foreach (var n in new[] { 1, 2 }) {
         Assert.IsFalse (pq.IsEmpty);
         Assert.AreEqual (n, pq.Dequeue ());
      }
      Assert.IsTrue (pq.IsEmpty);
      foreach (var n in new[] { 1, 2 }) {
         bool isThrown = false;
         try { pq.Dequeue (); } catch (InvalidOperationException) { isThrown = true; }
         Assert.IsTrue (isThrown);
      }
   }

   /// <summary>Tests whether the smallest element is dequeued first</summary>
   [TestMethod]
   public void TestDequeue () {
      var pq = new PriorityQueue<int> ();
      foreach (var n in new[] { 5, -3, 8, 1, 5, 0, -3 }) pq.Enqueue (n);
      foreach (var expected in new[] { -3, -3, 0, 1, 5, 5, 8 }) Assert.AreEqual (expected, pq.Dequeue ());
      Assert.IsTrue (pq.IsEmpty);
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
      foreach (var expected in values) Assert.AreEqual (expected, pq.Dequeue ());
      Assert.IsTrue (pq.IsEmpty);
   }

   /// <summary>Tests whether sorted order holds when Enqueue and Dequeue are interleaved</summary>
   [TestMethod]
   public void TestEnqueueDequeue () {
      var pq = new PriorityQueue<int> ();
      foreach (var n in new[] { 10, 4 }) pq.Enqueue (n);
      Assert.AreEqual (4, pq.Dequeue ());
      foreach (var n in new[] { 1, 7 }) pq.Enqueue (n);
      foreach (var expected in new[] { 1, 7, 10 }) Assert.AreEqual (expected, pq.Dequeue ());
      Assert.IsTrue (pq.IsEmpty);
   }

   /// <summary>Tests whether Count updates correctly during Enqueue and Dequeue operations</summary>
   [TestMethod]
   public void TestCount () {
      var pq = new PriorityQueue<int> ();
      Assert.AreEqual (0, pq.Count);
      foreach (var n in new[] { 10, 20, 30 }) pq.Enqueue (n);
      Assert.AreEqual (3, pq.Count);
      foreach (var expected in new[] { 2, 1, 0 }) {
         pq.Dequeue ();
         Assert.AreEqual (expected, pq.Count);
      }
   }
   #endregion
}
#endregion