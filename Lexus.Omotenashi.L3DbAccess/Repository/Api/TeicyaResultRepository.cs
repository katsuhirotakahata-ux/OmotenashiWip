using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface.Api;
using Lexus.Omotenashi.L3DbAccess.Repository.Api;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ITeicyaResultRepository _teicyaResult = null;
        public ITeicyaResultRepository teicyaResult
        {
            get { return _teicyaResult ?? (_teicyaResult = new TeicyaResultRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Api
{
    class TeicyaResultRepository : L3BaseRepository, ITeicyaResultRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="conn"></param>
        public TeicyaResultRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 来店者_店内情報の更新
        /// </summary>
        /// <param name="dto">来店者_店内情報テーブルDTO</param>
        /// <param name="nextTeicyaTime">次回呈茶予定までの間隔</param>
        /// <param name="isTeicyaTime">時間経過による呈茶必要</param>
        /// <returns>更新件数</returns>
        public int UpdateVisitorTenpoInfo(VisitorTenpoInfoT_DTO dto, string nextTeicyaTime, string isTeicyaTime)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"-- 呈茶実績登録(AC9L30316)
                UPDATE
                  TVWL310T
                SET
                  CD_TABLENO   = :NO_TABLE,
                  KB_TSIJI     = :KB_TSIJI,
                  DT_NTEICYA   =
                    CASE
                    WHEN :KB_TEI = :ACT
                      THEN SYSTIMESTAMP + :DT_NEXT / 1440
                      ELSE DT_NTEICYA
                      END,
                  DT_KOSIN     = SYSTIMESTAMP,
                  CD_KSNSYA    = :CD_KSNSYA,
                  CD_KSNKINO   = :CD_KSNKINO
                WHERE
                      CD_KAISYA = :CD_KAISYA
                  AND CD_TENPO  = :CD_TENPO
                  AND CD_RTT    = :CD_RTT";

            cmd.Add(":CD_KAISYA", dto.CdKaisya);
            cmd.Add(":CD_TENPO", dto.CdTenpo);
            cmd.Add(":CD_RTT", dto.CdRtt);
            cmd.Add(":NO_TABLE", dto.NoTable);
            cmd.Add(":KB_TSIJI", dto.KbTeicyaSiji);
            cmd.Add(":CD_KSNSYA", dto.CdKsnsya);
            cmd.Add(":CD_KSNKINO", dto.CdKsnkino);

            cmd.Add(":KB_TEI", isTeicyaTime);
            cmd.Add(":ACT", L3Constant.MJ_SETVALUE.ID_0002.ACT);
            cmd.Add(":DT_NEXT", nextTeicyaTime);

            // コマンド実行
            int count = this.ExecuteNonQuery(cmd);
            return count;
        }

        /// <summary>
        /// 来店者/同伴者ステータスを更新する
        /// </summary>
        /// <param name="dto">来店者/同伴者ステータスDTO</param>
        /// <returns>更新件数</returns>
        public int UpdateVisitorStatus(VisitorStatusT_DTO dto)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"-- 呈茶実績登録(AC9L30316)
                UPDATE
                  TVWL301T
                SET
                  KB_THUYO    = :KB_THUYO,
                  DT_TJISSEKI =
                    CASE
                    WHEN :KB_THUYO = :THUYO
                      THEN SYSTIMESTAMP
                      ELSE DT_TJISSEKI
                      END,
                  CD_DRINK    =
                    CASE
                    WHEN :KB_THUYO = :THUYO
                      THEN :CD_DRINK
                      ELSE CD_DRINK
                      END,
                  DT_KOSIN    = SYSTIMESTAMP,
                  CD_KSNSYA   = :CD_KSNSYA,
                  CD_KSNKINO  = :CD_KSNKINO
                WHERE
                      CD_KAISYA = :CD_KAISYA
                  AND CD_TENPO  = :CD_TENPO
                  AND CD_RTT    = :CD_RTT
                  AND CD_CSTMR  = :CD_CSTMR";

            // 更新内容
            cmd.Add(":KB_THUYO", dto.KbThuyou);
            cmd.Add(":CD_DRINK", dto.CdDrink);
            cmd.Add(":CD_KSNSYA", dto.CdKsnsya);
            cmd.Add(":CD_KSNKINO", dto.CdKsnkino);

            // 更新条件
            cmd.Add(":CD_KAISYA", dto.CdKaisya);
            cmd.Add(":CD_TENPO", dto.CdTenpo);
            cmd.Add(":CD_RTT", dto.CdRtt);
            cmd.Add(":CD_CSTMR", dto.CdCustomer);
            cmd.Add(":THUYO", L3Constant.DB.KB_THUYO.NECESSARY);

            // コマンド実行
            int count = this.ExecuteNonQuery(cmd);
            return count;
        }

        /// <summary>
        /// 呈茶実績履歴を追加する
        /// </summary>
        /// <param name="dto">呈茶実績履歴DTO</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>作成件数</returns>
        public int InsertTeicyaActualHistory(TeicyaActualHistoryT_DTO dto)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"-- 呈茶実績登録(AC9L30316)
                INSERT INTO TVWL303T (
                  NO_SEQ,
                  CD_KAISYA,
                  CD_TENPO,
                  CD_RTT,
                  CD_CSTMR,
                  CD_DRINK,
                  CD_TAREA,
                  CD_TABLENO,
                  DT_TEICYA,
                  DT_SAKUSEI,
                  DT_KOSIN,
                  CD_SKSISYA,
                  CD_KSNSYA,
                  CD_SKSIKINO,
                  CD_KSNKINO
                )
                VALUES (
                  Teicya_Actual_History_SeqNo.NEXTVAL,
                  :CD_KAISYA,
                  :CD_TENPO,
                  :CD_RTT,
                  :CD_CSTMR,
                  :CD_DRINK,
                  :CD_TAREA,
                  :CD_TABLENO,
                  SYSTIMESTAMP,
                  SYSTIMESTAMP,
                  SYSTIMESTAMP,
                  :CD_SKSISYA,
                  :CD_KSNSYA,
                  :CD_SKSIKINO,
                  :CD_KSNKINO
                )";

            cmd.Add(":CD_KAISYA", dto.CdKaisya);
            cmd.Add(":CD_TENPO", dto.CdTenpo);
            cmd.Add(":CD_RTT", dto.CdRtt);
            cmd.Add(":CD_CSTMR", dto.CdCustomer);
            cmd.Add(":CD_DRINK", dto.CdDrink);
            cmd.Add(":CD_TAREA", dto.CdTArea);
            cmd.Add(":CD_TABLENO", dto.NoTable);
            cmd.Add(":CD_SKSISYA", dto.CdSksisya);
            cmd.Add(":CD_KSNSYA", dto.CdKsnsya);
            cmd.Add(":CD_SKSIKINO", dto.CdSksikino);
            cmd.Add(":CD_KSNKINO", dto.CdKsnkino);

            // コマンド実行
            int count = this.ExecuteNonQuery(cmd);
            return count;
        }
    }
}
