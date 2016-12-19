using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// 店内利用状況詳細 モデル
    /// </summary>
    public class SC9L30328Model
    {
        #region 変数

        /// <summary>
        /// 処理結果
        /// </summary>
        public int Result { get; set; }

        /// <summary>
        /// 店内エリアコード
        /// </summary>
        public string CdTarea { get; set; }

        /// <summary>
        /// 店内エリア名
        /// </summary>
        public string MjTaname { get; set; }

        /// <summary>
        /// 満席フラグ
        /// </summary>
        public int FullFlg { get; set; }

        /// <summary>
        /// 空きテーブル総数
        /// </summary>
        public int TotalEmptyTable { get; set; }

        /// <summary>
        /// 利用中テーブル情報
        /// </summary>
        public UsedTableAreaData[] TableData { get; set; }

        /// <summary>
        /// 空きテーブルクラスのパラメータを設定
        /// </summary>
        public void SetTableCapacityParameter(TenpoAreaModel.TableCapacity tc)
        {
            if (tc != null && 
                tc.AreaData != null &&
                tc.AreaData[0] != null && 
                tc.AreaData.Length > 0)
            {
                CdTarea = tc.AreaData[0].Cd;
                MjTaname = tc.AreaData[0].Name;
                FullFlg = tc.AreaData[0].FullFlg;
                TotalEmptyTable = 0;
                List<UsedTableAreaData> dataList = new List<UsedTableAreaData>();
                foreach (var t in tc.AreaData[0].TableData)
                {
                    UsedTableAreaData data = new UsedTableAreaData();
                    data.Seat = t.Steat;
                    data.UsingTable = t.UsingTable;
                    data.EmptyTable = t.EmptyTable;
                    dataList.Add(data);
                    TotalEmptyTable += t.EmptyTable;
                }
                TableData = dataList.ToArray();
            }
        }

        /// <summary>
        /// 空きエリアクラスのパラメータを設定
        /// </summary>
        public void SetAreaCapacityParameter(TenpoAreaModel.AreaCapacity ac, int seat)
        {
            if (ac != null &&
                ac.FreeAreaData != null &&
                ac.FreeAreaData[0] != null &&
                ac.FreeAreaData.Length > 0)
            {
                CdTarea = ac.FreeAreaData[0].Cd;
                MjTaname = ac.FreeAreaData[0].Name;
                FullFlg = ac.FreeAreaData[0].FullFlg;
                List<UsedTableAreaData> dataList = new List<UsedTableAreaData>();
                UsedTableAreaData data = new UsedTableAreaData();
                data.Seat = seat;
                data.UsingTable = ac.FreeAreaData[0].UsingTable;
                data.EmptyTable = ac.FreeAreaData[0].EmptyTable;
                TotalEmptyTable = ac.FreeAreaData[0].EmptyTable;
                dataList.Add(data);
                TableData = dataList.ToArray();
            }
        }

        #endregion
    }

    public class UsedTableAreaData
    {
        /// <summary>
        /// 人掛数
        /// </summary>
        public int Seat { get; set; }

        /// <summary>
        /// 使用中テーブル数
        /// </summary>
        public int UsingTable { get; set; }

        /// <summary>
        /// 空きテーブル数
        /// </summary>
        public int EmptyTable { get; set; }
    }
}
