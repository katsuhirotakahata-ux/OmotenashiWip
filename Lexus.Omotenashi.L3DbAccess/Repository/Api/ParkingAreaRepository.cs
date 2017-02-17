using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.Transaction;
using Lexus.Omotenashi.L3DbAccess.Interface.Api;
using Lexus.Omotenashi.L3DbAccess.Repository.Api;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IParkingAreaRepository _parkingArea = null;
        public IParkingAreaRepository parkingArea
        {
            get { return _parkingArea ?? (_parkingArea = new ParkingAreaRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Api
{
    /// <summary>
    /// 駐車場エリア登録API
    /// </summary>
    public class ParkingAreaRepository : L3BaseRepository, IParkingAreaRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public ParkingAreaRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 駐車場エリア登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="nextPAreaCd">移動先駐車エリアコード</param>
        /// <returns>駐車場エリア登録DTO</returns>
        public AC9L30401_DTO GetVehicleInfo(string kaisyaCd, decimal vclCd, string nextPAreaCd)
        {
            DbCommand cmd = Connection.CreateCommand();

            cmd.CommandText =
                @"-- 駐車エリア登録　車両情報取得(AC9L30401-1)
                SELECT
                  L225T.CD_UMOKUTEKI, -- 受付時来店目的コード
                  L306T.CD_STTSWORK,  -- 作業ステータスコード
                  L306M.KB_PAREA,     -- 駐車場区分
                  L306M_NEXT.KB_PAREA NEXT_KB_PAREA,-- 移動先の駐車場区分
                  L306T.CD_RTT,       -- 来店通知ID
                  L306T.DT_LASTWASH,  -- 洗車場最終入場日時
                  L306T.DT_SERVCEND,  -- サービス作業終了日時
                  L306T.KB_KAISOST,   -- 回送ステータス区分
                  L306T.CD_ORGPAREA,  -- 回送元駐車エリアコード
                  L306T.CD_DSTPAREA,  -- 回送先駐車エリアコード
                  L306T.CD_KASYAIN,   -- 回送応対社員コード
                  L306T.KB_SMBLINK    -- SMB関連区分
                FROM
                  TVWL306T L306T
                INNER JOIN TVWL306M L306M -- 現在の駐車場区分取得
                        ON L306T.CD_KAISYA = L306M.CD_KAISYA
                       AND L306T.CD_TENPO  = L306M.CD_TENPO
                       AND L306T.CD_PAREA  = L306M.CD_PAREA
                INNER JOIN TVWL306M L306M_NEXT -- 移動先の駐車場区分取得
                        ON L306T.CD_KAISYA = L306M_NEXT.CD_KAISYA
                       AND L306T.CD_TENPO  = L306M_NEXT.CD_TENPO
                       AND L306M_NEXT.CD_PAREA  = :CD_PAREA
                LEFT  JOIN TVWL225T L225T
                        ON L306T.CD_RTT    = L225T.CD_RTT
                WHERE
                      L306T.CD_KAISYA = :CD_KAISYA
                  AND L306T.CD_VCL    = :CD_VCL";

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_VCL", vclCd);
            cmd.Add(":CD_PAREA", nextPAreaCd);

            var dt = new DataTable();
            Fill(dt, cmd);

            var dto = new AC9L30401_DTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            return dto;
        }

        /// <summary>
        /// 駐車場エリア登録(車両ステータス更新)
        /// </summary>
        /// <param name="dto">車両ステータスDTO</param>
        /// <param name="currentSttsWork">変更前作業ステータス</param>
        /// <param name="purpose">受付時来店目的コード</param>
        /// <param name="smbKb">SMB関連区分</param>
        /// <param name="currentPAreaKb">現在の駐車場区分</param>
        /// <param name="nextPAreaKb">移動先駐車場区分</param>
        /// <returns>更新件数</returns>
        public int UpdatePargkingArea(VehicleStatusT_DTO dto, string currentSttsWork, string purpose, string smbKb, string currentPAreaKb, string nextPAreaKb)
        {

            var sb = new StringBuilder();
            DbCommand cmd = Connection.CreateCommand();

            sb.AppendLine("-- 駐車場エリア登録　車両ステータス更新(AC9L30401-2)");
            sb.AppendLine("UPDATE");
            sb.AppendLine("  TVWL306T L306T");
            sb.AppendLine("SET");
            sb.AppendLine("  L306T.CD_PAREA    = :CD_PAREA,   -- 駐車エリアコード");
            sb.AppendLine("  L306T.KB_KAISOST  = :KB_KAISOST, -- 回送ステータス区分");
            sb.AppendLine("  L306T.DT_KSIJI    = NULL,        -- 回送指示日時");
            sb.AppendLine("  L306T.CD_ORGPAREA = NULL,        -- 回送元駐車エリアコード");
            sb.AppendLine("  L306T.CD_DSTPAREA = NULL,        -- 回送先駐車エリアコード");
            sb.AppendLine("  L306T.CD_KASYAIN  = NULL,        -- 回送社員コード");

            // 来店目的が「サービス」かつ、移動元が「ストール」かつ、作業ステータスが「完了 以外」かつ、SMBとの連携状態　0：連携無しの場合
            if (purpose == L3Constant.DB_L2.CD_MOKUTEKI.SERVICE &&
                currentPAreaKb == L3Constant.DB.KB_PAREA.STOLE &&
                //currentSttsWork != L3Constant.DB.CD_STTSWORK.COMPLETE &&
                currentSttsWork != L3Constant.DB.CD_STTSWORK.WIPE_COMPLETE && // TODO: 洗車ステータス変更対応
                smbKb == L3Constant.DB.KB_SMBLINK.NONE)
            {
                sb.AppendLine("  L306T.DT_SERVCEND = SYSTIMESTAMP,-- 整備終了日時");
            }

            // 来店目的が「サービス」かつ、移動先が「洗車場」かつ、作業ステータスが「完了 以外」場合
            if (purpose == L3Constant.DB_L2.CD_MOKUTEKI.SERVICE &&
                nextPAreaKb == L3Constant.DB.KB_PAREA.WORK &&
                //currentSttsWork != L3Constant.DB.CD_STTSWORK.COMPLETE)
                currentSttsWork != L3Constant.DB.CD_STTSWORK.WIPE_COMPLETE)  // TODO: 洗車ステータス変更対応
            {
                sb.AppendLine("  L306T.DT_LASTWASH = SYSTIMESTAMP,-- 洗車場最終入場日時");
            }

            // 来店目的が「サービス」か「洗車」の場合
            if ((purpose == L3Constant.DB_L2.CD_MOKUTEKI.SERVICE ||
                purpose == L3Constant.DB_L2.CD_MOKUTEKI.WASH) &&
                dto.CdSttsWork != null)
            {
                sb.AppendLine("L306T.CD_STTSWORK = :CD_STTSWORK, -- 作業ステータス");
                cmd.Add(":CD_STTSWORK", dto.CdSttsWork);
            }

            sb.AppendLine("  L306T.DT_KOSIN   = SYSTIMESTAMP,");
            sb.AppendLine("  L306T.CD_KSNSYA  = :USER_ID,");
            sb.AppendLine("  L306T.CD_KSNKINO = :FUNC_ID");
            sb.AppendLine("WHERE");
            sb.AppendLine("      L306T.CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("  AND L306T.CD_VCL    = :CD_VCL");

            cmd.CommandText = sb.ToString();

            cmd.Add(":CD_PAREA", dto.CdPArea);
            cmd.Add(":KB_KAISOST", dto.KbKaisoSt);
            cmd.Add(":USER_ID", dto.CdSksisya);
            cmd.Add(":FUNC_ID", dto.CdSksikino);
            
            cmd.Add(":CD_KAISYA", dto.CdKaisya);
            cmd.Add(":CD_VCL", dto.CdVcl);

            return ExecuteNonQuery(cmd);
        }

        /// <summary>
        /// 車両移動履歴テーブルに当該データを挿入
        /// </summary>
        /// <param name="dto">車両移動履歴DTO</param>
        public void InsertParkingMoveHistory(VehicleMoveHistoryT_DTO dto)
        {
            DbCommand cmd = Connection.CreateCommand();

            cmd.CommandText =
                @"-- 駐車場エリア登録　車両移動履歴追加(AC9L30401-3)
                INSERT INTO TVWL312T (
                  NO_SEQ,
                  CD_KAISYA,
                  CD_TENPO,
                  CD_VCL,
                  CD_RTT,
                  CD_PAREA,
                  DT_NYUJYO,
                  DT_SAKUSEI,
                  DT_KOSIN,
                  CD_SKSISYA,
                  CD_KSNSYA,
                  CD_SKSIKINO,
                  CD_KSNKINO
                ) VALUES (
                  TVWL312S.NEXTVAL,
                  :CD_KAISYA,
                  :CD_TENPO,
                  :CD_VCL,
                  :CD_RTT,
                  :CD_PAREA,
                  SYSTIMESTAMP,
                  SYSTIMESTAMP,
                  SYSTIMESTAMP,
                  :USER_ID,
                  :USER_ID,
                  :FUNC_ID,
                  :FUNC_ID)";

            cmd.Add(":CD_KAISYA", dto.CdKaisya);
            cmd.Add(":CD_TENPO", dto.CdTenpo);
            cmd.Add(":CD_VCL", dto.CdVcl);
            cmd.Add(":CD_RTT", dto.CdRtt);
            cmd.Add(":CD_PAREA", dto.CdPArea);
            cmd.Add(":USER_ID", dto.CdSksisya);
            cmd.Add(":FUNC_ID", dto.CdSksikino);
            ExecuteNonQuery(cmd);
        }

        /// <summary>
        /// 回送指示履歴テーブルに当該データを挿入
        /// </summary>
        /// <param name="dto">回送指示履歴DTO</param>
        public void InsertKaisoMoveHistory(KaisoHistoryT_DTO dto)
        {
            DbCommand cmd = Connection.CreateCommand();

            cmd.CommandText =
                @"-- 駐車場エリア登録　回送指示履歴追加(AC9L30401-4)
                INSERT INTO TVWL308T (
                  NO_SEQ,
                  CD_KAISYA,
                  CD_TENPO,
                  CD_VCL,
                  CD_RTT,
                  KB_KSSIJI,
                  CD_KSMOTOPA,
                  CD_KSSAKIPA,
                  DT_KSSIJI,
                  CD_KSOSYAIN,
                  DT_SAKUSEI,
                  DT_KOSIN,
                  CD_SKSISYA,
                  CD_KSNSYA,
                  CD_SKSIKINO,
                  CD_KSNKINO
                ) VALUES (
                  TVWL308S.NEXTVAL,
                  :CD_KAISYA,
                  :CD_TENPO,
                  :CD_VCL,
                  :CD_RTT,
                  :KB_KSSIJI,
                  :CD_KSMOTOPA,
                  :CD_KSSAKIPA,
                  SYSTIMESTAMP,
                  :CD_KSOSYAIN,
                  SYSTIMESTAMP,
                  SYSTIMESTAMP,
                  :USER_ID,
                  :USER_ID,
                  :FUNC_ID,
                  :FUNC_ID )";

            cmd.Add(":CD_KAISYA", dto.CdKaisya);
            cmd.Add(":CD_TENPO", dto.CdTenpo);
            cmd.Add(":CD_VCL", dto.CdVehicle);
            cmd.Add(":CD_RTT", dto.CdRtt);
            cmd.Add("KB_KSSIJI", dto.KbKaisoSiji);
            cmd.Add(":CD_KSMOTOPA", dto.CdKaisoOrgParking);
            cmd.Add("CD_KSSAKIPA", dto.CdKaisoDstParking);
            cmd.Add("CD_KSOSYAIN", dto.CdKaisoSyain);
            cmd.Add(":USER_ID", dto.CdSksisya);
            cmd.Add(":FUNC_ID", dto.CdSksikino);
            ExecuteNonQuery(cmd);
        }

        #endregion
    }
}