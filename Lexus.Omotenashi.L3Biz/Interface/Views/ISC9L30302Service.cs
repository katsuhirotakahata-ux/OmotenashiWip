using System.Collections.Generic;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30302;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;

namespace Lexus.Omotenashi.L3Biz.Service.Interface.Views
{
    public interface ISC9L30302Service
    {
        /// <summary>
        /// 来店者情報取得
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        IEnumerable<Visitor> GetVisitorInfo(CommonKey ck, IEnumerable<ChipKey> chipKeys);
        IEnumerable<Visitor> GetVisitorInfo(CommonKey ck, decimal rttId, decimal chipNo);

        /// <summary>
        /// 全エリア情報取得
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="withData"></param>
        /// <returns></returns>
        IEnumerable<Area> GetAreaLayout(CommonKey ck, string layoutId = "0");
        /// <summary>
        /// エリア単位情報取得
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        Area GetAreaData(CommonKey ck, string layoutId = "0", string areaCd = null);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="ck"></param>
        /// <returns></returns>
        IEnumerable<Area> GetAllAreaData(CommonKey ck, string layoutId);
        /// <summary>
        /// 退店登録
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="ro"></param>
        /// <returns></returns>
        int RegistOutside(CommonKey ck, RegistOutside ro, RegistDeliveredCar veDelivery, bool nousya);
        /// <summary>
        /// 店内お客様位置登録
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="va"></param>
        /// <returns></returns>
        int MoveVisitor(CommonKey ck, VisitorAreaInfo va, string prevTAreaCd, decimal? vehicle);
        /// <summary>
        /// 担当SC紐づけ情報登録
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="cs"></param>
        /// <returns></returns>
        int SetStaffBindInfo(CommonKey ck, decimal rttCd, string syainCd, string oprKb);
        /// <summary>
        /// スタッフスケジュール取得
        /// </summary>
        /// <param name="ck"></param>
        /// <returns></returns>
        IEnumerable<Staff> GetStaffData(CommonKey ck);
        /// <summary>
        /// 満席フラグ設定
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="cdArea"></param>
        /// <param name="kbManseki"></param>
        /// <returns></returns>
        int SetMansekiFlag(CommonKey ck, string areaCd, string kbManseki);
        /// <summary>
        /// チップ統合
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        /// <remarks>
        /// </remarks>
        int MergeChip(CommonKey ck, int rttId, decimal chipNo, string areaCd);
        /// <summary>
        /// 指定チップの店内エリアコードを取得する
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        IEnumerable<string> GetAreaCode(CommonKey ck, int rttId, bool includeOut);
        /// <summary>
        /// TODOステータス設定
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="category"></param>
        /// <returns></returns>
        int SetTodoStatus(CommonKey ck, int rttId, string category);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="rttId"></param>
        /// <param name="cstmrId"></param>
        /// <returns></returns>
        IEnumerable<string> GetCompanionImage(CommonKey ck, decimal rttId, decimal cstmrId);

        /// <summary>
        /// レイアウト設定IDを取得する
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="syainCd"></param>
        string GetLayoutId(CommonKey ck, string syainCd);

        /// <summary>
        /// 無料洗車予約の有無を確認する
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        SC9L30302Model.WashReserv GetFreeWash(CommonKey ck, decimal rttId);

        /// <summary>
        /// 洗車予約キャンセル
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="noWash"></param>
        /// <returns></returns>
        int CancelWash(CommonKey ck, decimal cdVcl, string washPlan, int noWash);

        /// <summary>
        /// 車両のステータス
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="rtt"></param>
        /// <param name="vcl"></param>
        /// <returns></returns>
        int GetVehicleNousyaStatus(CommonKey ck, decimal rtt, decimal? vcl);

        /// <summary>
        /// 車両のステータス
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="rtt"></param>
        /// <param name="vcl"></param>
        /// <returns></returns>
        List<SC9L30302_VehicleStatus> GetVehicleStatus(CommonKey ck, List<SC9L30302_VehicleInfo> veInfo);

        /// <summary>
        /// 作業完了日時初期化
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        int ClearWorkEnd(decimal rttId);
    }
}
