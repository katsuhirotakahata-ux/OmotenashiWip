using System.Runtime.Serialization;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3Biz.Models
{
    #region 回送車両情報

    /// <summary>
    /// 回送車両情報モデル
    /// </summary>
    public class SC9L30604Model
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
        /// 車両ID
        /// </summary>
        public decimal idVehicle { get; set; }

        /// <summary>
        /// 車名
        /// </summary>
        public string vclName { get; set; }

        /// <summary>
        /// 車色
        /// </summary>
        public string vclColor { get; set; }

        /// <summary>
        /// ナンバープレート
        /// </summary>
        public string noPlate { get; set; }

        /// <summary>
        /// お客様名称
        /// </summary>
        public string cstmrName { get; set; }

        /// <summary>
        /// 回送元駐車場エリアコード
        /// </summary>
        public string orgParkAreaCd { get; set; }
        /// <summary>
        /// 回送元駐車場エリアコード
        /// </summary>
        public string orgParkAreaName { get; set; }

        /// <summary>
        /// 回送先駐車場エリアコード
        /// </summary>
        public string dstParkAreaCd { get; set; }
        /// <summary>
        /// 回送先駐車場エリアコード
        /// </summary>
        public string dstParkAreaName { get; set; }

        /// <summary>
        /// 引渡し予定日
        /// </summary>
        public string dtHikiwatashi { get; set; }

        /// <summary>
        /// 引渡し予定時刻
        /// </summary>
        public string tmHikiwatashi { get; set; }

        /// <summary>
        /// 指示日時
        /// </summary>
        public string dtInstraction { get; set; }

        /// <summary>
        /// 回送社員コード
        /// </summary>
        public string cdAnsSyain { get; set; }

        /// <summary>
        /// 回送社員
        /// </summary>
        public string ansSyainName { get; set; }

        /// <summary>
        /// 回送社員ありフラグ
        /// </summary>
        public string flgAnsSyain { get; set; }
    }
    #endregion
}
