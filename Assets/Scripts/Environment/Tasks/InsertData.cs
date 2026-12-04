using Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Environment.Tasks {
    [CreateAssetMenu(fileName = "InsertData", menuName = "Tasks/InsertData")]
    public class InsertData : Task<string, EmployeeData> {

        public override EmployeeData Execute(Computer computer, string input) {
            if(string.IsNullOrWhiteSpace(input)) {
                Debug.LogWarning("[Insert Data Task] require input to work!");
                return null;
            }

            EmployeeDataDTO dto = JsonUtility.FromJson<EmployeeDataDTO>(input);

            if(dto == null || dto.employees == null) {
                Debug.LogWarning("[Insert Data Task] Invalid JSON!");
                return null;
            }

            HashMap<DateTime, Employee> employees = new();
            List<Employee> employeesList = new();

            for(int i = 0; i < dto.employees.Length; i++) {
                EmployeeDTO source = dto.employees[i];

                Employee employee = new Employee();

                employee.name = source.name;
                employee.employeeId = source.employeeId;
                employee.hasEngineRoomClearance = source.hasEngineRoomClearance;

                employee.lastEntranceInEngineRoom = DateTime.Parse(source.lastEntranceInEngineRoom);
                employee.lastExitFromEngineRoom = DateTime.Parse(source.lastExitFromEngineRoom);

                employees.Add(employee.lastEntranceInEngineRoom, employee);
                employeesList.Add(employee);
            }

            computer.employeesHashMap = employees;
            computer.employeesList = employeesList;

            return new EmployeeData();
        }
    }
}
