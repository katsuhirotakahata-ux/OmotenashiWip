using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30313;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// 呈茶マスタ設定画面モデル
    /// </summary>
    public class SC9L30313Model
    {

        /// <summary>
        /// 呈茶マスタ(DB内)
        /// </summary>
        public L30313_DrinkData DrinkData { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30313Model()
        {
            DrinkData = null;
            errMsg = new Dictionary<string,string>{};
        }

        /// <summary>
        /// エラーメッセージ(ローカル用)
        /// </summary>
        public Dictionary<string, string> errMsg { get; set; }
    }

    /// <summary>
    /// 呈茶マスタリスト
    /// </summary>
    public class L30313_DrinkData
    {
        /// <summary>
        /// 呈茶マスタ(編集)
        /// </summary>
        public L30313_Drink[] DrinkList { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public void SetRepository(List<SC9L30313_DTO> list)
        {
            List<L30313_Drink> wData = new List<L30313_Drink>(0);
            if (list != null && list.Count > 0)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    L30313_Drink data = new L30313_Drink();
                    data.cdDrink = list[i].cdDrink;
                    data.dispOrder = list[i].dispOrder;
                    data.drinkName = list[i].drinkName;
                    data.drinkNameAW = list[i].drinkNameAW;
                    data.isDelete = list[i].isDelete;
                    data.kbDisp = list[i].kbDisp;
                    wData.Add(data);
                }
            }
            DrinkList = wData.ToArray();
        }

    }

    /// <summary>
    /// 呈茶マスタリスト
    /// </summary>
    public class L30313_Drink
    {
        /// <summary>
        /// ドリンクID
        /// </summary>
        [Column("CD_DRINK")]
        public string cdDrink { get; set; }

        /// <summary>
        /// ドリンク名称
        /// </summary>
        [Column("MJ_DNAME")]
        public string drinkName { get; set; }

        /// <summary>
        /// ドリンク名称(アップルウォッチ用)
        /// </summary>
        [Column("MJ_DNAMEA")]
        public string drinkNameAW { get; set; }

        /// <summary>
        /// 表示順番
        /// </summary>
        [Column("NU_DISPORDR")]
        public string dispOrder { get; set; }

        /// <summary>
        /// 表示区分(1:表示、0:非表示)
        /// </summary>
        [Column("KB_DISP")]
        public string kbDisp { get; set; }

        /// <summary>
        /// 削除区分(1:削除、0:使用)
        /// </summary>
        [Column("KB_DELETE")]
        public string isDelete { get; set; }
    }

    /// <summary>
    /// マスタ登録時のパラメータ
    /// </summary>
    [System.Runtime.Serialization.DataContract]
    public class L30313_REGIST_DRINK
    {
        /// <summary>
        /// ドリンクコード
        /// </summary>
        [System.Runtime.Serialization.DataMember()]
        public string drinkCode { get; set; }

        /// <summary>
        /// ドリンク名
        /// </summary>
        [System.Runtime.Serialization.DataMember()]
        public string drinkName { get; set; }

        /// <summary>
        /// ドリンク名(アップルウォッチ)
        /// </summary>
        [System.Runtime.Serialization.DataMember()]
        public string drinkNameAW { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [System.Runtime.Serialization.DataMember()]
        public string dispNo { get; set; }

        /// <summary>
        /// 表示 or 非表示
        /// </summary>
        [System.Runtime.Serialization.DataMember()]
        public string dispEnable { get; set; }

        /// <summary>
        /// 削除フラグ
        /// </summary>
        [System.Runtime.Serialization.DataMember()]
        public string dispDelete { get; set; }
    }
}
