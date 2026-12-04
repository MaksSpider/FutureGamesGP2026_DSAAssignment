using Environment.Tasks;
using Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Environment {
    [Serializable]
    public class EmployeeDataDTO {
        public EmployeeDTO[] employees;
    }

    [Serializable]
    public class EmployeeDTO {
        public string name;
        public int employeeId;
        public bool hasEngineRoomClearance;

        public string lastEntranceInEngineRoom;
        public string lastExitFromEngineRoom;
    }

    [Serializable]
    public class EmployeeData {
        public Employee[] employees;
    }

    [Serializable]
    public class Employee {
        public string name;
        public int employeeId;
        public bool hasEngineRoomClearance;
        public DateTime lastEntranceInEngineRoom;
        public DateTime lastExitFromEngineRoom;
    }

    public class Computer : MonoBehaviour, IInteractable {
        [SerializeField] private Framework.Queue<Task> tasks = new();

        [NonSerialized] public HashMap<DateTime, Employee> employeesHashMap = new();
        [NonSerialized] public List<Employee> employeesList = new();


        public void OnInteract()
        {
            Benchmark benchmark = new Benchmark();

            object result = null;

            while(!tasks.IsEmpty()) {
                Task task = tasks.Pop();
                result = task.Execute(this, result);
            }
        }
    }
}
