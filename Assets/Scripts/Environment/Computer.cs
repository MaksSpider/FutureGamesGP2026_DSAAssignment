using Environment.Tasks;
using UnityEngine;
using Framework;
using System;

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
        [SerializeField] private Queue<Task> tasks = new();

        public EmployeeData Employees;

        public void OnInteract()
        {
            object result = null;

            while(!tasks.IsEmpty()) {
                Task task = tasks.Pop();
                result = task.Execute(this, result);
            }

            for(int i = 0; i < Employees.employees.Length; i++)
            {
                print("=========================================");
                print(i);
                //print(Employees.employees[i].name);
                //print(Employees.employees[i].hasEngineRoomClearance);
                print(Employees.employees[i].lastEntranceInEngineRoom);
                //print(Employees.employees[i].lastExitFromEngineRoom);
            }
        }
    }
}
