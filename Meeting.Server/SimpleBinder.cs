using System;
using System.Reflection;
using System.Runtime.Serialization;

public sealed class SimpleBinder : SerializationBinder
{
    public override Type BindToType(string assemblyName, string typeName)
    {
        if (typeName.EndsWith("Message"))
        {
            return Type.GetType(typeName);
        }
        return Type.GetType($"{typeName}, {assemblyName}");
    }
}