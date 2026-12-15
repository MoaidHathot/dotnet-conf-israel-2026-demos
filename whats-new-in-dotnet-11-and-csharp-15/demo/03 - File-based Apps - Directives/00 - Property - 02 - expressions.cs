#:property AssemblyTitle="Council of Elrond"
#:property Company="The Fellowship of the Ring"
#:property Description="$(AssemblyTitle), built for $(TargetFramework) with SDK $(NETCoreSdkVersion)"

using System.Reflection;

var assembly = Assembly.GetEntryAssembly()!;

new
{
    Title = assembly.GetCustomAttribute<AssemblyTitleAttribute>()?.Title,
    Company = assembly.GetCustomAttribute<AssemblyCompanyAttribute>()?.Company,
    Description = assembly.GetCustomAttribute<AssemblyDescriptionAttribute>()?.Description,
}.Dump();
