using System;
using System.Data;
using System.Data.Common;
using System.Data.OracleClient;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.Common;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30313Repository _SC9L30313 = null;
        public ISC9L30313Repository SC9L30313
        {
            get { return _SC9L30313 ?? (_SC9L30313 = new SC9L30313Repository(this._programId, UserId, _connection)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    /// <summary>
    /// 呈茶マスタ設定リポジトリ
    /// </summary>
    class SC9L30313Repository : L3BaseRepository, ISC9L30313Repository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public SC9L30313Repository(string programId, string userId, DbConnection con)
            : base(programId, userId, con)
        {
        }
        
        /// <summary>
        /// 呈茶マスタを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        public DataTable GetTeicyaMaster(string cdKaisya, string cdTenpo, bool scopeAll, DbTransaction txn = null)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"--呈茶マスタ設定(SC9L30313-GetTeicyaMaster) 
                SELECT
                  CD_DRINK,
                  MJ_DNAME,
                  NU_DISPORDR,
                  CASE WHEN KB_DISP = 1 THEN 'checked'
                  ELSE '' END KB_DISP ,
                  KB_DELETE
                FROM
                  TVWL303M
                WHERE
                      CD_KAISYA = :CD_KAISYA
                  AND CD_TENPO  = :CD_TENPO";

            // 削除済みを絞り込むか
            if (!scopeAll)
            {
                cmd.CommandText = cmd.CommandText +
                    @" AND KB_DELETE  = :NONE_DELETE ";
                cmd.Add(":NONE_DELETE", DBConst.KB_DELETE.NO_DELETE);
            }

            cmd.CommandText = cmd.CommandText + @"
                ORDER BY 
                  NU_DISPORDR ASC";
            if (txn != null)
            {
                cmd.Transaction = txn;
            }

            DataTable dt = new DataTable();

            // パラメータ設定
            cmd.Add(":CD_KAISYA", cdKaisya);
            cmd.Add(":CD_TENPO", cdTenpo);

            this.Fill(dt, cmd);

            return dt;
        }

        /// <summary>
        /// 呈茶マスタのドリンクIDの最大値を取得
        /// </summary>
        public DataTable GetMaxTeicyaMasterSeqNo(string funcId, string cdKaisya, string cdTenpo, DbTransaction txn)
        {
            var cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                "-- 呈茶マスタのドリンクIDの最大値を取得(" + funcId + @")
                SELECT
                  NVL(MAX(CD_DRINK), '00')
                FROM
                  TVWL303M L303M
                WHERE
                      L303M.CD_KAISYA = :CD_KAISYA
                  AND L303M.CD_TENPO  = :CD_TENPO
                ";
            // パラメータ設定
            cmd.Add(":CD_KAISYA", cdKaisya);
            cmd.Add(":CD_TENPO", cdTenpo);
            if (txn != null)
                cmd.Transaction = txn;

            DataTable dt = new DataTable();

            this.Fill(dt, cmd);

            return dt;
        }
    }
}
