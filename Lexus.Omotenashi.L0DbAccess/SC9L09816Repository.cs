using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// SC9L09816_来店目的(SMB)表示設定データアクセス
    /// </summary>
    class SC9L09816Repository : BaseRepository, ISC9L09816Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L09816Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        #region 取得

        /// <summary>
        /// 来店目的情報リストを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="isLexus">レクサス店フラグ</param>
        /// <returns>その他目的情報リスト</returns>
        public List<VisitPurposeInfoDTO> GetRaitenMokutekiInfoList(string cdKaisya, string cdTenpo, bool isLexus)
        {
            List<VisitPurposeInfoDTO> data = new List<VisitPurposeInfoDTO>();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                if (isLexus)
                {
                    command.CommandText = GetRaitenMokutekiInfoListLexusSQL(cdKaisya, cdTenpo);
                }
                else
                {
                    command.CommandText = GetRaitenMokutekiInfoListSQL(cdKaisya, cdTenpo);
                }

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);

                if (!isLexus)
                {
                    command.Add(":NO_SYOHIN_NOT_SET", L1Constant.TVWL103MConst.NO_SYOHIN.NotSet);
                    command.Add(":CD_TEITENSB_NOT_SET", L1Constant.TVWL103MConst.CD_TEITENSB.NotSet);
                    command.Add(":KB_DUO_NOT_SET", L1Constant.TVWL103MConst.KB_DUO.NotSet);
                }

                // 実行
                using (DataTable dt = new DataTable())
                {
                    Fill(dt, command);
                    CommonUtil.SetDTOListValueFromDataTable(data, dt);
                }
            }

            return data;
        }

        #endregion

        #region 更新

        /// <summary>
        /// 来店目的名称変換マスタを作成
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="noSyohin">SMB商品番号</param>
        /// <param name="mJMokuA">通知用来店目的名称(AppleWatch)</param>
        /// <param name="mjMokuP">通知用来店目的名称(PC)</param>
        /// <param name="cdTeitensb">定点整備コード</param>
        /// <param name="kbDuo">DUO区分</param>
        /// <returns>処理結果件数</returns>
        public int CreateRaitenMokutekiHenkanMaster(string cdKaisya, string cdTenpo, string noSyohin, string mJMokuA, string mjMokuP, string cdTeitensb, string kbDuo)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("INSERT ");
                sql.AppendLine("  INTO TVWL103M ( ");
                sql.AppendLine("       CD_HANBAITEN ");
                sql.AppendLine("     , CD_KAISYA ");
                sql.AppendLine("     , CD_TENPO ");
                sql.AppendLine("     , NO_SYOHIN ");
                sql.AppendLine("     , MJ_MOKUA ");
                sql.AppendLine("     , MJ_MOKUP ");
                sql.AppendLine("     , CD_TAREA ");
                sql.AppendLine("     , DT_SAKUSEI ");
                sql.AppendLine("     , DT_KOSIN ");
                sql.AppendLine("     , CD_SKSISYA ");
                sql.AppendLine("     , CD_KSNSYA ");
                sql.AppendLine("     , CD_SKSIKINO ");
                sql.AppendLine("     , CD_KSNKINO ");
                sql.AppendLine("     , CD_TEITENSB ");
                sql.AppendLine("     , KB_DUO ");
                sql.AppendLine("        ) ");
                sql.AppendLine("VALUES ( ");
                sql.AppendLine("       :CD_HANBAITEN ");
                sql.AppendLine("     , :CD_KAISYA ");
                sql.AppendLine("     , :CD_TENPO ");
                sql.AppendLine("     , :NO_SYOHIN ");
                sql.AppendLine("     , :MJ_MOKUA ");
                sql.AppendLine("     , :MJ_MOKUP ");
                sql.AppendLine("     , :CD_TAREA ");
                sql.AppendLine("     , SYSDATE ");
                sql.AppendLine("     , SYSDATE ");
                sql.AppendLine("     , :CD_SKSISYA ");
                sql.AppendLine("     , :CD_KSNSYA ");
                sql.AppendLine("     , :CD_SKSIKINO ");
                sql.AppendLine("     , :CD_KSNKINO ");
                sql.AppendLine("     , :CD_TEITENSB ");
                sql.AppendLine("     , :KB_DUO ");
                sql.AppendLine("        ) ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":NO_SYOHIN", noSyohin);
                command.Add(":MJ_MOKUA", mJMokuA);
                command.Add(":MJ_MOKUP", mjMokuP);
                command.Add(":CD_TAREA", DBNull.Value);
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_TEITENSB", cdTeitensb);
                command.Add(":KB_DUO", kbDuo);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        #endregion

        #region 削除

        /// <summary>
        /// 来店目的名称変換マスタを削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>処理結果件数</returns>
        public int DeleteRaitenMokutekiHenkanMaster(string cdKaisya, string cdTenpo)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" DELETE  ");
                sql.AppendLine("   FROM TVWL103M T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        #endregion

        #endregion

        #region 非公開関数
        /// <summary>
        /// レクサス店向けの来店目的情報取得SQLを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>レクサス店向けの来店目的情報取得SQL</returns>
        private string GetRaitenMokutekiInfoListLexusSQL(string cdKaisya, string cdTenpo)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" SELECT ");
            sql.AppendLine("     M015.CD_KAISYA ");
            sql.AppendLine("    ,M015.CD_TENPO ");
            sql.AppendLine("    ,M015.CD_SVKATEGR ");
            sql.AppendLine("    ,M006.MJ_KATEGRME ");
            sql.AppendLine("    ,M015.NO_SYOHIN ");
            sql.AppendLine("    ,M015.KJ_SYOHINM ");
            sql.AppendLine("    ,M222.KJ_SEIBIMEI ");
            sql.AppendLine("    ,M015.CD_TEITENSB ");
            sql.AppendLine("    ,M015.KB_DUO ");
            sql.AppendLine("    ,M103.MJ_MOKUP ");
            sql.AppendLine("    ,M103.MJ_MOKUA ");
            sql.AppendLine(" FROM TBSA015M M015 ");
            sql.AppendLine(" LEFT JOIN TBSA006M M006 ");
            sql.AppendLine("     ON M015.CD_HANBAITEN = M006.CD_HANBAITEN ");
            sql.AppendLine("     AND M015.CD_KAISYA = M006.CD_KAISYA ");
            sql.AppendLine("     AND M015.CD_SVKATEGR = M006.CD_SVKATEGR ");
            sql.AppendLine(" LEFT JOIN TBFY222M M222  ");
            sql.AppendLine("     ON M015.CD_HANBAITEN = M222.CD_HANBAITEN  ");
            sql.AppendLine("     AND M015.CD_KAISYA = M222.CD_KAISYA  ");
            sql.AppendLine("     AND M015.CD_TEITENSB = M222.CD_TEITENSB  ");
            sql.AppendLine("     AND M015.KB_DUO = M222.KB_DUO  ");
            sql.AppendLine(" LEFT JOIN TVWL103M M103 ");
            sql.AppendLine("     ON M015.CD_HANBAITEN = M103.CD_HANBAITEN ");
            sql.AppendLine("     AND M015.CD_KAISYA = M103.CD_KAISYA ");
            sql.AppendLine("     AND M015.CD_TENPO = M103.CD_TENPO ");
            sql.AppendLine("     AND M015.NO_SYOHIN = M103.NO_SYOHIN ");
            sql.AppendLine(" WHERE M015.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("     AND M015.CD_KAISYA = :CD_KAISYA ");
            sql.AppendLine("     AND M015.CD_TENPO = :CD_TENPO ");
            sql.AppendLine(" ORDER BY M015.CD_SVKATEGR, M015.NO_SYOHIN ");

            return sql.ToString();
        }

        /// <summary>
        /// レクサス店以外向けの来店目的情報取得SQLを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>レクサス店向けの来店目的情報取得SQL</returns>
        private string GetRaitenMokutekiInfoListSQL(string cdKaisya, string cdTenpo)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" SELECT ");
            sql.AppendLine("     M014.CD_KAISYA ");
            sql.AppendLine("    ,:CD_TENPO CD_TENPO ");
            sql.AppendLine("    ,M014.CD_SVKATEGR ");
            sql.AppendLine("    ,M006.MJ_KATEGRME ");
            sql.AppendLine("    ,:NO_SYOHIN_NOT_SET NO_SYOHIN ");
            sql.AppendLine("    ,'' KJ_SYOHINM ");
            sql.AppendLine("    ,M222.KJ_SEIBIMEI ");
            sql.AppendLine("    ,M014.CD_TEITENSB ");
            sql.AppendLine("    ,M014.KB_DUO ");
            sql.AppendLine("    ,M103.MJ_MOKUP ");
            sql.AppendLine("    ,M103.MJ_MOKUA ");
            sql.AppendLine(" FROM TBSA014M M014 ");
            sql.AppendLine(" LEFT JOIN TBSA006M M006 ");
            sql.AppendLine("     ON M014.CD_HANBAITEN = M006.CD_HANBAITEN ");
            sql.AppendLine("     AND M014.CD_KAISYA = M006.CD_KAISYA ");
            sql.AppendLine("     AND M014.CD_SVKATEGR = M006.CD_SVKATEGR ");
            sql.AppendLine(" LEFT JOIN TBFY222M M222  ");
            sql.AppendLine("     ON M014.CD_HANBAITEN = M222.CD_HANBAITEN  ");
            sql.AppendLine("     AND M014.CD_KAISYA = M222.CD_KAISYA  ");
            sql.AppendLine("     AND M014.CD_TEITENSB = M222.CD_TEITENSB  ");
            sql.AppendLine("     AND M014.KB_DUO = M222.KB_DUO  ");
            sql.AppendLine(" LEFT JOIN TVWL103M M103 ");
            sql.AppendLine("     ON M014.CD_HANBAITEN = M103.CD_HANBAITEN ");
            sql.AppendLine("     AND M014.CD_KAISYA = M103.CD_KAISYA ");
            sql.AppendLine("     AND M014.CD_TEITENSB = M103.CD_TEITENSB ");
            sql.AppendLine("     AND M014.KB_DUO = M103.KB_DUO ");
            sql.AppendLine("     AND M103.CD_TENPO = :CD_TENPO ");
            sql.AppendLine(" WHERE M014.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("     AND M014.CD_KAISYA = :CD_KAISYA ");
            sql.AppendLine("     AND M014.CD_TEITENSB <> :CD_TEITENSB_NOT_SET ");
            sql.AppendLine(" UNION ALL ");
            sql.AppendLine(" SELECT ");
            sql.AppendLine("     M015.CD_KAISYA ");
            sql.AppendLine("    ,M015.CD_TENPO ");
            sql.AppendLine("    ,M015.CD_SVKATEGR ");
            sql.AppendLine("    ,M006.MJ_KATEGRME ");
            sql.AppendLine("    ,M015.NO_SYOHIN ");
            sql.AppendLine("    ,M015.KJ_SYOHINM ");
            sql.AppendLine("    ,'' KJ_SEIBIMEI ");
            sql.AppendLine("    ,M015.CD_TEITENSB ");
            sql.AppendLine("    ,:KB_DUO_NOT_SET KB_DUO ");
            sql.AppendLine("    ,M103.MJ_MOKUP ");
            sql.AppendLine("    ,M103.MJ_MOKUA ");
            sql.AppendLine(" FROM TBSA015M M015 ");
            sql.AppendLine(" LEFT JOIN TBSA006M M006 ");
            sql.AppendLine("     ON M015.CD_HANBAITEN = M006.CD_HANBAITEN ");
            sql.AppendLine("     AND M015.CD_KAISYA = M006.CD_KAISYA ");
            sql.AppendLine("     AND M015.CD_SVKATEGR = M006.CD_SVKATEGR ");
            sql.AppendLine(" LEFT JOIN TVWL103M M103 ");
            sql.AppendLine("     ON M015.CD_HANBAITEN = M103.CD_HANBAITEN ");
            sql.AppendLine("     AND M015.CD_KAISYA = M103.CD_KAISYA ");
            sql.AppendLine("     AND M015.CD_TENPO = M103.CD_TENPO ");
            sql.AppendLine("     AND M015.NO_SYOHIN = M103.NO_SYOHIN ");
            sql.AppendLine(" WHERE M015.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("     AND M015.CD_KAISYA = :CD_KAISYA ");
            sql.AppendLine("     AND M015.CD_TENPO = :CD_TENPO ");
            sql.AppendLine("     AND M015.CD_TEITENSB = :CD_TEITENSB_NOT_SET ");
            sql.AppendLine(" ORDER BY CD_SVKATEGR, NO_SYOHIN, CD_TEITENSB, KB_DUO ");

            return sql.ToString();
        }
        #endregion

    }
}
