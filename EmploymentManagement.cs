class EmploymentManagement
{
    private DBManagement _db = new("output.txt");
   
    //A helper function to create an employee
    public void CreateEmployee(string code, string name, string gender, string dob, string doe, string role, string skills)
    {
        _db.CreateEmployee(code, name, gender, dob, doe, role, skills);
    }

    //A helper function to display all employees in the database file
    public void DisplayEmployees()
    {
        _db.DisplayEmployees();
    }

    //A helper function to display one employee
    public void DisplayAnEmployee(string code)
    {
        _db.DisplayAnEmployee(code);
    }

    //A helper function to update an employee data
    public void EditEmployeeData(string code, string? role, string? skills)
    {
        _db.EditEmployeeData(code, role, skills);
    }

}