using System.Reflection;
var core = Assembly.LoadFrom(Path.Combine(args[0], "AstatRadon.Core.dll"));
var execute = core.GetType("AstatRadon.Core.Tools.ToolEngine", true)!.GetMethod("Execute")!;
string Run(string operation, string input) => (string)execute.Invoke(null, new object[] { operation,input,CancellationToken.None })!;
return Run("sha256","abc").Contains("ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad", StringComparison.OrdinalIgnoreCase)
    && Run("base64.encode","AstatRadon") == "QXN0YXRSYWRvbg==" ? 0 : 1;
