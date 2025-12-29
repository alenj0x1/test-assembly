using System;
using TestAssembly.Main.Enums;

namespace TestAssembly.Main.Attributes;

[AttributeUsage(AttributeTargets.Class)]
public class ServiceAttribute(ServiceType serviceType = ServiceType.Scoped) : Attribute
{
    public ServiceType ServiceType = serviceType;
}
