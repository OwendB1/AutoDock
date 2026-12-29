// Gives the plugin direct access to private members of the listed game assemblies, checked at compile time.
// Pulsar reads these attributes. Local builds use the Publicize items in ClientPlugin.csproj instead.
#if !DEV_BUILD

using System.Runtime.CompilerServices;

[assembly: IgnoresAccessChecksTo("Sandbox.Game")]

// ReSharper disable once CheckNamespace
namespace System.Runtime.CompilerServices
{
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
    internal sealed class IgnoresAccessChecksToAttribute : Attribute
    {
        public IgnoresAccessChecksToAttribute(string assemblyName)
        {
            AssemblyName = assemblyName;
        }

        public string AssemblyName { get; }
    }
}

#endif
