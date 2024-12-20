using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IFaceAuthenticationRepository
    {
        /// <summary>
        /// 顔画像の来店チップへの紐づけ処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <param name="okyakuSeiKana">お客様カナ姓</param>
        /// <param name="okyakuMeiKana">お客様カナ名</param>
        /// <param name="okyakuMeiKanji">お客さま名漢字</param>
        /// <param name="zokugaraKbn">続柄区分</param>
        /// <returns>来店チップへ紐づけた顧客ID</returns>
        decimal LinkFacePicToVisitChip(string kaisyaCd, string tenpoCd, decimal raitenTutiId, decimal kaoTutiId
            , string okyakuSeiKana, string okyakuMeiKana, string okyakuMeiKanji, string zokugaraKbn);

        /// <summary>
        /// 来店チップに紐づく顔画像情報の更新処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <param name="okyakuSeiKana">お客様カナ姓</param>
        /// <param name="okyakuMeiKana">お客様カナ名</param>
        /// <param name="okyakuMeiKanji">お客さま名漢字</param>
        /// <param name="zokugaraKbn">続柄区分</param>
        /// <returns>更新した顧客ID</returns>
        decimal UpdateFacePicFromVisitChip(string kaisyaCd, string tenpoCd, decimal raitenTutiId, decimal kaoTutiId, string okyakuSeiKana, string okyakuMeiKana, string okyakuMeiKanji, string zokugaraKbn);

        /// <summary>
        /// 来店チップに紐づく顔画像の紐づけ解除処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <returns>処理結果</returns>
        int UnLinkFacePicFromVisitChip(string kaisyaCd, string tenpoCd, decimal raitenTutiId, decimal kaoTutiId);

        /// <summary>
        /// 顔通知履歴のステータスチェック処理
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <param name="status">チェック対象のステータス</param>
        /// <returns>
        /// 引数[kaoTutiId]に該当する顔通知履歴のステータスが
        /// 引数[status]と一致する場合Ture
        /// 上記以外の場合 False
        /// </returns>
        bool KaoTutiRirekiStatusCheck(decimal kaoTutiId, string[] statusCdList);

        /// <summary>
        /// 顔通知情報の紐づけチェック
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <param name="isDragRtt">来店通知チップドラッグフラグ</param>
        /// <returns>
        /// 引数[KaoTutiId]に該当する顔通知履歴が
        /// 既に来店通知情報と紐づいている場合Ture
        /// 上記以外の場合 False
        /// </returns>
        bool KaoInfoAssignCheck(decimal KaoTutiId, bool isDragRtt);

        /// <summary>
        /// 来店客リストの存在チェック
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="KaoTutiId">顔通知ID</param>
        bool ExistRaitenKyakuList(decimal raitenTutiId, decimal KaoTutiId);
        
        /// <summary>
        /// 来店客リストを取得
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns></returns>
        DataTable GetRaitenKyakuList(decimal raitenTutiId);

        /// <summary>
        /// 顔画像の削除処理
        /// </summary>
        /// <param name="cdKaoTuti">顔通知ID</param>
        /// <returns></returns>
        void FacePicDelete(decimal cdKaoTuti);

        /// <summary>
        /// 顔画像の非通知処理
        /// </summary>
        /// <param name="cdKaoTuti">顔通知ID</param>
        /// <returns></returns>
        void FacePicNonNotification(decimal cdKaoTuti);

        /// <summary>
        /// 未紐付け顔画像情報取得リスト
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="stData">取得開始日時</param>
        /// <param name="edDate">取得終了日時</param>
        /// <param name="excludedCameraList">除外カメラコードリスト</param>
        /// <returns></returns>
        DataTable GetUnLinkedFaceInfoList(string kaisyaCd, string tenpoCd, DateTime stData, DateTime edDate, string[] excludedCameraList);

        /// <summary>
        /// 来店通知に紐づく来店_客リストを削除する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>処理結果</returns>
        int AllDeleteVisitCustomerList(decimal cdRtt);

        /// <summary>
        /// 来店客リストを作成する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdKaoTuti">顔通知ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="kbZokugara">続柄区分</param>
        /// <returns></returns>
        int CreateVisitCustomer(decimal cdRtt, decimal cdKaoTuti, decimal cdCstmr, string kbZokugara);

        /// <summary>
        /// 来店客リストを更新する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdKaoTuti">顔通知ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="kbZokugara">続柄区分</param>
        /// <returns></returns>
        int UpdateVisitCustomer(decimal cdRtt, decimal cdKaoTuti, decimal cdCstmr, string kbZokugara);

        /// <summary>
        /// 来店通知に紐づく顔画像情報を取得する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>来店通知に紐づく顔画像情報</returns>
        DataTable GetLinkedFaceInfoList(decimal cdRtt);

        /// <summary>
        /// 顔通知履歴を更新する。
        /// </summary>
        /// <param name="cdKaoTuti">顔通知ID</param>
        /// <param name="kbZyoutai">続柄区分</param>
        /// <returns></returns>
        int UpdateFaceNotificationHistory(decimal cdKaoTuti, string kbZyoutai);
        
        /// <summary>
        /// 同一グループIDの顔画像を削除(非表示)する
        /// </summary>
        /// <param name="cdKaotuti">顔通知ID</param>
        /// <param name="cdGroup">グループID</param>
        /// <returns></returns>
        int DeleteFacePicSameGroupId(decimal cdKaotuti, decimal cdGroup);
        
        /// <summary>
        /// 顔通知履歴情報を取得
        /// </summary>
        /// <param name="cdKaotuti">顔通知ID</param>
        /// <returns></returns>
        TVWL226TDTO GetFaceNotificationHistory(decimal cdKaotuti);

        /// <summary>
        /// アバター用の固定アイコンを取得します
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        DataTable GetAvatarIconList(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 顔通知情報の紐づけチェック
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdKaotuti">顔通知ID</param>
        /// <returns>
        /// 引数[KaoTutiId]に該当する顔アイコンマスタに
        /// 存在する場合 Ture
        /// 上記以外の場合 False
        /// </returns>
        bool IsAvatarIcon(string kaisyaCd, string tenpoCd, decimal cdKaotuti);

        /// <summary>
        /// 顔グループを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdGroup">グループID</param>
        /// <returns>顔情報</returns>
        DataTable GetFaceInfoListByGroupId(string kaisyaCd, string tenpoCd, string cdGroup);

        /// <summary>
        /// 対象のグループの顔画像優先表示設定を解除する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdGroup">グループID</param>
        /// <returns></returns>
        int ClearPrioritySetting(string kaisyaCd, string tenpoCd, decimal cdGroup);

        /// <summary>
        /// 顔画像優先表示設定を更新
        /// </summary>
        /// <param name="cdKaotuti">顔通知ID</param>
        /// <param name="fgYuusen">優先表示フラグ</param>
        /// <returns></returns>
        int SetPrioritySetting(decimal cdKaotuti, string fgYuusen);

        /// <summary>
        /// おもてなし顧客基本の顔関連情報更新
        /// </summary>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdKaotoroku">顔登録ID</param>
        /// <param name="mjSkaoimg">顔画像(S)パス</param>
        /// <param name="mjLkaoimg">顔画像(L)パス</param>
        /// <param name="mjSskaoimg">顔画像(SS)パス</param>
        /// <returns></returns>
        int UpdateOmotenashiCustomerFaceInfo(decimal cdCstmr, decimal cdKaotoroku, string mjSkaoimg, string mjLkaoimg, string mjSskaoimg);

        /// <summary>
        /// 顧客関連顔情報を取得する
        /// </summary>
        /// <param name="kaoTourokuId">顔登録ID</param>
        /// <returns>取得結果</returns>
        DataTable GetKokyakuKanrenKaoInfo(decimal kaoTourokuId);

        /// <summary>
        /// 顧客関連顔情報をマージする
        /// </summary>
        /// <param name="kaoTourokuId">顔登録ID</param>
        /// <returns>取得結果</returns>
        int MergeKokyakuKanrenKaoInfo(decimal IdKaotuti, decimal cdCstmr, decimal IdKaotouroku, string kbZokugara);

        /// <summary>
        /// 顧客関連顔情報を削除する
        /// </summary>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdKaotoroku">顔登録ID</param>
        /// <returns></returns>
        int DeleteKokyakuKanrenKaoInfo(decimal cdCstmr, decimal cdKaotoroku);
    }
}
