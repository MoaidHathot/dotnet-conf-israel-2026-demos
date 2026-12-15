#:property AssemblyTitle=Council of Elrond

using System.Reflection;

var assembly = Assembly.GetEntryAssembly()!;

new
{
    Title = assembly.GetCustomAttribute<AssemblyTitleAttribute>()?.Title,
    Company = assembly.GetCustomAttribute<AssemblyCompanyAttribute>()?.Company,
    Description = assembly.GetCustomAttribute<AssemblyDescriptionAttribute>()?.Description,
}.Dump();
