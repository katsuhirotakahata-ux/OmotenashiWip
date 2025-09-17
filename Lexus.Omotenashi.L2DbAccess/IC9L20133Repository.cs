using System.Data.Common;
using System.Text;
using System;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess.Interface;

namespace Lexus.Omotenashi.L2DbAccess
{
    /// <summary>
    /// ゲートカメラ別ウォッチ表示選択状態登録データアクセス
    /// </summary>
    public class IC9L20133Repository : BaseRepository, IIC9L20133Repository
    {
        /// <summary>
        /// 初期化処理を行います。
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L20133Repository(BaseDbAccessContext context) : base(context)
        {
        }

        /// <summary>
        /// ゲートカメラ別ウォッチ表示選択状態を削除
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>件数</returns>
        public int DeleteGateCameraWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = @"
    DELETE FROM TVWL230T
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
        /// ゲートカメラ別ウォッチ表示選択状態を登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="gCameraCd">ゲートカメラコード</param>
        /// <param name="selectionFlag">選択フラグ</param>
        /// <returns>件数</returns>
        public int InsertGateCameraWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, string gCameraCd, string selectionFlag)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = @"
INSERT INTO TVWL230T (
      CD_HANBAITEN
    , CD_KAISYA
    , CD_TENPO
    , CD_SYAIN
    , CD_GCAMERA
    , FL_SELECT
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
    , :CD_GCAMERA
    , :FL_SELECT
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
                cmd.Add(":CD_GCAMERA", gCameraCd);
                cmd.Add(":FL_SELECT", selectionFlag);
                cmd.Add(":CD_SKSISYA", UserId);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_SKSIKINO", ProgramId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                return ExecuteNonQuery(cmd);
            }
        }
    }
}
