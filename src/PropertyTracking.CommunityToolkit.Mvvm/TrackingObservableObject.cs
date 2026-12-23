using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace PropertyTracking.CommunityToolkit.Mvvm;

public class TrackingObservableObject : ObservableObject, IDisposable
{
	private TrackingObservableData _data;

	public TrackingObservableObject()
	{
		_data.Initialize(this, DefineObservablePropertyPaths);
	}

	protected virtual void DefineObservablePropertyPaths(TrackingObservableData.PathsBuilder builder)
	{
	}

	protected virtual void CleanupObservablePropertyPaths()
	{
		_data.Dispose();
	}

	void IDisposable.Dispose()
	{
		CleanupObservablePropertyPaths();
	}
}
