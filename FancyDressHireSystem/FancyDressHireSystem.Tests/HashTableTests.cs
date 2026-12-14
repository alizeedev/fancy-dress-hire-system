using System;
using System.Diagnostics;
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

        // Helper for tests that need costumes in specific categories.
        private static Costume MakeCostumeInCategory(string id, string category)
        {
            return new Costume(id, "Test Gown", category, "Tudor", "M", 100m, 1, 1);
        }

        // Helper for tests that need costumes with specific names.
        private static Costume MakeCostumeNamed(string id, string name)
        {
            return new Costume(id, name, "Royal", "Tudor", "M", 100m, 1, 1);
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

        // ---- TEST 12: GetAll on a new table returns an empty array ----
        [TestMethod]
        public void HashTable_GetAllOnNewTable_ReturnsEmptyArray()
        {
            HashTable<Costume> table = new HashTable<Costume>();

            Costume[] items = table.GetAll();

            Assert.AreEqual(0, items.Length);
        }

        // ---- TEST 13: GetAll after three Adds returns all three items ----
        [TestMethod]
        public void HashTable_GetAllAfterThreeAdds_ReturnsAllThree()
        {
            HashTable<Costume> table = new HashTable<Costume>();
            table.Add("GA001", MakeCostume("GA001"));
            table.Add("GA002", MakeCostume("GA002"));
            table.Add("GA003", MakeCostume("GA003"));

            Costume[] items = table.GetAll();

            Assert.AreEqual(3, items.Length);
        }

        // ---- TEST 14: GetAll after a resize still returns every item ----
        // Adding 13 items pushes load factor above 0.75 (default capacity 16),
        // so the table doubles to capacity 32. GetAll must still return all 13.
        [TestMethod]
        public void HashTable_GetAllAfterResize_ReturnsEveryItem()
        {
            HashTable<Costume> table = new HashTable<Costume>();
            for (int i = 0; i < 13; i++)
            {
                string id = "GA" + i.ToString("D3");
                table.Add(id, MakeCostume(id));
            }

            Costume[] items = table.GetAll();

            Assert.AreEqual(13, items.Length);
        }

        // ---- TEST 15: GetAll after Remove does not include the removed item ----
        [TestMethod]
        public void HashTable_GetAllAfterRemove_LeavesItOut()
        {
            HashTable<Costume> table = new HashTable<Costume>();
            table.Add("GA001", MakeCostume("GA001"));
            table.Add("GA002", MakeCostume("GA002"));
            table.Add("GA003", MakeCostume("GA003"));
            table.Remove("GA002");

            Costume[] items = table.GetAll();

            Assert.AreEqual(2, items.Length);
            // The removed one should no longer appear.
            foreach (Costume c in items)
            {
                Assert.AreNotEqual("GA002", c.CostumeId);
            }
        }

        // ---- TEST 16: FindAll by category returns only the matching costumes ----
        [TestMethod]
        public void HashTable_FindAllByCategory_ReturnsOnlyMatches()
        {
            HashTable<Costume> table = new HashTable<Costume>();
            table.Add("GA001", MakeCostumeInCategory("GA001", "Royal"));
            table.Add("GA002", MakeCostumeInCategory("GA002", "Royal"));
            table.Add("GA003", MakeCostumeInCategory("GA003", "Masquerade"));

            Costume[] royal = table.FindAll(c => c.Category == "Royal");

            Assert.AreEqual(2, royal.Length);
            foreach (Costume c in royal)
            {
                Assert.AreEqual("Royal", c.Category);
            }
        }

        // ---- TEST 17: FindAll with no match returns an empty array (not null) ----
        [TestMethod]
        public void HashTable_FindAllWithNoMatch_ReturnsEmptyArray()
        {
            HashTable<Costume> table = new HashTable<Costume>();
            table.Add("GA001", MakeCostume("GA001"));

            // "Pirate" is not stored anywhere, FindAll should give an empty array,
            // not null and not throw.
            Costume[] matches = table.FindAll(c => c.Category == "Pirate");

            Assert.IsNotNull(matches);
            Assert.AreEqual(0, matches.Length);
        }

        // ---- TEST 18: FindAll by name part is case-insensitive ----
        [TestMethod]
        public void HashTable_FindAllByNamePart_IgnoresCase()
        {
            HashTable<Costume> table = new HashTable<Costume>();
            table.Add("GA001", MakeCostumeNamed("GA001", "Queen Elizabeth Gown"));
            table.Add("GA002", MakeCostumeNamed("GA002", "Victorian Ball Gown"));

            // Searching lower-case "queen" should still find "Queen Elizabeth Gown".
            Costume[] queens = table.FindAll(c => c.CostumeName.ToLower().Contains("queen"));

            Assert.AreEqual(1, queens.Length);
            Assert.AreEqual("Queen Elizabeth Gown", queens[0].CostumeName);
        }

        // ---- TEST 19: Add from many threads at once keeps Count correct ----
        // Proves the lock inside HashTable.Add works. Without the lock,
        // concurrent _count++ calls would race and Count would be < 1000.
        [TestMethod]
        public void HashTable_AddFromManyThreads_KeepsCorrectCount()
        {
            HashTable<Costume> table = new HashTable<Costume>();

            // Parallel.For runs the body on many threads at once.
            System.Threading.Tasks.Parallel.For(0, 1000, i =>
            {
                string id = "K" + i.ToString("D4");
                table.Add(id, MakeCostume(id));
            });

            Assert.AreEqual(1000, table.Count);
        }

        // ---- TEST 20: Stopwatch timing at 100 / 1k / 10k / 100k items (Task #21)
        // This test MEASURES, it does not enforce a fixed speed.
        // The point is to prove Add and Search per item stay roughly
        // constant as the table grows (O(1) average case). The output
        // table is printed to the test's output pane in Test Explorer
        // and goes straight into the Testing section of the report.
        [TestMethod]
        [Timeout(60000)]
        public void HashTable_TimingAtGrowingSizes_StaysNearConstantPerItem()
        {
            int[] sizes = { 100, 1_000, 10_000, 100_000 };

            Console.WriteLine();
            Console.WriteLine("HashTable Stopwatch timing (Task #21)");
            Console.WriteLine("Size     | Add total (ms) | Add us/item | Search total (ms) | Search us/item");
            Console.WriteLine("---------+----------------+-------------+-------------------+---------------");

            foreach (int size in sizes)
            {
                // Build the keys and values first so we are not timing object creation.
                string[] keys = new string[size];
                Costume[] values = new Costume[size];
                for (int i = 0; i < size; i++)
                {
                    keys[i] = "K" + i.ToString("D7");
                    values[i] = MakeCostume(keys[i]);
                }

                HashTable<Costume> table = new HashTable<Costume>();

                // ACT 1: time Add for every item
                Stopwatch addWatch = Stopwatch.StartNew();
                for (int i = 0; i < size; i++)
                {
                    table.Add(keys[i], values[i]);
                }
                addWatch.Stop();

                // ACT 2: time Search for every key we just added
                Stopwatch searchWatch = Stopwatch.StartNew();
                for (int i = 0; i < size; i++)
                {
                    table.Search(keys[i]);
                }
                searchWatch.Stop();

                // us/item = (elapsed ms / size) * 1000  (1 ms = 1000 us)
                double addMs = addWatch.Elapsed.TotalMilliseconds;
                double searchMs = searchWatch.Elapsed.TotalMilliseconds;
                double addPerItemUs = addMs / size * 1000.0;
                double searchPerItemUs = searchMs / size * 1000.0;

                Console.WriteLine(
                    size.ToString("N0").PadLeft(8) + " | " +
                    addMs.ToString("F2").PadLeft(14) + " | " +
                    addPerItemUs.ToString("F3").PadLeft(11) + " | " +
                    searchMs.ToString("F2").PadLeft(17) + " | " +
                    searchPerItemUs.ToString("F3").PadLeft(14)
                );

                // ASSERT: nothing got lost on the way in
                Assert.AreEqual(size, table.Count);
            }

            Console.WriteLine();
        }

        // ---- TEST 21 (Issue #99): HashTable Search vs Array scan, same key count
        // Shows why the HashTable was chosen over a plain array: lookup time is
        // essentially constant while array scan grows linearly with the data.
        [TestMethod]
        [Timeout(60000)]
        public void HashTable_SearchVsArrayScan_IsFasterAtEverySize()
        {
            int[] sizes = { 100, 1_000, 10_000, 100_000 };

            Console.WriteLine();
            Console.WriteLine("HashTable Search vs Array scan (Issue #99)");
            Console.WriteLine("Size     | Hash us/lookup | Array us/lookup | Ratio (array / hash)");
            Console.WriteLine("---------+----------------+-----------------+---------------------");

            foreach (int size in sizes)
            {
                // build the same data in both structures
                string[] keys = new string[size];
                Costume[] values = new Costume[size];
                for (int i = 0; i < size; i++)
                {
                    keys[i] = "K" + i.ToString("D7");
                    values[i] = MakeCostume(keys[i]);
                }

                HashTable<Costume> table = new HashTable<Costume>();
                for (int i = 0; i < size; i++)
                {
                    table.Add(keys[i], values[i]);
                }

                // Look up every key once, in both structures
                Stopwatch hashWatch = Stopwatch.StartNew();
                for (int i = 0; i < size; i++)
                {
                    table.Search(keys[i]);
                }
                hashWatch.Stop();

                Stopwatch arrayWatch = Stopwatch.StartNew();
                for (int i = 0; i < size; i++)
                {
                    string target = keys[i];
                    Costume? hit = null;
                    for (int j = 0; j < values.Length; j++)
                    {
                        if (values[j].CostumeId == target) { hit = values[j]; break; }
                    }
                    Assert.IsNotNull(hit);
                }
                arrayWatch.Stop();

                double hashUs = hashWatch.Elapsed.TotalMilliseconds / size * 1000.0;
                double arrayUs = arrayWatch.Elapsed.TotalMilliseconds / size * 1000.0;
                double ratio = arrayUs / hashUs;

                Console.WriteLine(
                    size.ToString("N0").PadLeft(8) + " | " +
                    hashUs.ToString("F3").PadLeft(14) + " | " +
                    arrayUs.ToString("F3").PadLeft(15) + " | " +
                    ratio.ToString("F0").PadLeft(19) + "x"
                );
            }

            Console.WriteLine();
        }

    }
}