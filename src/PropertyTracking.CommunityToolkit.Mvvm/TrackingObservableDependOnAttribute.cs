using System;

namespace PropertyTracking.CommunityToolkit.Mvvm;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public class TrackingObservableDependOnAttribute(string[] path) : Attribute
{
	public string[] Path => path;
}
