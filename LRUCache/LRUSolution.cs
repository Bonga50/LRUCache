using System;
using System.Collections.Generic;
using System.Text;

namespace LRUCache
{
    public class LRUSolution
    {
        Dictionary<int, LinkedListNode<(int key, int val)>> cacheMap = new();
        LinkedList<(int key, int val)> usageOrder = new();
        int capacity;
        public LRUSolution(int capacity)
        {
            this.capacity = capacity;
        }

        public int Get(int key)
        {
            if (cacheMap.ContainsKey(key))
            {

                var node = cacheMap[key];
                usageOrder.Remove(node);
                usageOrder.AddFirst(node.Value);          
                cacheMap[key] = usageOrder.First;
                return cacheMap[key].Value.val;
            }
            return -1;
        }

        public void Put(int key, int value)
        {

            if (cacheMap.ContainsKey(key))
            {
                usageOrder.Remove(cacheMap[key]);
            }
            else if (cacheMap.Count == capacity)
            {
                var lru = usageOrder.Last;
                usageOrder.RemoveLast();
                cacheMap.Remove(lru.Value.key);       
            }

            usageOrder.AddFirst((key, value));
            cacheMap[key] = usageOrder.First;

        }
    }
}
