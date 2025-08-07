class EmploymentManagement
{
    private DBManagement _db = new("output.txt");
   

    public void CreateEmployee(string code, string name, string gender, string dob, string doe, string role, string skills)
    {
        _db.CreateEmployee(code, name, gender, dob, doe, role, skills);
    }

    public void DisplayEmployees()
    {
        _db.DisplayEmployees();
    }

    public void DisplayAnEmployee(string code)
    {
        _db.DisplayAnEmployee(code);
    }
    public void EditEmployeeData(string code, string? role, string? skills)
    {
        _db.EditEmployeeData(code, role, skills);
    }

}