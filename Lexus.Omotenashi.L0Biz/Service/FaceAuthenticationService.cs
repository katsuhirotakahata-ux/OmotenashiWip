using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 顔認証関連共通処理クラス
    /// </summary>
    public class FaceAuthenticationService : BaseService<L0ServiceContext, L0DbAccessContext>, IFaceAuthenticationService
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public FaceAuthenticationService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region 公開定数

        /// <summary>
        /// 終了コード
        /// </summary>
        public static class ResultCode
        {
            /// <summary>
            /// 正常終了
            /// </summary>
            public static readonly string Success = "0";

            /// <summary>
            /// 排他エラー
            /// </summary>
            public static readonly string ExclusiveError = "7000";

        }

        #endregion

        #region 公開関数

        /// <summary>
        /// 顔画像の来店チップへの紐づけ処理
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <param name="okyakuSeiKana">お客様カナ姓</param>
        /// <param name="okyakuMeiKana">お客様カナ名</param>
        /// <param name="okyakuMeiKanji">お客さま名漢字</param>
        /// <param name="zokugaraKbn">続柄区分</param>
        /// <returns>処理結果</returns>
        public string LinkFacePicToVisitChip(string kaisyaCd, string tenpoCd, decimal raitenTutiId, decimal kaoTutiId
            , string okyakuSeiKana, string okyakuMeiKana, string okyakuMeiKanji, string zokugaraKbn)
        {
            // 顔画像の排他チェック
            if (!KaoHimodukeExclusiveCheck(kaoTutiId))
            {
                // 排他エラー
                return ResultCode.ExclusiveError;
            }

            // 顔紐づけ処理
            this.DbContext.FaceAuthenticationRepository.LinkFacePicToVisitChip(kaisyaCd, tenpoCd, raitenTutiId
                , kaoTutiId, okyakuSeiKana, okyakuMeiKana, okyakuMeiKanji, zokugaraKbn);

            return ResultCode.Success;
        }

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
        /// <returns>処理結果</returns>
        public string UpdateFacePicFromVisitChip(string kaisyaCd, string tenpoCd, decimal raitenTutiId, decimal kaoTutiId
            , string okyakuSeiKana, string okyakuMeiKana, string okyakuMeiKanji, string zokugaraKbn) 
        {
            // 顔情報更新処理
            this.DbContext.FaceAuthenticationRepository.UpdateFacePicFromVisitChip(kaisyaCd, tenpoCd, raitenTutiId
                , kaoTutiId, okyakuSeiKana, okyakuMeiKana, okyakuMeiKanji, zokugaraKbn);

            return ResultCode.Success;
        }

        /// <summary>
        /// 来店チップに紐づく顔画像の紐づけ解除処理
        /// </summary>
        /// <param name="raitenTutiId">来店通知ID</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <returns>処理結果</returns>
        public string UnLinkFacePicFromVisitChip(string kaisyaCd, string tenpoCd, decimal raitenTutiId, decimal kaoTutiId)
        {
            // 顔画像の排他チェック
            if (!KaoHimodukeExclusiveCheck(kaoTutiId))
            {
                // 排他エラー
                return ResultCode.ExclusiveError;
            }
            
            // 顔情報紐づけ解除処理
            this.DbContext.FaceAuthenticationRepository.UnLinkFacePicFromVisitChip(kaisyaCd, tenpoCd, raitenTutiId, kaoTutiId);

            return ResultCode.Success;
        }

        /// <summary>
        /// 顔画像情報の排他チェック
        /// </summary>
        /// <param name="KaoTutiId">顔通知ID</param>
        /// <returns></returns>
        public bool KaoHimodukeExclusiveCheck(decimal kaoTutiId)
        {
            // 顔画像のステータスチェック(既に削除されているかチェックする)
            if (this.DbContext.FaceAuthenticationRepository.KaoTutiRirekiStatusCheck(kaoTutiId, "9"))
            {
                // 既に削除済み
                return false;
            }

            // 顔画像の紐づけチェック
            if (this.DbContext.FaceAuthenticationRepository.KaoInfoAssignCheck(kaoTutiId))
            {
                // 既に画像の紐づけ済み
                return false;
            }

            return true;
        }
        #endregion
    }
}
