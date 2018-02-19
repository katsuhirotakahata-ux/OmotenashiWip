using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// スタッフ行動設定画面モデル
    /// </summary>
    public class SC9L09803Model
    {
        /// <summary>
        /// スタッフ行動マスタリスト
        /// </summary>
        public L09803_ActionData ActionData { get; set; }
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L09803Model()
        {
            ActionData = null;
            errMsg = new Dictionary<string,string>{};
        }

        /// <summary>
        /// エラーメッセージ(ローカル用)
        /// </summary>
        public Dictionary<string, string> errMsg { get; set; }
    }



    /// <summary>
    /// スタッフ行動設定マスタリスト
    /// </summary>
    public class L09803_ActionData
    {
        /// <summary>
        /// スタッフ行動設定マスタリスト
        /// </summary>
        public L09803_Action[] ActionList { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public void SetRepository(List<SC9L09803DTO> list)
        {
            List<L09803_Action> wData = new List<L09803_Action>(0);
            if (list != null && list.Count > 0)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    L09803_Action data = new L09803_Action();
                    data.kbAction = list[i].KbAction;
                    data.mjAction = list[i].MjAction;
                    data.kbColor = list[i].KbColor;
                    data.noOrder = list[i].NoOrder;
                    data.kbDetail2 = list[i].KbDetail2;
                    wData.Add(data);
                }
            }
            ActionList = wData.ToArray();
        }
    }
    
    /// <summary>
    /// スタッフ行動マスタリスト
    /// </summary>
    public class L09803_Action
    {
        /// <summary>
        /// 行動区分
        /// </summary>
        [Column("KB_ACTION")]
        public string kbAction { get; set; }

        /// <summary>
        /// 行動名称
        /// </summary>
        [Column("MJ_ACTION")]
        public string mjAction { get; set; }

        /// <summary>
        /// 色区分
        /// </summary>
        [Column("KB_COLOR")]
        public string kbColor { get; set; }

        /// <summary>
        /// 表示順番
        /// </summary>
        [Column("NO_ORDER")]
        public int noOrder { get; set; }

        /// <summary>
        /// 詳細項目2 - 時間設定不可区分
        /// </summary>
        [Column("KB_DETAIL2")]
        public string kbDetail2 { get; set; }
    }


    /// <summary>
    /// マスタ登録時のパラメータ
    /// </summary>
    [System.Runtime.Serialization.DataContract]
    public class L09803_REGIST_ACTION
    {
        /// <summary>
        /// 行動区分
        /// </summary>
        [System.Runtime.Serialization.DataMember()]
        public string actionCode { get; set; }

        /// <summary>
        /// 行動名称
        /// </summary>
        [System.Runtime.Serialization.DataMember()]
        public string actionName { get; set; }

        /// <summary>
        /// 色区分
        /// </summary>
        [System.Runtime.Serialization.DataMember()]
        public string colorCode { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [System.Runtime.Serialization.DataMember()]
        public int dispNo { get; set; }

        /// <summary>
        /// 詳細項目2
        /// </summary>
        [System.Runtime.Serialization.DataMember()]
        public string detail2Enable { get; set; }
    }
}
