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
        
        // Dijkstra: shortest metres from start to every place
        public int[] ShortestDistances(int start)
        {
            int count = _names.Length;
            int[] dist = new int[count];
            bool[] visited = new bool[count];
            int[] previous = new int[count];

            for (int i = 0; i < count; i++)
            {
                dist[i] = int.MaxValue;       
                previous[i] = -1;   
            }
            dist[start] = 0;       

            return dist;
        }
        
    }
    
    
}