namespace WorkshopApp;

public class Registration
{
    public string FirstName;
    public int Age;
    public string Workshop;
    public bool NeedsLaptop;

    public Registration(string firstName, int age, string workshop, bool needsLaptop)
    {
        this.FirstName = firstName;
        this.Age = age;
        this.Workshop = workshop;
        this.NeedsLaptop = needsLaptop;


    }

    public static bool IsValidAge(int age)
    {
        return age >= 1 && age <= 120;
    }
}