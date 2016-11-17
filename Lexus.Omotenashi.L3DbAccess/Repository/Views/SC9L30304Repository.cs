using System.Data;
using System.Data.Common;
using System.Data.OracleClient;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.Common;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30304Repository _SC9L30304 = null;
        public ISC9L30304Repository SC9L30304
        {
            get { return _SC9L30304 ?? (_SC9L30304 = new SC9L30304Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    class SC9L30304Repository : L3BaseRepository, ISC9L30304Repository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public SC9L30304Repository(BaseDbAccessContext context)
            : base(context)
        {
        }

        #region メソッド
        /// <summary>
        /// 呈茶マスタ取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>選択可能な飲物リスト</returns>
        public DataTable GetTeicyaMaster(string kaisyaCd, string tenpoCd)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"-- 呈茶実績登録画面(SC9L30304)
                SELECT
                	CD_DRINK,
                	MJ_DNAME
                FROM
                	TVWL303M
                WHERE
                      CD_KAISYA = :CD_KAISYA
                  AND CD_TENPO  = :CD_TENPO
                  AND KB_DISP   = :KB_DISP
                ORDER BY
                    NU_DISPORDR";
            cmd.Parameters.Add(new OracleParameter(":CD_KAISYA", kaisyaCd));
            cmd.Parameters.Add(new OracleParameter(":CD_TENPO", tenpoCd));
            cmd.Parameters.Add(new OracleParameter(":KB_DISP", L3Constant.DB.KB_DISP.DISP));

            var dt = new DataTable();
            this.Fill(dt, cmd);
            return dt;
        }

        /// <summary>
        /// お客様情報の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="kaotutiCds">顔通知IDの集合</param>
        /// <returns>お客様情報</returns>
        public DataTable GetCustomerData(string kaisyaCd, string tenpoCd, int rttCd)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"-- 呈茶実績登録画面(SC9L30304)
                SELECT
                  L010T.MJ_SKAOIMG,
                  L227T.KB_ZOKUGARA,
                  L301T.CD_DRINK
                FROM
                  TVWL010T L010T,
                  TVWL227T L227T,
                  TVWL301T L301T
                WHERE
                      L301T.CD_KAISYA   = :CD_KAISYA
                  AND L301T.CD_TENPO    = :CD_TENPO
                  AND L301T.CD_RTT      = :CD_RTT
                  AND L227T.CD_RTT      = L301T.CD_RTT(+)
                  AND L227T.CD_KAOTUTI  = L301T.CD_KAOTUTI
                  AND L010T.CD_CSTMR    = L227T.CD_CSTMR(+)";

            cmd.Parameters.Add(new OracleParameter(":CD_KAISYA", kaisyaCd));
            cmd.Parameters.Add(new OracleParameter(":CD_TENPO", tenpoCd));
            cmd.Parameters.Add(new OracleParameter(":CD_RTT", rttCd));

            var dt = new DataTable();
            this.Fill(dt, cmd);
            return dt;
        }

        /// <summary>
        /// 店内エリア内のテーブルNoの取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns>テーブルNo</returns>
        public DataTable GetTableNo(string kaisyaCd, string tenpoCd, string tAreaCd)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"-- 呈茶実績登録画面(SC9L30304)
                SELECT
                  NO_TABLE
                FROM
                  TVWL302M
                WHERE
                      CD_KAISYA = :CD_KAISYA
                  AND CD_TENPO  = :CD_TENPO
                  AND CD_TAREA  = :CD_TAREA";

            cmd.Parameters.Add(new OracleParameter(":CD_KAISYA", kaisyaCd));
            cmd.Parameters.Add(new OracleParameter(":CD_TENPO", tenpoCd));
            cmd.Parameters.Add(new OracleParameter(":CD_TAREA", tAreaCd));

            var dt = new DataTable();
            this.Fill(dt, cmd);
            return dt;
        }
        #endregion
    }
}
