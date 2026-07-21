using NUnit.Framework;

namespace Nano3.UI.Tests
{
    public class PopupQueueTests
    {
        private static PopupRequest Req(PopupId id, int priority) =>
            new PopupRequest { Id = id, Priority = priority };

        [Test]
        public void Dequeue_ReturnsHigherPriorityFirst()
        {
            PopupQueue queue = new();
            queue.Enqueue(Req(PopupId.RateUs, (int)PopupPriority.Low));
            queue.Enqueue(Req(PopupId.LevelComplete, (int)PopupPriority.Critical));

            // Higher priority jumps the queue regardless of arrival order.
            Assert.AreEqual(PopupId.LevelComplete, queue.Dequeue().Id);
            Assert.AreEqual(PopupId.RateUs, queue.Dequeue().Id);
        }

        [Test]
        public void Dequeue_KeepsFifoAmongEqualPriority()
        {
            PopupQueue queue = new();
            queue.Enqueue(Req(PopupId.RateUs, (int)PopupPriority.Normal));
            queue.Enqueue(Req(PopupId.LevelComplete, (int)PopupPriority.Normal));

            // Equal priority => the one enqueued first comes out first.
            Assert.AreEqual(PopupId.RateUs, queue.Dequeue().Id);
            Assert.AreEqual(PopupId.LevelComplete, queue.Dequeue().Id);
        }

        [Test]
        public void Enqueue_InsertsBetweenExistingPriorities()
        {
            PopupQueue queue = new();
            queue.Enqueue(Req(PopupId.RateUs, (int)PopupPriority.Low));
            queue.Enqueue(Req(PopupId.LevelComplete, (int)PopupPriority.High));
            queue.Enqueue(Req(PopupId.RateUs, (int)PopupPriority.Normal));

            Assert.AreEqual(PopupPriority.High, (PopupPriority)queue.Dequeue().Priority);
            Assert.AreEqual(PopupPriority.Normal, (PopupPriority)queue.Dequeue().Priority);
            Assert.AreEqual(PopupPriority.Low, (PopupPriority)queue.Dequeue().Priority);
        }

        [Test]
        public void Contains_ReflectsQueuedIds()
        {
            PopupQueue queue = new();
            queue.Enqueue(Req(PopupId.RateUs, (int)PopupPriority.Normal));

            Assert.IsTrue(queue.Contains(PopupId.RateUs));
            Assert.IsFalse(queue.Contains(PopupId.LevelComplete));
        }

        [Test]
        public void Clear_EmptiesTheQueue()
        {
            PopupQueue queue = new();
            queue.Enqueue(Req(PopupId.RateUs, (int)PopupPriority.Normal));
            queue.Enqueue(Req(PopupId.LevelComplete, (int)PopupPriority.Normal));

            queue.Clear();

            Assert.AreEqual(0, queue.Count);
            Assert.IsFalse(queue.Contains(PopupId.RateUs));
        }

        [Test]
        public void Count_TracksEnqueueAndDequeue()
        {
            PopupQueue queue = new();
            Assert.AreEqual(0, queue.Count);

            queue.Enqueue(Req(PopupId.RateUs, (int)PopupPriority.Normal));
            queue.Enqueue(Req(PopupId.LevelComplete, (int)PopupPriority.Normal));
            Assert.AreEqual(2, queue.Count);

            queue.Dequeue();
            Assert.AreEqual(1, queue.Count);
        }

        [Test]
        public void TryGet_ReturnsHeadMostRequestOfId()
        {
            PopupQueue queue = new();
            queue.Enqueue(Req(PopupId.RateUs, (int)PopupPriority.Low));
            queue.Enqueue(Req(PopupId.RateUs, (int)PopupPriority.High));

            // TryGet scans head-first, so it returns the one that would be shown next.
            Assert.IsTrue(queue.TryGet(PopupId.RateUs, out PopupRequest found));
            Assert.AreEqual(PopupPriority.High, (PopupPriority)found.Priority);
        }

        [Test]
        public void TryGet_ReturnsFalseWhenAbsent()
        {
            PopupQueue queue = new();
            queue.Enqueue(Req(PopupId.RateUs, (int)PopupPriority.Normal));

            Assert.IsFalse(queue.TryGet(PopupId.LevelComplete, out PopupRequest found));
            Assert.IsNull(found);
        }

        [Test]
        public void TryGet_ReturnsLiveRequestSoPayloadCanBeUpdated()
        {
            PopupQueue queue = new();
            queue.Enqueue(new PopupRequest { Id = PopupId.RateUs, Priority = 0, Payload = "old" });

            Assert.IsTrue(queue.TryGet(PopupId.RateUs, out PopupRequest found));
            found.Payload = "new"; // updating the queued request must reach the popup when it is shown

            Assert.AreEqual("new", queue.Dequeue().Payload);
        }

        [Test]
        public void Remove_RemovesAllOfIdAndReturnsCount()
        {
            PopupQueue queue = new();
            queue.Enqueue(Req(PopupId.RateUs, (int)PopupPriority.Normal));
            queue.Enqueue(Req(PopupId.RateUs, (int)PopupPriority.Normal));

            Assert.AreEqual(2, queue.Remove(PopupId.RateUs));
            Assert.AreEqual(0, queue.Count);
            Assert.IsFalse(queue.Contains(PopupId.RateUs));
        }

        [Test]
        public void Remove_LeavesOtherIdsIntact()
        {
            PopupQueue queue = new();
            queue.Enqueue(Req(PopupId.RateUs, (int)PopupPriority.Normal));
            queue.Enqueue(Req(PopupId.LevelComplete, (int)PopupPriority.Normal));

            Assert.AreEqual(1, queue.Remove(PopupId.RateUs));
            Assert.AreEqual(1, queue.Count);
            Assert.AreEqual(PopupId.LevelComplete, queue.Dequeue().Id);
        }

        [Test]
        public void Remove_ReturnsZeroWhenAbsent()
        {
            PopupQueue queue = new();
            queue.Enqueue(Req(PopupId.RateUs, (int)PopupPriority.Normal));

            Assert.AreEqual(0, queue.Remove(PopupId.LevelComplete));
            Assert.AreEqual(1, queue.Count);
        }
    }
}
