using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2DbAccess.DTO;

namespace Lexus.Omotenashi.L2Biz.Service.Interface
{
    /// <summary>
    /// SC9L20115_来店表示(管理モニター)サービスのInterface
    /// </summary>
    public interface ISC9L20115Service
    {
        /// <summary>
        /// 来店通知チップ表示エリア情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="type">取得区分(00:来店, 10:削除)</param>
        /// <param name="cameraCd">取得除外ゲートカメラコード</param>
        /// <returns>エリア情報</returns>
        SC9L20115AreaData GetAreaData(string kaisyaCd, string tenpoCd, string type, string[] cameraCd = null);

        /// <summary>
        /// アンドン情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        SC9L20115AndonAreaData GetAndonData(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// Push通知処理を実施します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="cameraCode">更新した来店チップのカメラコード</param>
        /// <param name="TutiIdList">通知IDリスト</param>
        /// <param name="tFloorCode">店内フロアコード(店内管理へPush時に使用)</param>
        /// <param name="kbDel">削除区分(店内管理へPush時に使用)</param>
        void ExecutPush(string kaisyaCd, string tenpoCd, decimal raitenTutiId, string cameraCode, Dictionary<string, string> TutiIdList, string tFloorCode = "", string kbDel = "");

        /// <summary>
        /// 来店通知チップ削除処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>更新結果</returns>
        int DeleteVisitChip(decimal RaitenTutiId);

        /// <summary>
        /// 複製先来店通知チップ削除処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>更新結果</returns>
        int DeleteCopyVisitChip(decimal RaitenTutiId, string userId);

        /// <summary>
        /// 来店通知チップ削除取消処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>更新結果</returns>
        int DeleteCancelVisitChip(decimal RaitenTutiId);

        /// <summary>
        /// ゲートカメラ情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cameraList">選択中カメラリスト</param>
        /// <returns></returns>
        List<SC9L20115GateCameraData> GetGateCameraList(string kaisyaCd, string tenpoCd, string[] cameraList);

        /// <summary>
        /// 顔カメラ情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cameraList">選択中カメラリスト</param>
        /// <returns>ゲートカメラ情報</returns>
        List<SC9L20115GateCameraData> GetFaceCameraList(string kaisyaCd, string tenpoCd, string[] cameraList);

        /// <summary>
        /// 入庫来店予約情報取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="dtRaiten">来店日</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>入庫来店予約情報リスト</returns>
        List<SC9L20115NyukoRaitenYoyaku> GetNyuukoRaitenYoyaku(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string dtRaiten, decimal RaitenTutiId);

        /// <summary>
        /// 来店通知IDを取得
        /// </summary>
        decimal GetRaitentuutiId();

        /// <summary>
        /// 来店通知IDをCdVcl,CdCstmrから取得
        /// </summary>
        decimal GetCdRttFromCdVclCdCstmr(string CdKaisya, string TempoCd, decimal? OutCdVcl, decimal? OutCdCstmr);


        /// <summary>
        /// 来店通知を作成
        /// </summary>
        /// <param name="id">新規来店通知ID</param>
        /// <param name="yoyaku">来店予約情報</param>
        /// <param name="RaitenTutiId">出庫来店通知</param>
        /// <returns>作成件数</returns>
        int InsertRaitenTuuti(decimal id, SC9L20115NyukoRaitenYoyaku yoyaku, decimal RaitenTutiId);

        /// <summary>
        /// 来店通知ID更新
        /// </summary>
        /// <param name="Yoyakuid">予約ID</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns>更新件数</returns>
        int UpdateRaitenTutiId(decimal Yoyakuid, decimal RaitenTutiId);

        /// <summary>
        /// 顔登録ID取得
        /// </summary>
        /// <param name="kokyakuId">顧客ID</param>
        /// <returns>顔登録ID</returns>
        decimal CheckKaoToroku(decimal kokyakuId);

        /// <summary>
        /// 顧客基本登録有無取得
        /// </summary>
        /// <param name="kokyakuId">顧客ID</param>
        /// <returns>顔登録有無</returns>
        bool CheckKokyakuKihon(decimal kokyakuId);

        /// <summary>
        /// 車両情報結合
        /// </summary>
        /// <param name="dropRaitenTutiId">ドロップ先来店通知ID</param>
        /// <param name="dropSyaryoId">ドロップ先車両ID</param>
        /// <param name="dragKokyakuId">ドラッグ元顧客ID</param>
        /// <param name="dragRaitenTutiId">ドラッグ元来店通知ID</param>
        void CombineCarInfo(decimal dropRaitenTutiId, decimal dropSyaryoId, decimal dragKokyakuId, decimal dragRaitenTutiId);

        /// <summary>
        /// 来店通知の車両情報マージ
        /// </summary>
        /// <param name="dropRaitenTutiId">ドロップ先来店通知ID</param>
        /// <param name="dragRaitenTutiId">ドラッグ元来店通知ID</param>
        void CombineChipCarInfo(decimal dropRaitenTutiId, decimal dragRaitenTutiId);

        /// <summary>
        /// 今回来店のみ顔紐づけ処理
        /// </summary>
        /// <param name="draggedFaceList">ドラッグ元顔リスト</param>
        /// <param name="dropRaitenTutiId">ドロップ先来店通知ID</param>
        /// <param name="dropKokyakuId">ドロップ先顧客ID</param>
        /// <param name="dragRaitenTutiId">ドラッグ元来店通知ID</param>
        void TempRegisterFaceLink(List<FaceChipData> draggedFaceList, decimal dropRaitenTutiId, decimal dropKokyakuId, decimal dragRaitenTutiId);

        /// <summary>
        /// 予約削除済処理
        /// </summary>
        /// <param name="yoyakuId">予約ID</param>
        void UpdateDeleteYoyaku(decimal yoyakuId);

        /// <summary>
        /// 来店客リスト削除
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        void DeleteRaitenkyaku(decimal raitenTutiId);

        /// <summary>
        /// 顧客基本の顔情報を更新
        /// </summary>
        /// <param name="kaotorokuId">顔登録ID</param>
        /// <param name="kokyakuId">顧客ID</param>
        void UpdateKokyakuKihonKao(decimal kaotorokuId, decimal kokyakuId);

        /// <summary>
        /// 新着のお知らせの告知対象か判定した値を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdSyain">社員コード</param>
        bool IsNoticeRecipient(string cdKaisya, string cdSyain);

        /// <summary>
        /// システムURLマスタよりポータルサイトURLを取得
        /// </summary>
        string GetPortalURL();
    }
}
