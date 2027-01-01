using Microsoft.Extensions.DependencyInjection;
using MvvmCross.Hosting;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;

namespace MinoriEditorShell.Helpers;

/// <summary>
/// Helper classes to IocProvider
/// </summary>
public static class TypeHelper
{
    /// <summary>
    /// Try to instantiate all non-abstract classes
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns>Returns a concrete array of type T</returns>
    public static T[] GetAll<T>() where T : class
    {
        // Setup results
        List<T> results = [];

        Assembly[] assemblies = [.. AppDomain.CurrentDomain.GetAssemblies().OrderBy(x => x.FullName)];
        foreach (Assembly assembly in assemblies)
        {
            Type[] types = assembly.GetTypes();
            IEnumerable<Type> interfaces = types.Where(x => x.GetInterfaces().Contains(typeof(T)));
            IEnumerable<Type> hasFlags = interfaces.Where(x => !x.Attributes.HasFlag(TypeAttributes.Abstract));

            foreach (Type type in hasFlags)
            {
                Debug.WriteLine($"TypeHelper: Found type {type.FullName} in assembly {assembly.FullName}");
                results.Add((T)Activator.CreateInstance(type));
            }
        }
        return [..results];
    }
}