using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1Biz.Models
{
    public class GraphModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public GraphModel()
        {
            Items = new List<GraphItemModel>();
        }

        /// <summary>
        /// サービスのCSSクラス名
        /// </summary>
        private const string CLASS_SERVICE = "graph-service";

        /// <summary>
        /// 洗車のCSSクラス名
        /// </summary>
        private const string CLASS_SENSYA = "graph-sensya";

        /// <summary>
        /// 商談のCSSクラス名
        /// </summary>
        private const string CLASS_SYODAN = "graph-syodan";

        /// <summary>
        /// その他のCSSクラス名
        /// </summary>
        private const string CLASS_SONOTA = "graph-sonota";

        /// <summary>
        /// 年月日
        /// </summary>
        public string Date { get; set; }

        /// <summary>
        /// パラメータ用　年月日
        /// </summary>
        public string DateParam { get; set; }

        /// <summary>
        /// グラフの時間別件数
        /// </summary>
        public List<GraphItemModel> Items { get; set; }

        /// <summary>
        /// 指定された時刻・件数位置のクラス名を取得します。
        /// </summary>
        /// <param name="time"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public string GetItemClass(int time, int count)
        {
            return GetClass(Items[time], count);
        }

        /// <summary>
        /// 時間外の指定された件数位置のクラス名を取得します。
        /// </summary>
        /// <param name="count"></param>
        /// <returns></returns>
        public string GetOtherClass(int count)
        {
            return GetClass(Items[Items.Count - 1], count);
        }

        /// <summary>
        /// 指定された時刻・件数位置のクラス名を取得します。
        /// </summary>
        /// <param name="item"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        private string GetClass(GraphItemModel item, int count)
        {
            count -= item.SonotaCount;
            if (count <= 0)
            {
                return CLASS_SONOTA;
            }

            count -= item.SyodanCount;
            if (count <= 0)
            {
                return CLASS_SYODAN;
            }

            count -= item.SensyaCount;
            if (count <= 0)
            {
                return CLASS_SENSYA;
            }

            count -= item.ServiceCount;
            if (count <= 0)
            {
                return CLASS_SERVICE;
            }

            return string.Empty;
        }
    }
}
