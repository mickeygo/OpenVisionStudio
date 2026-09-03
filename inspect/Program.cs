using System;
using System.IO;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

class Program
{
    static void Main()
    {
        // 读 Nodify dll 的元数据，看 ItemsHost 类型
        var path = @"C:\Users\yanggang\.nuget\packages\nodify.avalonia\2.0.0\lib\net8.0\Nodify.Avalonia.dll";
        using var fs = File.OpenRead(path);
        using var pe = new PEReader(fs);
        var md = pe.GetMetadataReader();

        foreach (var th in md.TypeDefinitions)
        {
            var td = md.GetTypeDefinition(th);
            var name = md.GetString(td.Name);
            var ns = md.GetString(td.Namespace);

            // 找 ItemContainer 的基类和 ItemsHost 字段
            if (name == "ItemContainer" || name == "NodifyEditor" || name.Contains("ItemHost") || name.Contains("ItemsPresenter"))
            {
                Console.WriteLine($"\n{ns}.{name} BaseType={td.BaseType}");
                foreach (var fh in td.GetFields())
                {
                    var f = md.GetFieldDefinition(fh);
                    var fn = md.GetString(f.Name);
                    if (fn.Contains("Item") || fn.Contains("Host") || fn.Contains("Presenter"))
                    {
                        Console.WriteLine($"  field: {fn}");
                    }
                }
                foreach (var ph in td.GetProperties())
                {
                    var p = md.GetPropertyDefinition(ph);
                    var pn = md.GetString(p.Name);
                    if (pn.Contains("Item") || pn.Contains("Host") || pn.Contains("Presenter"))
                    {
                        Console.WriteLine($"  property: {pn}");
                    }
                }
            }
        }
    }
}