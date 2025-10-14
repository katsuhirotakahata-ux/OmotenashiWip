using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using System.Configuration;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 来店者情報
    /// </summary>
    public class OC9L00213Service : BaseService<L0ServiceContext, L0DbAccessContext>, IOC9L00213Service
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public OC9L00213Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// 読込
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public OC9L00213Model Load(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            OC9L00213Model model = new OC9L00213Model();

            // 顔画像パス構築
            string FacePicPath = ConfigurationManager.AppSettings["FacePicturePath"];

            List<OC9L00213DTO> list = this.DbContext.OC9L00213.GetOC9L00213(kaisyaCd, tenpoCd, rttCd);
            model.visitorList = new List<OC9L00213VisitorModel>();
            foreach (OC9L00213DTO dto in list)
            {
                OC9L00213VisitorModel visitor = new OC9L00213VisitorModel();
                visitor.rttCd = dto.rttCd;
                visitor.kaotutiCd = dto.kaotutiCd;
                visitor.cstmrCd = dto.cstmrCd;
                visitor.okyakuseKn = dto.okyakuseKn;
                visitor.okyakumeKn = dto.okyakumeKn;
                visitor.okyakumKj = dto.okyakumKj;
                visitor.zokugaraKb = dto.zokugaraKb;
                visitor.skaoimgMj = FacePicPath + dto.skaoimgMj;
                visitor.lkaoimgMj = FacePicPath + dto.lkaoimgMj;
                visitor.ukestCd = dto.ukestCd;
                model.visitorList.Add(visitor);
            }

            List<OC9L00213DTO> nplist = this.DbContext.OC9L00213.GetNotPeggingFaceInfoList(kaisyaCd, tenpoCd, null, null);
            model.nopeggingList = new List<OC9L00213VisitorModel>();

            foreach (OC9L00213DTO dto in nplist)
            {
                OC9L00213VisitorModel nopegging = new OC9L00213VisitorModel();
                nopegging.kaotutiCd = dto.kaotutiCd;
                nopegging.skaoimgMj = FacePicPath + dto.skaoimgMj;
                nopegging.lkaoimgMj = FacePicPath + dto.lkaoimgMj;
                model.nopeggingList.Add(nopegging);
            }

            TVWL010TDTO kokyaku = this.DbContext.OC9L00213.GetSiyosyaInfo(rttCd);

            if (kokyaku != null)
            {
                model.SihosyaKanaSei = kokyaku.KnOkyakuse;
                model.SihosyaKanaMei = kokyaku.KnOkyakume;
                model.SihosyaKanjiMei = kokyaku.KjOkyakum;
            }

            return model;
        }

        /// <summary>
        /// 読込
        /// </summary>
        /// <param name="vclCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        public OC9L00213Model Load(decimal vclCd, decimal cstmrCd)
        {
            OC9L00213Model model = new OC9L00213Model();

            // 顔画像パス構築
            string FacePicPath = ConfigurationManager.AppSettings["FacePicturePath"];

            List<OC9L00213DTO> list = this.DbContext.OC9L00213.GetOC9L00213_Kanren(vclCd, cstmrCd);
            model.visitorList = new List<OC9L00213VisitorModel>();
            foreach (OC9L00213DTO dto in list)
            {
                OC9L00213VisitorModel visitor = new OC9L00213VisitorModel();
                visitor.rttCd = dto.rttCd;
                visitor.kaotutiCd = dto.kaotutiCd;
                visitor.cstmrCd = dto.cstmrCd;
                visitor.okyakuseKn = dto.okyakuseKn;
                visitor.okyakumeKn = dto.okyakumeKn;
                visitor.okyakumKj = dto.okyakumKj;
                visitor.zokugaraKb = dto.zokugaraKb;
                visitor.skaoimgMj = FacePicPath + dto.skaoimgMj;
                visitor.lkaoimgMj = FacePicPath + dto.lkaoimgMj;
                visitor.ukestCd = dto.ukestCd;
                visitor.kentiDt = dto.kentiDt;
                visitor.kokyakuMemo = dto.kokyakuMemo;
                model.visitorList.Add(visitor);
            }

            return model;
        }

        /// <summary>
        /// 未紐づけ顔画像情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="JogaiKaoTutiId">取得除外顔通知IDリスト</param>
        /// <returns></returns>
        public OC9L00213Model GetNotPeggingFaceInfoList(string kaisyaCd, string tenpoCd, string[] JogaiKaoTutiId, string[] cameraCdList, string groupCd = null)
        {
            OC9L00213Model model = new OC9L00213Model();

            // 顔画像パス構築
            string FacePicPath = ConfigurationManager.AppSettings["FacePicturePath"];

            List<OC9L00213DTO> nplist = this.DbContext.OC9L00213.GetNotPeggingFaceInfoList(kaisyaCd, tenpoCd, JogaiKaoTutiId, cameraCdList);
            model.nopeggingList = new List<OC9L00213VisitorModel>();

            if (groupCd != null)
            {
                nplist = nplist.Where(t => t.GroupCd == groupCd).Take(5).ToList();
            }
            foreach (OC9L00213DTO dto in nplist)
            {
                OC9L00213VisitorModel nopegging = new OC9L00213VisitorModel();
                nopegging.kaotutiCd = dto.kaotutiCd;
                nopegging.GroupCd = dto.GroupCd;
                nopegging.skaoimgMj = FacePicPath + dto.skaoimgMj;
                nopegging.lkaoimgMj = FacePicPath + dto.lkaoimgMj;
                model.nopeggingList.Add(nopegging);
            }
            return model;
        }

        /// <summary>
        /// 来店客リスト作成
        /// </summary>
        /// <param name="FaceNotifyId">顔通知ID</param>
        /// <param name="RelationVal">続柄コード</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns></returns>
        public int InsertFaceDragRelationChip(string FaceNotifyId, string RelationVal, decimal RaitenTutiId)
        {
            int ret = this.DbContext.OC9L00213.InsertFaceDragRelationChip(FaceNotifyId, RelationVal, RaitenTutiId);

            return ret;
        }

        /// <summary>
        /// 来店客リスト削除
        /// </summary>
        /// <param name="FaceNotifyId">顔通知ID</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns></returns>
        public int DelFaceChip(string FaceNotifyId, decimal RaitenTutiId)
        {
            int ret = this.DbContext.OC9L00213.DelFaceChip(FaceNotifyId, RaitenTutiId);

            return ret;
        }

        /// <summary>
        /// 来店客リストを取得
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public List<decimal> GetRaitenKyakuList(decimal rttCd) 
        {
            List<decimal> ret = new List<decimal>();

            // 来店客リストを取得
            DataTable dt = this.DbContext.OC9L00213.GetRaitenKyakuList(rttCd);

            if (dt == null || dt.Rows.Count == 0)
            {
                return ret;
            }

            List<TVWL227TDTO> dto = new List<TVWL227TDTO>();
            CommonUtil.SetDTOListValueFromDataTable(dto, dt);

            foreach (var item in dto)
            {
                ret.Add(item.CdCstmr);
            }

            return ret;
        }

        /// <summary>
        /// 親画面への返却用情報を取得を取得
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns></returns>
        public List<object> GetRetrunValue(decimal rttCd)
        {
            List<object> ret = new List<object>();

            // 来店客リストを取得
            DataTable dt = this.DbContext.OC9L00213.GetRaitenKyakuList(rttCd);

            if (dt == null || dt.Rows.Count == 0)
            {
                return ret;
            }

            List<TVWL227TDTO> dto = new List<TVWL227TDTO>();
            CommonUtil.SetDTOListValueFromDataTable(dto, dt);

            foreach (var item in dto)
            {
                ret.Add(new { KaoTutiId = item.CdKaotuti, CstmrId = item.CdCstmr });
            }

            return ret;
        }
    }
}
