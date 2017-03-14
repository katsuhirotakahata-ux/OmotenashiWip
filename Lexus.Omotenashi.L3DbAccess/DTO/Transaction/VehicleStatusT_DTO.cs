using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO
{
    /// <summary>
    /// 車両ステータステーブル(TVWL306T)
    /// </summary>
    public class VehicleStatusT_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：会社コード</summary>
        public const string CD_KAISYA = "CD_KAISYA";

        /// <summary>カラム名：車両</summary>
        public const string CD_VCL = "CD_VCL";

        /// <summary>カラム名：店舗コード</summary>
        public const string CD_TENPO = "CD_TENPO";

        /// <summary>カラム名：来店通知ID</summary>
        public const string CD_RTT = "CD_RTT";

        /// <summary>カラム名：駐車エリアコード</summary>
        public const string CD_PAREA = "CD_PAREA";

        /// <summary>カラム名：作業ステータスコード</summary>
        public const string CD_STTSWORK = "CD_STTSWORK";

        /// <summary>カラム名：回送ステータス区分</summary>
        public const string KB_KAISOST = "KB_KAISOST";

        /// <summary>カラム名：納車日</summary>
        public const string DT_DELIVERY = "DT_DELIVERY";

        /// <summary>カラム名：回送指示日時</summary>
        public const string DT_KSIJI = "DT_KSIJI";

        /// <summary>カラム名：回送元駐車エリアコード</summary>
        public const string CD_ORGPAREA = "CD_ORGPAREA";

        /// <summary>カラム名：回送先駐車エリアコード</summary>
        public const string CD_DSTPAREA = "CD_DSTPAREA";

        /// <summary>カラム名：回送応対社員コード</summary>
        public const string CD_KASYAIN = "CD_KASYAIN";

        /// <summary>カラム名：洗車場最終入場日時</summary>
        public const string DT_LASTWASH = "DT_LASTWASH";

        /// <summary>カラム名：サービス作業終了日時</summary>
        public const string DT_SERVCEND = "DT_SERVCEND";

        /// <summary>カラム名：SMB関連区分</summary>
        public const string KB_SMBLINK = "KB_SMBLINK";
        #endregion

        #region コンストラクタ
        public VehicleStatusT_DTO(string funcId, string user)
            : base("TVWL306T", funcId, user)
        { 
        }
        #endregion

        #region 列プロパティ定義
        /// <summary>
        /// 会社コード
        /// </summary>
        [PrimaryKey]
        [Column(CD_KAISYA)]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [PrimaryKey]
        [Column(CD_VCL)]
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column(CD_TENPO)]
        public string CdTenpo { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column(CD_RTT)]
        public decimal CdRtt { get; set; }

        /// <summary>
        /// 駐車エリアコード
        /// </summary>
        [Column(CD_PAREA)]
        public string CdPArea { get; set; }

        /// <summary>
        /// 作業ステータスコード
        /// </summary>
        [Column(CD_STTSWORK)]
        public string CdSttsWork { get; set; }

        /// <summary>
        /// 回送ステータス区分
        /// </summary>
        [Column(KB_KAISOST)]
        public string KbKaisoSt { get; set; }

        /// <summary>
        /// 納車日
        /// </summary>
        [Column(DT_DELIVERY)]
        public string DtDelivery { get; set; }

        /// <summary>
        /// 回送指示日時
        /// </summary>
        [Column(DT_KSIJI)]
        public DateTime DtKsiji { get; set; }

        /// <summary>
        /// 回送元駐車エリアコード
        /// </summary>
        [Column(CD_ORGPAREA)]
        public string CdOrgPArea { get; set; }

        /// <summary>
        /// 回送先駐車エリアコード
        /// </summary>
        [Column(CD_DSTPAREA)]
        public string CdDstPArea { get; set; }

        /// <summary>
        /// 回送応対社員コード
        /// </summary>
        [Column(CD_KASYAIN)]
        public string CdKaSyain { get; set; }

        /// <summary>
        /// 洗車場最終入場日時
        /// </summary>
        [Column(DT_LASTWASH)]
        public DateTime DtLastwash { get; set; }

        /// <summary>
        /// サービス作業終了日時
        /// </summary>
        [Column(DT_SERVCEND)]
        public DateTime DtServcend { get; set; }

        /// <summary>
        /// SMB連携区分
        /// </summary>
        [Column(KB_SMBLINK)]
        public string KbSmbLink { get; set; }
        #endregion
    }
}
