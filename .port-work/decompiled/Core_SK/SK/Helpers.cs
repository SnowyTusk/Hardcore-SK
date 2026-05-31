using System;
using System.Collections.Generic;
using System.Reflection;

namespace SK;

public static class Helpers
{
	private static BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.GetField | BindingFlags.GetProperty;

	public static T GetBaseInstanceField<T>(this object instance, string fieldName) where T : class
	{
		return instance.GetType().BaseType.GetField(fieldName, bindingFlags).GetValue(instance) as T;
	}

	public static T GetInstanceField<T>(this object instance, string fieldName) where T : class
	{
		return instance.GetType().GetField(fieldName, bindingFlags).GetValue(instance) as T;
	}

	public static void SetInstanceField<T>(this object instance, string fieldName, T value)
	{
		instance.GetType().GetField(fieldName, bindingFlags).SetValue(instance, value);
	}

	public static void InvokeMethod(this object obj, string methodName, params object[] methodParams)
	{
		obj.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(obj, methodParams);
	}

	public static T InvokeMethod<T>(this object obj, string methodName, params object[] methodParams) where T : class
	{
		return obj.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(obj, methodParams) as T;
	}

	public static void InvokeBaseMethod(this object obj, string methodName, params object[] methodParams)
	{
		obj.GetType().BaseType.GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(obj, methodParams);
	}

	public static T InvokeBaseMethod<T>(this object obj, string methodName, params object[] methodParams) where T : class
	{
		return obj.GetType().BaseType.GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(obj, methodParams) as T;
	}

	public static void ForEach<T>(this IEnumerable<T> list, Action<T> action)
	{
		foreach (T item in list)
		{
			action(item);
		}
	}
}


