using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess.Common;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// 動作選択モデル
    /// </summary>
    public class SC9L30406Model
    {
        #region 変数

        /// <summary>
        /// 処理結果 0:キャンセル 1:移動指示 2:回送指示
        /// </summary>
        public int Result { get; set; }

        /// <summary>
        /// 来客通知ID
        /// </summary>
        public int CdRtt { get; set; }

        /// <summary>
        /// 回送指示区分 [1:回送指示登録]
        /// </summary>
        public string OperationKb { get; set; }

        /// <summary>
        /// コモンキー
        /// </summary>
        public CommonKey CKey { get; set; }

        /// <summary>
        /// 検索結果
        /// </summary>
        public SC9L30406SearchResult SearchResult { get; set; }

        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30406Model()
        {
            CKey = null;
            SearchResult = null;

            OperationKb = L3Constant.DB.KB_KSSIJI.SIJI_REGIST;
        }
        #endregion
    }


    /// <summary>
    /// 動作選択検索結果
    /// </summary>
    public class SC9L30406SearchResult
    {

        /// <summary>
        /// 登録ＮＯ陸支名称
        /// </summary>
        [Column("KJ_RIKUSIM")]
        public string KJ_RIKUSIM { get; set; }

        /// <summary>
        /// 登録ＮＯ車種区分
        /// </summary>
        [Column("KB_NOSYASYU")]
        public string KB_NOSYASYU { get; set; }

        /// <summary>
        /// 登録ＮＯ業態コード
        /// </summary>
        [Column("CD_NOGYOTAI")]
        public string CD_NOGYOTAI { get; set; }

        /// <summary>
        /// 登録ＮＯ整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NO_NOSEIRI { get; set; }

        /// <summary>
        /// お客様名カナ
        /// </summary>
        [Column("KN_MEIGIME")]
        public string KN_MEIGIME { get; set; }

        /// <summary>
        /// お客様名漢字
        /// </summary>
        [Column("KJ_MEIGIME")]
        public string KJ_MEIGIME { get; set; }

        /// <summary>
        /// ナンバー
        /// </summary>
        public string CAR_NUMBER
        {
            get
            {
                return KJ_RIKUSIM
                    + " " + KB_NOSYASYU
                    + " " + CD_NOGYOTAI
                    + " " + NO_NOSEIRI
                    ;
            }
        }

        /// <summary>
        /// 移動前駐車エリアCD
        /// </summary>
        public string CD_PREV_PARKINGAREA { get; set; }

        /// <summary>
        /// 移動前駐車エリア名
        /// </summary>
        [Column("PREV_PARKINGAREA")]
        public string PREV_PARKINGAREA { get; set; }

        /// <summary>
        /// 移動後駐車エリアCD
        /// </summary>
        public string CD_NEXT_PARKINGAREA { get; set; }

        /// <summary>
        /// 移動後駐車エリア名
        /// </summary>
        [Column("NEXT_PARKINGAREA")]
        public string NEXT_PARKINGAREA { get; set; }


    }
}
