using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Reflection;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.CodeAnalysis;

namespace CSharpPlayground.Services;

public class CSharpCompilerService
{
    private readonly HttpClient _http;
    private List<MetadataReference>? _references;

    public CSharpCompilerService(HttpClient http)
    {
        _http = http;
    }

	public async Task Init()
	{
	    if (_references != null) return;

	    var bootJson = await _http.GetFromJsonAsync<JsonDocument>("_framework/blazor.boot.json");
	    var resources = bootJson.RootElement.GetProperty("resources");
	    
	    // 映射表：原始名 -> 带哈Hash名
	    var nameMapping = new Dictionary<string, string>();
	    
	    if (resources.TryGetProperty("fingerprinting", out var fingerprinting))
	    {
	        foreach (var prop in fingerprinting.EnumerateObject())
	        {
	            nameMapping[prop.Value.GetString()!] = prop.Name;
	        }
	    }

	    var references = new List<MetadataReference>();
	    var targetLibs = new[] { 
	        "System.Private.CoreLib.dll", 
	        "System.Runtime.dll", 
	        "System.Console.dll", 
	        "System.dll", // 对应 System.dll
	        "netstandard.dll" 
	    };

	    foreach (var lib in targetLibs)
	    {
	        // 优先找带 Hash 的，找不到就用原始名
	        string fileName = nameMapping.ContainsKey(lib) ? nameMapping[lib] : lib;
	        
	        try 
	        {
	            var resp = await _http.GetAsync($"_framework/{fileName}");
	            if (resp.IsSuccessStatusCode)
	            {
	                var stream = await resp.Content.ReadAsStreamAsync();
	                // 必须拷贝到内存流，因为 ReadAsStreamAsync 的流不支持 Seek
	                var ms = new MemoryStream();
	                await stream.CopyToAsync(ms);
	                ms.Seek(0, SeekOrigin.Begin);
	                references.Add(MetadataReference.CreateFromStream(ms));
	            }
	        }
	        catch { /* 可以在这里打印调试信息 */ }
	    }
	    _references = references;
	}

    public string Execute(string code)
    {
        var writer = new StringWriter();
        var originalOut = Console.Out;
        Console.SetOut(writer);

        try
        {
            var syntaxTree = CSharpSyntaxTree.ParseText(code);
            var compilation = CSharpCompilation.Create("Playground")
                .WithOptions(new CSharpCompilationOptions(OutputKind.ConsoleApplication))
                .AddReferences(_references)
                .AddSyntaxTrees(syntaxTree);

            using var ms = new MemoryStream();
            var result = compilation.Emit(ms);

            if (!result.Success)
            {
                var errors = result.Diagnostics
                    .Where(d => d.Severity == DiagnosticSeverity.Error)
                    .Select(d => d.ToString());
                return "编译错误:\n" + string.Join("\n", errors);
            }

            ms.Seek(0, SeekOrigin.Begin);
            var assembly = Assembly.Load(ms.ToArray());
            assembly.EntryPoint?.Invoke(null, new object[] { Array.Empty<string>() });

            return writer.ToString();
        }
        catch (Exception ex)
        {
            return $"运行异常: {ex.Message}";
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }
}