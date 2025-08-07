//This class manages the data and stores it in a file. It makes the data available when the program wants to retrieve and manipulate the data
class DBManagement(string filePath)
{
    private string _filePath = filePath;

    //The function writes the newly created employee data into a file
    public void CreateEmployee(string code, string name, string gender, string dob, string doe, string role, string skills)
    {
        using (StreamWriter writer = new StreamWriter(_filePath, true))
        {
            string employeeInfo = $"{code}~{name}~{gender}~{dob}~{doe}~{role}~{skills}";
            writer.WriteLine(employeeInfo);
        }
        Console.WriteLine("Successfully saved employee data to the database");
    }
    
    //The function retrieves all employee data from the file that serves as database
    public void DisplayEmployees()
    {
        string[] lines = System.IO.File.ReadAllLines(_filePath);
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            string[] parts = line.Split("~");
            string employeeCode = parts[0];
            string employeeName = parts[1];
            string employeeGender = parts[2];
            string employeeDOB = parts[3];
            string employeeDOE = parts[4];
            string employeeRole = parts[5];
            string employeeSkills = parts[6];

            Console.WriteLine($"{i + 1}.");
            Console.WriteLine($"Employee Code - {employeeCode}");
            Console.WriteLine($"Employee Name - {employeeName}");
            Console.WriteLine($"Employee Gender - {employeeGender}");
            Console.WriteLine($"Employee Date of Birth - {employeeDOB}");
            Console.WriteLine($"Employee Date of Employment - {employeeDOE}");
            Console.WriteLine($"Employee Role - {employeeRole}");
            
            Console.WriteLine("Skills:");

            foreach (string part in employeeSkills.Split("@"))
            {
                Console.WriteLine($"- {part}");
            }
        }
    }

    //Function retrieves the data of an employee whose code is specified
    public void DisplayAnEmployee(string code)
    {
        string[] lines = System.IO.File.ReadAllLines(_filePath);
        bool found = false;
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            string[] parts = line.Split("~");
            string employeeCode = parts[0];
            string employeeName = parts[1];
            string employeeGender = parts[2];
            string employeeDOB = parts[3];
            string employeeDOE = parts[4];
            string employeeRole = parts[5];
            string employeeSkills = parts[6];

            if (employeeCode == code)
            {
                Console.WriteLine($"{i + 1}.");
                Console.WriteLine($"Employee Code - {employeeCode}");
                Console.WriteLine($"Employee Name - {employeeName}");
                Console.WriteLine($"Employee Gender - {employeeGender}");
                Console.WriteLine($"Employee Date of Birth - {employeeDOB}");
                Console.WriteLine($"Employee Date of Employment - {employeeDOE}");
                Console.WriteLine($"Employee Role - {employeeRole}");
                Console.WriteLine("Skills:");

                foreach (string part in employeeSkills.Split("@"))
                {
                    Console.WriteLine($"- {part}");
                }
                found = true;
                return;
            }
        }
        if (!found)
        {
            Console.WriteLine("Code not found. Exiting...");
            return;
        }
    }

    //Function retrieves the data of the employee whose code is specified and updates the role or skills or both of that employee
    public void EditEmployeeData(string code, string? newRole, string? newSkills)
    {
        string[] lines = File.ReadAllLines(_filePath);
        bool found = false;

        for (int i = 0; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split("~");
            if (parts[0] == code && parts.Length == 7)
            {
                string existingName = parts[1];
                string existingGender = parts[2];
                string existingDOB = parts[3];
                string existingDOE = parts[4];
                string existingRole = parts[5];
                string existingSkills = parts[6];

                string updatedRole = !string.IsNullOrWhiteSpace(newRole) ? newRole : existingRole;
                string updatedSkills = !string.IsNullOrWhiteSpace(newSkills) ? newSkills : existingSkills;

                lines[i] = $"{code}~{existingName}~{existingGender}~{existingDOB}~{existingDOE}~{updatedRole}~{updatedSkills}";
                found = true;
                break;
            }
        }

        if (found)
        {
            File.WriteAllLines(_filePath, lines);
            Console.WriteLine("Employee data updated successfully.");
        }
        else
        {
            Console.WriteLine("Employee not found. No data updated.");
        }
    }


}