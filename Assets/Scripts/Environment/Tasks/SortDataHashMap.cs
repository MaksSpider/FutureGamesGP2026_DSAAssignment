using Framework;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Environment.Tasks {
    [CreateAssetMenu(fileName = "SortHashMap", menuName = "Tasks/SortHashMap")]
    public class SortHashMap : Task<EmployeeData, EmployeeData> {

        [Header("Search range")]
        [SerializeField] private string minEntrance = "1970-01-01T00:00:00";
        [SerializeField] private string maxEntrance = "2050-01-01T00:00:00";

        public override EmployeeData Execute(Computer computer, EmployeeData input) {
            Benchmark benchmark = new Benchmark();

            DateTime min = DateTime.Parse(minEntrance);
            DateTime max = DateTime.Parse(maxEntrance);

            List<Employee> sortedEmployes = new();

            foreach(Employee e in computer.employeesHashMap.Values) {
                if(e.lastEntranceInEngineRoom >= min && e.lastEntranceInEngineRoom <= max) {
                    sortedEmployes.Add(e);
                }
            }

            Debug.Log("Benchmark for Hashmap:");
            Debug.Log(benchmark.End() + "ms");
            return input;
        }
    }
}
