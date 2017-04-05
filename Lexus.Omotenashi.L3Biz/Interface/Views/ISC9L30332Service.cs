using System;
using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30332;
using Lexus.Omotenashi.L3Biz.Service;

namespace Lexus.Omotenashi.L3Biz.Interface.Views
{
    /// <summary>
    /// 統合画面
    /// </summary>
    public interface ISC9L30332Service
    {
        /// <summary>
        /// 初期パラメータ取得
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        SC9L30332Model GetInitParameter(CommonParameter cp);


        /// <summary>
        /// お客様情報取得(全情報取得)
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="va"></param>
        /// <returns></returns>
        List<SC9L30337Model> GetAllCstmrInfo(CommonParameter cp);

        /// <summary>
        /// お客様情報取得(フロア毎)
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="va"></param>
        /// <returns></returns>
        List<SC9L30337Model> GetTFloorCstmrInfo(CommonParameter cp, string cdTFloor);

        /// <summary>
        /// お客様情報取得(来店通知)
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="va"></param>
        /// <returns></returns>
        List<SC9L30337Model> GetRttCstmrInfo(CommonParameter cp, decimal rttId);

        /// <summary>
        /// お客様情報取得
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="va"></param>
        /// <returns></returns>
        SC9L30337Model GetChipCstmrInfo(CommonParameter cp, decimal rttId, decimal chipNo);

        /// <summary>
        /// 同伴者の写真を取得する
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        List<SC9L30337Companion> GetCompanions(CommonParameter cp, decimal rttId, int chipNo);

        /// <summary>
        /// お客様移動処理
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="va"></param>
        /// <param name="prevTAreaCd"></param>
        /// <returns></returns>
        int MoveVisitor(CommonParameter cp, VisitorAreaInfo va, string prevTAreaCd);

        /// <summary>
        /// 退店登録
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="ro"></param>
        /// <returns></returns>
        int RegistOutside(CommonParameter cp, RegistOutside ro);

        /// <summary>
        /// コピーチップ作成
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="cstmrId"></param>
        /// <param name="areaCd"></param>
        /// <param name="tableNo"></param>
        /// <returns></returns>
        decimal SetCopyChip(CommonParameter cp, decimal rttId, int chipNo, decimal cstmrId, string tFloor, string areaCd, string tableNo);

        /// <summary>
        /// チップ統合
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        int SetMergeChip(CommonParameter cp, decimal rttId, int chipNo, string tFloor, string areaCd);

        /// <summary>
        /// スタッフ情報取得
        /// </summary>
        /// <param name="ck"></param>
        /// <returns></returns>
        //IEnumerable<STAFF> GetStaffData(CommonParameter cp);

        /// <summary>
        /// スタッフ情報取得
        /// </summary>
        /// <param name="ck"></param>
        /// <returns></returns>
        List<STAFF> GetStaffData(CommonParameter cp, string scCode = null);

        /// <summary>
        /// 担当SC紐づけ情報
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="cs"></param>
        /// <returns></returns>
        int SetStaffBindInfo(CommonParameter cp, decimal rttCd, string syainCd, bool Set);

        /// <summary>
        /// 洗車No取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        decimal GetFreeWash(CommonParameter cp, decimal rttId);

        /// <summary>
        /// 予約キャンセル
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="noWash"></param>
        /// <returns></returns>
        int CancelWash(CommonParameter cp, decimal noWash);
    }
}
