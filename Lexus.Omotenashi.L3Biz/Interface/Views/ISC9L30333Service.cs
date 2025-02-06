using System;
using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30333;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    /// <summary>
    /// お客様行先管理画面(フロア管理タブ)
    /// </summary>
    public interface ISC9L30333Service
    {
        /// <summary>
        /// レイアウト取得
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="floor"></param>
        /// <param name="layoutId"></param>
        /// <returns></returns>
        Layout GetLayout(CommonParameter cp, string floor, string layoutId);

        /// <summary>
        /// レイアウトID取得
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="syainCd"></param>
        /// <returns></returns>
        string GetLayoutId(CommonParameter cp, string syainCd);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        SC9L30337Model GetChipArea(CommonParameter cp, decimal rttId, int chipNo);

        /// <summary>
        /// チップ移動
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="va"></param>
        /// <param name="prevTAreaCd"></param>
        /// <param name="prevTAreaKb"></param>
        /// <returns></returns>
        int MoveArea(CommonParameter cp, VisitorAreaInfo va, string prevTAreaCd, string prevTAreaKb);

        /// <summary>
        /// テーブル移動
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="tsijiKb"></param>
        /// <param name="warningtype"></param>
        /// <param name="fteicyaflg"></param>
        /// <param name="floor"></param>
        /// <param name="fromArea"></param>
        /// <param name="fromAreaKb"></param>
        /// <param name="fromTable"></param>
        /// <param name="fromTeicyaAlertKb"></param>
        /// <param name="fromTeicyaAreaKb"></param>
        /// <param name="toArea"></param>
        /// <param name="toAreaKb"></param>
        /// <param name="toTable"></param>
        /// <param name="toTeicyaAlertKb"></param>
        /// <param name="toTeicyaAreaKb"></param>
        /// <returns></returns>
        int MoveTable(CommonParameter cp, decimal rttId, int chipNo, string tsijiKb, string warningtype, string fteicyaflg, string floor,
                      string fromArea, string fromAreaKb, string fromTable, string fromTeicyaAlertKb, string fromTeicyaAreaKb,
                      string toArea, string toAreaKb, string toTable, string toTeicyaAlertKb, string toTeicyaAreaKb);

        /// <summary>
        /// チップコピー
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="cstmrId"></param>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        int CopyChip(CommonParameter cp, decimal rttId, int chipNo, decimal cstmrId, string floorCd, string areaCd, string tableNo);

        /// <summary>
        /// チップ統合
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        int MergeChip(CommonParameter cp, decimal rttId, int chipNo, string floorCd, string areaCd);

        /// <summary>
        /// 移動ボタン取得
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="floor"></param>
        /// <returns></returns>
        IEnumerable<Button> GetButtons(CommonParameter cp, string floor);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="layoutId"></param>
        /// <returns></returns>
        IEnumerable<Lexus.Omotenashi.L3Biz.Models.SC9L30333.Area> GetAreaData(CommonParameter cp, string layoutId);

        /// <summary>
        /// フロア情報取得
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="cdFloor"></param>
        /// <returns></returns>
        Floor GetFloorData(CommonParameter cp, string cdFloor);

        /// <summary>
        /// 来店者情報取得
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        SC9L30337Model GetVisitor(CommonParameter cp, decimal rttId, int chipNo);

        /// <summary>
        /// 来店者情報取得(フロア単位)
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cp"></param>
        /// <param name="floor"></param>
        /// <returns></returns>
        IEnumerable<SC9L30337Model> GetVisitorInFloor(CommonParameter cp, string floor);

        /// <summary>
        /// 来店者情報取得(エリア単位)
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="area"></param>
        /// <returns></returns>
        IEnumerable<SC9L30337Model> GetVisitorInArea(CommonParameter cp, string area);

        /// <summary>
        /// 来店者情報取得(グループ単位)
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        IEnumerable<SC9L30337Model> GetVisitorGroup(CommonParameter cp, decimal rttId);

        /// <summary>
        /// 来店者情報取得(テーブル単位)
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="area"></param>
        /// <param name="table"></param>
        /// <returns></returns>
        IEnumerable<SC9L30337Model> GetVisitorInTable(CommonParameter cp, string area, string table);

        /// <summary>
        /// 同伴者情報取得
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        IEnumerable<SC9L30337Companion> GetCompanions(CommonParameter cp, decimal rttId, int chipNo);

        /// <summary>
        /// 作業報告完了
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="delayCheck"></param>
        /// <param name="compCheck"></param>
        /// <returns></returns>
        int SetWorkCompleteStatus(CommonParameter cp, decimal rttId, int chipNo, string delayCheck, string compCheck);

        /// <summary>
        /// 再呈茶
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="tsiji"></param>
        /// <returns></returns>
        int SetTsiji(CommonParameter cp, decimal rttId, int chipNo, string tsiji);

        /// <summary>
        /// 戻り時間設定
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="rtDate"></param>
        /// <returns></returns>
        int SetReturnTime(CommonParameter cp, decimal rttId, string date, string time);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        decimal GetFreeWash(CommonParameter cp, decimal rttId);

        /// <summary>
        /// SCスタッフ表示区分取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns>0: 表示無し, 1: 表示あり</returns>
        string GetKbShowSc(CommonParameter cp);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="noWash"></param>
        /// <returns></returns>
        int CancelWash(CommonParameter cp, decimal noWash);

        /// <summary>
        /// 移動回数を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="kbTfloor">フロア区分</param>
        /// <param name="cdTfoor">フロアコード</param>
        /// <param name="cdTarea">店内エリアコード</param>
        /// <param name="cdTableNo">テーブルNO</param>
        /// <returns>回数</returns>
        int GetSeatCount(string cdKaisya, string cdTenpo, string kbTfloor, string cdTfoor, string cdTarea, string cdTableNo);

        /// <summary>
        /// 移動履歴を登録
        /// </summary>
        /// <param name="cp">共通パラメータ</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdTarea">店内エリアコード</param>
        /// <param name="cdTableNo">テーブルNO</param>
        /// <param name="cdTfloor">フロアコード</param>
        /// <param name="chipNo">チップNO</param>
        /// <param name="kbTfloor">フロア区分</param>
        void CreateMoveHistory(CommonParameter cp, decimal cdRtt, string cdTarea, string cdTableNo, string cdTfloor, string chipNo, string kbTfloor);

        /// <summary>
        /// 座席またはエリア使用情報取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="kbTfloor">フロア区分</param>
        /// <param name="cdTfloor">フロアコード</param>
        /// <param name="cdTarea">店内エリアコード</param>
        /// <param name="cdTableNo">テーブルNO</param>
        /// <returns>座席使用情報</returns>
        List<SeatList> GetSeatList(string cdKaisya, string cdTenpo, string kbTfloor, string cdTfloor, string cdTarea, string cdTableNo);

        #region 個室予約
        /// <summary>
        /// 個室予約取得(全件取得)
        /// </summary>
        /// <param name="cp"></param>
        /// <returns></returns>
        List<PrivateRoomReservInfo> GetPrivateRoomReservAll(CommonParameter cp);

        /// <summary>
        /// 個室予約情報取得(1件)
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="RttId"></param>
        /// <param name="YoyakuCds"></param>
        /// <returns></returns>
        List<PrivateRoomReservInfo> GetPrivateRoomReserv(CommonParameter cp, string YoyakuCds);
        #endregion

        #region お客様検索
        /// <summary>
        /// 顧客検索
        /// </summary>
        /// <param name="cp">共通キークラス</param>
        /// <param name="target">検索種別</param>
        /// <param name="word">検索入力</param>
        /// <returns>検索結果情報</returns>
        SC9L30342Model GetSearchCstmrInfo(CommonParameter cp, string target, string word);
        #endregion
    }
}
