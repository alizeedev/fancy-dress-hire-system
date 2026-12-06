using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FancyDressHireSystem.Core.Data;
using FancyDressHireSystem.Core.DataStructures;
using FancyDressHireSystem.Core.Models;

namespace FancyDressHireSystem.Api.Controllers;

///<summary>
///Shortest walking route from the counter to a costume's rack (Dijkstra).</summary>
[ApiController]
[Route("/api/costumes")]
[Authorize]
public class StoreroomController : ControllerBase
{
    private readonly StorageRepository _storage;

    public StoreroomController(StorageRepository storage)
    {
        _storage = storage;
    }
    
    ///<summary>
    ///GET /api/costumes/{id}/route - shortest walk from the counter to the costume's rack.
    ///</summary>
    ///<returns>200 with the path and metres, 404 if the costume or route is not found, 500 if the database is down.</returns>
    [HttpGet("{id}/route")]
    public async Task<IActionResult> GetRoute(string id)
    {
        try
        {
            string? location = await _storage.GetCostumeLocationAsync(id);
            if (location == null)
                return NotFound(new { error = $"Costume {id} not found" });

            StorageNode[] nodes = await _storage.GetNodesAsync();
            StorageEdge[] edges = await _storage.GetEdgeAsync();

            // the graph only knows names, in the same order as nodes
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
            if (path.Length == 0)
                return NotFound(new { error = $"No walkable route to costume {id}" });

            return Ok(new { costumeId = id, location = names[end], path, metres = dist[end]});
        }
        catch (InvalidOperationException)
        {
            return StatusCode(500, new { error = "Database is not available" });
        }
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
        return -1 ;
    }
}