//Handles the user interaction with the program
class UserInteraction
{
    private EmploymentManagement _em = new();

    //The user interacts with the program using this method
    public void Start()
    {
        Console.WriteLine("Welcome to the Employee Management System. What would you like to do?");
        Console.WriteLine("1. Create a new employee data");
        Console.WriteLine("2. View an employee");
        Console.WriteLine("3. View all employees");
        Console.WriteLine("4. Edit an employee data");
        Console.WriteLine("Type the corresponding number of your choice to continue:\n");

        string? inputStr = Console.ReadLine();

        if (inputStr == null)
        {
            Console.WriteLine("Please choose what you would like to do");
            this.Start();
        }
        else if (inputStr == "1")
        {
            this.CreateEmployee();
        }
        else if (inputStr == "2")
        {
            this.DisplayAnEmployee();
        }
        else if (inputStr == "3")
        {
            _em.DisplayEmployees();
        }
        else if (inputStr == "4")
        {
            this.EditEmployeeData();
        }

        Console.WriteLine("Thank You for using our program.");
        return;
    }

    //An interactive function to create a new employee
    private void CreateEmployee()
    {
        Console.WriteLine("Create a code: Four letter word that alternates letter and number like this: e.g a2b3");
        string? code = Console.ReadLine();
        Console.WriteLine("Type the name");
        string? name = Console.ReadLine();
        Console.WriteLine("Type the gender");
        string? gender = Console.ReadLine();
        Console.WriteLine("Type the date of birth");
        string? dob = Console.ReadLine();
        Console.WriteLine("Type the date of employment");
        string? doe = Console.ReadLine();
        Console.WriteLine("Type the role");
        string? role = Console.ReadLine();
        Console.WriteLine("Type the skills. If skills is more than one separate them using @ like so: qa@devops@backend@design or problem solving@communication@collaboration");
        string? skills = Console.ReadLine();
        if (code is null || name is null || gender is null || dob is null || doe is null || role is null || skills is null)
        {
            Console.WriteLine("One or more required fields were not provided. Exiting.");
            return;
        }
        _em.CreateEmployee(code, name, gender, dob, doe, role, skills);
    }

    //An interactive function to view an employee
    private void DisplayAnEmployee()
    {
        Console.WriteLine("Type the employee code");
        string? code = Console.ReadLine();
        if (code is null)
        {
            Console.WriteLine("enter a code. Exiting ...");
            return;
        }
        _em.DisplayAnEmployee(code);
    }

    //An interactive method to update an employee
    private void EditEmployeeData()
    {
        Console.WriteLine("Type the code of Employee to update");
        string? code = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(code))
        {
            Console.WriteLine("You have to put in the code to edit. Exiting...");
            return;
        }

        _em.DisplayAnEmployee(code);

        Console.WriteLine("Edit the role (or press Enter to leave unchanged):");
        string? roleInput = Console.ReadLine();
        string? newRole = string.IsNullOrWhiteSpace(roleInput) ? null : roleInput;

        Console.WriteLine("Edit the skills (use @ to separate skills, or press Enter to leave unchanged):");
        string? skillsInput = Console.ReadLine();
        string? newSkills = string.IsNullOrWhiteSpace(skillsInput) ? null : skillsInput;

        _em.EditEmployeeData(code, newRole, newSkills);
    }

}