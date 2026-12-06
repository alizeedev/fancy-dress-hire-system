using FancyDressHireSystem.Core.Data;
using FancyDressHireSystem.Core.DataStructures;
using FancyDressHireSystem.Core.Models;

namespace FancyDressHireSystem.Core.Services
{
    ///<summary>
    ///Finds the shortest walk from the counter to a costume's rack (Dijkstra).
    ///Used by the route endpoint and the AI agent, so both give the same answer.
    ///</summary>
    public class RouteFinder
    {
        private readonly StorageRepository _storage;

        ///<summary>Creates a RouteFinder that reads the storeroom map.</summary>
        public RouteFinder(StorageRepository storage)
        {
            _storage = storage;
        }

        ///<summary>
        ///Shortest route to a costume. Null if the costume doesn't exist;
        ///an empty Path if its rack can't be reached.
        ///</summary>
        public async Task<RouteResult?> FindRouteAsync(string costumeId)
        {
            string? location = await _storage.GetCostumeLocationAsync(costumeId);
            if (location == null)
                return null;

            StorageNode[] nodes = await _storage.GetNodesAsync();
            StorageEdge[] edges = await _storage.GetEdgeAsync();

            string[] names = new string[nodes.Length];
            for (int i = 0; i < nodes.Length; i++)
                names[i] = nodes[i].Name;

            StoreroomGraph graph = new StoreroomGraph(names);
            for (int i = 0; i < edges.Length; i++)
            {
                int from = FindIndex(nodes, edges[i].FromNodeId);
                int to = FindIndex(nodes, edges[i].ToNodeId);
                graph.AddEdge(from, to, edges[i].Metres);
            }

            int start = FindIndex(nodes, "N01");   // the Counter
            int end = FindIndex(nodes, location);

            int[] dist = graph.ShortestDistances(start);
            string[] path = graph.GetRoute(end);

            return new RouteResult(names[end], path, dist[end]);
        }

        ///<summary>
        ///Finds the array index of a node ID, e.g. "N11" → 10, or -1 if not found.
        ///</summary>
        private static int FindIndex(StorageNode[] nodes, string nodeId)
        {
            for (int i = 0; i < nodes.Length; i++)
            {
                if (nodes[i].NodeId == nodeId)
                    return i;
            }
            return -1;
        }
    }
}