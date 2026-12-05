using System.Globalization;

namespace FancyDressHireSystem.Core.Models
{
    ///<summary>
    ///A walkable path between 2 storageroom places. 
    ///</summary>
    public class StorageEdge
    {
        ///<summary>
        ///Creates a path between 2 places.
        ///</summary>
        public StorageEdge (string fromNodeId, string toNodeId, int metres)
        {
            if (string.IsNullOrWhiteSpace(fromNodeId) || string.IsNullOrWhiteSpace(toNodeId))
                throw new ArgumentException("Both ends of a path must have a node ID.");
            if (metres <= 0)
                throw new ArgumentException("Path length must be greater than 0 metres.");
            FromNodeId = fromNodeId.Trim();
            ToNodeId = toNodeId.Trim();
            Metres = metres;

        }
        ///<summary>
        ///The place at one end</summary>
        public string FromNodeId { get; }

        ///<summary>
        ///The place at the other end</summary>
        public string ToNodeId { get; }

        ///<summary>Walking distance in whole metres more than 0</summary>
        public int Metres { get; }
    }

}