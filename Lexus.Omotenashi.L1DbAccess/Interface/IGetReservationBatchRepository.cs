using Lexus.Omotenashi.L1DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Data;

namespace Lexus.Omotenashi.L1DbAccess.Interface
{
    public interface IGetReservationBatchRepository
    {

        /// <summary>
        /// SMBから予約情報を抽出する。
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="lastupdates">最新更新日リスト</param>
        /// <param name="isLexus">レクサス店フラグ</param>
        /// <returns>SMBから取得した予約データのリスト</returns>
        List<GetReservationBatchDTO> GetSMBReservationBatch(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, List<LastestUpdateDTO> lastupdates, bool isLexus);

        /// <summary>
        /// 現行i-CROP-Jから予約情報を抽出する。
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="lstUpdateLatest">最新更新日リスト</param>
        /// <returns>現行i-CROP-Jから取得した予約データのリスト</returns>
        List<GetReservationBatchDTO> GetGenkouICJReservationBatch(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, List<LastestUpdateDTO> lstUpdateLatest);

        /// <summary>
        /// 次期i-CROP-J予約情報の項目変換、顧客車両情報抽出
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="lstUpdateLatest">最新更新日リスト</param>
        /// <param name="serverUrl">サーバURL</param>
        /// <param name="sessionId">セッションId</param>
        /// <returns>次期i-CROP-J予約データのリスト</returns>
        List<GetReservationBatchDTO> GetJikiICJReservationBatch(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, List<LastestUpdateDTO> lstUpdateLatest, string serverUrl, string sessionId);

        List<CodeKubunDTO> GetCodeKubunListDB(string cdKaisya, string idList);

        List<ReservationCheckTantoDTO> GetReservationModifiedTBAZ006M(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo);

        List<ReservationCheckMekaDTO> GetReservationModifiedTBSA012G(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo);
        List<ReservationCheckMekaDTO> GetReservationModifiedTBSA011G(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo);

        List<ReservationDeleteCheckDTO> GetReservationDeletedTBSA001G(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo);

        /// <summary>
        /// ストール予約DB、来店予定DBから来店予定日情報を取得
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="DD_LastupdateFrom">最新更新日自</param>
        /// <param name="DD_LastupdateTo">最新更新日至</param>
        /// <returns></returns>
        List<ReservationDeleteCheckDTO> GetReservationModifiedYoyakuDt(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo);

        /// <summary>
        /// バッチで作成した予約を取得する
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="CD_Smbyoyaku">SMB予約ID</param>
        /// <param name="DT_Yoyaku">予約年月日</param>
        /// <returns>予約情報</returns>
        Lexus.Omotenashi.L1DbAccess.DTO.ReservationDTO GetYoyaku(string CD_Kaisya, string CD_Tenpo, string CD_Smbyoyaku, string DT_Yoyaku);
        List<string> GetYoyakuId(string CD_Kaisya, string CD_Tenpo, string CD_Smbyoyaku);
        string GetWalkInServiceId(string CD_Kaisya, string CD_Tenpo, string CD_Cstmr, string CD_Vcl);

        /// <summary>
        /// ナンバーからおもてなし_顧客基本とおもてなし_車両基本を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        DataTable GetCarAndCostomerInfoForOmotenashi(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo);

        /// <summary>
        /// SMBの単位(ストール表示区分)を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>SMBの単位(0:ストール単位 1:エンジニア単位)</returns>
        string GetSmbUnit(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 顧客関連性情報の取得(本人以外)
        /// </summary>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns>顧客関連性情報</returns>
        DataTable IsHasTVWL013T(decimal cdVcl, decimal cdCstmr);

        /// <summary>
        /// 顧客関連性の新規・更新処理
        /// </summary>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdKanrenCstmr">関連顧客ID</param>
        /// <returns>処理結果件数</returns>
        int MergeTVWL013T(decimal cdVcl, decimal cdCstmr, decimal cdKanrenCstmr);

        /// <summary>
        /// 除外ストールマスタから取込対象外ストールNo取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>取込対象外ストールNoリスト</returns>
        List<int> GetOutStallNoList(string cdKaisya, string cdTenpo);
    }
}
