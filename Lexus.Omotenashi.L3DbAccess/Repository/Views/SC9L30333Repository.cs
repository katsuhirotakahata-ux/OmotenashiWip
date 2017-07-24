using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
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
            get { return _SC9L30333 ?? (_SC9L30333 = DbProxy<ISC9L30333Repository>.Create(new SC9L30333Repository(this))); }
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
        /// 
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public IEnumerable<SC9L30333Companion_DTO> GetCompanionList(string cdKaisya, string cdTenpo, decimal rttId)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- 同伴者ステータス取得(SC9L30333-GetCompanionList)
                          SELECT L241V.CD_RTT
                               , L241V.CD_CSTMR
                               , L241V.MJ_SKAOIMG
                            FROM TVWL241V L241V
                           WHERE L241V.CD_KAISYA = :kaisya
                             AND L241V.CD_TENPO  = :tenpo
                             AND L241V.CD_RTT    = :rtt";
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":rtt", rttId);
                Fill(dt, cmd);

                var result = new List<SC9L30333Companion_DTO>();

                CommonUtil.SetDTOListValueFromDataTable(result, dt);

                return result;
            }
        }

        /// <summary>
        /// 指定チップの店内エリアコードを取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="includeOut">退店済みも結果に含めるかのフラグ</param>
        /// <returns></returns>
        public SC9L30333_DTO GetAreaCode(string kaisyaCd, string tenpoCd, decimal rttId, int chipNo)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- お客様行先管理画面
                      SELECT
                          L310T.CD_TAREA
                        , L310T.CD_TABLENO
                      FROM
                        TVWL310T L310T
                      WHERE
                            L310T.CD_KAISYA = :kaisyaCd
                        AND L310T.CD_TENPO  = :tenpoCd
                        AND L310T.CD_RTT    = :rttId
                        AND L310T.NO_RCHIP  = :chipNo
                        AND L310T.DD_TAITEN IS NULL
                        AND L310T.KB_DELETE = :noDel";
                cmd.Add(":kaisyaCd", kaisyaCd);
                cmd.Add(":tenpoCd", tenpoCd);
                cmd.Add(":rttId", rttId);
                cmd.Add(":chipNo", chipNo);
                cmd.Add(":noDel", L3Constant.DB.KB_DELETE.NO_DELETE);

                Fill(dt, cmd);
                var dto = new SC9L30333_DTO();
                CommonUtil.SetDTOValueFromDataTable(dto, dt);

                return dto;
            }
        }
    }
}
