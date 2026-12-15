Fellowship fellowship = ["Frodo", "Sam", "Gandalf"];
fellowship.Dump(fellowship.Name);

public class Fellowship(string name) : List<string>
{
    public string Name { get; } = name;
}
