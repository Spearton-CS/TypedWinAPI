using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

using TypedWinAPI;

namespace Runner;

internal unsafe class Program
{
    static void Main()
    {
        
    }

    [RequiresUnreferencedCode("Calls System.Reflection.Assembly.GetExportedTypes()")]
    [RequiresDynamicCode("Calls System.Reflection.MethodInfo.MakeGenericMethod(params Type[])")]
    static void Reflect()
    {
        using StreamWriter writer = new(File.Create("reflection.txt"), Encoding.UTF8) { AutoFlush = false };
        string limiter = new('=', 100);
        Dictionary<string, List<Type>> namespaces = [];
        foreach (var type in Assembly.GetAssembly(typeof(HANDLE))!.GetExportedTypes())
            if (type.Name[0] == '<' || (type.IsClass && (!type.IsAbstract || !type.IsSealed)))
                continue;
            else if (namespaces.TryGetValue(type.Namespace!, out var list))
                list.Add(type);
            else
                namespaces.Add(type.Namespace!, [type]);

        foreach (var @namespace in namespaces)
        {
            writer.WriteLine(@namespace.Key);
            writer.WriteLine(); writer.WriteLine();
            writer.WriteLine(limiter);
            writer.WriteLine(); writer.WriteLine();

            writer.Flush();

            foreach (var type in @namespace.Value)
            {
                if (type.IsEnum)
                {
                    writer.Write("[Enum, ");
                    writer.Write(type.GetEnumUnderlyingType().Name);
                    writer.Write("] ");
                    writer.WriteLine(type.Name);
                    writer.WriteLine("{");
                    var nameEn = type.GetEnumNames().GetEnumerator();
                    var valueEn = type.GetEnumValuesAsUnderlyingType().GetEnumerator();
                    while (nameEn.MoveNext() && valueEn.MoveNext())
                    {
                        writer.Write('\t');
                        writer.Write(nameEn.Current);
                        writer.Write(": ");
                        writer.Write(valueEn.Current);
                        writer.WriteLine(";");
                    }
                    writer.Write('}');
                }
                else if (type.IsValueType)
                {
                    writer.Write("[Struct, ");
                    writer.Write(typeof(Unsafe).GetMethod(nameof(Unsafe.SizeOf), BindingFlags.Public | BindingFlags.Static)!.MakeGenericMethod(type).Invoke(null, null));
                    writer.Write("] ");
                    writer.WriteLine(type.Name);
                    writer.WriteLine("{");
                    foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic))
                    {
                        writer.Write('\t');
                        writer.Write(field.Name);
                        writer.Write(" is ");
                        writer.Write(field.FieldType.ToString());
                        writer.Write(" at ");
                        writer.Write(Marshal.OffsetOf(type, field.Name));
                        writer.WriteLine(";");
                    }
                    writer.Write('}');
                }
                else
                {
                    writer.Write("[Import] ");
                    writer.WriteLine(type.Name);
                    writer.WriteLine("{");
                    foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
                    {
                        writer.Write('\t');
                        writer.Write(method.ReturnType.Name);
                        writer.Write(' ');
                        writer.Write(method.Name);
                        writer.Write('(');
                        var args = method.GetParameters();
                        if (args.Length >= 1)
                        {
                            ParameterInfo arg;
                            for (int i = 0; i < (args.Length - 1); i++)
                            {
                                arg = args[i];
                                writer.Write(arg.ParameterType.ToString());
                                writer.Write(' ');
                                writer.Write(arg.Name);
                                writer.Write(", ");
                            }

                            arg = args[^1];
                            writer.Write(arg.ParameterType.Name);
                            writer.Write(' ');
                            writer.Write(arg.Name);
                        }

                        writer.Write(')');
                        writer.WriteLine(";");
                    }
                    writer.Write('}');
                }

                writer.WriteLine(); writer.WriteLine();
                writer.Flush();
            }

            writer.WriteLine(limiter);
            writer.WriteLine(); writer.WriteLine();

            writer.Flush();
        }
    }
}