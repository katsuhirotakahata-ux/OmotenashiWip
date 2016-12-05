using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3DbAccess.Common.Attribute
{
    [AttributeUsage(AttributeTargets.Property, Inherited = true)]
    public class PrimaryKeyAttribute : System.Attribute
    {
    }

    public static class PrimaryKeyAttributeExt
    {
        /// <summary>
        /// プロパティに主キー属性が付与されているか
        /// </summary>
        /// <param name="prop"></param>
        /// <returns></returns>
        public static bool IsPrimaryKey(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(PrimaryKeyAttribute), true) == null)
                return false;
            else
                return true;
        }
    }
}
