using Environment;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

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
            IComparer<T> comparer = compare != null
                ? Comparer<T>.Create(compare)
                : Comparer<T>.Default;

            QuickSortRecursive(table, 0, table.Length - 1, comparer);

            return table;
        }

        private static void QuickSortRecursive<T>(
            T[] table, int low, int high, IComparer<T> comparer) {
            if(low < high) {
                int pivotIndex = Partition(table, low, high, comparer);

                QuickSortRecursive(table, low, pivotIndex - 1, comparer);
                QuickSortRecursive(table, pivotIndex + 1, high, comparer);
            }
        }

        private static int Partition<T>(
            T[] table, int low, int high, IComparer<T> comparer) {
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
                Debug.LogWarning($"File doesn't exist: {fullPath}");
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
                Debug.LogWarning($"Directory doesn't exist: {fullPath}");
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
