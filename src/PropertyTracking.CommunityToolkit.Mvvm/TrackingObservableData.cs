using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Text;

namespace PropertyTracking.CommunityToolkit.Mvvm;

public struct TrackingObservableData
{
	private ObservablePropertyPath[] _paths;

	public void Initialize(
		INotifyPropertyChanged instance,
		Action<PathsBuilder> build)
	{
		var builder = new PathsBuilder();
		build(builder);
		_paths = [.. builder.Paths];
		for (int i = 0; i < _paths.Length; i++)
		{
			_paths[i].SetInstanceDynamic(instance);
		}
	}

	public void Dispose()
	{
		for (int i = 0; i < _paths.Length; i++)
		{
			_paths[i].Dispose();
		}
	}
	

	public sealed class PathsBuilder
	{
		internal readonly List<ObservablePropertyPath> Paths = [];

		public PathBuilder<TInstance> Path<TInstance>(TInstance instance)
			where TInstance : class, INotifyPropertyChanging, INotifyPropertyChanged
		{
			return new PathBuilder<TInstance>(this, instance);
		}

		internal ObservablePropertyPath<TInstance, TValue> Build<TInstance, TValue>(
			ObservablePropertyPathItem[] items,
			Action<TValue?> valueChanged)
			where TInstance : class, INotifyPropertyChanging, INotifyPropertyChanged
		{
			var path = new ObservablePropertyPath<TInstance, TValue>(items, valueChanged);
			Paths.Add(path);
			return path;
		}
	}

	public sealed class PathBuilder<TInstance>
		where TInstance : class, INotifyPropertyChanging, INotifyPropertyChanged
	{
		internal PathBuilder(
			PathsBuilder ownerPaths,
			TInstance instance)
		{
			OwnerPaths = ownerPaths;
			Instance = instance;
		}

		internal readonly PathsBuilder OwnerPaths;

		internal readonly TInstance Instance;

		public NameBuilder<TInstance, TInstance, TValue> Name<TValue>(
			string name,
			Func<TInstance, TValue> evaluateValue)
		{
			return new NameBuilder<TInstance, TInstance, TValue>(
				this,
				null,
				name,
				evaluateValue);
		}
	}

	public abstract class NameBuilder<TRoot>
		where TRoot : class, INotifyPropertyChanging, INotifyPropertyChanged
	{
		internal NameBuilder(
			PathBuilder<TRoot> ownerPath,
			NameBuilder<TRoot>? prevItem,
			string itemName)
		{
			OwnerPath = ownerPath;
			PrevItem = prevItem;
			ItemName = itemName;
		}

		internal readonly PathBuilder<TRoot> OwnerPath;

		internal readonly NameBuilder<TRoot>? PrevItem;

		internal readonly string ItemName;

		internal abstract void Build(List<ObservablePropertyPathItem> list, Delegate changedDynamic);
	}

	public sealed class NameBuilder<TRoot, TInstance, TValue> : NameBuilder<TRoot>
		where TRoot : class, INotifyPropertyChanging, INotifyPropertyChanged
	{
		internal NameBuilder(
			PathBuilder<TRoot> ownerPath,
			NameBuilder<TRoot>? prevItem,
			string itemName,
			Func<TInstance, TValue> evaluateValue)
			: base(ownerPath, prevItem, itemName)
		{
			EvaluateValue = evaluateValue;
		}

		private readonly Func<TInstance, TValue> EvaluateValue;


		public NameBuilder<TRoot, TValue, TNext> Name<TNext>(
			string name,
			Func<TValue, TNext> evaluateValue)
		{
			return new NameBuilder<TRoot, TValue, TNext>(
				OwnerPath,
				this,
				name,
				evaluateValue);
		}

		internal override void Build(List<ObservablePropertyPathItem> list, Delegate changedDynamic)
		{
			ObservablePropertyPathItem<TInstance, TValue> item = default!;
			if (PrevItem is not null)
			{
				PrevItem.Build(list, (Action<TInstance?>)(value => item.SetInstance(value)));
			}
			var changed = (Action<TValue?>)changedDynamic;
			item = new ObservablePropertyPathItem<TInstance, TValue>(
				ItemName,
				() => changed(item.Value),
				EvaluateValue);
			list.Add(item);
		}

		public PathsBuilder Build(Action<TValue?> valueChanged)
		{
			ObservablePropertyPath<TRoot, TValue> path = default!;
			List<ObservablePropertyPathItem> list = [];
			Build(list, (Action<TValue?>)(value => path.SetValue(value)));
			path = OwnerPath.OwnerPaths.Build<TRoot, TValue>([.. list], valueChanged);
			return OwnerPath.OwnerPaths;
		}
	}

	public interface ICodeGenerator
	{
		public void BeginPath(Type type);

		public void PutName(Type type, string name);

		public void EndBindPath(Type type, string name);

		public void EndDependOnPath(Type type, string name);

		public void EndSubscribePath(Type type, string name);
	}

	public class CodeGenerator(StringBuilder builder, int indent, string tab) : ICodeGenerator
	{
		protected void Indent(int count)
		{
			for (int i = 0; i < count; i++)
			{
				builder.Append(tab);
			}
		}

		public virtual void BeginPath(Type type)
		{
			Indent(indent);
			builder.AppendLine("builder.Path(this)");
		}

