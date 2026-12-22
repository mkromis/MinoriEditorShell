using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace MinoriEditorShell.Helpers
{
    /// <summary>
    /// Helper classes to IocProvider
    /// </summary>
    public static class TypeHelper
    {
        /// <summary>
        /// Try to instantiate all non-abstract classes
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="_"></param>
        /// <returns></returns>
        public static IEnumerable<T> GetAll<T>() where T : class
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
                    results.Add((T)Activator.CreateInstance(type));
                }
            }
            return results;
        }
    }
}