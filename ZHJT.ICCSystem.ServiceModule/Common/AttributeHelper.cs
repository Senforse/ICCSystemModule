using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.ServiceModule.Common
{
    public static class AttributeHelper
    {
        public static T GetClassAttribute<T>(Type classType) where T : Attribute
        {
            if (Attribute.IsDefined(classType, typeof(T)))
            {
                try
                {
                    return Attribute.GetCustomAttribute(classType, typeof(T)) as T;
                }
                catch (AmbiguousMatchException)
                {
                    return GetClassAttributes<T>(classType)[0];
                }
            }
            return null;
        }

        public static List<T> GetClassAttributes<T>(Type classType) where T : Attribute
        {
            List<T> list = new List<T>();
            if (Attribute.IsDefined(classType, typeof(T)))
            {
                Attribute[] customAttributes = Attribute.GetCustomAttributes(classType, typeof(T));
                if (customAttributes != null)
                {
                    Attribute[] array = customAttributes;
                    for (int i = 0; i < array.Length; i++)
                    {
                        T item = (T)array[i];
                        list.Add(item);
                    }
                }
            }
            return list;
        }

        public static Dictionary<PropertyInfo, T> GetPropertyAttributes<T>(Type classType) where T : Attribute
        {
            Dictionary<PropertyInfo, T> dictionary = new Dictionary<PropertyInfo, T>();
            PropertyInfo[] properties = classType.GetProperties();
            if (properties != null)
            {
                PropertyInfo[] array = properties;
                foreach (PropertyInfo propertyInfo in array)
                {
                    if (propertyInfo.IsDefined(typeof(T), inherit: false))
                    {
                        dictionary.Add(propertyInfo, Attribute.GetCustomAttribute(propertyInfo, typeof(T)) as T);
                    }
                }
            }
            return dictionary;
        }
    }
}