		public virtual void PutName(Type type, string name)
		{
			Indent(indent + 1);
			builder.AppendLine($".Name(nameof({type.FullName}.{name}), v => v.{name})");
		}

		public virtual void EndBindPath(Type type, string name)
		{
			Indent(indent + 1);
			builder.AppendLine($".Build(v => {name} = v!);");
		}

		public virtual void EndDependOnPath(Type type, string name)
		{
			Indent(indent + 1);
			builder.AppendLine(".Build(");
			Indent(indent + 2);
			builder.AppendLine("v =>");
			Indent(indent + 2);
			builder.AppendLine("{");
			Indent(indent + 2);
			builder.AppendLine($"OnPropertyChanging(nameof({name}));");
			Indent(indent + 2);
			builder.AppendLine($"OnPropertyChanged(nameof({name}));");
			Indent(indent + 2);
			builder.AppendLine("});");
		}

		public virtual void EndSubscribePath(Type type, string name)
		{
			Indent(indent + 1);
			builder.AppendLine(".Build(");
			Indent(indent + 2);
			builder.AppendLine("v =>");
			Indent(indent + 2);
			builder.AppendLine("{");
			Indent(indent + 2);
			builder.AppendLine($"Action? action = {name};");
			Indent(indent + 2);
			builder.AppendLine("action?.Invoke();");
			Indent(indent + 2);
			builder.AppendLine("});");
		}

		public static void GenerateCode(ICodeGenerator generator, Type instanceType)
		{
			foreach (var property in instanceType.GetProperties(
				BindingFlags.DeclaredOnly |
				BindingFlags.Public |
				BindingFlags.NonPublic |
				BindingFlags.Instance))
			{
				if (property.CanRead && property.CanWrite)
				{
					foreach (var attribute in property.GetCustomAttributes<TrackingObservableBindFromAttribute>())
					{
						if (attribute.Path.Length > 0)
						{
							var propertyName = property.Name;
							var type = instanceType;
							var flags =
								BindingFlags.Public |
								BindingFlags.NonPublic |
								BindingFlags.Instance;
							generator.BeginPath(instanceType);
							foreach (string name in attribute.Path)
							{
								generator.PutName(type, name);
								type = type.GetProperty(
									name,
									flags)
									?.PropertyType
									?? throw new InvalidOperationException();
								flags &= ~BindingFlags.NonPublic;
							}
							generator.EndBindPath(instanceType, propertyName);
						}
					}
				}
				if (property.CanRead)
				{
					foreach (var attribute in property.GetCustomAttributes<TrackingObservableDependOnAttribute>())
					{
						if (attribute.Path.Length > 0)
						{
							var propertyName = property.Name;
							var type = instanceType;
							var flags =
								BindingFlags.Public |
								BindingFlags.NonPublic |
								BindingFlags.Instance;
							generator.BeginPath(instanceType);
							foreach (string name in attribute.Path)
							{
								generator.PutName(type, name);
								type = type.GetProperty(
									name,
									flags)
									?.PropertyType
									?? throw new InvalidOperationException();
								flags &= ~BindingFlags.NonPublic;
							}
							generator.EndDependOnPath(instanceType, propertyName);
						}
					}
				}
			}
			foreach (var method in instanceType.GetMethods(
				BindingFlags.DeclaredOnly |
				BindingFlags.Public |
				BindingFlags.NonPublic |
				BindingFlags.Instance |
				BindingFlags.Static))
			{
				if (method.ReturnType == typeof(void) && method.GetParameters().Length == 0)
				{
					foreach (var attribute in method.GetCustomAttributes<TrackingObservableSubscribeAttribute>())
					{
						if (attribute.Path.Length > 0)
						{
							var methodName = method.Name;
							var type = instanceType;
							var flags =
								BindingFlags.Public |
								BindingFlags.NonPublic |
								BindingFlags.Instance;
							generator.BeginPath(instanceType);
							foreach (string name in attribute.Path)
							{
								generator.PutName(type, name);
								type = type.GetProperty(
									name,
									flags)
									?.PropertyType
									?? throw new InvalidOperationException();
								flags &= ~BindingFlags.NonPublic;
							}
							generator.EndSubscribePath(instanceType, methodName);
						}
					}
				}
			}
			foreach (var @event in instanceType.GetEvents(
				BindingFlags.DeclaredOnly |
				BindingFlags.Public |
				BindingFlags.NonPublic |
				BindingFlags.Instance |
				BindingFlags.Static))
			{
				if (@event.EventHandlerType?.GetMethod("Invoke") is not null &&
					@event.EventHandlerType!.GetMethod("Invoke")!.GetParameters().Length == 0)
				{
					foreach (var attribute in @event.GetCustomAttributes<TrackingObservableSubscribeAttribute>())
					{
						if (attribute.Path.Length > 0)
						{
							var eventName = @event.Name;
							var type = instanceType;
							var flags =
								BindingFlags.Public |
								BindingFlags.NonPublic |
								BindingFlags.Instance;
							generator.BeginPath(instanceType);
							foreach (string name in attribute.Path)
							{
								generator.PutName(type, name);
								type = type.GetProperty(
									name,
									flags)
									?.PropertyType
									?? throw new InvalidOperationException();
								flags &= ~BindingFlags.NonPublic;
							}
							generator.EndSubscribePath(instanceType, eventName);
						}
					}
				}
			}
		}
	}
}
