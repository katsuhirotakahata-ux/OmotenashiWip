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
            List<OC9L00213DTO> list = this.DbContext.OC9L00213.GetOC9L00213(kaisyaCd, tenpoCd, rttCd);
            OC9L00213Model model = new OC9L00213Model();
            model.visitorList = new List<OC9L00213VisitorModel>();
            foreach (OC9L00213DTO dto in list)
            {
                OC9L00213VisitorModel visitor = new OC9L00213VisitorModel();
                visitor.rttCd = dto.rttCd;
                visitor.kaotutiCd = dto.kaotutiCd;
                visitor.cstmrCd = dto.cstmrCd;
                visitor.okyakuseKn = dto.okyakuseKn;
                visitor.okyakumeKn = dto.okyakumeKn;
                visitor.okyakuseKj = dto.okyakuseKj;
                visitor.okyakumeKj = dto.okyakumeKj;
                visitor.zokugaraKb = dto.zokugaraKb;
                model.visitorList.Add(visitor);
            }

            DataTable dt = this.DbContext.OC9L00213.GetNotPeggingFaceInfoList(kaisyaCd, tenpoCd);
            List<Lexus.Omotenashi.L0Biz.Models.OC9L00213Model.FaceChipData> Facelist = new List<Lexus.Omotenashi.L0Biz.Models.OC9L00213Model.FaceChipData>();
            if (dt.Rows.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(Facelist, dt);
            }

            // 顔画像パス構築
            string FacePicPath = ConfigurationManager.AppSettings["FacePicturePath"];
            foreach (var item in Facelist)
            {
                item.MjSkaoimg = FacePicPath + item.MjSkaoimg;
            }

            model.FaceAreaData = Facelist;

            return model;
        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="model">保存データ</param>
        public void Commit(OC9L00213Model model)
        {
            List<OC9L00213DTO> list = new List<OC9L00213DTO>();
            foreach (OC9L00213VisitorModel visitor in model.visitorList)
            {
                OC9L00213DTO dto = new OC9L00213DTO();
                dto.rttCd = visitor.rttCd;
                dto.kaotutiCd = visitor.kaotutiCd;
                dto.cstmrCd = visitor.cstmrCd;
                dto.okyakuseKn = visitor.okyakuseKn;
                dto.okyakumeKn = visitor.okyakumeKn;
                dto.okyakuseKj = visitor.okyakuseKj;
                dto.okyakumeKj = visitor.okyakumeKj;
                dto.zokugaraKb = visitor.zokugaraKb;
            }
            this.DbContext.OC9L00213.UpdateOC9L00213(list);
        }

        /// <summary>
        /// 来店客リスト作成
        /// </summary>
        /// <param name="FaceNotifyId">顔通知ID</param>
        /// <param name="RelationVal">続柄コード</param>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <returns></returns>
        public int InsertFaceDragRelationChip(string FaceNotifyId, string RelationVal, int RaitenTutiId)
        {
            int ret = this.DbContext.OC9L00213.InsertFaceDragRelationChip(FaceNotifyId, RelationVal, RaitenTutiId);

            return ret;
        }
    }
}
