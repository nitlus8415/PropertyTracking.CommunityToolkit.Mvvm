using System;

namespace PropertyTracking.CommunityToolkit.Mvvm;

[AttributeUsage(AttributeTargets.Property)]
public class TrackingObservableBindFromAttribute(string[] path) : Attribute
{
	public string[] Path => path;
}
