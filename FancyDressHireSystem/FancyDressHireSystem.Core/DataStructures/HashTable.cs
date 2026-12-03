namespace FancyDressHireSystem.Core.DataStructures
{
    // Our own hash table: an array of drawers, each holding a chain of HashNode cards
    public class HashTable<TValue> where TValue : class
    {
        private HashNode<string, TValue>?[] _buckets;
        private int _capacity;
        private int _count;
        private readonly object _lock = new object();

        public int Count
        {
            get { return _count; }
        }

        public HashTable()
        {
            _capacity = 16;
            _buckets = new HashNode<string, TValue>?[_capacity];
            _count = 0;
        }

        // Our own hash function: turns a key like "GA001" into a drawer number
        private int Hash(string key)
        {
            int total = 0;
            foreach (char c in key)
            {
                total = (total * 31 + (int)c) % _capacity;
            }

            return total;
        }
        
        // Adds a new item. Throws an error if the key is already used
        public void Add(string key, TValue value)
        {
            lock (_lock)
            {
                int index = Hash(key);
                HashNode<string, TValue>? node = _buckets[index];

                while (node != null)
                {
                    if (node.Key == key)
                    {
                        throw new ArgumentException("Key already exists: " + key);
                    }
                    node = node.Next;
                }

                HashNode<string, TValue> newNode = new HashNode<string, TValue>(key, value);
                newNode.Next = _buckets[index];
                _buckets[index] = newNode;
                _count = _count + 1;

                // Resize check 
                // Grow the cabinet when it's more than 75% full
                if ((double)_count / _capacity > 0.75)
                {
                    Resize();
                }
            }
            
        }
        
        // Finds an item by its key. Returns null if it isn't there
        public TValue? Search(string key)
        {
            lock (_lock)
            {
                int index = Hash(key);
                HashNode<string, TValue>? node = _buckets[index];

                while (node != null)
                {
                    if (node.Key == key)
                    {
                        return node.Value;
                    }
                    node = node.Next;
                }

                return null;
            }
            
        }
        
        // Removes an item by its key. Returns true if removed, false if not found
        public bool Remove(string key)
        {
            lock (_lock)
            {
                int index = Hash(key);
                HashNode<string, TValue>? node = _buckets[index];
                HashNode<string, TValue>? previousNode = null;

                while (node != null)
                {
                    if (node.Key == key)
                    {
                        if (previousNode == null)
                        {
                            _buckets[index] = node.Next;
                        }
                        else
                        {
                            previousNode.Next = node.Next;
                        }
                        _count = _count - 1;
                        return true;
                    }
                    previousNode = node;
                    node = node.Next;
                }

                return false;
            }
            
        }
        // Doubles the number of drawers and moves every card into its new drawer
        private void Resize()
        {
            HashNode<string, TValue>?[] oldBuckets = _buckets;
            _capacity = _capacity * 2;
            _buckets = new HashNode<string, TValue>?[_capacity];

            for (int i = 0; i < oldBuckets.Length; i++)
            {
                HashNode<string, TValue>? node = oldBuckets[i];
                while (node != null)
                {
                    int index = Hash(node.Key);
                    HashNode<string, TValue> newNode = new HashNode<string, TValue>(node.Key, node.Value);
                    newNode.Next = _buckets[index];
                    _buckets[index] = newNode;
                    node = node.Next;
                }
            }
        }
        // Returns every value in the table as an array (order = drawer order, not ID order)
        public TValue[] GetAll()
        {
            lock (_lock)
            {
                TValue[] results = new TValue[_count];
                int position = 0;
                for (int i = 0; i < _capacity; i++)
                {
                    HashNode<string, TValue>? node = _buckets[i];
                    while (node != null)
                    {
                        results[position] = node.Value;
                        position++;
                        node = node.Next;
                    
                    }
                }
                return results; 
            }
            
            
        }
        
        // Returns every value that passes the test, e.g. FindAll(c => c.Category == "Royal")
        public TValue[] FindAll(Func<TValue, bool> match)
        {
            lock (_lock)
            {
                int matches = 0;
                for (int i = 0; i < _capacity; i++)
                {
                    HashNode<string, TValue>? node = _buckets[i];
                    while (node != null)
                    {
                        if (match(node.Value))
                        {
                            matches++;
                        }
                        node = node.Next;
                    }
                }
            
                TValue[] results = new TValue[matches];
                int position = 0;
                for (int i = 0; i < _capacity; i++)
                {
                    HashNode<string, TValue>? node = _buckets[i];
                    while (node != null)
                    {
                        if (match(node.Value))
                        {
                            results[position] = node.Value;
                            position++;
                                
                        }
                        node = node.Next;
                    }
                    
                }

                return results;
            }
            
        }
    }
}