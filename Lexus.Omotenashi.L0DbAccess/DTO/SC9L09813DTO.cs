using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class SC9L09813DTO
    {
    }

    /// <summary>
    /// エリア情報(画面表示用)
    /// </summary>
    public class SC9L09813DTO_AREA
    {
        /// <summary>
        /// 店内エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string cdTArea { get; set; }
        
        /// <summary>
        /// 店内エリア名（PCモニタ）
        /// </summary>
        [Column("MJ_TANAME")]
        public string mjTaname  { get; set; }

        /// <summary>
        /// 店内エリア名（AppleWatch）
        /// </summary>
        [Column("MJ_TANAMEA")]
        public string mjTanamea  { get; set; }

        /// <summary>
        /// 店内エリア名カナ（読み上げ文言）
        /// </summary>
        [Column("KN_TANAME")]
        public string knTaname { get; set; }

        /// <summary>
        /// 店内エリア区分
        /// </summary>
        [Column("KB_TAREA")]
        public string kbTArea { get; set; }

        /// <summary>
        /// フロアコード
        /// </summary>
        [Column("CD_TFLOOR")]
        public string cdTFloor { get; set; }

        /// <summary>
        /// 最大収容組数表示区分
        /// </summary>
        [Column("KB_DISPCAPA")]
        public string kbDispcapa { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column("NU_DISPORDR")]
        public string nuDispordr { get; set; }

        /// <summary>
        /// 受付行先表示順
        /// </summary>
        [Column("NO_RECPDEST")]
        public string noRecpdest { get; set; }

        /// <summary>
        /// 受付アンドン表示順
        /// </summary>
        [Column("NO_RANDON")]
        public string noRandon { get; set; }

        /// <summary>
        /// 呈茶アラート表示区分
        /// </summary>
        [Column("KB_TEICYAALERT")]
        public string kbTeicyaalert { get; set; }

        /// <summary>
        /// 呈茶同一エリア区分
        /// </summary>
        [Column("KB_TEICYAAREA")]
        public string kbTeicyaarea { get; set; }
        
        /// <summary>
        /// フロア区分
        /// </summary>
        [Column("KB_TFLOOR")]
        public string kbTFloor { get; set; }

        /// <summary>
        /// 移動先エリアコードセットフラグ
        /// </summary>
        [Column("FLG_DSTN_AREA")]
        public string flgDstnArea { get; set; }

        /// <summary>
        /// データ更新日時
        /// </summary>
        [Column("DT_KOSIN")]
        public DateTime dtKosin { get; set; }
    }

    /// <summary>
    /// フロア情報
    /// </summary>
    public class SC9L09813DTO_FLOOR
    {
        /// <summary>
        /// フロアコード
        /// </summary>
        [Column("CD_TFLOOR")]
        public string cdTFloor { get; set; }

        /// <summary>
        /// フロア区分
        /// </summary>
        [Column("KB_TFLOOR")]
        public string kbTFloor { get; set; }

        /// <summary>
        /// フロア名(AW)
        /// </summary>
        [Column("MJ_TFLOORA")]
        public string mjTFloora { get; set; }
    }

    /// <summary>
    /// TVWL301M 店内エリアマスタ
    /// </summary>
    public class SC9L09813DTO_TVWL301M
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string cdKaisya { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_TENPO")]
        public string cdTenpo { get; set; }

        /// <summary>
        /// 店内エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string cdTArea { get; set; }

        /// <summary>
        /// 店内エリア名（PCモニタ）
        /// </summary>
        [Column("MJ_TANAME")]
        public string mjTaname { get; set; }

        /// <summary>
        /// 店内エリア名（AppleWatch）
        /// </summary>
        [Column("MJ_TANAMEA")]
        public string mjTanamea { get; set; }

        /// <summary>
        /// 店内エリア名カナ（読み上げ文言）
        /// </summary>
        [Column("KN_TANAME")]
        public string knTaname { get; set; }

        /// <summary>
        /// 店内エリア区分
        /// </summary>
        [Column("KB_TAREA")]
        public string kbTArea { get; set; }

        /// <summary>
        /// フロアコード
        /// </summary>
        [Column("CD_TFLOOR")]
        public string cdTFloor { get; set; }

        /// <summary>
        /// 受付行先表示フラグ
        /// </summary>
        [Column("FL_RECPDEST")]
        public string flRecpdest { get; set; }

        /// <summary>
        /// 受付行先表示順
        /// </summary>
        [Column("NO_RECPDEST")]
        public string noRecpdest { get; set; }

        /// <summary>
        /// 受付アンドン表示フラグ
        /// </summary>
        [Column("FL_RANDON")]
        public string flRandon { get; set; }

        /// <summary>
        /// 受付アンドン表示順
        /// </summary>
        [Column("NO_RANDON")]
        public string noRandon { get; set; }

        /// <summary>
        /// 最大収容組数表示区分
        /// </summary>
        [Column("KB_DISPCAPA")]
        public string kbDispcapa { get; set; }

        /// <summary>
        /// 満席フラグ
        /// </summary>
        [Column("KB_MANSEKI")]
        public string kbManseki { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column("NU_DISPORDR")]
        public string nuDispordr { get; set; }

        /// <summary>
        /// AppleWatch表示順
        /// </summary>
        [Column("NU_DSPORDRA")]
        public string nuDspordra { get; set; }

        /// <summary>
        /// 呈茶アラート表示区分
        /// </summary>
        [Column("KB_TEICYAALERT")]
        public string kbTeicyaalert { get; set; }

        /// <summary>
        /// 呈茶同一エリア区分
        /// </summary>
        [Column("KB_TEICYAAREA")]
        public string kbTeicyaarea { get; set; }
    }
}
