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
            
            for (int round = 0; round < count; round++) // one round per place
            {
                int closest = -1; // none found yet

                for (int i = 0; i < count; i++) // inner search
                {
                    if (!visited[i] && dist[i] != int.MaxValue
                             && (closest == -1 || dist[i] < dist[closest]))
                    {
                        closest = i;
                    }
                }

                if (closest == -1) // nothing reachable left
                {
                    break;
                }

                visited[closest] = true;

                // update neighbours
                for (int n = 0; n < count; n++) // every place
                {
                    if (_metres[closest, n] > 0  && !visited[n]) // check is there is a path, any path is greater than 0
                    {
                        int newDist = dist[closest] + _metres[closest, n];

                        if (newDist < dist[n]) // shorter distance?
                        {
                            dist[n] = newDist;
                            previous[n] = closest; // came from here
                        }
                    }
                }
            }

            return dist;
        }
        
    }
    
    
}