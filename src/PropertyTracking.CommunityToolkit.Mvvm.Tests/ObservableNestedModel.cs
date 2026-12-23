using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace PropertyTracking.CommunityToolkit.Mvvm.Tests;

public partial class ObservableNestedModel : TrackingObservableObject
{
	[ObservableProperty]
	public partial string Name { get; set; }

	[ObservableProperty]
	public partial ObservableCollection<string> Items { get; private set; } = [];
}
