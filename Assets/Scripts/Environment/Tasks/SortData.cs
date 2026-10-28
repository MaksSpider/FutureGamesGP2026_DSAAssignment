
using Framework;
using UnityEngine;

namespace Environment.Tasks {
    [CreateAssetMenu(fileName = "SortData", menuName = "Tasks/SortData")]
    public class SortData : Task<EmployeeData, EmployeeData> {

        [Header("Sorting criteria")]
        [SerializeField] private bool useSortingCriteria = false;
        [SerializeField] private bool hasEngineRoomClearance = false;

        public override EmployeeData Execute(Computer computer, EmployeeData input) {

            QuickSort.Sort<Employee>(input.employees, (a, b) => a.lastEntranceInEngineRoom.CompareTo(b.lastEntranceInEngineRoom));

            return input;
        }
    }
}
