using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// SC9L09816_来店目的(SMB)表示画面モデル
    /// </summary>
    public class SC9L09816Model
    {
        /// <summary>
        /// 処理結果コード
        /// </summary>
        public string ResultCode { get; set; }

        /// <summary>
        /// 来店目的(SMB)情報リスト
        /// </summary>
        public List<SC9L09816SmbRaitenMokuteki> SmbRaitenMokutekiList { get; set; }
    }

    /// <summary>
    /// 来店目的(SMB)情報モデル
    /// </summary>
    public class SC9L09816SmbRaitenMokuteki
    {
        /// <summary>
        /// サービスカテゴリコード
        /// </summary>
        public string CdSvkategr { get; set; }

        /// <summary>
        /// カテゴリ名称
        /// </summary>
        public string MjKategrme { get; set; }

        /// <summary>
        /// SMB商品番号
        /// </summary>
        public string NoSyohin { get; set; }

        /// <summary>
        /// SMB商品名
        /// </summary>
        public string KjSyohinm { get; set; }

        /// <summary>
        /// 定点整備コード
        /// </summary>
        public string CdTeitensb { get; set; }

        /// <summary>
        /// DUO区分
        /// </summary>
        public string KbDuo { get; set; }

        /// <summary>
        /// 整備名称
        /// </summary>
        public string KjSeibimei { get; set; }

        /// <summary>
        /// 通知用来店目的名称(PCモニタ)
        /// </summary>
        public string MjMokuP { get; set; }

        /// <summary>
        /// 通知用来店目的名称(AppleWatch)
        /// </summary>
        public string MJMokuA { get; set; }
    }
}
