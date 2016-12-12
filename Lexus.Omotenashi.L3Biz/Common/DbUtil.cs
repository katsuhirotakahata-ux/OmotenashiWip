using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Reflection;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3Biz
{
    public static class DbUtil
    {
        #region ユーティリティメソッド


        /// <summary>
        /// DTOリストの項目値を設定する
        /// </summary>
        /// <param name="dto">DTO</param>
        /// <param name="dt">DataTable</param>
        public static void SetDTOListValueFromDTOList<T, T2>(List<T> setObj, List<T2> Obj) where T : new()
        {
            for (int i = 0; i < Obj.Count; i++)
            {
                setObj.Add(new T());
                SetDTOValueFromDTO<T, T2>(setObj[i], Obj[i]);
            }
        }

        /// <summary>
        /// DTOの項目値を設定する
        /// </summary>
        /// <param name="dto">DTO</param>
        /// <param name="dt">DataTable</param>
        public static void SetDTOValueFromDTO<T, T2>(T setObj, T2 Obj)
        {
            // DB列名を設定されたDTOプロパティを取得する
            IEnumerable<PropertyInfo> propertiesSetObj = setObj.GetType().GetProperties(BindingFlags.GetProperty | BindingFlags.Instance
                | BindingFlags.Public).Where(o => o.GetCustomAttributes(typeof(ColumnAttribute), true).Length > 0);

            // DB列名を設定されたDTOプロパティを取得する
            IEnumerable<PropertyInfo> properties = Obj.GetType().GetProperties(BindingFlags.GetProperty | BindingFlags.Instance
                | BindingFlags.Public).Where(o => o.GetCustomAttributes(typeof(ColumnAttribute), true).Length > 0);

            // DTOのプロパティに紐付いたDataTableの値を設定する
            foreach (PropertyInfo p in properties)
            {
                // DTO項目のColumnAttributeを取得する
                CustomAttributeData columnAttribute = p.CustomAttributes.First(o => o.AttributeType.Name == "ColumnAttribute");

                // DTO項目がColumnAttributeを設定された場合
                if (columnAttribute != null)
                {
                    // DTOのプロパティに紐付いたDataTableの値を設定する
                    foreach (PropertyInfo pSetObj in propertiesSetObj)
                    {
                        // DTO項目のColumnAttributeを取得する
                        CustomAttributeData columnAttributeSetObj = pSetObj.CustomAttributes.First(o => o.AttributeType.Name == "ColumnAttribute");

                        // DTO項目がColumnAttributeを設定された場合
                        if (columnAttributeSetObj != null)
                        {
                            // 列名
                            string columnNm = columnAttribute.ConstructorArguments[0].Value.ToString();
                            // 列名
                            string columnNmSetObj = columnAttributeSetObj.ConstructorArguments[0].Value.ToString();

                            if ((columnNm == columnNmSetObj) && (p.GetValue(Obj) != null))
                            {
                                SetValue(setObj, pSetObj, columnNm, p.GetValue(Obj));
                                break;
                            }
                        }
                    }
                }
            }
        }


        /// <summary>
        /// DTOのプロパティのタイプに合わせて値を設定する
        /// </summary>
        /// <typeparam name="T">DTOタイプ</typeparam>
        /// <param name="dto">DTO</param>
        /// <param name="p">DTOのプロパティインフォ</param>
        /// <param name="val">DBから取得した値</param>
        private static void SetValue<T>(T dto, PropertyInfo p, string columnNm, object val)
        {
            switch (p.PropertyType.FullName)
            {
                case "System.String":
                    if (columnNm.StartsWith("CD_") || columnNm.StartsWith("KB_"))
                    {
                        p.SetValue(dto, val.ToString());
                    }
                    else
                    {
                        p.SetValue(dto, val.ToString().Trim().Trim('　'));
                    }
                    break;
                case "System.Int32":
                    int o;
                    p.SetValue(dto, Int32.TryParse(val.ToString(), out o) ? Int32.Parse(val.ToString()) : val);
                    break;
                case "System.DateTime":
                    DateTime dt;
                    p.SetValue(dto, DateTime.TryParse(val.ToString(), out dt) ? DateTime.Parse(val.ToString()) : val);
                    break;
                case "System.Decimal":
                    Decimal dcml;
                    p.SetValue(dto, Decimal.TryParse(val.ToString(), out dcml) ? Decimal.Parse(val.ToString()) : val);
                    break;
                default:
                    p.SetValue(dto, val);
                    break;
            }
        }



        
        /// <summary>
        /// DataTableの項目値をDTOに設定する
        /// </summary>
        /// <param name="dto">DTO</param>
        /// <param name="dt">DataTable</param>
        public static void SetDTOValueFromDataTable(object obj, DataTable dt)
        {
            // DB列名を設定されたDTOプロパティを取得する
            IEnumerable<PropertyInfo> properties = obj.GetType().GetProperties(BindingFlags.GetProperty | BindingFlags.Instance
                | BindingFlags.Public).Where(o => o.GetCustomAttributes(typeof(ColumnAttribute), true).Length > 0);

            if (dt.Rows.Count > 0)
            {
                // DTOのプロパティに紐付いたDataTableの値を設定する
                foreach (PropertyInfo p in properties)
                {
                    // DTO項目のColumnAttributeを取得する
                    CustomAttributeData columnAttribute = p.CustomAttributes.First(o => o.AttributeType.Name == "ColumnAttribute");

                    // DTO項目がColumnAttributeを設定された場合
                    if (columnAttribute != null)
                    {
                        // 列名
                        string columnNm = columnAttribute.ConstructorArguments[0].Value.ToString();
                        if (dt.Columns.Contains(columnNm) && !(dt.Rows[0][columnNm] is DBNull))
                        {
                            SetValue(obj, p, dt.Rows[0][columnNm]);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// DataTableの項目値をDTOリストに設定する
        /// </summary>
        /// <param name="lst">DTOリスト</param>
        /// <param name="dt">DataTable</param>
        public static void SetDTOListValueFromDataTable<T>(List<T> lst, DataTable dt) where T : new()
        {
            // DB列名を設定されたDTOプロパティを取得する
            IEnumerable<PropertyInfo> properties = ((new T()).GetType()).GetProperties(BindingFlags.GetProperty | BindingFlags.Instance
                | BindingFlags.Public).Where(o => o.GetCustomAttributes(typeof(ColumnAttribute), true).Length > 0);

            // データテーブルの値をDTOにセットする
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                // DTOのインスタンスを作成する
                T dto = new T();

                // DTOのプロパティに紐付いたDataTableの値を設定する
                foreach (PropertyInfo p in properties)
                {
                    // DTO項目のColumnAttributeを取得する
                    CustomAttributeData columnAttribute = p.CustomAttributes.First(o => o.AttributeType.Name == "ColumnAttribute");

                    // DTO項目がColumnAttributeを設定された場合
                    if (columnAttribute != null)
                    {
                        // 列名
                        string columnNm = columnAttribute.ConstructorArguments[0].Value.ToString();
                        if (dt.Columns.Contains(columnNm) && !(dt.Rows[i][columnNm] is DBNull))
                        {
                            SetValue(dto, p, dt.Rows[i][columnNm]);
                        }
                    }
                }

                lst.Add(dto);
            }
        }

        /// <summary>
        /// DTOのプロパティのタイプに合わせて値を設定する
        /// </summary>
        /// <typeparam name="T">DTOタイプ</typeparam>
        /// <param name="dto">DTO</param>
        /// <param name="p">DTOのプロパティインフォ</param>
        /// <param name="val">DBから取得した値</param>
        private static void SetValue<T>(T dto, PropertyInfo p, object val)
        {
            switch (p.PropertyType.FullName)
            {
                case "System.String":
                    p.SetValue(dto, val.ToString().Trim().Trim('　'));
                    break;
                case "System.Int32":
                    int o;
                    p.SetValue(dto, Int32.TryParse(val.ToString(), out o) ? Int32.Parse(val.ToString()) : val);
                    break;
                case "System.DateTime":
                    DateTime dt;
                    p.SetValue(dto, DateTime.TryParse(val.ToString(), out dt) ? DateTime.Parse(val.ToString()) : val);
                    break;
                case "System.Nullable`1[[System.Int32, mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089]]":
                    {
                        p.SetValue(dto, Decimal.ToInt32(Convert.ToDecimal(val)));
                        break;
                    }
                case "System.Nullable`1[[System.DateTime, mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089]]":
                    {
                        DateTime wkDate;
                        if (DateTime.TryParse(val.ToString(), out wkDate))
                        {
                            p.SetValue(dto, wkDate);
                        }
                        break;
                    }
                default:
                    p.SetValue(dto, val);
                    break;
            }
        }
        #endregion
    }
}
