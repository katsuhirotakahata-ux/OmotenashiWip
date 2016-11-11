using System;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.Api;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Repository.Api;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IVisitorAreaSetPosiRepository _visitorAreaSetPosi = null;
        public IVisitorAreaSetPosiRepository visitorAreaSetPosi
        {
            get { return _visitorAreaSetPosi ?? (_visitorAreaSetPosi = new VisitorAreaSetPosiRepository(_programId, UserId, _connection)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Api
{
    class VisitorAreaSetPosiRepository : L3BaseRepository, IVisitorAreaSetPosiRepository
    {

        #region コンストラクタ
        public VisitorAreaSetPosiRepository(string programId, string userId, DbConnection conn)
            : base(programId, userId, conn)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 来店者ステータス情報の更新(NULL更新あり)
        /// </summary>
        /// <param name="dto">来店者ステータステーブル</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>更新件数</returns>
        public int UpdateVisitorStatus(VisitorTenpoInfoT_DTO dto, DbTransaction txn)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"-- 店内お客様位置情報登録(AC9L30301)
                UPDATE
                  TVWL310T L310T
                SET
                  L310T.NO_TABLE     = :tableNo,
                  L310T.CD_TAREA     = :tAreaCd,
                  L310T.DT_KOSIN     = :kosinDt,
                  L310T.CD_KSNKINO   = :ksnkinoCd,
                  L310T.CD_KSNSYA    = :ksnsyaCd
                WHERE
                      L310T.CD_KAISYA = :kaisyaCd
                  AND L310T.CD_TENPO  = :tenpoCd
                  AND L310T.CD_RTT    = :rttCd
                  AND L310T.NO_RCHIP  = :chipNo";

            // パラメータ設定
            cmd.Add(":tableNo", DBNull.Value);
            cmd.Add(":tAreaCd", dto.CdTenpoArea);
            cmd.Add(":kosinDt", dto.DtKosin);
            cmd.Add(":ksnkinoCd", dto.CdKsnkino);
            cmd.Add(":ksnsyaCd", dto.CdKsnsya);

            cmd.Add(":kaisyaCd", dto.CdKaisya);
            cmd.Add(":tenpoCd", dto.CdTenpo);
            cmd.Add(":rttCd", dto.CdRtt);
            cmd.Add(":chipNo", dto.NoRaitenChip);

            if (txn != null)
                cmd.Transaction = txn;

            int count = cmd.ExecuteNonQuery();
            return count;
        }
        #endregion
    }
}
