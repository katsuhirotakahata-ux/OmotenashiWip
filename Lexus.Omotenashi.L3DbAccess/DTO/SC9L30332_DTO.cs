using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO.SC9L30332
{
    /// <summary>
    /// 統合管理画面
    /// </summary>
    public class SC9L30332_DTO
    {
    }

    /// <summary>
    /// レイアウトDTO
    /// </summary>
    public class LAYOUT_DTO 
    {
        /// <summary>
        /// 設定No
        /// </summary>
        [Column("SETNO")]
        public int setNo { get; set; }

        /// <summary>
        /// フロアコード
        /// </summary>
        [Column("CD_TFLOOR")]
        public string cdTFloor { get; set; }
    }

    /// <summary>
    /// フロア情報DTO
    /// </summary>
    public class TFLOOR_DTO
    {
        /// <summary>
        /// フロアコード
        /// </summary>
        [Column("CD_TFLOOR")]
        public string cdTFloor { get; set; }

        /// <summary>
        /// フロア名称
        /// </summary>
        [Column("MJ_TFLOOR")]
        public string mjTFloor { get; set; }

        /// <summary>
        /// フロア区分
        /// </summary>
        [Column("KB_TFLOOR")]
        public string kbTFloor { get; set; }

        /// <summary>
        /// フロア管理区分
        /// </summary>
        [Column("KB_MGRTFLOOR")]
        public string kbMgrTFloor { get; set; }

        /// <summary>
        /// 移動先店内エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string cdTArea { get; set; }
        
    }

    /// <summary>
    /// エリア情報DTO
    /// </summary>
    public class TAREA_DTO
    {
        /// <summary>
        /// フロアコード
        /// </summary>
        [Column("CD_TFLOOR")]
        public string cdTFloor { get; set; }

        /// <summary>
        /// エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string cdTArea { get; set; }

    }




}
