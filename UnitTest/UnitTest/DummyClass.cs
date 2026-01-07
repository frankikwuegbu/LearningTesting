namespace UnitTest;

public class DummyClass(string myName, int myAge)
{
    public string Name { get; set; } = myName;
    public int Age { get; set; } = myAge;

    public DummyClass NameChanger(string name)
    {
        Name = name;
        return this;
    }
}
