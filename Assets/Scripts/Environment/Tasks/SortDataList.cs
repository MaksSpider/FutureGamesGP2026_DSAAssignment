using Framework;
using UnityEngine;
using System.Collections.Generic;
using System;

namespace Environment.Tasks {
    [CreateAssetMenu(fileName = "SortDataList", menuName = "Tasks/SortDataList")]
    public class SortDataList : Task<EmployeeData, EmployeeData> {

        [Header("Search range")]
        [SerializeField] private string minEntrance = "1970-01-01T00:00:00";
        [SerializeField] private string maxEntrance = "2050-01-01T00:00:00";

        public override EmployeeData Execute(Computer computer, EmployeeData input) {
            DateTime min = DateTime.Parse(minEntrance);
            DateTime max = DateTime.Parse(maxEntrance);

            QuickSort.Sort<Employee>(computer.employeesList, (a, b) => {
                return DateTime.Compare(a.lastEntranceInEngineRoom, b.lastEntranceInEngineRoom);
            });

            Benchmark benchmark = new Benchmark();

            List<Employee> results = BinarySearch.FindRange<Employee, DateTime>(
                computer.employeesList.ToArray(),
                min,
                max,
                e => e.lastEntranceInEngineRoom
            );

            Debug.Log("Benchmark for List with quick sort:");
            Debug.Log(benchmark.End() + "ms");

            return input;
        }
    }
}
