using System.Data.Common;
using System.Text;
using System;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// 工程別ウォッチ表示選択状態登録データアクセス
    /// </summary>
    public class IC9L00305Repository : BaseRepository, IIC9L00305Repository
    {
        /// <summary>
        /// 初期化処理を行います。
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L00305Repository(BaseDbAccessContext context) : base(context)
        {
        }

        /// <summary>
        /// 工程別ウォッチ表示選択状態を削除
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>件数</returns>
        public int DeleteProcessWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = @"
    DELETE FROM TVWL045T
     WHERE CD_HANBAITEN  = :CD_HANBAITEN
       AND CD_KAISYA  = :CD_KAISYA
       AND CD_TENPO   = :CD_TENPO
       AND CD_SYAIN   = :CD_SYAIN
";
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_SYAIN", shainCd);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 工程別ウォッチ表示選択状態を登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="processCd">工程コード</param>
        /// <param name="selectionFlag">選択フラグ</param>
        /// <param name="notificationFlag">通知選択フラグ/param>
        /// <param name="ownAssignedOnlyFlag">担当顧客のみ通知選択フラグ</param>
        /// <returns>件数</returns>
        public int InsertProcessWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, string processCd, string selectionFlag, string notificationFlag, string ownAssignedOnlyFlag)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = @"
INSERT INTO TVWL045T (
      CD_HANBAITEN
    , CD_KAISYA
    , CD_TENPO
    , CD_SYAIN
    , CD_PROCESS
    , FL_SELECT
    , FL_NOTI
    , FL_OWNASGONLY
    , DT_SAKUSEI
    , DT_KOSIN
    , CD_SKSISYA
    , CD_KSNSYA
    , CD_SKSIKINO
    , CD_KSNKINO
) VALUES ( 
      :CD_HANBAITEN
    , :CD_KAISYA
    , :CD_TENPO
    , :CD_SYAIN
    , :CD_PROCESS
    , :FL_SELECT
    , :FL_NOTI
    , :FL_OWNASGONLY
    , SYSDATE
    , SYSDATE
    , :CD_SKSISYA
    , :CD_KSNSYA
    , :CD_SKSIKINO
    , :CD_KSNKINO
)
";

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_SYAIN", shainCd);
                cmd.Add(":CD_PROCESS", processCd);
                cmd.Add(":FL_SELECT", selectionFlag);
                cmd.Add(":FL_NOTI", notificationFlag);
                cmd.Add(":FL_OWNASGONLY", ownAssignedOnlyFlag);
                cmd.Add(":CD_SKSISYA", UserId);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_SKSIKINO", ProgramId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }
    }
}
