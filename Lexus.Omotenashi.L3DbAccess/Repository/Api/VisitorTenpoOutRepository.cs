using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository.Api;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IVisitorTenpoOutRepository _visitorTenpoOut = null;
        public IVisitorTenpoOutRepository visitorTenpoOut
        {
            get { return _visitorTenpoOut ?? (_visitorTenpoOut = new VisitorTenpoOutRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Api
{
    /// <summary>
    /// 来店者ステータステーブルリポジトリ
    /// </summary>
    public class VisitorTenpoOutRepository : L3BaseRepository, IVisitorTenpoOutRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public VisitorTenpoOutRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 退店登録する
        /// </summary>
        /// <param name="dto">アップデートデータ</param>
        /// <param name="cstmrCd">顔通知ID</param>
        /// <param name="isNeedOpen">DB接続のOpen実行フラグ</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>更新件数</returns>
        public int RegisterTaiten(VisitorStatusT_DTO dto, int[] cstmrCd)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"--退店登録(退店登録する)(AC9L30703)
                UPDATE 
                  TVWL301T
                SET
                  DD_TAITEN  = SYSDATE,
                  DT_KOSIN   = SYSTIMESTAMP,
                  CD_KSNSYA  = :CD_KSNSYA,
                  CD_KSNKINO = :CD_KSNKINO
                WHERE
                      CD_KAISYA   = :CD_KAISYA
                  AND CD_TENPO    = :CD_TENPO
                  AND CD_RTT      = :CD_RTT
                  AND CD_CSTMR IN (";

            for (int i = 0; i < cstmrCd.Length; i++)
            {
                if (i != 0) cmd.CommandText += ", ";
                cmd.CommandText += ":CD_CSTMR" + i;
                cmd.Add(":CD_CSTMR" + i, cstmrCd[i]);
            }
            cmd.CommandText += ")";

            // パラメータ設定
            cmd.Add(":CD_KSNSYA", dto.CdKsnsya);
            cmd.Add(":CD_KSNKINO", dto.CdKsnkino);
            cmd.Add(":CD_KAISYA", dto.CdKaisya);
            cmd.Add(":CD_TENPO", dto.CdTenpo);
            cmd.Add(":CD_RTT", dto.CdRtt);

            // コマンド実行
            int count = this.ExecuteNonQuery(cmd);
            return count;
        }

        /// <summary>
        /// 退店取消する
        /// </summary>
        /// <param name="dto">アップデートデータ</param>
        /// <param name="cstmrCd">顔通知ID</param>
        /// <param name="isNeedOpen">DB接続のOpen実行フラグ</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>更新件数</returns>
        public int CancelTaiten(VisitorStatusT_DTO dto, int[] cstmrCd)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"--退店登録(退店取消する)(AC9L30703)
                UPDATE 
                  TVWL301T
                SET
                  DD_TAITEN  = NULL,
                  DT_KOSIN   = SYSTIMESTAMP,
                  CD_KSNSYA  = :CD_KSNSYA,
                  CD_KSNKINO = :CD_KSNKINO
                WHERE
                      CD_KAISYA   = :CD_KAISYA
                  AND CD_TENPO    = :CD_TENPO
                  AND CD_RTT      = :CD_RTT
                  AND CD_CSTMR IN (";

            for (int i = 0; i < cstmrCd.Length; i++)
            {
                if (i != 0) cmd.CommandText += ", ";
                cmd.CommandText += ":CD_CSTMR" + i;
                cmd.Add(":CD_CSTMR" + i, cstmrCd[i]);
            }
            cmd.CommandText += ")";

            // パラメータ設定
            cmd.Add(":CD_KSNSYA", dto.CdKsnsya);
            cmd.Add(":CD_KSNKINO", dto.CdKsnkino);
            cmd.Add(":CD_KAISYA", dto.CdKaisya);
            cmd.Add(":CD_TENPO", dto.CdTenpo);
            cmd.Add(":CD_RTT", dto.CdRtt);

            // コマンド実行
            int count = this.ExecuteNonQuery(cmd);
            return count;
        }
    }
}
