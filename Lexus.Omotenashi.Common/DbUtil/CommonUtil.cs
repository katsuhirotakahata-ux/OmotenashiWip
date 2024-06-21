using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.Common.DbUtil
{
    public static class CommonUtil
    {
        /// <summary>
        /// リストに対してフィルタ関数を適用し、条件に当てはまる要素のリストと当てはまらない要素のリストに振り分けて返す
        /// </summary>
        /// <typeparam name="T">リスト要素のクラス</typeparam>
        /// <param name="source">分割対象リスト</param>
        /// <param name="filter">判定フィルタ関数</param>
        /// <returns>Item1: フィルタ該当要素リスト, Item2: フィルタ対象外リスト</returns>
        public static Tuple<IList<T>, IList<T>> Split<T>(this IEnumerable<T> source, Func<T, bool> filter)
        {
            var result = source.Aggregate(Tuple.Create<IList<T>, IList<T>>(
                new List<T>(source.Count()), new List<T>(source.Count())),
                (total, next) =>
                {
                    if (filter(next))
                        total.Item1.Add(next);
                    else
                        total.Item2.Add(next);
                    return total;
                });
            return result;
        }

        #region ユーティリティメッソド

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
                            SetValue(obj, p, columnNm, dt.Rows[0][columnNm]);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// DataRowの項目値をDTOに設定する
        /// </summary>
        /// <param name="obj">DTO</param>
        /// <param name="dr">DataRow</param>
        public static void SetDTOValueFromDataTable(object obj, DataRow dr)
        {
            DataTable dt = dr.Table.Clone();
            dt.ImportRow(dr);
            SetDTOValueFromDataTable(obj, dt);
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
                            SetValue(dto, p, columnNm, dt.Rows[i][columnNm]);
                        }
                    }
                }

                lst.Add(dto);
            }
        }

        /// <summary>
        /// DataTableの項目値をDTOリストに設定する
        /// </summary>
        /// <param name="lst">DTOリスト</param>
        /// <param name="dt">DataTable</param>
        public static void SetDTOListValueFromDataTable<T>(List<T> lst, DataRow[] rows) where T : new()
        {
            // DB列名を設定されたDTOプロパティを取得する
            IEnumerable<PropertyInfo> properties = ((new T()).GetType()).GetProperties(BindingFlags.GetProperty | BindingFlags.Instance
                | BindingFlags.Public).Where(o => o.GetCustomAttributes(typeof(ColumnAttribute), true).Length > 0);


            // データテーブルの値をDTOにセットする
            for (int i = 0; i < rows.Length; i++)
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
                        if (rows[i].Table.Columns.Contains(columnNm) && !(rows[i][columnNm] is DBNull))
                        {
                            SetValue(dto, p, columnNm, rows[i][columnNm]);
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
        private static void SetValue<T>(T dto, PropertyInfo p, string columnNm, object val)
        {
            Type info = p.PropertyType;
            if (info.IsGenericType)
            {
                if (info.GetGenericTypeDefinition() == typeof(Nullable<>))
                {
                    info = Nullable.GetUnderlyingType(info);
                }
            }

            switch (info.FullName)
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
                case "System.Decimal":
                    decimal d;
                    p.SetValue(dto, Decimal.TryParse(val.ToString(), out d) ? Convert.ToDecimal(val.ToString()) : val);
                    break;
                case "System.DateTime":
                    DateTime dt;
                    p.SetValue(dto, DateTime.TryParse(val.ToString(), out dt) ? DateTime.Parse(val.ToString()) : val);
                    break;
                default:
                    p.SetValue(dto, val);
                    break;
            }
        }

        /// <summary>
        /// ペーパレスサーバ
        /// </summary>
        /// <returns></returns>
        public static String GetAppServerURL()
        {
            String serverURL =
                new StringBuilder(ConfigurationManager.AppSettings["AppServer.IP"])
                .Append(":")
                .Append(ConfigurationManager.AppSettings["AppServer.Port"]).ToString();
            return serverURL;
        }

        /// <summary>
        /// カルテサーバ
        /// </summary>
        /// <returns></returns>
        public static string GetKatreServerHost()
        {
            return ConfigurationManager.AppSettings["KarteServer.Host"];
        }
        #endregion

        #region 拡張メソッド

        /// <summary>
        /// DbCommand にパラメーターを追加する
        /// </summary>
        /// <param name="command">DbCommandインスタンス</param>
        /// <param name="parameterName">パラメーター名</param>
        /// <param name="value">パラメーター値</param>
        /// <returns>DbCommandオブジェクト</returns>
        public static DbParameter Add(this DbCommand command, string parameterName, object value)
        {
            DbParameter param = command.CreateParameter();
            param.ParameterName = parameterName;
            param.Value = value;
            command.Parameters.Add(param);
            return param;
        }

        /// <summary>
        /// SELECT にTRIMを追加する
        /// </summary>
        /// <param name="column">TRIM追加要な列</param>
        /// <returns>追加後の文字列</returns>
        public static string AddTrim(string column)
        {
            return "LTRIM(RTRIM(TRIM(" + column + "), '　'), '　')";
        }

        /// <summary>
        /// 現在ロケを取得する
        /// </summary>
        /// <param name="inZone">ゾーン</param>
        /// <param name="inLane">レーン</param>
        /// <returns>現在ロケ</returns>
        public static string GetLocation(string inZone, string inLane)
        {
            // 戻り値を格納
            string ret = String.Empty;

            // ゾーン
            string zone = String.IsNullOrEmpty(inZone) ? inZone : inZone.Trim();

            if (!String.IsNullOrEmpty(zone))
            {
                // レーン番号
                string lane = string.Empty;
                Int16 intLane;
                if (Int16.TryParse(inLane, out intLane))
                {
                    lane = intLane.ToString();
                }

                // ゾーンとレーン番号より、現在ロケを編集する。
                switch (zone)
                {
                    case "A":
                        ret = "A" + lane;
                        break;
                    case "B":
                        ret = "B" + lane;
                        break;
                    case "C":
                        ret = "C" + lane;
                        break;
                    case "D":
                        ret = "D" + lane;
                        break;
                    case "Z":
                        ret = "Z" + lane;
                        break;
                    case "0":
                        ret = "S" + lane;
                        break;
                    case "1":
                        ret = "検" + lane;
                        break;
                    case "2":
                        ret = "洗" + lane;
                        break;
                }
            }

            return ret;
        }

        #endregion
    }
}
