using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;

namespace PropertyTracking.CommunityToolkit.Mvvm.Tests;

public partial class ObservableModel : ObservableNestedModel
{
	[ObservableProperty]
	public partial ObservableNestedModel Nested { get; set; } = new();

	[ObservableProperty]
	[TrackingObservableBindFrom([
		nameof(Name)])]
	public partial string NameDepended { get; set; }

	[ObservableProperty]
	[TrackingObservableBindFrom([
		nameof(Nested),
		nameof(Nested.Name)])]
	public partial string NestedNameDepended { get; set; }

	[ObservableProperty]
	[TrackingObservableBindFrom([
		nameof(Items),
		nameof(Items.Count)])]
	public partial int CountDepended { get; set; }

	[ObservableProperty]
	[TrackingObservableBindFrom([
		nameof(Nested),
		nameof(Nested.Items),
		nameof(Nested.Items.Count)])]
	public partial int NestedCountDepended { get; set; }

	[TrackingObservableDependOn([
		nameof(Items)])]
	[TrackingObservableDependOn([
		nameof(Nested),
		nameof(Nested.Items),
		nameof(Nested.Items.Count)])]
	public string FirstDepended => $"{Items?.FirstOrDefault()}/{Nested?.Items?.Count ?? 0}";

	[TrackingObservableSubscribe([
		nameof(Items)])]
	public Action? ItemsChanged;

	[TrackingObservableSubscribe([
		nameof(Nested),
		nameof(Nested.Items)])]
	public Action? NestedItemsChanged;
}
