using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.ExceptionServices;

namespace Ptc.Core.Mcp;

/// <summary>
/// Small reflection shim for MathcadPrime.dll types.  The Mathcad assembly is
/// loaded by the host executable and is not a compile-time reference of
/// Ptc.Core, so every application / worksheet call goes through here.
/// </summary>
internal static class McpReflect
{
	private const BindingFlags InstanceFlags = BindingFlags.Public | BindingFlags.Instance;

	public static bool TryGetProperty(object target, string name, out object value)
	{
		value = null;
		if (target == null)
		{
			return false;
		}
		PropertyInfo property = FindProperty(target.GetType(), name);
		if (property == null || !property.CanRead || property.GetIndexParameters().Length != 0)
		{
			return false;
		}
		try
		{
			value = property.GetValue(target);
			return true;
		}
		catch (TargetInvocationException ex) when (ex.InnerException != null)
		{
			ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
			throw;
		}
	}

	public static object GetProperty(object target, string name)
	{
		if (!TryGetProperty(target, name, out object value))
		{
			throw new MissingMemberException(target?.GetType().FullName ?? "<null>", name);
		}
		return value;
	}

	public static void SetProperty(object target, string name, object value)
	{
		if (target == null)
		{
			throw new ArgumentNullException(nameof(target));
		}
		PropertyInfo property = FindProperty(target.GetType(), name);
		if (property == null)
		{
			throw new MissingMemberException(target.GetType().FullName, name);
		}
		MethodInfo setter = property.GetSetMethod(nonPublic: false);
		if (setter == null)
		{
			throw new MissingMethodException(target.GetType().FullName, "set_" + name);
		}
		object converted = ConvertArgument(value, property.PropertyType);
		try
		{
			setter.Invoke(target, new object[1] { converted });
		}
		catch (TargetInvocationException ex) when (ex.InnerException != null)
		{
			ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
			throw;
		}
	}

	public static object Invoke(object target, string name, params object[] args)
	{
		if (target == null)
		{
			throw new ArgumentNullException(nameof(target));
		}
		args ??= Array.Empty<object>();
		Type type = target.GetType();
		List<MethodInfo> candidates = new List<MethodInfo>();
		foreach (MethodInfo method in type.GetMethods(InstanceFlags))
		{
			if (string.Equals(method.Name, name, StringComparison.OrdinalIgnoreCase))
			{
				candidates.Add(method);
			}
		}
		foreach (Type iface in type.GetInterfaces())
		{
			foreach (MethodInfo method in iface.GetMethods(InstanceFlags))
			{
				if (string.Equals(method.Name, name, StringComparison.OrdinalIgnoreCase))
				{
					candidates.Add(method);
				}
			}
		}

		Exception lastConvert = null;
		foreach (MethodInfo method in candidates)
		{
			ParameterInfo[] parameters = method.GetParameters();
			if (!ParametersMatch(parameters, args.Length))
			{
				continue;
			}
			object[] converted;
			try
			{
				converted = ConvertArguments(parameters, args);
			}
			catch (Exception ex)
			{
				lastConvert = ex;
				continue;
			}
			try
			{
				object result = method.Invoke(target, converted);
				for (int i = 0; i < args.Length; i++)
				{
					if (parameters[i].ParameterType.IsByRef)
					{
						args[i] = converted[i];
					}
				}
				return result;
			}
			catch (TargetInvocationException ex) when (ex.InnerException != null)
			{
				ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
				throw;
			}
		}

		throw new MissingMethodException(type.FullName + "." + name + "(" + args.Length + " args)", lastConvert?.Message);
	}

	private static PropertyInfo FindProperty(Type type, string name)
	{
		foreach (PropertyInfo property in type.GetProperties(InstanceFlags))
		{
			if (string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase))
			{
				return property;
			}
		}
		foreach (Type iface in type.GetInterfaces())
		{
			foreach (PropertyInfo property in iface.GetProperties(InstanceFlags))
			{
				if (string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase))
				{
					return property;
				}
			}
		}
		return null;
	}

	private static bool ParametersMatch(ParameterInfo[] parameters, int argCount)
	{
		if (argCount > parameters.Length)
		{
			return false;
		}
		for (int i = argCount; i < parameters.Length; i++)
		{
			if (!parameters[i].IsOptional)
			{
				return false;
			}
		}
		return true;
	}

	private static object[] ConvertArguments(ParameterInfo[] parameters, object[] args)
	{
		object[] converted = new object[parameters.Length];
		for (int i = 0; i < parameters.Length; i++)
		{
			if (i >= args.Length)
			{
				converted[i] = parameters[i].HasDefaultValue ? parameters[i].DefaultValue : Type.Missing;
				continue;
			}
			Type parameterType = parameters[i].ParameterType;
			Type targetType = parameterType.IsByRef ? parameterType.GetElementType() : parameterType;
			converted[i] = ConvertArgument(args[i], targetType);
		}
		return converted;
	}

	private static object ConvertArgument(object value, Type targetType)
	{
		if (targetType == typeof(object))
		{
			return value;
		}
		if (value == null)
		{
			if (targetType.IsValueType && Nullable.GetUnderlyingType(targetType) == null)
			{
				throw new ArgumentException("null cannot be passed for value type " + targetType.Name);
			}
			return null;
		}
		if (targetType.IsInstanceOfType(value))
		{
			return value;
		}
		if (targetType.IsEnum)
		{
			if (value is string text)
			{
				return Enum.Parse(targetType, text, ignoreCase: true);
			}
			return Enum.ToObject(targetType, Convert.ToInt64(value));
		}
		if (targetType == typeof(string))
		{
			return value.ToString();
		}
		if (targetType == typeof(bool))
		{
			return Convert.ToBoolean(value);
		}
		if (targetType == typeof(int))
		{
			return Convert.ToInt32(value);
		}
		if (targetType == typeof(long))
		{
			return Convert.ToInt64(value);
		}
		if (targetType == typeof(double))
		{
			return Convert.ToDouble(value);
		}
		return Convert.ChangeType(value, targetType);
	}
}
