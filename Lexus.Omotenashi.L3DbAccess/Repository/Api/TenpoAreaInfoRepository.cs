using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3DbAccess.Common;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository.Api;


namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ITenpoAreaInfoRepository _tenpoAreaInfo = null;
        public ITenpoAreaInfoRepository tenpoAreaInfo
        {
            get { return _tenpoAreaInfo ?? (_tenpoAreaInfo = new TenpoAreaInfoRepository(_programId, UserId, _connection)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Api
{
    /// <summary>
    /// 店内エリア情報取得ステータステーブルリポジトリ
    /// </summary>
    public class TenpoAreaInfoRepository : L3BaseRepository, ITenpoAreaInfoRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public TenpoAreaInfoRepository(string programId, string userId, DbConnection con)
            : base(programId, userId, con)
        {
        }

        /// <summary>
        /// 店内エリアの空き情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>取得レコード</returns>
        public DataTable GetAvailablesSeats(string kaisyaCd, string tenpoCd)
        {
            DbCommand command = this.Connection.CreateCommand();
            command.CommandText =
                @"--店内空き情報取得(AC9L30311)
                SELECT
                  L301M.CD_TAREA        AS CD,
                  L301M.MJ_TANAME       AS NAME,
                  COUNT(L310T.CD_TAREA) AS COUNT,
                  L301M.KB_DISPCAPA 　　AS DISP_MAX_COUNT,
                  L301M.NU_CAPACITY     AS MAX_COUNT
                FROM
                  TVWL310T L310T,
                  TVWL301M L301M
                WHERE
                      L301M.CD_KAISYA = L310T.CD_KAISYA
                  AND L301M.CD_TENPO  = L310T.CD_TENPO
                  AND L301M.CD_TAREA  = L310T.CD_TAREA
                  AND L310T.CD_KAISYA = :CD_KAISYA
                  AND L310T.CD_TENPO  = :CD_TENPO
                  AND L310T.KB_ZAITEN = :KB_ZAITEN
                GROUP BY
                  L301M.CD_TAREA, 
                  L301M.MJ_TANAME,
                  L310T.CD_TAREA,
                  L301M.KB_DISPCAPA,
                  L301M.NU_CAPACITY
                ORDER BY
                  L301M.CD_TAREA";

            DataTable dt = new DataTable();

            // パラメータ設定
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            //command.Add(":KB_ZAITEN", L3Constant.DB.KB_ZAITEN.STAY);

            this.Fill(dt, command);

            return dt;
        }
    }
}
