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