using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30341;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Views
{
    /// <summary>
    /// お客様行先管理画面(外出客リストタブ)
    /// </summary>
    public interface ISC9L30341Repository
    {
        /// <summary>
        /// 外出客リストの取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        List<SC9L30341_Visitor_DTO> GetAllTenpoOutCustomer(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 外出客リストの取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="target">検索対象</param>
        /// <param name="word">検索条件</param>
        /// <param name="isKanji">漢字フラグ</param>
        /// <returns></returns>
        List<SC9L30341_Visitor_DTO> GetAllTenpoOutCustomer(string kaisyaCd, string tenpoCd, int target, string word, bool isKanji);

        /// <summary>
        /// 外出客リストの取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="target">検索対象</param>
        /// <param name="word">検索条件</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="chipNo">チップ番号</param>
        /// <param name="isKanji">漢字フラグ</param>
        /// <returns></returns>
        List<SC9L30341_Visitor_DTO> GetAllTenpoOutCustomer(string kaisyaCd, string tenpoCd, int target, string word, decimal rttId, decimal chipNo, bool isKanji);

        /// <summary>
        /// 外出エリア情報の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        SC9L30341_TENPO_OUT_DTO GetOutTenpo(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 戻り先エリア情報の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="tAreaCd">戻り先店内エリアコード</param>
        /// <returns></returns>
        SC9L30341_TENPO_OUT_DTO GetReturnTFloorCd(string kaisyaCd, string tenpoCd, string tAreaCd);

        /// <summary>
        /// 駐車エリアマスタ取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        List<SC9L30341_PAREA_DTO> GetPAreaMaster(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 車両ステータスデータ存在確認
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="vclCd">車両ID</param>
        /// <returns></returns>
        decimal SelectVehicleData(string kaisyaCd, string tenpoCd, decimal vclCd);

        /// <summary>
        /// カギ、駐車エリアコード更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="updateClm">更新対象(0: 鍵, 1: 駐車エリア)</param>
        /// <param name="param">更新値</param>
        /// <returns></returns>
        int UpdateVehicleData(string kaisyaCd, string tenpoCd, decimal rttId, int updateClm, string param);

        /// <summary>
        /// 車両ステータス作成
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="setClm">設定対象区分</param>
        /// <param name="param">設定値</param>
        /// <returns></returns>
        int InsertVehicleData(string kaisyaCd, string tenpoCd, decimal vclCd, decimal rttId, int setClm, string param);

        /// <summary>
        /// 車両ステータス初期化
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="updateClm">更新対象区分</param>
        /// <param name="param">更新値</param>
        /// <returns></returns>
        int ReSetVehicleData(string kaisyaCd, string tenpoCd, decimal vclCd, decimal rttId, int updateClm, string param);
    }
}
