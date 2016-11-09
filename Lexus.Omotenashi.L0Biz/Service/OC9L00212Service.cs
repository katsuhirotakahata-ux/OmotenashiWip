using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;

namespace Lexus.Omotenashi.L0Biz.Service
{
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
        /// 来店予定有フラグ１：有
        /// </summary>
        private const string CONST_FGYOTEI_YES = "1";

        /// <summary>
        /// 受付ステータス00：未処理
        /// </summary>
        private const string CONST_CDUKEST_00 = "00";

        /// <summary>
        /// 受付ステータス10：お出迎え中
        /// </summary>
        private const string CONST_CDUKEST_10 = "10";

        /// <summary>
        /// 受付ステータス20：ウォッチ受付済
        /// </summary>
        private const string CONST_CDUKEST_20 = "20";

        /// <summary>
        /// 来店目的コード10：サービス
        /// </summary>
        private const int CONST_MOKUTEKICD_10 = 10;

        /// <summary>
        /// 来店目的コード20：洗車
        /// </summary>
        private const int CONST_MOKUTEKICD_20 = 20;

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
        /// <returns></returns>
        public OC9L00212Model Load(string kaisyaCd, string tenpoCd, decimal rttCd, decimal mokutekiCd)
        {

            var dto = this.DbContext.OC9L00212.GetOC9L00212(kaisyaCd, tenpoCd, rttCd, mokutekiCd);
            var model = new OC9L00212Model();

            //来店通知．受付ステータスが「00：未処理」「10：お出迎え中」「20：ウォッチ受付済」の場合	
            if (dto.cdUkest == CONST_CDUKEST_00 || dto.cdUkest == CONST_CDUKEST_10 || dto.cdUkest == CONST_CDUKEST_20)
            {
                //    来店通知．来店予定有フラグが「１：有」の場合		
                if (dto.fgYotei == CONST_FGYOTEI_YES)
                {
                    //        来店予定リスト．来店目的コードが「10:サービス」「20:洗車」の場合	
                    if (dto.mokutekiCd == CONST_MOKUTEKICD_10 || dto.mokutekiCd == CONST_MOKUTEKICD_20)
                    {
                        //            【画面表示項目一覧】表示パターン①
                        //待ち/預かり						TODO判断方法未定	
                        model.matiazukariKb = dto.matiazukariKb;
                        //戻り予定日						来店予定リスト．引渡年月日	
                        model.modoriDd = dto.ddHkyotei;
                        //戻り予定時間						来店予定リスト．引渡時間
                        model.modoriTm = dto.tmHkyotei;
                        //その他ご用命						来店予定リスト．SMBメモ	
                        model.sntagymeMj = dto.mjSmbmem;
                    }
                    else
                    {
                        //        上記以外	
                        //            【画面表示項目一覧】表示パターン②
                        //待ち/預かり						待ち固定
                        model.matiazukariKb = CONST_MATIAZUKARIKB_MATI;
                        //戻り予定日						来店予定リスト．引渡年月日
                        model.modoriDd = dto.ddHkyotei;
                        //戻り予定時間						来店予定リスト．引渡時間
                        model.modoriTm = dto.tmHkyotei;
                        //その他ご用命						空欄
                        model.sntagymeMj = string.Empty;
                    }
                }
                else
                {
                    //    上記以外		
                    //        【画面表示項目一覧】表示パターン③	
                    //待ち/預かり						待ち固定
                    model.matiazukariKb = CONST_MATIAZUKARIKB_MATI;
                    //戻り予定日						本日日付
                    model.modoriDd = DateTime.Now.ToString("MM/DD");
                    //戻り予定時間						空欄
                    model.modoriTm = string.Empty;
                    //その他ご用命						空欄
                    model.sntagymeMj = string.Empty;
                }
            }
            else
            {
                //上記以外			
                //    【画面表示項目一覧】表示パターン④	
                //待ち/預かり						来店通知．受付時待ち預かり区分
                model.matiazukariKb = dto.matiazukariKb;
                //戻り予定日						来店通知．受付時戻り予定日
                model.modoriDd = dto.modoriDd;
                //戻り予定時間						来店通知．受付時戻り予定時間
                model.modoriTm = dto.modoriTm;
                //その他ご用命						来店通知．受付時その他ご用命
                model.sntagymeMj = dto.sntagymeMj;
            }
            model.kaisyaCd = dto.kaisyaCd;
            model.tenpoCd = dto.tenpoCd;
            model.rttCd = dto.rttCd;
            model.mokutekiCd = dto.mokutekiCd;
            model.mokutekiMj = dto.mokutekiMj;
            model.matiazukariKb = dto.matiazukariKb;
            model.modoriDd = dto.modoriDd;
            model.modoriTm = dto.modoriTm;
            model.sntagymeMj = dto.sntagymeMj;

            //ご用命入力補助マスタ データ取得
            var list = this.DbContext.OC9L00212.GetInputAssistanceList(kaisyaCd, tenpoCd, rttCd, mokutekiCd);
            model.InputAssistanceList = list;

            return model;
        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="model">保存データ</param>
        public void Commit(OC9L00212Model model)
        {
            this.DbContext.OC9L00212.UpdateOC9L00212(
                model.kaisyaCd, model.tenpoCd, model.rttCd, model.mokutekiCd,
                model.mokutekiMj, model.matiazukariKb, model.modoriDd, model.modoriTm, model.sntagymeMj);
        }
    }
}
