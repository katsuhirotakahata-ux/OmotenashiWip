using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IFaceAuthenticationService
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
        /// <exception cref="ArgumentException">引数エラーの場合に送出する。</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する。</exception>
        decimal LinkFacePicToVisitChip(string kaisyaCd, string tenpoCd, decimal raitenTutiId, decimal kaoTutiId, string okyakuSeiKana, string okyakuMeiKana, string okyakuMeiKanji, string zokugaraKbn);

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
        /// <returns>来店チップへ紐づけた顧客ID</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する。</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する。</exception>
        decimal UpdateFacePicFromVisitChip(string kaisyaCd, string tenpoCd, decimal raitenTutiId, decimal kaoTutiId, string okyakuSeiKana, string okyakuMeiKana, string okyakuMeiKanji, string zokugaraKbn, bool isNew);

        /// <summary>
        /// 来店チップに紐づく顔画像の紐づけ解除処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <returns>処理結果</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する。</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する。</exception>
        string UnLinkFacePicFromVisitChip(string kaisyaCd, string tenpoCd, decimal raitenTutiId, decimal kaoTutiId);

        /// <summary>
        /// 来店チップに紐づく全ての顔画像の紐づけ解除処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns>処理結果</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する。</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する。</exception>
        string AllUnLinkFacePicFromVisitChip(string kaisyaCd, string tenpoCd, decimal raitenTutiId);

        /// <summary>
        /// 顔画像情報紐づけ時の排他チェック
        /// </summary>
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <returns>排他エラーの場合False</returns>
        bool KaoHimodukeExclusiveCheck(decimal KaoTutiId);

        /// <summary>
        /// 顔画像情報紐づけ情報更新時の排他チェック
        /// </summary>
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <returns>排他エラーの場合False</returns>
        bool KaoHimodukeUpdateExclusiveCheck(decimal raitenTutiId, decimal kaoTutiId);

        /// <summary>
        /// 顔画像情報紐づけ解除時の排他チェック
        /// </summary>
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <returns>排他エラーの場合False</returns>
        bool KaoHimodukeCancelExclusiveCheck(decimal raitenTutiId, decimal kaoTutiId);

        /// <summary>
        /// 顔画像の削除処理
        /// </summary>
        /// <param name="cdKaoTuti">顔通知ID</param>
        /// <returns></returns>
        string FacePicDelete(decimal cdKaoTuti);

        /// <summary>
        /// 顔画像の非通知処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdKaoTuti">顔通知ID</param>
        /// <returns></returns>
        string FacePicNonNotification(string kaisyaCd, string tenpoCd, decimal cdKaoTuti);

        /// <summary>
        /// 未紐付け顔画像情報取得リスト
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="excludedCameraList">除外カメラコードリスト</param>
        /// <returns>未紐付け顔画像情報リスト</returns>
        List<FaceChipData> GetUnLinkedFaceInfoList(string kaisyaCd, string tenpoCd, string[] excludedCameraList);

        /// <summary>
        /// 来店通知の紐付け済顔情報の更新処理
        /// </summary>
        /// <param name="data">来店通知に紐づく顔画像データ</param>
        /// <returns></returns>
        string UpdateLinkedFaceInfo(VisitNoticeLinkedFaceData data);

        /// <summary>
        /// 来店通知に紐づく顔画像情報を取得する
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>来店通知に紐づく顔画像情報</returns>
        List<FaceChipData> GetLinkedFaceInfoList(decimal cdRtt);

        /// <summary>
        /// アバター用の固定アイコンを取得します
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        List<FaceChipData> GetAvatarIconList(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 来店通知のダミーの顔紐付け情報を作成
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns></returns>
        string CreateLinkedDummyFaceInfo(decimal cdRtt);

        /// <summary>
        /// 顔グループ、最新5件顔画像を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdGroup">グループID</param>
        /// <returns>顔グループ</returns>
        List<FaceChipData> GetGroupFaceInfoList(string cdKaisya, string cdTenpo, string cdGroup);

        /// <summary>
        /// 顔画像の優先表示設定処理
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdGroup">顔グループID</param>
        /// <param name="cdKaoTuti">顔通知ID</param>
        /// <returns>処理結果</returns>
        string UpdateFacePicPriorityConfirm(string cdKaisya, string cdTenpo, decimal cdGroup, decimal cdKaoTuti);
    }
}
