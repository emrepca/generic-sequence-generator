using System.Collections.ObjectModel;
using NUnit.Framework;
using System.Reflection;

namespace GenericSequenceGenerator.Tests;

[TestFixture]
public class ReflectionTests
{
    public static IEnumerable<Type> SequenceGeneratorTypes()
    {
        return new List<Type>
        {
            typeof(FibonacciSequenceGenerator),
            typeof(IntegerSequenceGenerator),
            typeof(DoubleSequenceGenerator),
            typeof(CharSequenceGenerator),
            typeof(SequenceGenerator<>)
        };
    }

    [Test]
    public void ISequenceGenerator_Should_Have_Required_Members()
    {
        var type = typeof(ISequenceGenerator<>);
        Assert.That(type.IsInterface, "ISequenceGenerator should be an interface.");
        Assert.That(type.IsGenericType, "ISequenceGenerator should be generic interface.");

        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var requiredProperties = new[] { "Previous", "Current", "Next" };

        foreach (var property in requiredProperties)
        {
            Assert.That(
                properties.Any(p => p.Name == property),
                $"Property '{property}' is missing in ISequenceGenerator.");
        }

        foreach (var property in properties)
        {
            Assert.That(property.CanRead, $"Property '{property.Name}' can read.");
            Assert.That(!property.CanWrite, $"Property '{property.Name}' cannot write.");
        }
    }

    [Test]
    public void SequenceGenerator_Should_Have_Required_Members()
    {
        var type = typeof(SequenceGenerator<>);
        Assert.That(type.IsAbstract, "SequenceGenerator should be an abstract class.");
        Assert.That(type.IsGenericType, "SequenceGenerator should be an generic class.");
        Assert.That(
            type.GetInterface("ISequenceGenerator`1"),
            Is.Not.Null,
            "SequenceGenerator should implement 'ISequenceGenerator`1' generic interface.");

        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var requiredProperties = new[] { "Previous", "Current", "Count", "Next" };

        foreach (var property in requiredProperties)
        {
            Assert.That(
                properties.Any(p => p.Name == property),
                $"Property '{property}' is missing in SequenceGenerator.");
        }

        foreach (var property in properties)
        {
            Assert.That(property.CanRead, $"Property '{property.Name}' can read.");

            if (property.Name == "Count")
            {
                Assert.That(property.CanWrite, $"Property '{property.Name}' can write.");
                Assert.That(
                    property.SetMethod!.IsPrivate,
                    $"Set accessor of the '{property.Name}' property should be private.");
            }
            else
            {
                Assert.That(!property.CanWrite, $"Property '{property.Name}' cannot write.");
            }
        }

        var method = type.GetMethod("GetNext", BindingFlags.NonPublic | BindingFlags.Instance);
        Assert.That(method, Is.Not.Null, "Abstract method 'GetNext' is missing in SequenceGenerator.");
        Assert.That(method!.IsAbstract, "Method 'GetNext' should be abstract.");
    }

    [Test]
    public void FibonacciSequenceGenerator_Should_Implement_GetNext()
    {
        var type = typeof(FibonacciSequenceGenerator);
        var method = type.GetMethod("GetNext", BindingFlags.NonPublic | BindingFlags.Instance);

        Assert.That(method, Is.Not.Null, "Method 'GetNext' is missing in FibonacciSequenceGenerator.");
        Assert.That(!method!.IsAbstract, "Method 'GetNext' should be implemented in FibonacciSequenceGenerator.");
    }

    [Test]
    public void IntegerSequenceGenerator_Should_Implement_GetNext()
    {
        var type = typeof(IntegerSequenceGenerator);
        Assert.That(type.BaseType, Is.EqualTo(typeof(SequenceGenerator<int>)));
        var method = type.GetMethod("GetNext", BindingFlags.NonPublic | BindingFlags.Instance);

        Assert.That(method, Is.Not.Null, "Method 'GetNext' is missing in IntegerSequenceGenerator.");
        Assert.That(!method!.IsAbstract, "Method 'GetNext' should be implemented in IntegerSequenceGenerator.");
    }

