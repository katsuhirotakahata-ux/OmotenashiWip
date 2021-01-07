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
        /// <returns>その他目的情報リスト</returns>
        public List<VisitPurposeInfoDTO> GetRaitenMokutekiInfoList(string cdKaisya, string cdTenpo)
        {
            List<VisitPurposeInfoDTO> data = new List<VisitPurposeInfoDTO>();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT ");
                sql.AppendLine("      SMB_VISIT.CD_KAISYA ");
                sql.AppendLine("     ,SMB_VISIT.CD_TENPO ");
                sql.AppendLine("     ,SMB_VISIT.CD_SVKATEGR ");
                sql.AppendLine("     ,SMB_VISIT.MJ_KATEGRME ");
                sql.AppendLine("     ,SMB_VISIT.NO_SYOHIN ");
                sql.AppendLine("     ,SMB_VISIT.KJ_SYOHINM ");
                sql.AppendLine("     ,SMB_VISIT.KJ_SEIBIMEI ");
                sql.AppendLine("     ,SMB_VISIT.CD_TEITENSB ");
                sql.AppendLine("     ,SMB_VISIT.KB_DUO ");
                sql.AppendLine("     ,VISIT_CV.MJ_MOKUP ");
                sql.AppendLine("     ,VISIT_CV.MJ_MOKUA ");
                sql.AppendLine("FROM ");
                sql.AppendLine(" (SELECT ");
                sql.AppendLine("        SH.CD_KAISYA ");
                sql.AppendLine("       ,SH.CD_TENPO ");
                sql.AppendLine("       ,SH.CD_SVKATEGR ");
                sql.AppendLine("       ,SC.MJ_KATEGRME ");
                sql.AppendLine("       ,SH.NO_SYOHIN ");
                sql.AppendLine("       ,SH.KJ_SYOHINM ");
                sql.AppendLine("       ,SH.CD_TEITENSB ");
                sql.AppendLine("       ,SH.KB_DUO ");
                sql.AppendLine("       ,SO.KJ_SEIBIMEI ");
                sql.AppendLine("   FROM TBSA015M@AI21J SH ");
                sql.AppendLine("   LEFT JOIN TBSA006M@AI21J SC ");
                sql.AppendLine("     ON SC.CD_KAISYA = SH.CD_KAISYA ");
                sql.AppendLine("    AND SC.CD_SVKATEGR = SH.CD_SVKATEGR ");
                sql.AppendLine("   LEFT JOIN TBFY222M@AI21J SO ");
                sql.AppendLine("     ON SO.CD_KAISYA = SH.CD_KAISYA ");
                sql.AppendLine("    AND SO.CD_TEITENSB = SH.CD_TEITENSB ");
                sql.AppendLine("    AND SO.KB_DUO = SH.KB_DUO ");
                sql.AppendLine("  WHERE SH.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND SH.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND SH.MJ_SAKUJYO = :MJ_SAKUJYO_015M ");
                sql.AppendLine("    AND SC.MJ_YOYKRNKE = :MJ_YOYKRNKE_006M ");
                sql.AppendLine("    AND SC.MJ_SAKUJYO = :MJ_SAKUJYO_006M ");
                sql.AppendLine("  UNION ");
                sql.AppendLine("  SELECT ");
                sql.AppendLine("        SH.CD_KAISYA ");
                sql.AppendLine("       ,:CD_TENPO CD_TENPO ");
                sql.AppendLine("       ,SH.CD_SVKATEGR ");
                sql.AppendLine("       ,SC.MJ_KATEGRME ");
                sql.AppendLine("       ,0 NO_SYOHIN ");
                sql.AppendLine("       ,'' KJ_SYOHINM ");
                sql.AppendLine("       ,SH.CD_TEITENSB ");
                sql.AppendLine("       ,SH.KB_DUO ");
                sql.AppendLine("       ,SO.KJ_SEIBIMEI ");
                sql.AppendLine("   FROM TBSA014M@AI21J SH ");
                sql.AppendLine("   LEFT JOIN TBSA006M@AI21J SC ");
                sql.AppendLine("     ON SC.CD_KAISYA = SH.CD_KAISYA ");
                sql.AppendLine("    AND SC.CD_SVKATEGR = SH.CD_SVKATEGR ");
                sql.AppendLine("   LEFT JOIN TBFY222M@AI21J SO ");
                sql.AppendLine("     ON SO.CD_KAISYA = SH.CD_KAISYA ");
                sql.AppendLine("    AND SO.CD_TEITENSB = SH.CD_TEITENSB ");
                sql.AppendLine("    AND SO.KB_DUO = SH.KB_DUO ");
                sql.AppendLine("  WHERE SH.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND SH.MJ_SAKUJYO = :MJ_SAKUJYO_014M ");
                sql.AppendLine("    AND SC.MJ_YOYKRNKE = :MJ_YOYKRNKE_006M ");
                sql.AppendLine("    AND SC.MJ_SAKUJYO = :MJ_SAKUJYO_006M ");
                sql.AppendLine(" ) SMB_VISIT ");
                sql.AppendLine("   LEFT JOIN TVWL103M VISIT_CV ");
                sql.AppendLine("     ON VISIT_CV.CD_KAISYA = SMB_VISIT.CD_KAISYA ");
                sql.AppendLine("    AND VISIT_CV.CD_TENPO = SMB_VISIT.CD_TENPO ");
                sql.AppendLine("    AND VISIT_CV.NO_SYOHIN = SMB_VISIT.NO_SYOHIN ");
                sql.AppendLine("    AND VISIT_CV.CD_TEITENSB = SMB_VISIT.CD_TEITENSB ");
                sql.AppendLine("    AND VISIT_CV.KB_DUO = SMB_VISIT.KB_DUO ");
                sql.AppendLine("ORDER BY ");
                sql.AppendLine("      SMB_VISIT.CD_SVKATEGR ");
                sql.AppendLine("     ,SMB_VISIT.NO_SYOHIN ");
                sql.AppendLine("     ,SMB_VISIT.CD_TEITENSB ");
                sql.AppendLine("     ,SMB_VISIT.KB_DUO ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":MJ_SAKUJYO_014M", L0Constant.TBSA014MConst.MJ_SAKUJYO.NotDelete);
                command.Add(":MJ_SAKUJYO_015M", L0Constant.TBSA015MConst.MJ_SAKUJYO.NotDelete);
                command.Add(":MJ_YOYKRNKE_006M", L0Constant.TBSA006MConst.MJ_YOYKRNKE.Link);
                command.Add(":MJ_SAKUJYO_006M", L0Constant.TBSA006MConst.MJ_SAKUJYO.NotDelete);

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
                sql.AppendLine("       CD_KAISYA ");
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
                sql.AppendLine("       :CD_KAISYA ");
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
                sql.AppendLine("  WHERE T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        #endregion

        #endregion

        #region 非公開関数

        #endregion

    }
}
