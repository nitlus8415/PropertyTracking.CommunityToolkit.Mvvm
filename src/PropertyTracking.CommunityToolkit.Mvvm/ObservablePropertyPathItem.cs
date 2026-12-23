using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace PropertyTracking.CommunityToolkit.Mvvm;

internal abstract class ObservablePropertyPathItem(string name) : IDisposable
{
	public string Name => name;

	public object? Instance => GetInstanceDynamic();

	public object? Value => GetValueDynamic();

	protected abstract object? GetInstanceDynamic();

	protected abstract object? GetValueDynamic();

	protected abstract void SetInstanceDynamicInner(object? instance);

	protected abstract void SetValueDynamicInner(object? value);

	protected abstract void ValueChanged();

	protected abstract object? EvaluateValueDynamic();

	public void SetInstanceDynamic(object? instance)
	{
		if (Instance != instance)
		{
			if (Instance is not null)
			{
				if (Instance is INotifyPropertyChanged observable)
				{
					observable.PropertyChanged -= DoInstanceChanged;
				}
			}
			SetInstanceDynamicInner(instance);
			if (Instance is not null)
			{
				if (Instance is INotifyPropertyChanged observable)
				{
					observable.PropertyChanged += DoInstanceChanged;
				}
			}
			DoInstanceChanged();
		}
	}

	protected void DoInstanceChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (sender == Instance && e.PropertyName == Name)
		{
			DoInstanceChanged();
		}
	}

	protected virtual void DoInstanceChanged()
	{
		SetValueDynamic(EvaluateValueDynamic());
	}

	protected void SetValueDynamic(object? value)
	{
		if (Value != value)
		{
			SetValueDynamicInner(value);
			ValueChanged();
		}
	}

	public virtual void Dispose()
	{
		SetInstanceDynamic(null);
		SetValueDynamic(null);
	}
}

internal sealed class ObservablePropertyPathItem<TInstance, TValue>(
	string name,
	Action valueChanged,
	Func<TInstance, TValue?> evaluateValue)
	: ObservablePropertyPathItem(name)
{
	public new TInstance? Instance { get; private set; }

	public new TValue? Value { get; private set; }

	protected override object? GetInstanceDynamic() => Instance;

	protected override object? GetValueDynamic() => Value;

	protected override void SetInstanceDynamicInner(object? instance)
	{
		Instance = instance is not null ? (TInstance)instance : default;
	}

	protected override void SetValueDynamicInner(object? value)
	{
		Value = value is not null ? (TValue)value : default;
	}

	protected override void ValueChanged()
	{
		valueChanged();
	}

	protected override object? EvaluateValueDynamic()
	{
		return Instance is not null ? evaluateValue(Instance) : null;
	}

	public void SetInstance(TInstance? instance)
	{
		if (!EqualityComparer<TInstance>.Default.Equals(Instance, instance))
		{
			if (!typeof(TInstance).IsValueType && Instance is not null)
			{
				if (Instance is INotifyPropertyChanged observable)
				{
					observable.PropertyChanged -= DoInstanceChanged;
				}
			}
			Instance = instance;
			if (!typeof(TInstance).IsValueType && Instance is not null)
			{
				if (Instance is INotifyPropertyChanged observable)
				{
					observable.PropertyChanged += DoInstanceChanged;
				}
			}
			DoInstanceChanged();
		}
	}

	protected override void DoInstanceChanged()
	{
		SetValue(Instance is not null ? evaluateValue(Instance) : default);
	}

	private void SetValue(TValue? value)
	{
		if (!EqualityComparer<TValue>.Default.Equals(Value, value))
		{
			Value = value;
			ValueChanged();
		}
	}
}
