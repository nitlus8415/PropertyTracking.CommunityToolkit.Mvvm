using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;

namespace PropertyTracking.CommunityToolkit.Mvvm.Tests;

public partial class DerivedModel : BaseModel
{
	[ObservableProperty]
	public partial BaseModel Nested { get; set; } = new();
	
	[ObservableProperty]
	public partial string NestedNameDepended { get; set; }
	
	[ObservableProperty]
	public partial string NameDepended { get; set; }
	
	[ObservableProperty]
	public partial int NestedCountDepended { get; set; }
	
	[ObservableProperty]
	public partial int CountDepended { get; set; }

	public string FirstDepended => $"{Items?.FirstOrDefault()}/{Nested?.Items?.Count ?? 0}";

	public Action? NestedItemsChanged;
	
	public Action? ItemsChanged;


	protected override void DefineObservablePropertyPaths(TrackingObservableData.PathsBuilder builder)
	{
		base.DefineObservablePropertyPaths(builder);
		builder.Path(this)
			.Name(nameof(DerivedModel.Name), v => v.Name)
			.Build(v => NameDepended = v!);
		builder.Path(this)
			.Name(nameof(DerivedModel.Nested), v => v.Nested)
			.Name(nameof(BaseModel.Name), v => v.Name)
			.Build(v => NestedNameDepended = v!);
		builder.Path(this)
			.Name(nameof(DerivedModel.Items), v => v.Items)
			.Name(nameof(ObservableCollection<>.Count), v => v.Count)
			.Build(v => CountDepended = v!);
		builder.Path(this)
			.Name(nameof(DerivedModel.Nested), v => v.Nested)
			.Name(nameof(BaseModel.Items), v => v.Items)
			.Name(nameof(ObservableCollection<>.Count), v => v.Count)
			.Build(v => NestedCountDepended = v!);
		builder.Path(this)
			.Name(nameof(DerivedModel.Items), v => v.Items)
			.Build(
				v =>
				{
					OnPropertyChanging(nameof(FirstDepended));
					OnPropertyChanged(nameof(FirstDepended));
				});
		builder.Path(this)
			.Name(nameof(DerivedModel.Nested), v => v.Nested)
			.Name(nameof(BaseModel.Items), v => v.Items)
			.Name(nameof(ObservableCollection<>.Count), v => v.Count)
			.Build(
				v =>
				{
					OnPropertyChanging(nameof(FirstDepended));
					OnPropertyChanged(nameof(FirstDepended));
				});
		builder.Path(this)
			.Name(nameof(DerivedModel.Items), v => v.Items)
			.Build(
				v =>
				{
					Action? action = ItemsChanged;
					action?.Invoke();
				});
		builder.Path(this)
			.Name(nameof(DerivedModel.Nested), v => v.Nested)
			.Name(nameof(BaseModel.Items), v => v.Items)
			.Build(
				v =>
				{
					Action? action = NestedItemsChanged;
					action?.Invoke();
				});
	}
}
