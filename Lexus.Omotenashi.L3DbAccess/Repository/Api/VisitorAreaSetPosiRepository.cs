using System;
using System.Data;
using System.Data.Common;
using System.Data.OracleClient;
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
            get { return _visitorAreaSetPosi ?? (_visitorAreaSetPosi = new VisitorAreaSetPosiRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Api
{
    class VisitorAreaSetPosiRepository : L3BaseRepository, IVisitorAreaSetPosiRepository
    {

        #region コンストラクタ
        public VisitorAreaSetPosiRepository(BaseDbAccessContext context)
            : base(context)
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
        public int UpdateVisitorStatus(VisitorTenpoInfoT_DTO dto)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 店内お客様位置情報登録(AC9L30301)
                      UPDATE
                        TVWL310T L310T
                      SET
                        L310T.CD_TABLENO = :tableNo,
                        L310T.CD_TAREA   = :tAreaCd,
                        L310T.DT_KOSIN   = :kosinDt,
                        L310T.CD_KSNKINO = :ksnkinoCd,
                        L310T.CD_KSNSYA  = :ksnsyaCd
                      WHERE
                            L310T.CD_KAISYA = :kaisyaCd
                        AND L310T.CD_TENPO  = :tenpoCd
                        AND L310T.CD_RTT    = :rttCd
                        AND L310T.NO_RCHIP  = :chipNo";

                // パラメータ設定
                cmd.Parameters.Add(new OracleParameter(":tableNo", DBNull.Value));
                cmd.Parameters.Add(new OracleParameter(":tAreaCd", dto.CdTenpoArea));
                cmd.Parameters.Add(new OracleParameter(":kosinDt", dto.DtKosin));
                cmd.Parameters.Add(new OracleParameter(":ksnkinoCd", dto.CdKsnkino));
                cmd.Parameters.Add(new OracleParameter(":ksnsyaCd", dto.CdKsnsya));

                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", dto.CdKaisya));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", dto.CdTenpo));
                cmd.Parameters.Add(new OracleParameter(":rttCd", dto.CdRtt));
                cmd.Parameters.Add(new OracleParameter(":chipNo", dto.NoRaitenChip));

                int count = 0;
                count = ExecuteNonQuery(cmd);

                return count;
            }
        }
        #endregion
    }
}
