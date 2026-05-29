using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class SC9L09818Model : BaseModel
    {
        /// <summary>
        /// 処理結果コード
        /// </summary>
        public string ResultCode { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string cdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string cdTenpo { get; set; }

        /// <summary>
        /// 来店目的リスト
        /// </summary>
        public List<SC9L09818ModelMokuteki> Mokuteki;

        /// <summary>
        /// 来店目的マスタ(DB内)
        /// </summary>
        public L09818_MokutekiDate MokutekiDate { get; set; }

        /// <summary>
        /// 未入力エラーメッセージ
        /// </summary>
        public string inputErr { get; set; }

        /// <summary>
        /// 登録限界エラーメッセージ
        /// </summary>
        public string maxData { get; set; }

        /// <summary>
        /// 空白エラーメッセージ
        /// </summary>
        public string empty { get; set; }

        /// <summary>
        /// 登録エラーメッセージ
        /// </summary>
        public string err { get; set; }
    }

    /// <summary>
    /// 来店目的マスタリスト
    /// </summary>
    public class L09818_MokutekiDate
    {
        /// <summary>
        /// 来店目的マスタ(編集)
        /// </summary>
        public SC9L09818ModelMokuteki[] MokutekiList { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public void SetRepository(List<SC9L09818_DTO> list)
        {
            List<SC9L09818ModelMokuteki> wData = new List<SC9L09818ModelMokuteki>(0);
            if (list != null && list.Count > 0)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    SC9L09818ModelMokuteki data = new SC9L09818ModelMokuteki();
                    data.cdMokuteki = list[i].cdMokuteki;
                    data.dispOrder = list[i].dispOrder;
                    data.mjMokuteki = list[i].mjMokuteki;
                    data.knMokuteki = list[i].knMokuteki == null ? string.Empty : list[i].knMokuteki;
                    data.mjSiyo = list[i].mjSiyo;
                    data.kbMemo = list[i].kbMemo;
                    wData.Add(data);
                }
            }
            MokutekiList = wData.ToArray();
        }

    }

    /// <summary>
    /// 来店目的
    /// </summary>
    public class SC9L09818ModelMokuteki : BaseModel
    {

        /// <summary>
        /// 会社コード
        /// </summary>
        public string cdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string cdTenpo { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        public string cdMokuteki { get; set; }

        /// <summary>
        /// 来店目的分類
        /// </summary>
        public string kbMokuteki { get; set; }

        /// <summary>
        /// 来店目的名称
        /// </summary>
        public string mjMokuteki { get; set; }

        /// <summary>
        /// 来店目的名称カナ（読み上げ文言）
        /// </summary>
        public string knMokuteki { get; set; }

        /// <summary>
        /// リスト使用フラグ
        /// </summary>
        public string mjRsiyo { get; set; }

        /// <summary>
        /// リスト使用フラグ(ウォッチ用)
        /// </summary>
        public string mjWrsiyo { get; set; }

        /// <summary>
        /// 使用フラグ
        /// </summary>
        public string mjSiyo { get; set; }

        /// <summary>
        /// MJ_SRSIYO
        /// </summary>
        public string mjSrsiyo { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        public string dispOrder { get; set; }

        /// <summary>
        /// メモ区分(1:表示、0:非表示)
        /// </summary>
        public string kbMemo { get; set; }
    }
}