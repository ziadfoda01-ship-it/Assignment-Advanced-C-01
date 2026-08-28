//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace Assignment_Advanced_C_01
//{
//    internal class Chche<Tkey, TValue>
//    {
//        private class CacheItem
//        {
//            public TValue Value { get; set; }
//            public DateTime Expiration { get; set; }
//        }
//        private Dictionary <Tkey, CacheItem> cache=new Dictionary<Tkey, CacheItem> ();
//        public void Add (Tkey key, TValue value, TimeSpan duration)
//        {
//            cache[key]= new CacheItem { Value= value, Expiration = DateTime.Now.Add(duration) };
            
//        }
//        public TValue Get(Tkey key)
//        {
//            if (cache.TryGetValue(key ,out var item)&& DateTime.Now<= item.Expiration)
//                return item.Value;
//            cache.Remove(key);
//            return default;
//        }
//        public bool Remove (Tkey key)=>cache.Remove(key);
//        public bool Contains(Tkey key)
//        {
//            if (cache.TryGetValue(key, out var item) && DateTime.Now <= item.Expiration)
//                return true;
//            cache.Remove(key);
//            return false;
//        }
//    }
//}
