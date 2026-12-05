using Microsoft.VisualStudio.TestTools.UnitTesting;
using FancyDressHireSystem.Core.DataStructures;

namespace FancyDressHireSystem.Tests
{
    [TestClass]
    public class StoreroomGraphTests
    {
        // Test 1: Dijkstra picks the shorter route in metres, not the one with fewer steps
        [TestMethod]
        public void ShortestDistances_LongDirectPath_PicksShorterRoute()
        {
            // ARRANGE: 3 places, direct path 18 m vs via corridor 5 + 8 = 13 m
            string[] names = { "Counter", "Main Corridor", "Masquerade Aisle" };
            StoreroomGraph graph = new StoreroomGraph(names);
            graph.AddEdge(0, 1, 5);
            graph.AddEdge(1, 2, 8);
            graph.AddEdge(0, 2, 18);    //the side passage

            // ACT: run Dijkstra from the Counter (index 0)
            int[] dist = graph.ShortestDistances(0);

            // ASSERT: Masquerade Aisle should be 13, not 18
            Assert.AreEqual(13, dist[2]);   // expected metres
        }
        
        // Test 2: the route goes through the corridor, not the side passage
        [TestMethod]
        public void GetRoute_LongDirectPath_GoesThroughCorridor()
        {
            // ARRANGE: same map as Test 1
            string[] names = { "Counter", "Main Corridor", "Masquerade Aisle" };
            StoreroomGraph graph = new StoreroomGraph(names);
            graph.AddEdge(0, 1, 5);
            graph.AddEdge(1, 2, 8);
            graph.AddEdge(0, 2, 18);

            // ACT: run Dijkstra from Counter, then build the route to Masquerade Aisle
            graph.ShortestDistances(0);
            string[] route = graph.GetRoute(2);      // index of Masquerade Aisle

            // ASSERT: Counter → Main Corridor → Masquerade Aisle
            string[] expected = { "Counter", "Main Corridor", "Masquerade Aisle" };   // the middle stop
            CollectionAssert.AreEqual(expected, route);
        }
        
        // Test 3: a place with no paths gets an empty route
        [TestMethod]
        public void GetRoute_PlaceWithNoPaths_ReturnsEmptyRoute()
        {
            // ARRANGE: Island Rack has no paths to anything
            string[] names = { "Counter", "Main Corridor", "Island Rack" };
            StoreroomGraph graph = new StoreroomGraph(names);
            graph.AddEdge(0, 1, 5);
            // no AddEdge for Island Rack (index 2)

            // ACT
            graph.ShortestDistances(0);
            string[] route = graph.GetRoute(2);       // index of Island Rack

            // ASSERT: empty route = 0 places
            Assert.AreEqual( 0,route.Length); // how many places in an empty route?
        }
    }
}   