using System.Collections.Generic;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30341;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    /// <summary>
    /// お客様行先管理画面(退店客リストタブ)
    /// </summary>
    public interface ISC9L30341Service
    {
        /// <summary>
        /// 外出客リスト取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        SC9L30341Model GetViewInfo(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 外出客リスト取得(検索)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="target">検索対象</param>
        /// <param name="word">検索条件</param>
        /// <returns></returns>
        SC9L30341Model GetViewInfo(string cdKaisya, string cdTenpo, int target, string word);

        /// <summary>
        /// 外出客リスト取得(お客様指定)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="target">検索対象</param>
        /// <param name="word">検索条件</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="chipNo">チップ番号</param>
        /// <returns></returns>
        SC9L30341Model GetViewInfo(string cdKaisya, string cdTenpo, int target, string word, decimal rttId, decimal chipNo);

        /// <summary>
        /// 退店登録API呼び出し
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="ro">退店登録クラス</param>
        /// <returns>処理結果</returns>        
        int RegistOutside(CommonParameter cp, List<TaitenCustomer> tList);

        /// <summary>
        /// 応対SC解除
        /// </summary>
        /// <param name="cp">共通キークラス</param>
        /// <param name="tList"></param>
        /// <returns>処理結果</returns>
        int SetScOutaiCancel(CommonParameter cp, List<TaitenCustomer> tList);

        /// <summary>
        /// 外出戻り客　エリア移動
        /// </summary>
        /// <param name="cp">共通キークラス</param>
        /// <param name="va">外出戻り客情報</param>
        /// <param name="prevTAreaCd">移動元エリアコード</param>
        /// <returns>処理結果</returns>
        int ReturnVisitor(CommonParameter cp, VisitorAreaInfo va);

        /// <summary>
        /// PUSH通知番号の取得
        /// </summary>
        /// <returns></returns>
        Dictionary<string, string> GetPushNofityNo();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns>-1: 予約無し, 0以上: 洗車枠数</returns>
        List<decimal> GetFreeWash(CommonParameter cp, List<TaitenCustomer> tList);


        /// <summary>
        /// 洗車枠キャンセル
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId">来店通知ID</param>
        /// <returns></returns>
        int CancelWash(CommonParameter cp, List<TaitenCustomer> tList);


        /// <summary>
        /// 戻り先エリアのエリアコード、フロアコード取得
        /// </summary>
        /// <returns></returns>
        OutTAreaCode GetReturnTFloorCd(CommonParameter cp, string tAreaCd);

        /// <summary>
        /// 外出エリアのエリアコード、フロアコード取得
        /// </summary>
        /// <returns></returns>
        OutTAreaCode GetOutTenpo(CommonParameter cp);


        /// <summary>
        /// 駐車エリアマスタの取得
        /// </summary>
        /// <returns></returns>
        List<PAreaMasterCode> GetPAreaMaster(CommonParameter cp);

        /// <summary>
        /// 車両ステータスデータ存在確認
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="vclCd">車両ID</param>
        /// <returns></returns>
        decimal SelectVehicleData(CommonParameter cp, decimal vclCd);

        /// <summary>
        /// カギ、駐車エリアコード更新
        /// </summary>
        /// <returns></returns>
        int UpdateVehicleData(CommonParameter cp, decimal rttId, int updateClm, string param);

        /// <summary>
        /// 車両ステータス登録
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="SetClm">設定対象(0: 鍵, 1: 駐車エリア)</param>
        /// <param name="param">設定値</param>
        /// <returns></returns>
        int InsertVehicleData(CommonParameter cp, decimal vclCd, decimal rttId, int SetClm, string param);

        /// <summary>
        /// 車両ステータス初期化
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="updateClm">更新対象(0: 鍵, 1: 駐車エリア)</param>
        /// <param name="param">更新値</param>
        /// <returns></returns>
        int ResetVehicleData(CommonParameter cp, decimal vclCd, decimal rttId, int updateClm, string param);
    }
}
