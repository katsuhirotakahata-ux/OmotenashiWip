using System.Collections.Generic;
using System.Data;
using System.Data.OracleClient;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;


namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30305Repository _SC9L30305 = null;
        public ISC9L30305Repository ISC9L30305
        {
            get { return _SC9L30305 ?? (_SC9L30305 = new SC9L30305Repository(this)); }
        }
    }
}


namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    public class SC9L30305Repository : L3BaseRepository, ISC9L30305Repository
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId"></param>
        /// <param name="user"></param>
        /// <param name="conn"></param>
        public SC9L30305Repository(L3DbAccessContext context)
            : base(context)
        {
        }
        #endregion


        #region メソッド

        /// <summary>
        /// 退店客リスト情報の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public List<SC9L30305_Visitor_DTO> GetAllClosedCustomer(string kaisyaCd, string tenpoCd)
        {
            var cmd = this.Connection.CreateCommand();

            cmd.CommandText =
                @"-- 退店客リスト画面(SC9L30305)
                  SELECT
                    L310T.CD_RTT,
                    L310T.NO_RCHIP,
                    L310T.KB_RCHIP,
                    L310T.CD_CSTMR,
                    L225T.CD_VCL,                         -- 車両ID
                    L225T.KB_ONAJI,
                    L225T.KN_OKYAKUSE,
                    L225T.KN_OKYAKUME,
                    L225T.KN_SIYOSEI,
                    L225T.KN_SIYOMEI,
                    L225T.FG_NEW,
                    L225T.DT_UKETSIKE,
                    L225T.DD_UMODORI,
                    L225T.TM_UMODORI,
                    L225T.MJ_SYASYU,
                    L225T.NO_NOSEIRI,
                    L225T.CD_UKEST AS UKETUKE_ST,         -- 受付ステータス
                    L225T.MJ_RTMOKUTEKI,
                    L225T.CD_UMOKUTEKI,
                    L225T.MJ_UMOKUTEKI,
                    L310T.CD_TABLENO,
                    L225T.KJ_TANSCMEI,
                    L225T.FG_TOKUBETU,
                    L225T.FG_RYUUI,
                    L225T.CD_TODOID,
                    L225T.FG_TANJYOBI,
                    L101T.DD_HKYOTEI,
                    L101T.TM_HKYOTEI,
                    L306T.CD_STTSWORK AS VEHICLE_ST       -- 作業状況
                  FROM
                    TVWL310T L310T
                  LEFT JOIN TVWL225T L225T
                         ON L310T.CD_KAISYA = L225T.CD_KAISYA
                        AND L310T.CD_TENPO  = L225T.CD_TENPO
                        AND L310T.CD_RTT    = L225T.CD_RTT
                  LEFT JOIN TVWL101T L101T
                         ON L101T.CD_YOYAKU = L225T.CD_YOYAKU
                  LEFT JOIN TVWL306T L306T
                         ON L225T.CD_KAISYA = L306T.CD_KAISYA
                        AND L225T.CD_TENPO  = L306T.CD_TENPO
                        AND L225T.CD_VCL    = L306T.CD_VCL
                  WHERE
                        L310T.CD_KAISYA = :CD_KAISYA
                    AND L310T.CD_TENPO  = :CD_TENPO
                    AND L310T.KB_DELETE = :KB_DELETE
                    AND L310T.DD_TAITEN >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')
                    AND L310T.DD_TAITEN <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')
                  ORDER BY L310T.DD_TAITEN DESC";

            cmd.Parameters.Add(new OracleParameter(":CD_KAISYA", kaisyaCd));
            cmd.Parameters.Add(new OracleParameter(":CD_TENPO", tenpoCd));
            cmd.Parameters.Add(new OracleParameter(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE));

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            List<SC9L30305_Visitor_DTO> list = new List<SC9L30305_Visitor_DTO>();
            CommonUtil.SetDTOListValueFromDataTable<SC9L30305_Visitor_DTO>(list, dt);
            
            return list;
        }

        /// <summary>
        /// 退店客リストの顔写真の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>取得結果</returns>
        public List<SC9L30305_VisitorImg_DTO> GetAllCustomerImgList(string kaisyaCd, string tenpoCd)
        {
            var cmd = this.Connection.CreateCommand();

            cmd.CommandText =
                @"-- 退店客リスト画面(SC9L30305)
                  SELECT 
                    L310T.CD_RTT,
                    L227T.CD_CSTMR,
                    L226T.MJ_SKAOIMG
                  FROM  
                    TVWL310T L310T
                  LEFT JOIN TVWL227T L227T
                         ON L310T.CD_RTT     = L227T.CD_RTT 
                  LEFT JOIN TVWL226T L226T
                         ON L227T.CD_KAOTUTI = L226T.CD_KAOTUTI
                  WHERE 
                        L310T.CD_KAISYA      = :CD_KAISYA
                    AND L310T.CD_TENPO       = :CD_TENPO
                    AND L310T.KB_DELETE      = :KB_DELETE
                    AND L310T.DD_TAITEN      >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')
                    AND L310T.DD_TAITEN      <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')
                    AND L226T.MJ_SKAOIMG     IS NOT NULL
                  GROUP BY L310T.CD_RTT , L227T.CD_CSTMR ,L226T.MJ_SKAOIMG ";

            cmd.Parameters.Add(new OracleParameter(":CD_KAISYA", kaisyaCd));
            cmd.Parameters.Add(new OracleParameter(":CD_TENPO", tenpoCd));
            cmd.Parameters.Add(new OracleParameter(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE));

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            List<SC9L30305_VisitorImg_DTO> list = new List<SC9L30305_VisitorImg_DTO>();
            CommonUtil.SetDTOListValueFromDataTable<SC9L30305_VisitorImg_DTO>(list, dt);

            return list;
        }

        /// <summary>
        /// 車両のステータスを取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="rttId"></param>
        /// <param name="vclId"></param>
        /// <returns></returns>
        public SC9L30305_vehicleDeliveryInfo_DTO GetVehicleNousyaStatus(string kaisyaCd, decimal rttId, decimal vclId)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- SC9L30302 車両のステータスを取得する
                      SELECT L225T.CD_VCL
                           , L225T.DD_UMODORI
                           , L225T.TM_UMODORI
                           , L306T.DT_DELIVERY
                        FROM TVWL225T L225T
                   LEFT JOIN TVWL306T L306T
                          ON L225T.CD_KAISYA = L306T.CD_KAISYA
                         AND L225T.CD_VCL    = L306T.CD_VCL
                         AND L225T.CD_RTT    = L306T.CD_RTT
                       WHERE L225T.CD_KAISYA = :kaisyaCd
                         AND L225T.CD_RTT    = :rttId
                         AND L225T.CD_VCL    = :vclId";

                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":rttId", rttId));
                cmd.Parameters.Add(new OracleParameter(":vclId", vclId));

                DataTable dt = new DataTable();
                this.Fill(dt, cmd);

                SC9L30305_vehicleDeliveryInfo_DTO para = new SC9L30305_vehicleDeliveryInfo_DTO();
                CommonUtil.SetDTOValueFromDataTable(para, dt);

                return para;
            }
        }

        #endregion
    }
}
