namespace FancyDressHireSystem.Core.DataStructures
{
    // Storeroom map: places (nodes) + paths in metres (edges)
    public class StoreroomGraph
    {
        private string[] _names;
        private int[,] _metres;

        public StoreroomGraph(string[] names)
        {
            _names = names;
            _metres = new int[names.Length, names.Length];
        }
        // A path can be walked both ways
        public void AddEdge(int from, int to, int metres)
        {
            _metres[from, to] = metres;
            _metres[to, from] = metres;
        }
    }
    
    
}