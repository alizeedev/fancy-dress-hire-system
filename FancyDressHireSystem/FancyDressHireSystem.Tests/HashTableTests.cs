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

    }
}