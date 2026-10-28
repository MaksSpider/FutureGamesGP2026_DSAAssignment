using System;
using System.Globalization;
using UnityEngine;

namespace Environment.Tasks {
    [CreateAssetMenu(fileName = "InsertData", menuName = "Tasks/InsertData")]
    public class InsertData : Task<string, EmployeeData> {

        public override EmployeeData Execute(Computer computer, string input) {
            if(string.IsNullOrWhiteSpace(input)) {
                Debug.LogWarning($"[Insert Data Task] require input to work!");
                return null;
            }

            EmployeeDataDTO dto = JsonUtility.FromJson<EmployeeDataDTO>(input);

            if(dto == null || dto.employees == null) {
                Debug.LogWarning("[Insert Data Task] Invalid JSON!");
                return null;
            }

            EmployeeData employeeData = new EmployeeData();

            employeeData.employees = new Employee[dto.employees.Length];

            for(int i = 0; i < dto.employees.Length; i++) {

                EmployeeDTO source = dto.employees[i];

                Employee employee = new Employee();

                employee.name = source.name;
                employee.employeeId = source.employeeId;
                employee.hasEngineRoomClearance = source.hasEngineRoomClearance;

                employee.lastEntranceInEngineRoom = DateTime.Parse(source.lastEntranceInEngineRoom);
                employee.lastExitFromEngineRoom = DateTime.Parse(source.lastExitFromEngineRoom);

                employeeData.employees[i] = employee;
            }


            computer.Employees = employeeData;

            return employeeData;
        }
    }
}
