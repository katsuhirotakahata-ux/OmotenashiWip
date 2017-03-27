using System;
using System.Collections.Generic;
using System.Data;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.Matser;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30333Repository _SC9L30333 = null;
        public ISC9L30333Repository SC9L30333
        {
            get { return _SC9L30333 ?? (_SC9L30333 = new SC9L30333Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    /// <summary>
    /// お客様行先管理画面(フロア管理タブ)
    /// </summary>
    public class SC9L30333Repository : L3BaseRepository, ISC9L30333Repository
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30333Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        /// <summary>
        /// フロアマスタ取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdFloor"></param>
        /// <returns></returns>
        public FloorM_DTO GetFloorMaster(string cdKaisya, string cdTenpo, string cdFloor)
        {
            using (var cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- フロアマスタ取得
                      SELECT
                          L316M.KB_TFLOOR
                        , L316M.MJ_TFLOORP
                        , L316M.MJ_TFLOORA
                        , L316M.KB_MGRTFLR
                        --, L316M.CD_MVTFAREA
                        , L316M.FL_TAITEN
                        , L316M.NO_DISPORDR
                      FROM
                        TVWL316M L316M
                      WHERE
                            L316M.CD_KAISYA = :kaisya
                        AND L316M.CD_TENPO  = :tenpo
                        AND L316M.CD_TFLOOR = :floor";
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":floor", cdFloor);
                Fill(dt, cmd);

                var result = new FloorM_DTO();

                CommonUtil.SetDTOValueFromDataTable(result, dt);

                return result;
            }
        }

        /// <summary>
        /// 来店者情報取得
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public SC9L30333_DTO GetVisitor(string funcId, string cdKaisya, string cdTenpo, decimal rttId, int chipNo)
        {
            using (var cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- エリアマスタ取得
                      SELECT
                          L310T.CD_RTT
                        , L310T.CD_TAREA
                        , L310T.CD_TABLENO
                        , L310T.NO_RCHIP
                        , L310T.KB_RCHIP

                        , L240V.CD_KAISYA
                        , L240V.CD_TENPO
                        , L240V.DT_KENTI
                        , L240V.DT_UKETSIKE
                        , L240V.KJ_RIKUSIM
                        , L240V.KB_NOSYASYU
                        , L240V.CD_NOGYOTAI
                        , L240V.NO_NOSEIRI
                        , L240V.CD_GCAMERA
                        , L240V.KB_SYASYU
                        , L240V.KB_INOUT
                        , L240V.MJ_VCLPICNM
                        , L240V.KB_RTT
                        , L240V.CD_CSTMR
                        , L240V.KB_ONAJI
                        , L240V.KN_OKYAKUSE
                        , L240V.KN_OKYAKUME
                        , L240V.KJ_OKYAKUM
                        , L240V.KN_SIYOSEI
                        , L240V.KN_SIYOMEI
                        , L240V.KJ_SIYOM
                        , L240V.CD_VCL
                        , L240V.MJ_SYASYU
                        , L240V.MJ_COLOR
                        , L240V.DT_SHODO
                        , L240V.MJ_KONYUTENPO
                        , L240V.FG_NEW
                        , L240V.FG_YOTEI
                        , L240V.FG_TOHO
                        , L240V.CD_YOYAKU
                        , L240V.DT_YOYAKU
                        , L240V.TM_YOTEI
                        , L240V.MJ_DAISYAME
                        , L240V.FG_YOYAKU
                        , L240V.MJ_RTMOKUTEKI
                        , L240V.CD_TODOID
                        , L240V.FG_RYUUI
                        , L240V.FG_TOKUBETU
                        , L240V.FG_TANJYOBI
                        , L240V.FG_EKEA
                        , L240V.CD_UKEST
                        , L240V.CD_UKESYA
                        , L240V.CD_UMOKUTEKI
                        , L240V.MJ_UMOKUTEKI
                        , L240V.KB_UMATIGAISYUTU
                        , L240V.DD_UMODORI
                        , L240V.TM_UMODORI
                        , L240V.MJ_SNTAGYME
                        , L240V.CD_OUTAISC
                        , L240V.MJ_MEM
                        , L240V.DD_SGYOED
                        , L240V.TM_SGYOED
                        , L240V.NO_WASH
                        , L240V.KB_WASHMOTO
                        , L240V.KB_KYAKUZOKUSEI
                        , L240V.MJ_KYAKUZOKUSEI
                        , L240V.CD_TFLOOR
                        , L240V.DT_TAITEN
                        , L240V.CD_HONCSTMR
                        , L240V.MJ_SKAOIMG
                        , L240V.MJ_LKAOIMG
                        , L240V.MJ_SSKAOIMG
                        , L301M.CD_TFLOOR
                      FROM
                        TVWL310T L310T
                      LEFT JOIN
                        TVWL301T L301T
                      ON
                            L310T.CD_KAISYA = L301T.CD_KAISYA
                        AND L310T.CD_TENPO  = L301T.CD_TENPO
                        AND L310T.CD_CSTMR  = L301T.CD_CSTMR
                      LEFT JOIN
                        TVWL240V L240V
                      ON
                            L310T.CD_KAISYA = L240V.CD_KAISYA
                        AND L310T.CD_TENPO  = L240V.CD_TENPO
                        AND L310T.CD_RTT    = L240V.CD_RTT
                      LEFT JOIN
                        TVWL301M L301M
                      ON
                            L310T.CD_KAISYA = L301M.CD_KAISYA
                        AND L310T.CD_TENPO  = L301M.CD_TENPO
                        AND L310T.CD_TAREA  = L301M.CD_TAREA
                      WHERE
                            L310T.CD_KAISYA = :kaisya
                        AND L310T.CD_TENPO  = :tenpo
                        AND L310T.CD_RTT    = :rttID
                        AND L310T.NO_RCHIP  = :chipNo
                        AND L310T.DD_TAITEN IS NULL
                        AND L301T.DD_RAITEN = :NOW_DATE";
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":rttId", rttId);
                cmd.Add(":chipNo", chipNo);
                cmd.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));
                Fill(dt, cmd);

                var result = new SC9L30333_DTO();

                CommonUtil.SetDTOValueFromDataTable(result, dt);

                return result;
            }
        }

        /// <summary>
        /// 来店者情報取得
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public IEnumerable<SC9L30333_DTO> GetVisitorInFloor(string funcId, string cdKaisya, string cdTenpo, string cdFloor)
        {
            using (var cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- エリアマスタ取得
                      SELECT
                          L310T.CD_RTT
                        , L310T.CD_TAREA
                        , L310T.CD_TABLENO
                        , L310T.NO_RCHIP
                        , L310T.KB_RCHIP

                        , L240V.CD_KAISYA
                        , L240V.CD_TENPO
                        , L240V.DT_KENTI
                        , L240V.DT_UKETSIKE
                        , L240V.KJ_RIKUSIM
                        , L240V.KB_NOSYASYU
                        , L240V.CD_NOGYOTAI
                        , L240V.NO_NOSEIRI
                        , L240V.CD_GCAMERA
                        , L240V.KB_SYASYU
                        , L240V.KB_INOUT
                        , L240V.MJ_VCLPICNM
                        , L240V.KB_RTT
                        , L240V.CD_CSTMR
                        , L240V.KB_ONAJI
                        , L240V.KN_OKYAKUSE
                        , L240V.KN_OKYAKUME
                        , L240V.KJ_OKYAKUM
                        , L240V.KN_SIYOSEI
                        , L240V.KN_SIYOMEI
                        , L240V.KJ_SIYOM
                        , L240V.CD_VCL
                        , L240V.MJ_SYASYU
                        , L240V.MJ_COLOR
                        , L240V.DT_SHODO
                        , L240V.MJ_KONYUTENPO
                        , L240V.FG_NEW
                        , L240V.FG_YOTEI
                        , L240V.FG_TOHO
                        , L240V.CD_YOYAKU
                        , L240V.DT_YOYAKU
                        , L240V.TM_YOTEI
                        , L240V.MJ_DAISYAME
                        , L240V.FG_YOYAKU
                        , L240V.MJ_RTMOKUTEKI
                        , L240V.CD_TODOID
                        , L240V.FG_RYUUI
                        , L240V.FG_TOKUBETU
                        , L240V.FG_TANJYOBI
                        , L240V.FG_EKEA
                        , L240V.CD_UKEST
                        , L240V.CD_UKESYA
                        , L240V.CD_UMOKUTEKI
                        , L240V.MJ_UMOKUTEKI
                        , L240V.KB_UMATIGAISYUTU
                        , L240V.DD_UMODORI
                        , L240V.TM_UMODORI
                        , L240V.MJ_SNTAGYME
                        , L240V.CD_OUTAISC
                        , L240V.MJ_MEM
                        , L240V.DD_SGYOED
                        , L240V.TM_SGYOED
                        , L240V.NO_WASH
                        , L240V.KB_WASHMOTO
                        , L240V.KB_KYAKUZOKUSEI
                        , L240V.MJ_KYAKUZOKUSEI
                        , L240V.CD_TFLOOR
                        , L240V.DT_TAITEN
                        , L240V.CD_HONCSTMR
                        , L240V.MJ_SKAOIMG
                        , L240V.MJ_LKAOIMG
                        , L240V.MJ_SSKAOIMG

                        , L301M.CD_TFLOOR
                      FROM
                        TVWL310T L310T
                      LEFT JOIN
                        TVWL301T L301T
                      ON
                            L310T.CD_KAISYA = L301T.CD_KAISYA
                        AND L310T.CD_TENPO  = L301T.CD_TENPO
                        AND L310T.CD_CSTMR  = L301T.CD_CSTMR
                      LEFT JOIN
                        TVWL240V L240V
                      ON
                            L310T.CD_KAISYA = L240V.CD_KAISYA
                        AND L310T.CD_TENPO  = L240V.CD_TENPO
                        AND L310T.CD_RTT    = L240V.CD_RTT
                      LEFT JOIN
                        TVWL301M L301M
                      ON
                            L310T.CD_KAISYA = L301M.CD_KAISYA
                        AND L310T.CD_TENPO  = L301M.CD_TENPO
                        AND L310T.CD_TAREA  = L301M.CD_TAREA
                      WHERE
                            L310T.CD_KAISYA = :kaisya
                        AND L310T.CD_TENPO  = :tenpo
                        AND L310T.DD_TAITEN IS NULL
                        AND L301T.DD_RAITEN = :NOW_DATE
                        AND L301M.CD_TFLOOR = :floor";
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":floor", cdFloor);
                cmd.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));
                Fill(dt, cmd);

                var result = new List<SC9L30333_DTO>();

                CommonUtil.SetDTOListValueFromDataTable(result, dt);

                return result;
            }
        }

        /// <summary>
        /// 来店者情報取得
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public IEnumerable<SC9L30333_DTO> GetVisitorInArea(string funcId, string cdKaisya, string cdTenpo, string cdArea)
        {
            using (var cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- エリアマスタ取得
                      SELECT
                          L310T.CD_RTT
                        , L310T.CD_TAREA
                        , L310T.CD_TABLENO
                        , L310T.NO_RCHIP
                        , L310T.KB_RCHIP

                        , L240V.CD_KAISYA
                        , L240V.CD_TENPO
                        , L240V.DT_KENTI
                        , L240V.DT_UKETSIKE
                        , L240V.KJ_RIKUSIM
                        , L240V.KB_NOSYASYU
                        , L240V.CD_NOGYOTAI
                        , L240V.NO_NOSEIRI
                        , L240V.CD_GCAMERA
                        , L240V.KB_SYASYU
                        , L240V.KB_INOUT
                        , L240V.MJ_VCLPICNM
                        , L240V.KB_RTT
                        , L240V.CD_CSTMR
                        , L240V.KB_ONAJI
                        , L240V.KN_OKYAKUSE
                        , L240V.KN_OKYAKUME
                        , L240V.KJ_OKYAKUM
                        , L240V.KN_SIYOSEI
                        , L240V.KN_SIYOMEI
                        , L240V.KJ_SIYOM
                        , L240V.CD_VCL
                        , L240V.MJ_SYASYU
                        , L240V.MJ_COLOR
                        , L240V.DT_SHODO
                        , L240V.MJ_KONYUTENPO
                        , L240V.FG_NEW
                        , L240V.FG_YOTEI
                        , L240V.FG_TOHO
                        , L240V.CD_YOYAKU
                        , L240V.DT_YOYAKU
                        , L240V.TM_YOTEI
                        , L240V.MJ_DAISYAME
                        , L240V.FG_YOYAKU
                        , L240V.MJ_RTMOKUTEKI
                        , L240V.CD_TODOID
                        , L240V.FG_RYUUI
                        , L240V.FG_TOKUBETU
                        , L240V.FG_TANJYOBI
                        , L240V.FG_EKEA
                        , L240V.CD_UKEST
                        , L240V.CD_UKESYA
                        , L240V.CD_UMOKUTEKI
                        , L240V.MJ_UMOKUTEKI
                        , L240V.KB_UMATIGAISYUTU
                        , L240V.DD_UMODORI
                        , L240V.TM_UMODORI
                        , L240V.MJ_SNTAGYME
                        , L240V.CD_OUTAISC
                        , L240V.MJ_MEM
                        , L240V.DD_SGYOED
                        , L240V.TM_SGYOED
                        , L240V.NO_WASH
                        , L240V.KB_WASHMOTO
                        , L240V.KB_KYAKUZOKUSEI
                        , L240V.MJ_KYAKUZOKUSEI
                        , L240V.CD_TFLOOR
                        , L240V.DT_TAITEN
                        , L240V.CD_HONCSTMR
                        , L240V.MJ_SKAOIMG
                        , L240V.MJ_LKAOIMG
                        , L240V.MJ_SSKAOIMG
                        , L301M.CD_TFLOOR
                      FROM
                        TVWL310T L310T
                      LEFT JOIN
                        TVWL301T L301T
                      ON
                            L310T.CD_KAISYA = L301T.CD_KAISYA
                        AND L310T.CD_TENPO  = L301T.CD_TENPO
                        AND L310T.CD_CSTMR  = L301T.CD_CSTMR
                      LEFT JOIN
                        TVWL240V L240V
                      ON
                            L310T.CD_KAISYA = L240V.CD_KAISYA
                        AND L310T.CD_TENPO  = L240V.CD_TENPO
                        AND L310T.CD_RTT    = L240V.CD_RTT
                      LEFT JOIN
                        TVWL301M L301M
                      ON
                            L310T.CD_KAISYA = L301M.CD_KAISYA
                        AND L310T.CD_TENPO  = L301M.CD_TENPO
                        AND L310T.CD_TAREA  = L301M.CD_TAREA
                      WHERE
                            L310T.CD_KAISYA = :kaisya
                        AND L310T.CD_TENPO  = :tenpo
                        AND L310T.DD_TAITEN IS NULL
                        AND L301T.DD_RAITEN = :NOW_DATE
                        AND L301M.CD_TAREA  = :area";
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":area", cdArea);
                cmd.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));
                Fill(dt, cmd);

                var result = new List<SC9L30333_DTO>();

                CommonUtil.SetDTOListValueFromDataTable(result, dt);

                return result;
            }
        }
    }
}
