using System.Reflection;

namespace AssemblyFundamentals.WebAPI;

public class Test : ITest
{
    public string Name { get; set; } = "Ahmet Mahir Demirelli";
    public int Age { get; set; } = 22;
    public void Method()
    {
        Console.WriteLine("I am working...");
    }
}

public class AssemblyTest
{
    public void Method()
    {
        var assembly = Assembly.GetExecutingAssembly();

        /*var types = assembly.GetTypes();
        foreach (var type in types)
        {
            var instance = Activator.CreateInstance(type);

            PropertyInfo? propertyInfo = type.GetProperty("Name");
            if (propertyInfo is null) continue;
            var name = propertyInfo.GetValue(instance);
            Console.WriteLine(name);

            MethodInfo? methodInfo = type.GetMethod("Method");
            if (methodInfo is null) continue;
            methodInfo.Invoke(instance, null);
        }*/

        // filtreleme
        var filteredTypes = assembly
            .GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && typeof(ITest).IsAssignableFrom(t));
        foreach (var type in filteredTypes)
        {
            Console.WriteLine(type);
        }
    }
}

public static class StaticTest
{

}

public interface ITest;

public abstract class AbstractTest;
