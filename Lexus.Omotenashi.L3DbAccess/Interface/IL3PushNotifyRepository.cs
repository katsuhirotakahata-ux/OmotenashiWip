using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Common
{
    /// <summary>
    /// お見送り表示用情報
    /// </summary>
    public class SendOffInfo_DTO
    {
        /// <summary>
        /// お客様名
        /// </summary>
        public string okyakuMei { get; set; }
        /// <summary>
        /// お客様姓
        /// </summary>
        public string okyakuSei { get; set; }
        /// <summary>
        /// 使用者名
        /// </summary>
        public string siyoMei { get; set; }
        /// <summary>
        /// 使用者姓
        /// </summary>
        public string siyoSei { get; set; }
        /// <summary>
        /// 目的
        /// </summary>
        public string Purpose { get; set; }
        /// <summary>
        /// 車色
        /// </summary>
        public string Color { get; set; }
        /// <summary>
        /// 車名
        /// </summary>
        public string CarName { get; set; }
        /// <summary>
        /// 整理番号
        /// </summary>
        public string Number { get; set; }
        /// <summary>
        /// 写真URL
        /// </summary>
        public string ImageUrl { get; set; }
        /// <summary>
        /// 留意事項
        /// </summary>
        public string Note { get; set; }
    }

    /// <summary>
    /// 回送車両情報
    /// </summary>
    public class KaisoInfo_DTO
    {
        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal VclId { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal CdRtt { get; set; }
        /// <summary>
        /// 回送指示時間
        /// </summary>
        [Column("DT_KSIJI")]
        public DateTime OrderDate { get; set; }

        /// <summary>
        /// 陸支名称
        /// </summary>
        [Column("KJ_RIKUSIM")]
        public string RikusiName { get; set; }

        /// <summary>
        /// 登録No
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoSeiri { get; set; }

        /// <summary>
        /// 車名
        /// </summary>
        [Column("MJ_SYAMEI")]
        public string VehicleName { get; set; }

        /// <summary>
        /// 車色
        /// </summary>
        [Column("MJ_COLOR")]
        public string VehicleColor { get; set; }

        /// <summary>
        /// 車両位置
        /// </summary>
        [Column("ORG_PA_NAME")]
        public string PrevArea { get; set; }

        /// <summary>
        /// 回送先
        /// </summary>
        [Column("DST_PA_NAME")]
        public string DestArea { get; set; }

        /// <summary>
        /// 留意事項
        /// </summary>
        [Column("MJ_RYUUI")]
        public string Note { get; set; }
    }

    #region 情報取得
    public interface IL3PushNotifyRepository
    {
        /// <summary>
        /// ゲートカメラコードを取得する
        /// </summary>
        /// <param name="rttID"></param>
        /// <returns></returns>
        string GetGateCameraCode(decimal rttID);
        /// <summary>
        /// お見送り顧客情報取得
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="cstmrId"></param>
        /// <returns></returns>
        SendOffInfo_DTO GetSendOffCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId, decimal noChip, decimal cstmrId);
        /// <summary>
        /// チップの区分を取得
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="cstmrId"></param>
        /// <returns></returns>
        string GetChipType(string kaisyaCd, string tenpoCd, decimal rttId, decimal cstmrId);
        /// <summary>
        /// 来店単位の在店客数を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        decimal CountCustomer(string kaisyaCd, string tenpoCd, decimal rttId);
        /// <summary>
        /// 回送通知情報を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="vclId"></param>
        /// <returns></returns>
        KaisoInfo_DTO GetKaisoInfo(string kaisyaCd, string tenpoCd, decimal vclId);
    }
    #endregion
}
