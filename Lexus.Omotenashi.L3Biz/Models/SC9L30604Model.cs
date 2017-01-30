using System.Runtime.Serialization;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3DbAccess.DTO;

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

        /// <summary>
        /// 回送応対ステータス
        /// </summary>
        public string kaisoStatus { get; set; }

        public void setParameter(SC9L30604_DTO dto){

            // 車両・顧客
            this.vclName = dto.vclName;                    // 車名
            this.vclColor = dto.vclColor;                  // 車色
            this.noPlate  =  dto.vclRikusim + "  " +  dto.vclNoSyasyu + "  " +  dto.vclGyoutai + "  " +  dto.vclNoSeiri; // ナンバープレート
            //this.cstmrName =

            // 来店情報
            this.dtHikiwatashi = dto.ddUmodori;            // 引渡し予定日
            if (dto.ddUmodori.Length >= 8)
                this.dtHikiwatashi = this.dtHikiwatashi.Substring(4, 2) + "/" + this.dtHikiwatashi.Substring(6, 2);

            this.tmHikiwatashi = dto.tmUmodori;            // 引渡し予定時間
            if (dto.ddUmodori.Length >= 4)
                this.tmHikiwatashi = this.tmHikiwatashi.Substring(0, 2) + ":" + this.tmHikiwatashi.Substring(2, 2);

            // 回送情報
            this.orgParkAreaCd = dto.cdOrgParkingArea;  　 // 回送元駐車場コード
            this.orgParkAreaName = dto.mjOrgParkingArea;   // 回送元駐車場名称
            this.dstParkAreaCd = dto.cdDstParkingArea; 　  // 回送先駐車場コード
            this.dstParkAreaName = dto.mjDstParkingArea;   // 回送先駐車場名称
            this.dtInstraction = dto.dtKaisoSiji;          // 回送指示時間
            this.cdAnsSyain = dto.cdKSyain;                // 回送応対社員コード
            this.ansSyainName = dto.kjSyainMei;            // 回送応対社員名
            this.kaisoStatus = dto.kbKaisoSt;              // 回送ステータス区分
            this.flgAnsSyain = "0";                        // チェックアイコン非表示表示
            if (string.IsNullOrEmpty(this.cdAnsSyain) == false)
                this.flgAnsSyain = "1";                    // チェックアイコン表示
        }
    }
    #endregion
}
