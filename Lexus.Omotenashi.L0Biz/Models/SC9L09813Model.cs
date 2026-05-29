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
    public class SC9L09813Model : BaseModel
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
        /// データ更新日時(排他制御用)
        /// </summary>
        public string LastUpdate { get; set; }

        /// <summary>
        /// エリア情報
        /// </summary>
        public List<SC9L09813ModelArea> Areas;

        /// <summary>
        /// フロア情報
        /// </summary>
        public List<SC9L09813ModelFloor> Floors;
    }

    /// <summary>
    /// エリア情報
    /// </summary>
    public class SC9L09813ModelArea : BaseModel
    {
        /// <summary>
        /// 店内エリアコード
        /// </summary>
        public string cdTArea { get; set; }

        /// <summary>
        /// 店内エリア名（PCモニタ）
        /// </summary>
        public string mjTaname { get; set; }

        /// <summary>
        /// 店内エリア名（AppleWatch）
        /// </summary>
        public string mjTanamea { get; set; }

        /// <summary>
        /// 店内エリア名カナ（読み上げ文言）
        /// </summary>
        public string knTaname { get; set; }

        /// <summary>
        /// 店内エリア区分
        /// </summary>
        public string kbTArea { get; set; }

        /// <summary>
        /// フロアコード
        /// </summary>
        public string cdTFloor { get; set; }

        /// <summary>
        /// 最大収容組数表示区分
        /// </summary>
        public string kbDispcapa { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        public string nuDispordr { get; set; }

        /// <summary>
        /// 受付行先表示順
        /// </summary>
        public string noRecpdest { get; set; }

        /// <summary>
        /// 受付アンドン表示順
        /// </summary>
        public string noRandon { get; set; }

        /// <summary>
        /// 呈茶アラート表示区分
        /// </summary>
        public string kbTeicyaalert { get; set; }

        /// <summary>
        /// 呈茶同一エリア区分
        /// </summary>
        public string kbTeicyaarea { get; set; }

        /// <summary>
        /// フロア区分
        /// </summary>
        public string kbTFloor { get; set; }

        /// <summary>
        /// 移動先エリアコードセットフラグ
        /// </summary>
        public string flgDstnArea { get; set; }

        /// <summary>
        /// データ更新日時
        /// </summary>
        public DateTime dtKosin { get; set; }
    }

    /// <summary>
    /// フロア情報
    /// </summary>
    public class SC9L09813ModelFloor : BaseModel
    {
        /// <summary>
        /// フロアコード
        /// </summary>
        public string cdTFloor { get; set; }

        /// <summary>
        /// フロア区分
        /// </summary>
        public string kbTFloor { get; set; }

        /// <summary>
        /// フロア名(AW)
        /// </summary>
        public string mjTFloora { get; set; }
    }
}