    [Test]
    public void DoubleSequenceGenerator_Should_Implement_GetNext()
    {
        var type = typeof(DoubleSequenceGenerator);
        Assert.That(type.BaseType, Is.EqualTo(typeof(SequenceGenerator<double>)));
        var method = type.GetMethod("GetNext", BindingFlags.NonPublic | BindingFlags.Instance);

        Assert.That(method, Is.Not.Null, "Method 'GetNext' is missing in DoubleSequenceGenerator.");
        Assert.That(!method!.IsAbstract, "Method 'GetNext' should be implemented in DoubleSequenceGenerator.");
    }

    [Test]
    public void CharSequenceGenerator_Should_Implement_GetNext()
    {
        var type = typeof(CharSequenceGenerator);
        Assert.That(type.BaseType, Is.EqualTo(typeof(SequenceGenerator<char>)));
        var method = type.GetMethod("GetNext", BindingFlags.NonPublic | BindingFlags.Instance);

        Assert.That(method, Is.Not.Null, "Method 'GetNext' is missing in CharSequenceGenerator.");
        Assert.That(!method!.IsAbstract, "Method 'GetNext' should be implemented in CharSequenceGenerator.");
    }

    [Test]
    public void DelegateSequenceGenerator_Should_Implement_GetNext()
    {
        var type = typeof(DelegateSequenceGenerator<>);
        Assert.That(type.BaseType!.Name, Is.EqualTo(typeof(SequenceGenerator<>).Name));
        var method = type.GetMethod("GetNext", BindingFlags.NonPublic | BindingFlags.Instance);

        Assert.That(method, Is.Not.Null, "Method 'GetNext' is missing in DelegateSequenceGenerator.");
        Assert.That(!method!.IsAbstract, "Method 'GetNext' should be implemented in DelegateSequenceGenerator.");
    }

    [Test]
    public void DelegateSequenceGenerator_Should_Have_Func_Parameter_In_Gtor()
    {
        var type = typeof(DelegateSequenceGenerator<int>);
        var constructor = type.GetConstructor([typeof(int), typeof(int), typeof(Func<int, int, int>)]);

        Assert.That(constructor, Is.Not.Null, "Constructor with Func<T, T, T> parameter is missing in DelegateSequenceGenerator.");
        _ = (DelegateSequenceGenerator<int>)constructor!.Invoke(new object[] { 0, 1, (Func<int, int, int>)((a, b) => a + b) });
    }

    private static void AssertNoArrayOrGenericCollectionFields(Type type)
    {
        var fields = type.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
        foreach (var field in fields)
        {
            Assert.That(!IsArrayOrGenericCollection(field.FieldType), $"Field of the type {type.Name} should not be an array or any generic collection type.");
        }
    }

    [Test, TestCaseSource(nameof(SequenceGeneratorTypes))]
    public void NoArrayOrGenericCollectionFields_In_SequenceGenerator(Type type)
    {
        AssertNoArrayOrGenericCollectionFields(type);
    }

    private static bool IsArrayOrGenericCollection(Type fieldType)
    {
        if (fieldType.IsArray)
        {
            return true;
        }

        if (fieldType.IsGenericType)
        {
            var genericTypeDefinition = fieldType.GetGenericTypeDefinition();
            if (genericTypeDefinition == typeof(List<>) ||
                genericTypeDefinition == typeof(Dictionary<,>) ||
                genericTypeDefinition == typeof(HashSet<>) ||
                genericTypeDefinition == typeof(Queue<>) ||
                genericTypeDefinition == typeof(Stack<>) ||
                genericTypeDefinition == typeof(LinkedList<>) ||
                genericTypeDefinition == typeof(Collection<>))
            {
                return true;
            }
        }

        return false;
    }
}
