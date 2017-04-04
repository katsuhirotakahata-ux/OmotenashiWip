using System;
using System.Data;
using System.Data.Common;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository.Api;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IWorkWarningNoticeRepository _WorkWarningNotice = null;
        public IWorkWarningNoticeRepository WorkWarningNotice
        {
            get { return _WorkWarningNotice ?? (_WorkWarningNotice = new WorkWarningNoticeRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Api
{
    /// <summary>
    /// 来店者ステータステーブルリポジトリ
    /// </summary>
    public class WorkWarningNoticeRepository : L3BaseRepository, IWorkWarningNoticeRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public WorkWarningNoticeRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        #region 作業状況登録

        /// <summary>
        /// 引渡予定日時変更取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public List<MC9L30501ChangedHikiwatashiDateDTO> GetChangedHikiwatashi(string kaisyaCd, string tenpoCd, DateTime? DtLastUpdate)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 車両ステータス（車両：店内/来店目的：サービス）
                        SELECT L306T.CD_RTT,
                               TO_CHAR(TBSA001G.DT_SYUKOYT, 'YYYYMMDD') DD_HIKIWATASHI,
                               TO_CHAR(TBSA001G.DT_SYUKOYT, 'HH24MI') TM_HIKIWATASHI
                          FROM TVWL306T L306T 
                         INNER JOIN TVWL225T L225T
                            ON L306T.CD_KAISYA = L225T.CD_KAISYA
                           AND L306T.CD_TENPO = L225T.CD_TENPO
                           AND L306T.CD_RTT = L225T.CD_RTT
                           AND L306T.CD_KAISYA = :CD_KAISYA
                           AND L306T.CD_TENPO  = :CD_TENPO
                           AND L306T.DT_DELIVERY IS NULL
                           AND L225T.CD_UMOKUTEKI = :SERVICE
                         INNER JOIN TVWL101T L101T
                            ON L225T.CD_YOYAKU = L101T.CD_YOYAKU
                           AND L225T.CD_KAISYA = L101T.CD_KAISYA
                           AND L225T.CD_TENPO = L101T.CD_TENPO
                         INNER JOIN TBSA001G@ai21j TBSA001G
                            ON L101T.CD_SMBYOYAKU = TBSA001G.NO_YOYAKUID
                           AND L101T.CD_KAISYA = TBSA001G.CD_KAISYA
                           AND L101T.CD_TENPO = TBSA001G.CD_TENPO
                           AND TBSA001G.MJ_SAKUJYO = :NOT_DELETE
                         INNER JOIN TBSA005G@ai21j TBSA005G
                            ON TBSA001G.NO_YOYAKUID = TBSA005G.NO_YOYAKUID
                           AND TBSA001G.CD_KAISYA = TBSA005G.CD_KAISYA
                           AND TBSA001G.CD_TENPO = TBSA005G.CD_TENPO
                           AND TBSA005G.MJ_SAKUJYO = :NOT_DELETE
                           AND TBSA005G.DT_KOSIN > TO_DATE(:DT_LASTUPDATE, :FORMAT)
                         WHERE TO_CHAR(TBSA001G.DT_SYUKOYT, 'YYYYMMDD') <> L225T.DD_UMODORI
                            OR TO_CHAR(TBSA001G.DT_SYUKOYT, 'HH24MI') <> L225T.TM_UMODORI
                    ";

                // パラメータ設定
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":SERVICE", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE);
                cmd.Add(":NOT_DELETE", L3Constant.DB_SMB.DELETE_FLG.NOT_DELETE);
                cmd.Add(":DT_LASTUPDATE", DtLastUpdate.ToString());
                cmd.Add(":FORMAT", L3Constant.Format.DD_KOSIN);
                

                // コマンド実行
                var dt = new DataTable();
                this.Fill(dt, cmd);

                if (dt.Rows.Count == 0)
                {
                    return null;
                }

                // データの領域確保
                List<MC9L30501ChangedHikiwatashiDateDTO> changedDateList = new List<MC9L30501ChangedHikiwatashiDateDTO>();
                CommonUtil.SetDTOListValueFromDataTable(changedDateList, dt);

                return changedDateList;
            }
        }


        #endregion
    }
}
