using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;

namespace PropertyTracking.CommunityToolkit.Mvvm;

internal abstract class ObservablePropertyPath : IDisposable
{
	public object Instance => GetInstanceDyncamic();

	public object? Value => GetValueDynamic();

	public abstract object GetInstanceDyncamic();

	public abstract void SetInstanceDynamic(object? instance);

	public abstract object? GetValueDynamic();

	public abstract void Dispose();
}

internal sealed class ObservablePropertyPath<TInstance, TValue>(
	ObservablePropertyPathItem[] items,
	Action<TValue?> valueChanged)
	: ObservablePropertyPath
	where TInstance : class, INotifyPropertyChanging, INotifyPropertyChanged
{
	private TInstance? _instance;

	private TValue? _value;

	public new TInstance? Instance => _instance;

	public new TValue? Value => _value;

	public override object GetInstanceDyncamic() => Instance!;

	public override object? GetValueDynamic() => _value;

	public void SetInstance(TInstance? instance)
	{
		if (_instance != instance)
		{
			_instance = instance;
			items[0].SetInstanceDynamic(instance);
		}
	}

	public override void SetInstanceDynamic(object? instance)
	{
		SetInstance(instance is not null ? (TInstance)instance : default);
	}

	public void SetValue(TValue? value)
	{
		if (!EqualityComparer<TValue>.Default.Equals(_value, value))
		{
			if (!typeof(TValue).IsValueType && _value is not null)
			{
				if (_value is INotifyCollectionChanged observable)
				{
					observable.CollectionChanged -= DoValueCollectionChanged;
				}
			}
			_value = value;
			if (!typeof(TValue).IsValueType && _value is not null)
			{
				if (_value is INotifyCollectionChanged observable)
				{
					observable.CollectionChanged += DoValueCollectionChanged;
				}
			}
			valueChanged(_value);
		}
	}

	private void DoValueCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
	{
		valueChanged(_value);
	}

	public override void Dispose()
	{
		for (int i = 0; i < items.Length; i++)
		{
			items[i].Dispose();
		}
		SetValue(default);
	}
}
