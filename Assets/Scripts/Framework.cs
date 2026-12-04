using Environment;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;

namespace Framework {
    [Serializable]
    public class Queue<T>
    {
        [field: SerializeField] private List<T> queue = new List<T>();

        public void Push(T data) {
            queue.Add(data);
        }

        public T Pop() {
            if(queue.Count == 0) {
                throw new InvalidOperationException("Queue is empty");
            }

            T data = queue[0];
            queue.RemoveAt(0);
            return data;
        }

        public bool IsEmpty() {
            return queue.Count == 0;
        }

        public void Sort(Comparison<T> compare = null) {
            QuickSort.Sort(queue, compare);
        }
    }

    public static class QuickSort {
        public static List<T> Sort<T>(List<T> list, Comparison<T> compare = null) {
            T[] table = list.ToArray();

            Sort(table, compare);

            list.Clear();
            list.AddRange(table);

            return list;
        }

        public static T[] Sort<T>(T[] table, Comparison<T> compare = null) {
            IComparer<T> comparer = compare != null ? Comparer<T>.Create(compare) : Comparer<T>.Default;

            QuickSortRecursive(table, 0, table.Length - 1, comparer);

            return table;
        }

        private static void QuickSortRecursive<T>(T[] table, int low, int high, IComparer<T> comparer) {
            if(low < high) {
                int pivotIndex = Partition(table, low, high, comparer);

                QuickSortRecursive(table, low, pivotIndex - 1, comparer);
                QuickSortRecursive(table, pivotIndex + 1, high, comparer);
            }
        }

        private static int Partition<T>(T[] table, int low, int high, IComparer<T> comparer) {
            T pivot = table[high];
            int i = low - 1;

            for(int j = low; j < high; j++) {
                if(comparer.Compare(table[j], pivot) <= 0) {
                    i++;
                    (table[i], table[j]) = (table[j], table[i]);
                }
            }

            (table[i + 1], table[high]) = (table[high], table[i + 1]);

            return i + 1;
        }
    }

    public static class BinarySearch {

        public static List<T> FindRange<T, TValue>(T[] array, TValue min, TValue max, Func<T, TValue> selector) where TValue : IComparable<TValue> {

            List<T> results = new List<T>();

            int left = 0;
            int right = array.Length;

            while (left < right) {
                int mid = left + (right - left) / 2;

                if (selector(array[mid]).CompareTo(max) > 0)
                {
                    left = mid + 1;
                }
                else {
                    right = mid;
                }
            }

            int start = left;
            left = start;
            right = array.Length;

            while (left < right) {
                int mid = left + (right - left) / 2;

                if (selector(array[mid]).CompareTo(min) >= 0) {
                    left = mid + 1;
                }
                else {
                    right = mid;
                }
            }

            int end = left;

            for(int i = start; i < end; i++)
            {
                results.Add(array[i]);
            }

            return results;
        }
    }

    public class Benchmark {
        private readonly Stopwatch stopwatch;

        public Benchmark() {
            stopwatch = Stopwatch.StartNew();
        }

        public float End() {
            stopwatch.Stop();
            return (float)stopwatch.Elapsed.TotalMilliseconds;
        }
    }

    [Serializable]
    public class HashMap<TKey, TValue> {
        [Serializable]
        private class Entry {
            public TKey Key;
            public TValue Value;

            public Entry(TKey key, TValue value) {
                Key = key;
                Value = value;
            }
        }

        [SerializeField] private List<Entry>[] buckets;
        [SerializeField] private int count;

        public int Count => count;

        public List<TValue> Values {
            get {
                List<TValue> values = new List<TValue>();

                foreach(List<Entry> bucket in buckets) {
                    foreach(Entry entry in bucket) {
                        values.Add(entry.Value);
                    }
                }

                return values;
            }
        }

        public HashMap(int capacity = 16) {
            buckets = new List<Entry>[capacity];

            for(int i = 0; i < capacity; i++) {
                buckets[i] = new List<Entry>();
            }
        }

        private int GetIndex(TKey key) {
            unchecked { // to avoid error when overflow
                int hash = 17;
                string value = key.ToString();

                for(int i = 0; i < value.Length; i++) {
                    hash = hash * 31 + value[i];
                }

                return (hash & 0x7FFFFFFF) % buckets.Length;
            }
        }

        public void Add(TKey key, TValue value) {
            int index = GetIndex(key);

            foreach(Entry entry in buckets[index]) {
                if(EqualityComparer<TKey>.Default.Equals(entry.Key, key)) {
                    entry.Value = value;
                    return;
                }
            }

            buckets[index].Add(new Entry(key, value));
            count++;
        }

        public bool TryGetValue(TKey key, out TValue value) {
            int index = GetIndex(key);

            foreach(Entry entry in buckets[index]) {
                if(EqualityComparer<TKey>.Default.Equals(entry.Key, key)) {
                    value = entry.Value;
                    return true;
                }
            }

            value = default;
            return false;
        }

        public bool ContainsKey(TKey key) {
            return TryGetValue(key, out _);
        }

        public bool Remove(TKey key) {
            int index = GetIndex(key);

            for(int i = 0; i < buckets[index].Count; i++) {
                if(EqualityComparer<TKey>.Default.Equals(buckets[index][i].Key, key)) {
                    buckets[index].RemoveAt(i);
                    count--;
                    return true;
                }
            }

            return false;
        }
    }


    public static class JsonFile
    {
        private static string SavePath => Application.persistentDataPath;

        public static void Save<T>(string fileName, string path, T data)
        {
            string directoryPath = Path.Combine(SavePath, path);

            Directory.CreateDirectory(directoryPath);

            string json = JsonConvert.SerializeObject(data, Formatting.Indented);

            string fullPath = Path.Combine(directoryPath, fileName + ".json");

            File.WriteAllText(fullPath, json);
        }

        public static T Load<T>(string fileName, string path = "")
        {
            string fullPath = Path.Combine(SavePath, path, fileName + ".json");

            if (!File.Exists(fullPath))
            {
                UnityEngine.Debug.LogWarning($"File doesn't exist: {fullPath}");
                return default;
            }

            string json = File.ReadAllText(fullPath);

            return JsonConvert.DeserializeObject<T>(json);
        }

        public static List<T> LoadAll<T>(string path)
        {
            string fullPath = Path.Combine(SavePath, path);

            if (!Directory.Exists(fullPath))
            {
                UnityEngine.Debug.LogWarning($"Directory doesn't exist: {fullPath}");
                return new List<T>();
            }

            string[] files = Directory.GetFiles(fullPath, "*.json");

            List<T> dataList = new();

            foreach (string file in files)
            {
                string json = File.ReadAllText(file);

                T data = JsonConvert.DeserializeObject<T>(json);

                if (data != null)
                {
                    dataList.Add(data);
                }
            }

            return dataList;
        }
    }
}
