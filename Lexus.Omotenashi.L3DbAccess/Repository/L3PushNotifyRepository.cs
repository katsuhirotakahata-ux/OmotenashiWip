using System;
using System.Data;
using System.Data.Common;
using System.Data.OracleClient;
using System.Linq;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface.Common;
using Lexus.Omotenashi.L3DbAccess.Repository.Common;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IL3PushNotifyRepository _L3PushNotify = null;
        public IL3PushNotifyRepository L3PushNotify
        {
            get { return _L3PushNotify ?? (_L3PushNotify = new L3PushNotifyRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Common
{
    public class L3PushNotifyRepository : L3BaseRepository, IL3PushNotifyRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public L3PushNotifyRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// ゲートカメラコードを取得
        /// </summary>
        /// <param name="rttID"></param>
        /// <returns></returns>
        public string GetGateCameraCode(decimal rttID)
        {
            string ret = "";
            using (var cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 通知処理(GetGateCameraCode) 
                       SELECT CD_GCAMERA
                         FROM TVWL225T L225T
                        WHERE CD_RTT = :CD_RTT";

                cmd.Parameters.Add(new OracleParameter(":CD_RTT", rttID));

                var dt = new DataTable();
                this.Fill(dt, cmd);

                // ゲートカメラコードを取得する
                if (dt != null && dt.Rows.Count > 0) 
                {
                    ret = dt.Rows[0][0].ToString();
                }
            }
            return ret;
        }



        /// <summary>
        /// お見送り表示用顧客情報取得
        /// </summary>
        /// <param name="cstmrId"></param>
        /// <returns></returns>
        public SendOffInfo_DTO GetSendOffCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId, decimal cstmrId)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 顧客情報取得
                      SELECT
                        L010T.KN_OKYAKUME,
                        L010T.KN_OKYAKUSE,
                        L225T.KN_SIYOMEI,
                        L225T.KN_SIYOSEI,
                        L225T.NO_NOSEIRI,
                        L225T.MJ_SYASYU,
                        L225T.MJ_COLOR,
                        L103M.MJ_MOKUA,
                        L012T.MJ_RYUUI
                      FROM
                        TVWL010T L010T
                      LEFT JOIN
                        TVWL225T L225T
                      ON
                        L010T.CD_CSTMR = L225T.CD_CSTMR
                      LEFT JOIN
                        TVWL227T L227T
                      ON
                        L225T.CD_RTT = L227T.CD_RTT
                      LEFT JOIN
                        TVWL103M L103M
                      ON
                        L225T.MJ_UMOKUTEKI = L103M.MJ_MOKUP
                      LEFT JOIN
                        (SELECT
                           CD_CSTMR,
                           CD_KOTEI,
                           MJ_RYUUI
                         FROM
                           TVWL012T
                         WHERE
                           TVWL012T.CD_KOTEI = :kotei) L012T
                      ON
                        L010T.CD_CSTMR = L012T.CD_CSTMR
                      WHERE
                             L010T.CD_KAISYA = :kaisyaCd
                        AND (L225T.CD_TENPO  = :tenpoCd OR L225T.CD_TENPO IS NULL)
                        AND (L225T.CD_RTT    = :rttId   OR L225T.CD_RTT IS NULL)
                        AND  L010T.CD_CSTMR  = :cstmrCd";
                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":rttId", rttId));
                cmd.Parameters.Add(new OracleParameter(":cstmrCd", cstmrId));
                cmd.Parameters.Add(new OracleParameter(":kotei", L0Constant.TVWL012TConst.CD_KOTEI.HIKIWATASHI));

                var dt = new DataTable();
                Fill(dt, cmd);
                var result = new SendOffInfo_DTO();

                if (dt.Rows.Count > 0)
                {
                    result.okyakuMei = dt.Rows[0]["KN_OKYAKUME"].ToString();
                    result.okyakuSei = dt.Rows[0]["KN_OKYAKUSE"].ToString();
                    result.siyoMei = dt.Rows[0]["KN_SIYOMEI"].ToString();
                    result.siyoSei = dt.Rows[0]["KN_SIYOSEI"].ToString();
                    result.Number = dt.Rows[0]["NO_NOSEIRI"].ToString();
                    result.CarName = dt.Rows[0]["MJ_SYASYU"].ToString();
                    result.Color = dt.Rows[0]["MJ_COLOR"].ToString();
                    result.Purpose = dt.Rows[0]["MJ_MOKUA"].ToString();
                    result.Note = string.Join(",", dt.AsEnumerable()
                        .Where(r => r["MJ_RYUUI"] != DBNull.Value)
                        .Select(r => r["MJ_RYUUI"].ToString()));
                }

                return result;
            }
        }

        public string GetChipType(string kaisyaCd, string tenpoCd, decimal rttId, decimal cstmrId)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- チップ区分取得
                      SELECT
                        L310T.KB_RCHIP
                      FROM
                        TVWL310T L310T
                      WHERE
                            L310T.CD_RTT = :rttId
                        AND L310T.CD_CSTMR = :cstmrId";
                cmd.Parameters.Add(new OracleParameter(":rttId", rttId));
                cmd.Parameters.Add(new OracleParameter(":cstmrId", cstmrId));

                var dt = new DataTable();
                Fill(dt, cmd);
                return dt.Rows[0][0].ToString();
            }
        }

        public decimal CountCustomer(string kaisyaCd, string tenpoCd, decimal rttId)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- チップ区分取得
                      SELECT
                        COUNT(*)
                      FROM
                        TVWL310T L310T
                      WHERE
                            L310T.CD_KAISYA = :kaisyaCd
                        AND L310T.CD_TENPO  = :tenpoCd
                        AND L310T.CD_RTT    = :rttId
                        AND L310T.DD_TAITEN IS NULL
                        AND L310T.KB_DELETE = :noDelete";
                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
                cmd.Parameters.Add(new OracleParameter(":rttId", rttId));
                cmd.Parameters.Add(new OracleParameter(":noDelete", L3Constant.DB.KB_DELETE.NO_DELETE));

                var dt = new DataTable();
                Fill(dt, cmd);
                return (decimal)dt.Rows[0][0];
            }
        }
    }
}
