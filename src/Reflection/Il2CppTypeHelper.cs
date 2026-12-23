using System.Reflection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;


namespace Nebula.Reflection;

internal static class Il2CppTypeHelper
{
    private static Dictionary<IntPtr, Type> _types =  new Dictionary<IntPtr, Type>();

    public static Type FindType(Il2CppSystem.Object il2CppObject)
    {
        IntPtr ptr = il2CppObject.Pointer;
        if (_types.TryGetValue(ptr, out Type type))
        {
            return type;
        }
        else
        {
            string fullName = il2CppObject.GetIl2CppType().FullName;
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type foundType =  assembly.GetType(fullName);
                if (foundType != null)
                {
                    _types.Add(ptr, foundType);
                    return foundType;
                }
            }
        }

        throw new Exception($"Could not find type {il2CppObject.GetIl2CppType().FullName}");
    }
}