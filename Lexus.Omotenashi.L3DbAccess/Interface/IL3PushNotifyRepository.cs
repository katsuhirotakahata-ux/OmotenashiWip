using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

    #region シーケンス情報取得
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
        /// SC名称を取得する
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        string GetSCName(decimal rttId);
    }
    #endregion
}
