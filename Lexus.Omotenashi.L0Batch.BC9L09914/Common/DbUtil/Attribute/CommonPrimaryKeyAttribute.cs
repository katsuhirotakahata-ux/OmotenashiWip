using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.BC9L09914Common.DbUtil.Attribute
{
    [AttributeUsage(AttributeTargets.Property, Inherited = true)]
    public class CommonPrimaryKeyAttribute : System.Attribute
    {
    }

    public static class CommonPrimaryKeyAttributeExt
    {
        /// <summary>
        /// プロパティに主キー属性が付与されているか
        /// </summary>
        /// <param name="prop"></param>
        /// <returns></returns>
        public static bool IsPrimaryKey(this PropertyInfo prop)
        {
            if (prop.GetCustomAttribute(typeof(CommonPrimaryKeyAttribute), true) == null)
                return false;
            else
                return true;
        }
    }
}
