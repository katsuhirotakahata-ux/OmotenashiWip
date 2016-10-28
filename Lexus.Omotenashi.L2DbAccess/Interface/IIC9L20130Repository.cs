using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        /// <param name="kaotutiCd">顔通知ID</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiDt">顔通知日時</param>
        /// <param name="kaoTourokuId">顔登録ID</param>
        /// <param name="kaoImageSPath">顔画像(S)パス</param>
        /// <param name="kaoImageLPath">顔画像(L)パス</param>
        /// <param name="zyotaiKb">状態区分</param>
        /// <param name="userId">ユーザID</param>
        /// <param name="programId">プログラムID</param>
        void SaveKaoTuti(decimal kaotutiCd, string kaisyaCd, string tenpoCd, DateTime tutiDt, decimal kaoTourokuId, string kaoImageSPath, string kaoImageLPath, string zyotaiKb, string userId, string programId);

        /// <summary>
        /// 顔通知履歴の顔通知ID用にシーケンスを取得
        /// </summary>
        /// <returns>シーケンス</returns>
        decimal GetSequence(DbTransaction trans = null);

        /// <summary>
        /// おもてなし_顧客基本を取得する
        /// </summary>
        /// <param name="kaoTourokuId">顔登録ID</param>
        /// <returns>取得結果</returns>
        DataTable GetKokyakuKihon(decimal kaoTourokuId);

        // <summary>
        /// 顧客関連性を取得する
        /// </summary>
        /// <param name="kokyakuId">顧客ID</param>
        /// <returns>取得結果</returns>
        DataTable GetKokyakuKanrensei(decimal kokyakuId);

        /// <summary>
        /// 来店通知を取得する
        /// </summary>
        /// <param name="syaryoId">車両ID</param>
        /// <param name="ownKokyakuId">顧客ID(使用者)</param>
        /// <returns>取得結果</returns>
        DataTable GetRaitenTuti(decimal syaryoId, decimal ownKokyakuId);

        /// <summary>
        /// 受信した情報がDBの登録情報に紐付く場合、
        /// おもてなし_顧客基本の更新と来店_客リストの登録を実施する
        /// </summary>
        /// <param name="kaoTourokuId">顔登録ID</param>
        /// <param name="kaoImageSPath">顔画像(S)パス</param>
        /// <param name="kaoImageLPath">顔画像(L)パス</param>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <param name="kokyakuId">顧客ID</param>
        /// <param name="kana">氏名カナ</param>
        /// <param name="knj">氏名漢字</param>
        /// <param name="zokugaraKb">続柄区分</param>
        /// <param name="userId">ユーザID</param>
        /// <param name="programId">プログラムID</param>
        void UpdateKokyakuKihonAndInsertRaitenkyakuList(decimal kaoTourokuId, string kaoImageSPath, string kaoImageLPath, decimal raitenTutiId, decimal kaoTutiId, decimal kokyakuId, string kana, string knj, string zokugaraKb, string userId, string programId);

        /// <summary>
        /// おもてなし_顧客基本を更新する
        /// </summary>
        /// <param name="kaoTourokuId">顔登録Id</param>
        /// <param name="kaoImageSPath">顔画像(S)パス</param>
        /// <param name="kaoImageLPath">顔画像(L)パス</param>
        /// <param name="userId">ユーザID</param>
        /// <param name="programId">プログラムID</param>
        int UpdateKokyakuKihon(decimal kaoTourokuId, string kaoImageSPath, string kaoImageLPath, string userId, string programId);

        /// <summary>
        /// 来店_客リストを登録する
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="kokyakuId">顧客ID</param>
        /// <param name="kana">氏名カナ</param>
        /// <param name="knj">氏名漢字</param>
        /// <param name="zokugaraKb">続柄区分</param>
        /// <param name="userId">ユーザID</param>
        /// <param name="programId">プログラムID</param>
        void SaveRaitenKyakuList(decimal raitenTutiId, decimal kaoTutiId, decimal kokyakuId, string kana, string knj, string zokugaraKb, string userId, string programId);
    }
}
