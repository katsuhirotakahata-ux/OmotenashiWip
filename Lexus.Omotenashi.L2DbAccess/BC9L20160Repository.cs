using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess.Interface;
using System;
using System.Data;
using System.Data.Common;
using System.Text;

namespace Lexus.Omotenashi.L2DbAccess
{
    class BC9L20160Repository : BaseRepository, IBC9L20160Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public BC9L20160Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数
        /// <summary>
        /// TVWL010T登録ファイル取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <returns></returns>
        public DataTable GetFilesFromTVWL010T(string kaisyaCd)
        {
            DataTable dt = new DataTable();

            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    var sql = new StringBuilder();

                    // おもてなし_顧客基本
                    sql.AppendLine(" SELECT MJ_SKAOIMG FROM TVWL010T WHERE CD_HANBAITEN = :CD_HANBAITEN AND CD_KAISYA = :CD_KAISYA AND MJ_SKAOIMG IS NOT NULL ");
                    sql.AppendLine(" UNION ");
                    sql.AppendLine(" SELECT MJ_LKAOIMG FROM TVWL010T WHERE CD_HANBAITEN = :CD_HANBAITEN AND CD_KAISYA = :CD_KAISYA AND MJ_LKAOIMG IS NOT NULL ");
                    sql.AppendLine(" UNION ");
                    sql.AppendLine(" SELECT MJ_SSKAOIMG FROM TVWL010T WHERE CD_HANBAITEN = :CD_HANBAITEN AND CD_KAISYA = :CD_KAISYA AND MJ_SSKAOIMG IS NOT NULL ");

                    command.CommandText = sql.ToString();

                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_KAISYA", kaisyaCd);

                    this.Fill(dt, command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("GetRegisteredFiles Select error", ex);
            }

            return dt;
        }
        /// <summary>
        /// TVWL226T登録ファイル取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public DataTable GetFilesFromTVWL226T(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    var sql = new StringBuilder();

                    // 顔通知履歴
                    sql.AppendLine(" SELECT MJ_SKAOIMG FROM TVWL226T WHERE CD_HANBAITEN = :CD_HANBAITEN AND CD_KAISYA = :CD_KAISYA  AND CD_TENPO = :CD_TENPO AND MJ_SKAOIMG IS NOT NULL ");
                    sql.AppendLine(" UNION ");
                    sql.AppendLine(" SELECT MJ_LKAOIMG FROM TVWL226T WHERE CD_HANBAITEN = :CD_HANBAITEN AND CD_KAISYA = :CD_KAISYA  AND CD_TENPO = :CD_TENPO AND MJ_LKAOIMG IS NOT NULL ");
                    sql.AppendLine(" UNION ");
                    sql.AppendLine(" SELECT MJ_SSKAOIMG FROM TVWL226T WHERE CD_HANBAITEN = :CD_HANBAITEN AND CD_KAISYA = :CD_KAISYA  AND CD_TENPO = :CD_TENPO AND MJ_SSKAOIMG IS NOT NULL ");

                    command.CommandText = sql.ToString();

                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_KAISYA", kaisyaCd);
                    command.Add(":CD_TENPO", tenpoCd);

                    this.Fill(dt, command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("GetRegisteredFiles Select error", ex);
            }

            return dt;
        }
        #endregion
    }
}