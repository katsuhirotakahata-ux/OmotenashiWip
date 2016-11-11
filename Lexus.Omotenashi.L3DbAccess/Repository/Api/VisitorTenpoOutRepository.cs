using System.Data;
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
            get { return _visitorTenpoOut ?? (_visitorTenpoOut = new VisitorTenpoOutRepository(_programId, UserId, _connection)); }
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
        public VisitorTenpoOutRepository(string programId, string userId, DbConnection con)
            : base(programId, userId, con)
        {
        }

        /// <summary>
        /// 退店登録(退店)をする
        /// </summary>
        /// <param name="dto">アップデートデータ</param>
        /// <param name="isNeedOpen">DB接続のOpen実行フラグ</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>更新件数</returns>
        public int UpdateTaiten(VisitorTenpoInfoT_DTO dto, bool isNeedOpen = false, DbTransaction txn = null)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"--退店登録(退店)(AC9L30703)
                UPDATE 
                  TVWL310T
                SET
                  CD_TAREA   = NULL,
                  CD_TAITEN  = CD_TAREA,
                  KB_ZAITEN  = :KB_ZAITEN,
                  DT_KOSIN   = :DT_KOSIN,
                  CD_KSNSYA  = :CD_KSNSYA,
                  CD_KSNKINO = :CD_KSNKINO
                WHERE
                      CD_KAISYA = :CD_KAISYA
                  AND CD_TENPO  = :CD_TENPO
                  AND CD_RTT    = :CD_RTT";

            if (txn != null)
                cmd.Transaction = txn;

            // パラメータ設定
            //cmd.Add(":KB_ZAITEN", dto.KbZaiten);
            cmd.Add(":DT_KOSIN", dto.DtKosin);
            cmd.Add(":CD_KSNSYA", dto.CdKsnsya);
            cmd.Add(":CD_KSNKINO", dto.CdKsnkino);
            //cmd.Add(":CD_KAISYA", dto.CdKaisya);
            //cmd.Add(":CD_TENPO", dto.CdTenpo);
            cmd.Add(":CD_RTT", dto.CdRtt);

            // コマンド実行
            if (isNeedOpen && this.Connection.State != ConnectionState.Open)
                this.Connection.Open();

            int count = cmd.ExecuteNonQuery();

            if (isNeedOpen)
                this.Connection.Close();

            return count;
        }

        /// <summary>
        /// 退店登録(在店)をする
        /// </summary>
        /// <param name="dto">アップデートデータ</param>
        /// <param name="isNeedOpen">DB接続のOpen実行フラグ</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>更新件数</returns>
        public int UpdateZaiten(VisitorTenpoInfoT_DTO dto, bool isNeedOpen = false, DbTransaction txn = null)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"--退店登録(在店)(AC9L30703)
                UPDATE 
                  TVWL310T
                SET
                  CD_TAREA   = CD_TAITEN,
                  CD_TAITEN  = NULL,
                  KB_ZAITEN  = :KB_ZAITEN,
                  DT_KOSIN   = :DT_KOSIN,
                  CD_KSNSYA  = :CD_KSNSYA,
                  CD_KSNKINO = :CD_KSNKINO
                WHERE
                      CD_KAISYA = :CD_KAISYA
                  AND CD_TENPO  = :CD_TENPO
                  AND CD_RTT    = :CD_RTT";

            if (txn != null)
                cmd.Transaction = txn;

            // パラメータ設定
            //cmd.Add(":KB_ZAITEN", dto.KbZaiten);
            cmd.Add(":DT_KOSIN", dto.DtKosin);
            cmd.Add(":CD_KSNSYA", dto.CdKsnsya);
            cmd.Add(":CD_KSNKINO", dto.CdKsnkino);
            //cmd.Add(":CD_KAISYA", dto.CdKaisya);
            //cmd.Add(":CD_TENPO", dto.CdTenpo);
            cmd.Add(":CD_RTT", dto.CdRtt);

            // コマンド実行
            if (isNeedOpen && this.Connection.State != ConnectionState.Open)
                this.Connection.Open();

            int count = cmd.ExecuteNonQuery();

            if (isNeedOpen)
                this.Connection.Close();

            return count;
        }

    }
}
