using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// OC9L00212_受付情報部品 ビジネスロジック
    /// </summary>
    public class OC9L00212Service : BaseService<L0ServiceContext, L0DbAccessContext>, IOC9L00212Service
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public OC9L00212Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// 来店目的コード10：サービス
        /// </summary>
        private const string CONST_MOKUTEKICD_10 = "10";

        /// <summary>
        /// 来店目的コード20：洗車
        /// </summary>
        private const string CONST_MOKUTEKICD_20 = "20";

        /// <summary>
        /// 待ち
        /// </summary>
        private const string CONST_MATIAZUKARIKB_MATI = "1";


        /// <summary>
        /// 預かり
        /// </summary>
        private const string CONST_MATIAZUKARIKB_AZUKARI = "2";

        /// <summary>
        /// 読込
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="mokutekiCd">来店目的コード</param>
        /// <param name="mokutekiName">来店目的名称</param>
        /// <param name="MatiGaisyutuKbn">待ち外出区分</param>
        /// <param name="ModoriDate">戻り予定日</param>
        /// <param name="ModoriTime">戻り予定時間</param>
        /// <returns></returns>
        public OC9L00212Model Load(string kaisyaCd, string tenpoCd, decimal rttCd, decimal mokutekiCd,
            string mokutekiName, string MatiGaisyutuKbn, string ModoriDate, string ModoriTime)
        {

            var dto = this.DbContext.OC9L00212.GetOC9L00212(kaisyaCd, tenpoCd, rttCd);
            var model = new OC9L00212Model();

            //来店通知．受付ステータスが「00：未処理」「10：お出迎え中」「20：ウォッチ受付済」の場合	
            //if (dto.cdUkest == L2Constant.TVWL225TConst.CD_UKEST.Untreated
            // || dto.cdUkest == L2Constant.TVWL225TConst.CD_UKEST.Welcome
            // || dto.cdUkest == L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete)
            //{
            //    //    来店通知．来店予定有フラグが「１：有」の場合		
            //    if (dto.fgYotei == L2Constant.TVWL225TConst.FG_YOTEI.On)
            //    {
            //        //        来店予定リスト．来店目的コードが「10:サービス」「20:洗車」の場合	
            //        if (dto.mokutekiCd == CONST_MOKUTEKICD_10 || dto.mokutekiCd == CONST_MOKUTEKICD_20)
            //        {
            //            //【画面表示項目一覧】表示パターン①
            //            //待ち/預かり						パラメータ．待ち/外出区分
            //            model.matiazukariKb = MatiGaisyutuKbn;
            //            //戻り予定日						パラメータ．戻り予定日
            //            model.modoriDd = ModoriDate;
            //            //戻り予定時間						パラメータ．戻り予定時間
            //            model.modoriTm = ModoriTime;
            //            //その他ご用命						来店予定リスト．SMBその他ご用命
            //            model.sntagymeMj = dto.mjSntagyme;
            //        }
            //        else
            //        {
            //            //上記以外		
            //            //【画面表示項目一覧】表示パターン②	
            //            //待ち/預かり						パラメータ．待ち/外出区分
            //            model.matiazukariKb = MatiGaisyutuKbn;
            //            //戻り予定日						パラメータ．戻り予定日
            //            model.modoriDd = ModoriDate;
            //            //戻り予定時間						パラメータ．戻り予定時間
            //            model.modoriTm = ModoriTime;
            //            //その他ご用命						空欄
            //            model.sntagymeMj = string.Empty;
            //        }
            //    }
            //    else
            //    {
            //        //上記以外		
            //        //【画面表示項目一覧】表示パターン②	
            //        //待ち/預かり						パラメータ．待ち/外出区分
            //        model.matiazukariKb = MatiGaisyutuKbn;
            //        //戻り予定日						パラメータ．戻り予定日
            //        model.modoriDd = ModoriDate;
            //        //戻り予定時間						パラメータ．戻り予定時間
            //        model.modoriTm = ModoriTime;
            //        //その他ご用命						空欄
            //        model.sntagymeMj = string.Empty;
            //    }
            //}
            //else
            //{
            //    //上記以外			
            //    //【画面表示項目一覧】表示パターン③	
            //    //待ち/預かり						来店通知．受付時待ち預かり区分
            //    model.matiazukariKb = dto.matiazukariKb;
            //    //戻り予定日						来店通知．受付時戻り予定日
            //    model.modoriDd = dto.modoriDd;
            //    //戻り予定時間						来店通知．受付時戻り予定時間
            //    model.modoriTm = dto.modoriTm;
            //    //その他ご用命						来店通知．受付時その他ご用命
            //    model.sntagymeMj = dto.sntagymeMj;
            //}

            //待ち/預かり						来店通知．受付時待ち預かり区分
            model.matiazukariKb = dto.matiazukariKb;
            //戻り予定日						来店通知．受付時戻り予定日
            model.modoriDd = dto.modoriDd;
            //戻り予定時間						来店通知．受付時戻り予定時間
            model.modoriTm = dto.modoriTm;
            //その他ご用命						来店通知．受付時その他ご用命
            model.sntagymeMj = dto.sntagymeMj;

            model.kaisyaCd = kaisyaCd;
            model.tenpoCd = tenpoCd;
            model.rttCd = rttCd;
            model.mokutekiCd = mokutekiCd;
            model.mokutekiMj = mokutekiName;

            //ご用命入力補助マスタ データ取得
            var list = this.DbContext.OC9L00212.GetInputAssistanceList(kaisyaCd, tenpoCd);
            model.InputAssistanceList = list;

            // 来店予定有フラグ
            model.fgYotei = dto.fgYotei;

            // 顧客ID
            model.cstmrCd = dto.cstmrCd;
            // 車両ID
            model.vclCd = dto.vclCd;

            return model;
        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="model">保存データ</param>
        public void Commit(OC9L00212Model model)
        {
            // 該当の来店通知情報を取得
            var dto = this.ServiceContext.ReceptionService.GetRaitenTuti(model.rttCd);

            if (L2Constant.TVWL225TConst.CD_UKEST.Untreated.Equals(dto.CdUkest) ||
                L2Constant.TVWL225TConst.CD_UKEST.Welcome.Equals(dto.CdUkest) ||
                L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete.Equals(dto.CdUkest))
            {
                // 受付前の場合は、同一顧客車両の来店通知情報を全て更新する
                this.DbContext.OC9L00212.UpdateOC9L00212(
                    model.kaisyaCd, model.tenpoCd, model.rttCd, model.mokutekiCd, model.mokutekiMj,
                    model.matiazukariKb, model.modoriDd, model.modoriTm, model.sntagymeMj, dto.CdCstmr, dto.CdVcl);
            }
            else
            {
                // 受付後の場合は、対象の来店通知情報を更新する
                this.DbContext.OC9L00212.UpdateOC9L00212(
                    model.kaisyaCd, model.tenpoCd, model.rttCd, model.mokutekiCd, model.mokutekiMj,
                    model.matiazukariKb, model.modoriDd, model.modoriTm, model.sntagymeMj, 0, 0);
            }
        }
    }
}
