using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L2DbAccess.DTO;
using System.Data;
using System.Data.Common;

namespace Lexus.Omotenashi.L2DbAccess.Interface
{
    /// <summary>
    /// IC9L20130_顔認証受信APIデータアクセスクラスのインタフェース
    /// </summary>
    public interface IIC9L20130Repository
    {
        /// <summary>
        /// 顔認証カメラから受信した顔情報を登録する
        /// </summary>
        /// </summary>
        /// <param name="kaotutiCd">顔通知ID</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiDt">顔通知日時</param>
        /// <param name="kaoTourokuId">顔登録ID</param>
        /// <param name="kaoImageSPath">顔画像(S)パス</param>
        /// <param name="kaoImageSPath">顔画像(SS)パス</param>
        /// <param name="kaoImageLPath">顔画像(L)パス</param>
        /// <param name="zyotaiKb">状態区分</param>
        /// <param name="cameraCd">カメラコード</param>
        /// <param name="GroupId">グループID</param>
        /// <param name="verifyScore">照合スコア</param>
        void SaveKaoTuti(decimal kaotutiCd, string kaisyaCd, string tenpoCd, DateTime tutiDt, decimal kaoTourokuId, string kaoImageSPath, string kaoImageLPath, string kaoImageSSPath, string zyotaiKb, string cameraCd, decimal GroupId, decimal verifyScore);

        /// <summary>
        /// 顔通知履歴の顔通知ID用にシーケンスを取得
        /// </summary>
        /// <returns>シーケンス</returns>
        decimal GetSequence();

        /// <summary>
        /// おもてなし_顧客基本を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="kaoTourokuId">顔登録ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>取得結果</returns>
        DataTable GetKokyakuKihon(string kaisyaCd, string tenpoCd, decimal kaoTourokuId, decimal? cstmrCd = null);

        // <summary>
        /// 顧客関連性を取得する
        /// </summary>
        /// <param name="kokyakuId">顧客ID</param>
        /// <returns>取得結果</returns>
        DataTable GetKokyakuKanrensei(decimal kokyakuId);

        /// <summary>
        /// 来店通知を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="ownKokyakuId">顧客ID(使用者)</param>
        /// <returns>取得結果</returns>
        DataTable GetRaitenTuti(string kaisyaCd, string tenpoCd, decimal ownKokyakuId);

        /// <summary>
        /// 来店通知を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="syaryoId">車両ID</param>
        /// <param name="ownKokyakuId">顧客ID(使用者)</param>
        /// <returns>取得結果</returns>
        DataTable GetRaitenTuti(string kaisyaCd, string tenpoCd, decimal syaryoId, decimal ownKokyakuId);

        /// <summary>
        /// 来店_客リストを取得する
        /// </summary>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <param name="GroupId">グループID</param>
        /// <returns>取得結果</returns>
        DataTable GetRaitenKyakuList(decimal? raitenTutiId, decimal GroupId);

        /// <summary>
        /// おもてなし_顧客基本を更新する
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="kaoTourokuId">顔登録ID</param>
        /// <param name="kaoImageSPath">顔画像(S)パス</param>
        /// <param name="kaoImageLPath">顔画像(L)パス</param>
        /// <param name="kaoImageSSPath">顔画像(SS)パス</param>
        int UpdateKokyakuKihon(DbTransaction tx, string kaisyaCd, string tenpoCd, decimal kaoTourokuId, string kaoImageSPath, string kaoImageLPath, string kaoImageSSPath);

        /// <summary>
        /// 来店_客リストを登録する
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="kokyakuId">顧客ID</param>
        /// <param name="kanaSei">お客様カナ姓</param>
        /// <param name="kanaMei">お客様カナ名</param>
        /// <param name="knjName">お客さま名漢字</param>
        /// <param name="zokugaraKb">続柄区分</param>
        void SaveRaitenKyakuList(DbTransaction tx, decimal raitenTutiId, decimal kaoTutiId, decimal kokyakuId, string kanaSei, string kanaMei, string knjName, string zokugaraKb);
    
        /// <summary>
        /// 顔非通知情報
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="id">顔通知ID</param>
        /// <returns>顔非通知情報</returns>
        DataTable GetNonNotifFaceInfo(string kaisyaCd, string tenpoCd, decimal id);

        /// <summary>
        /// 既に削除済みの顔情報か確認する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="groupCd">グループID</param>
        /// <returns></returns>
        bool IsDeleted(string kaisyaCd, string tenpoCd, decimal groupCd);

        /// <summary>
        /// 同一グループIDの顔画像が既に来店通知情報に紐づいているか確認する
        /// </summary>
        /// <param name="groupCd">グループID</param>
        /// <returns></returns>
        bool IsFaceChipAssignToVisitChip(decimal groupCd);

        /// <summary>
        /// 顔認証非通知設定を更新する
        /// </summary>
        /// <param name="kaotutiid">顔通知ID</param>
        /// <param name="kaohitutiid">顔認証非通知ID</param>
        void UpdateNonNotifFaceInfo(decimal kaotutiid, decimal kaohitutiid);

        /// <summary>
        /// 顧客関連顔情報を取得する
        /// </summary>
        /// <param name="kaoTourokuId">顔登録ID</param>
        /// <returns>取得結果</returns>
        DataTable GetKokyakuKanrenKaoInfo(decimal kaoTourokuId);

        /// <summary>
        /// 既にご本人様が来店済みか確認する
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <returns>取得結果</returns>
        DataTable GetRaitenKyakuListPrincipal(decimal raitenTutiId);

        /// <summary>
        /// 来店予定を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="kokyakuId">顧客ID</param>
        /// <returns>取得結果</returns>
        List<ReservationDTO> GetRaitenYotei(string kaisyaCd, string tenpoCd, decimal kokyakuId);
    }
}
