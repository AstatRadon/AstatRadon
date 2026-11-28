#:property PublishAot=false
#:package Mono.Cecil@0.11.6
using Mono.Cecil;
using Mono.Cecil.Cil;
using System.Security.Cryptography;

var source = args[0];
var target = args[1];
using var input = File.OpenRead(source);
if (Convert.ToHexString(SHA256.HashData(input)) != "EE7A95BA75255FC6E0B52669C043C6B332C0EECF11CDCD2A4DA4B84E1C23156F")
    throw new InvalidDataException("Unsupported client build");
var resolver = new DefaultAssemblyResolver();
resolver.AddSearchDirectory(Path.GetDirectoryName(Path.GetFullPath(source))!);
using var module = ModuleDefinition.ReadModule(source, new ReaderParameters { AssemblyResolver = resolver });
var vm = module.GetType("AstatRadon.Desktop.ViewModels.ShellViewModel");
var getter = vm.Properties.Single(p => p.Name == "ProfileText").GetMethod;
var getId = vm.Properties.Single(p => p.Name == "ProfileAccountId").GetMethod;
var il = getter.Body.GetILProcessor();
var end = getter.Body.Instructions.Single(i => i.OpCode == OpCodes.Ret);

// Keep the profile text on the stack. Append the identifier only for a signed-in profile.
il.InsertBefore(end, il.Create(OpCodes.Ldarg_0));
il.InsertBefore(end, il.Create(OpCodes.Call, getId));
il.InsertBefore(end, il.Create(OpCodes.Brfalse, end));
il.InsertBefore(end, il.Create(OpCodes.Ldstr, "\nID аккаунта: "));
il.InsertBefore(end, il.Create(OpCodes.Ldarg_0));
il.InsertBefore(end, il.Create(OpCodes.Call, getId));
var concat = typeof(string).GetMethod("Concat", [typeof(string), typeof(string), typeof(string)])!;
il.InsertBefore(end, il.Create(OpCodes.Call, module.ImportReference(concat)));
module.Write(target);
