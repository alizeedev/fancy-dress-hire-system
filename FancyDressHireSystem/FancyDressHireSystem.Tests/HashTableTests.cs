using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using FancyDressHireSystem.Core.DataStructures;
using FancyDressHireSystem.Core.Models;

namespace FancyDressHireSystem.Tests
{
    [TestClass]
    public class HashTableTests
    {
        // Returns a valid Costume whose CostumeId matches the given id.
        private static Costume MakeCostume(string id)
        {
            return new Costume(
                id,              
                "Test Gown",     
                "Royal",         
                "Tudor",         
                "M",             
                100m,            
                1,               
                1                
            );
        }

        //Test1: a brand-new hash table should have count=0
        [TestMethod]
        public void HashTable_WhenNew_CountIsZero()
        {
            //ARRANGE+ACT : make an empty hash table.
            HashTable<Costume> table = new HashTable<Costume>();
            
            //ASSERT: no items yet so count must be 0.
            Assert.AreEqual(0, table.Count);
        }

        //Test2: adding a costume should increase the count by 1
        [TestMethod]
        public void HashTable_AddingCostume_IncreasesCount()
        {
            //ARRANGE: make an empty hash table.
            HashTable<Costume> table = new HashTable<Costume>();

            //ACT: add a costume under its ID.
            table.Add("GA001", MakeCostume("GA001"));

            //ASSERT: count should now be 1
            Assert.AreEqual(1, table.Count);
        }

        // TEST 3: Search after Add should return the same object
        [TestMethod]
        public void HashTable_SearchAfterAdd_ReturnsStoredValue()
        {
            HashTable<Costume> table = new HashTable<Costume>();
            Costume stored = MakeCostume("GA001");
            table.Add("GA001", stored);

            // ACT: look the costume back up by its key.
            Costume? found = table.Search("GA001");

            // ASSERT: we should get back the EXACT same object we put in.
            // Assert.AreSame checks they are the same object in memory,
            // not just two objects that look equal.
            Assert.AreSame(stored, found);
        }

        // TEST 4: Search for a missing key should return null 
        [TestMethod]
        public void HashTable_SearchWithMissingKey_ReturnsNull()
        {
            HashTable<Costume> table = new HashTable<Costume>();
            table.Add("GA001", MakeCostume("GA001"));

            // ACT: look up a key that was never added.
            Costume? found = table.Search("GA999");

            // ASSERT: the table should give back null, not crash.
            Assert.IsNull(found);
        }

        // TEST 5: adding the same key twice should throw 
        // This test PASSES if the class throws the error it should.
        [TestMethod]
        public void HashTable_AddingDuplicateKey_ThrowsError()
        {
            HashTable<Costume> table = new HashTable<Costume>();
            table.Add("GA001", MakeCostume("GA001"));

            Assert.ThrowsExactly<ArgumentException>(() =>
            {
                // ACT: try to add the SAME key again -- should throw.
                table.Add("GA001", MakeCostume("GA001"));
            });
        }

        // TEST 6: Remove an existing key -> true, Count drops 
        [TestMethod]
        public void HashTable_RemovingExistingKey_ReturnsTrueAndReducesCount()
        {
            HashTable<Costume> table = new HashTable<Costume>();
            table.Add("GA001", MakeCostume("GA001"));

            // ACT: remove the key we just added.
            bool removed = table.Remove("GA001");

            // ASSERT: Remove reports success AND Count is back to 0.
            Assert.IsTrue(removed);
            Assert.AreEqual(0, table.Count);
        }

        // TEST 7: Remove a missing key -> false, Count unchanged
        [TestMethod]
        public void HashTable_RemovingMissingKey_ReturnsFalse()
        {
            HashTable<Costume> table = new HashTable<Costume>();
            table.Add("GA001", MakeCostume("GA001"));

            // ACT: try to remove a key that is NOT in the table.
            bool removed = table.Remove("GA999");

            // ASSERT: Remove reports false and the count stays at 1.
            Assert.IsFalse(removed);
            Assert.AreEqual(1, table.Count);
        }

        // TEST 8: after Remove, Search for that key should be null
        [TestMethod]
        public void HashTable_SearchAfterRemove_ReturnsNull()
        {
            HashTable<Costume> table = new HashTable<Costume>();
            table.Add("GA001", MakeCostume("GA001"));
            table.Remove("GA001");

            // ACT: look up the key we just removed.
            Costume? found = table.Search("GA001");

            // ASSERT: it should be gone, so null comes back.
            Assert.IsNull(found);
        }

        // TEST 9: adding many items triggers a resize
        // Default capacity is 16 and the table resizes when it goes above 75% full, so the 13th Add triggers a resize. Adding
        // 20 items forces at least one resize; every item must still be findable after the resize finishes.
        [TestMethod]
        public void HashTable_AfterResize_KeepsAllItems()
        {
            HashTable<Costume> table = new HashTable<Costume>();

            // ACT: add 20 costumes with IDs GA000..GA019.
            for (int i = 0; i < 20; i++)
            {
                string id = "GA" + i.ToString("D3");   // "GA000","GA001",...
                table.Add(id, MakeCostume(id));
            }

            // ASSERT 1: Count should be exactly 20 (nothing lost in resize).
            Assert.AreEqual(20, table.Count);

            // ASSERT 2: every key we added should still be findable.
            for (int i = 0; i < 20; i++)
            {
                string id = "GA" + i.ToString("D3");
                Assert.IsNotNull(table.Search(id));
            }
        }

        //TEST 10: two keys that hash to the same bucket both work
        // "A" is char 65 and "Q" is char 81. The default capacity is 16,
        // so 65 % 16 == 81 % 16 == 1 -- both land in bucket 1. If the
        // chain (linked list inside the bucket) is broken, one of them
        // would be lost. Both should still be findable.
        [TestMethod]
        public void HashTable_WithCollidingKeys_FindsBoth()
        {
            HashTable<Costume> table = new HashTable<Costume>();

            // ACT: add two keys that are KNOWN to collide (same bucket).
            table.Add("A", MakeCostume("A"));
            table.Add("Q", MakeCostume("Q"));

            // ASSERT: both should still be findable; neither was dropped.
            Assert.IsNotNull(table.Search("A"));
            Assert.IsNotNull(table.Search("Q"));
        }

        // ---- TEST 11: removing a key from the MIDDLE of a chain keeps the rest ----
        // "A" (65), "Q" (81) and "a" (97) all mod 16 give 1, so all three land
        // in bucket 1. Add them in that order and the chain becomes a -> Q -> A
        // (Add prepends). Removing "Q" should leave "A" and "a" findable and
        // should drop Count by 1.
        [TestMethod]
        public void HashTable_RemovingMiddleOfChain_KeepsOtherKeys()
        {
            HashTable<Costume> table = new HashTable<Costume>();
            table.Add("A", MakeCostume("A"));
            table.Add("Q", MakeCostume("Q"));
            table.Add("a", MakeCostume("a"));

            // ACT: remove the middle key in the chain.
            bool removed = table.Remove("Q");

            // ASSERT: Remove reports success; the middle is gone; the other two remain.
            Assert.IsTrue(removed);
            Assert.IsNull(table.Search("Q"));
            Assert.IsNotNull(table.Search("A"));
            Assert.IsNotNull(table.Search("a"));
            Assert.AreEqual(2, table.Count);
        }

    }
}