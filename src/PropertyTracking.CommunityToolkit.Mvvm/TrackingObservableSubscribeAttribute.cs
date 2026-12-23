using System;

namespace PropertyTracking.CommunityToolkit.Mvvm;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Event | AttributeTargets.Field)]
public class TrackingObservableSubscribeAttribute(string[] path) : Attribute
{
	public string[] Path => path;
}
