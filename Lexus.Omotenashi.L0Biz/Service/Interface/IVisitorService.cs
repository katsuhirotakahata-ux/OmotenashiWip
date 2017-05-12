using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.Visitor;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IVisitorService
    {

        /// <summary>
        /// ステータス初期化処理(受付完了用)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="Trigger">1:受付完了、2:詳細画面</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="vehicleId">予約ID</param>
        /// <param name="WorkCompDate">null:予約なし、null以外:予約あり</param>
        /// <param name="WorkNo">null:予約なし、null以外:予約あり</param>
        /// <param name="pAreaCd">初期登録エリア</param>
        /// <returns></returns>
        //int SetInitStatusAcceptComp(string kaisyaCd, string tenpoCd
        //                , decimal rttCd, decimal cstmrCd, decimal? vehicleId
        //                , string pAreaCd = null, string WorkCompDate = null, int? WorkNo = null);


        /// <summary>
        /// ステータス初期化処理(受付完了用)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="vehicleId">車両ID</param>
        /// <param name="floorCd">移動先フロアコード</param>
        /// <param name="pAreaCd">初期駐車エリアコード</param>
        /// <param name="WorkCompDate">洗車計画日</param>
        /// <param name="WorkNo">洗車No</param>
        /// <returns></returns>
        SetinitStatusAcceptCompResult SetInitStatusAcceptComp(string kaisyaCd, string tenpoCd
                                                            , decimal rttCd, decimal cstmrCd, decimal? vehicleId, string floorCd, string tAreaCd
                                                            , string pAreaCd = null, string WorkCompDate = null, int? WorkNo = null);

        /// <summary>
        /// ステータス初期化処理(詳細画面用)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        //int SetInitStatus(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd);

        /// <summary>
        /// ステータス初期化処理(ナンバー通知用)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        SetInitStatusResult SetInitStatus(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd, decimal? vehicleId, string pAreaCd = null);

        /// <summary>
        /// 来店者単位でデータを削除する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        int DelVisitor(string kaisyaCd, string tenpoCd, decimal rttCd, decimal[] cstmrCd);

        /// <summary>
        /// メインチップに表示する顧客の顔写真情報を登録する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        int SetMainChipCustomer(string kaisyaCd, string tenpoCd, decimal rttCd);

        /// <summary>
        /// 来店者登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns></returns>
        int CreateVisitor(string kaisyaCd, string tenpoCd, decimal[] cstmrCd);

        /// <summary>
        /// 外出エリア移動
        /// </summary>
        /// <param name="cp">共通キークラス</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="chipNo">チップNo</param>
        /// <returns></returns>
        OutAreaModel SetOutArea(CommonParameter cp, decimal rttCd, decimal chipNo);
    }
}
