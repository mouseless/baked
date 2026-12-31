using Baked.Architecture;
using Baked.Tools.Commands;
using System.CommandLine;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace Baked;

public static class CommandBindingFeature
{
    public static IFeature<BindingFeature.Configurator> Command(this BindingFeature.Configurator x,
        IEnumerable<Type> types
    ) => x.Define(configurator =>
    {
        configurator.CommandLine.ConfigureCommandCollection(commands =>
        {
            foreach (var type in types)
            {
                commands.Add(BuildCommand(type));
            }
        });
    });

    static Command BuildCommand(Type type)
    {
        var options = type.GetProperties().ToDictionary(property => property, BuildOption);

        var result = new Command(NameOf(type), DescriptionOf(type));
        foreach (var option in options.Values)
        {
            result.Add(option);
        }

        result.SetAction(parsed =>
        {
            var command = (ICommand?)Activator.CreateInstance(type) ?? throw new($"`{type.Name}` cannot be created");
            foreach (var (property, option) in options)
            {
                if (parsed.GetResult(option) is not { } given) { continue; }

                property.SetValue(command, given.GetValueOrDefault<object?>());
            }

            command.Execute();
        });

        return result;
    }

    static Option BuildOption(PropertyInfo property)
    {
        var type = typeof(Option<>).MakeGenericType(property.PropertyType);
        var result = (Option?)Activator.CreateInstance(type, $"--{NameOf(property)}", Array.Empty<string>()) ??
            throw new($"`{property.Name}` cannot be an option");

        result.Description = DescriptionOf(property);
        result.Required = property.IsDefined(typeof(RequiredMemberAttribute));

        return result;
    }

    static string NameOf(MemberInfo member) =>
        JsonNamingPolicy.KebabCaseLower.ConvertName(member.Name);

    static string? DescriptionOf(MemberInfo member) =>
        member.GetCustomAttribute<DescriptionAttribute>()?.Description;
}