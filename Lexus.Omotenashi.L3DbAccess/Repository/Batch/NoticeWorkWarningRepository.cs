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
        private INoticeWorkWarningRepository _NoticeWorkWarning = null;
        public INoticeWorkWarningRepository NoticeWorkWarning
        {
            get { return _NoticeWorkWarning ?? (_NoticeWorkWarning = new NoticeWorkWarningRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Api
{
    /// <summary>
    /// 来店者ステータステーブルリポジトリ
    /// </summary>
    public class NoticeWorkWarningRepository : L3BaseRepository, INoticeWorkWarningRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public NoticeWorkWarningRepository(BaseDbAccessContext context)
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
        public List<MC9L30340DTO> SelectTeicyaWarning(string kaisyaCd, string tenpoCd)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 車両ステータス（車両：店内/来店目的：サービス）
                     SELECT L240V.CD_KAISYA,
                            L240V.CD_TENPO,
                            L240V.CD_RTT,
                            L240V.CD_VCL,
                            L240V.CD_CSTMR,
                            L240V.KN_SIYOSEI,
                            L240V.KN_SIYOMEI,
                            L240V.KJ_SIYOM,
                            L240V.MJ_SYASYU,
                            L240V.NO_NOSEIRI,
                            L240V.MJ_UMOKUTEKI,
                            L240V.KJ_TANSCMEI,
                            L240V.DD_SGYOED,
                            L240V.TM_SGYOED,
                            L310T.CD_TAREA,
                            L301M.MJ_TANAMEA,
                            L310T.CD_TABLENO
                       FROM TVWL240V L240V
                      INNER JOIN TVWL310T L310T
                         ON L240V.CD_RTT = L310T.CD_RTT
                        AND L240V.CD_KAISYA = L310T.CD_KAISYA
                        AND L240V.CD_TENPO = L310T.CD_TENPO
                       LEFT JOIN TVWL301M L301M
                         ON L310T.CD_KAISYA = L301M.CD_KAISYA
                        AND L310T.CD_TENPO = L301M.CD_TENPO
                        AND L310T.CD_TAREA = L301M.CD_TAREA
                    ";

                // パラメータ設定
                /*
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":SERVICE", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE);
                cmd.Add(":NOT_DELETE", L3Constant.DB_SMB.DELETE_FLG.NOT_DELETE);
                cmd.Add(":FORMAT", L3Constant.Format.DD_KOSIN);
                */ 

                // コマンド実行
                var dt = new DataTable();
                this.Fill(dt, cmd);

                if (dt.Rows.Count == 0)
                {
                    return null;
                }

                // データの領域確保
                List<MC9L30340DTO> teicyaWarningList = new List<MC9L30340DTO>();
                CommonUtil.SetDTOListValueFromDataTable(teicyaWarningList, dt);

                return teicyaWarningList;
            }
        }


        #endregion
    }
}
