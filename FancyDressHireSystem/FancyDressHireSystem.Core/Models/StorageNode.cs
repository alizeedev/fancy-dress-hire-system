namespace FancyDressHireSystem.Core.Models
{
    ///<summary>
    ///One place in the storeroom (counter, corridor, aisle, rack)
    ///</summary>
    public class StorageNode
    {
        ///<summary>
        ///Creates a storeroom place
        ///</summary>
        public StorageNode(string nodeId, string name)
        {
            if (string.IsNullOrWhiteSpace(nodeId))
                throw new ArgumentException("Node ID cannot be empty");
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Node name cannot be empty");
            NodeId = nodeId.Trim();
            Name = name.Trim();
        }

        ///<summary>
        ///Unique code for the place eg "N01"
        ///</summary>
        public string NodeId { get; }

        ///<summary>
        ///Display name eg Counter or Royal rack A</summary>
        public string Name { get; }
    }

}
