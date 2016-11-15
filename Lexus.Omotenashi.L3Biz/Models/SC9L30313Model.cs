using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// 呈茶マスタ設定画面モデル
    /// </summary>
    public class SC9L30313Model
    {
        /// <summary>
        /// 処理結果
        /// </summary>
        public int Result { get; set; }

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
        }
    }

    /// <summary>
    /// 呈茶マスタリスト
    /// </summary>
    public class L30313_DrinkData
    {
        /// <summary>
        /// 処理結果
        /// </summary>
        public int Result { get; set; }
        /// <summary>
        /// 呈茶マスタ(編集)
        /// </summary>
        public L30313_Drink[] DrinkList { get; set; }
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
    //[System.Runtime.Serialization.DataContract]
    class L30313_REGIST_DRINK
    {
        /// <summary>
        /// ドリンクコード
        /// </summary>
       // [System.Runtime.Serialization.DataMember()]
        public string drinkCode { get; set; }

        /// <summary>
        /// ドリンク名
        /// </summary>
   //     [System.Runtime.Serialization.DataMember()]
        public string drinkName { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
     //   [System.Runtime.Serialization.DataMember()]
        public string dispNo { get; set; }

        /// <summary>
        /// 表示 or 非表示
        /// </summary>
     //   [System.Runtime.Serialization.DataMember()]
        public string dispEnable { get; set; }

        /// <summary>
        /// 削除フラグ
        /// </summary>
      //  [System.Runtime.Serialization.DataMember()]
        public string dispDelete { get; set; }

    }
}
