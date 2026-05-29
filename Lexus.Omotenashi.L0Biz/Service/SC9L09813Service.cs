using System;
using System.Collections.Generic;
using System.Linq;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class SC9L09813Service : BaseService<L0ServiceContext, L0DbAccessContext>, ISC9L09813Service
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L09813Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        /// <summary>
        /// エリア情報を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public List<SC9L09813ModelArea> GetAreas(string cdKaisya, string cdTenpo)
        {
            List<SC9L09813DTO_AREA> DTOAreas = this.DbContext.SC9L09813.GetAreas(cdKaisya, cdTenpo);
            List<SC9L09813ModelArea> ModelAreas = new List<SC9L09813ModelArea>();
            foreach (SC9L09813DTO_AREA dto in DTOAreas)
            {
                SC9L09813ModelArea model = new SC9L09813ModelArea();
                model.cdTArea = dto.cdTArea;
                model.mjTaname = dto.mjTaname;
                model.mjTanamea = dto.mjTanamea;
                model.knTaname = dto.knTaname == null ? string.Empty : dto.knTaname;
                model.kbTArea = dto.kbTArea;
                model.cdTFloor = dto.cdTFloor;
                model.kbDispcapa = dto.kbDispcapa;
                model.nuDispordr = dto.nuDispordr;

                // NULL 許容カラムで null 値の場合は画面に文字列 null と渡されるため空文字に置換する
                model.noRecpdest = dto.noRecpdest == null ? String.Empty : dto.noRecpdest;
                model.noRandon = dto.noRandon == null ? String.Empty : dto.noRandon;
                
                model.kbTeicyaalert = dto.kbTeicyaalert;
                model.kbTeicyaarea = dto.kbTeicyaarea;
                model.kbTFloor = dto.kbTFloor;
                model.flgDstnArea = dto.flgDstnArea;
                model.dtKosin = dto.dtKosin;
                ModelAreas.Add(model);
            }
            return ModelAreas;
        }

        /// <summary>
        /// エリア情報の更新日時の最大日時を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public string GetAreaLastUpdated(string cdKaisya, string cdTenpo)
        {
            string lastUpdate = "";
            lastUpdate = this.DbContext.SC9L09813.GetAreaLastUpdated(cdKaisya, cdTenpo);
            return lastUpdate;
        }

        /// <summary>
        /// フロア情報を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public List<SC9L09813ModelFloor> GetFloors(string cdKaisya, string cdTenpo)
        {
            List<SC9L09813DTO_FLOOR> DTOFloors = this.DbContext.SC9L09813.GetFloors(cdKaisya, cdTenpo);
            List<SC9L09813ModelFloor> ModelFloors = new List<SC9L09813ModelFloor>();
            foreach (SC9L09813DTO_FLOOR dto in DTOFloors)
            {
                SC9L09813ModelFloor model = new SC9L09813ModelFloor();
                model.cdTFloor = dto.cdTFloor;
                model.kbTFloor = dto.kbTFloor;
                model.mjTFloora = dto.mjTFloora;
                ModelFloors.Add(model);
            }
            return ModelFloors;
        }

        /// <summary>
        /// エリア情報を専有しているか・排他チェックする
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="lastUpdate"></param>
        /// <returns></returns>
        public bool IsExclusiveAreas(string cdKaisya, string cdTenpo, string lastUpdate)
        {
            bool result = false;

            string lastUpdateDb = "";
            lastUpdateDb = this.DbContext.SC9L09813.GetAreaLastUpdated(cdKaisya, cdTenpo);

            if (lastUpdate == lastUpdateDb)
            {
                result = true;
            }

            return result;
        }

        /// <summary>
        /// エリア情報を登録・更新する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="areas"></param>
        /// <returns></returns>
        public bool SetAreas(string cdKaisya, string cdTenpo, List<SC9L09813ModelArea> areas)
        {
            bool result = false;

            // もしコネクションが閉じている場合はオープンする
            if (DbContext.Connection.State != System.Data.ConnectionState.Open)
            {
                DbContext.Connection.Open();
            }

            // トランザクション開始
            using (var transaction = DbContext.Connection.BeginTransaction())
            {
                try
                {
                    // エリアの削除
                    DbContext.SC9L09813.DeleteAreas(cdKaisya, cdTenpo, transaction);

                    // エリアの登録

                    // 新規エリアにエリアIDを付与するため未使用のエリアコード郡を取得
                    List<string> blankAreaCds = GetBlankAreaCds(areas);

                    foreach (SC9L09813ModelArea area in areas)
                    {
                        // 新規エリアの場合
                        if (String.IsNullOrEmpty(area.cdTArea))
                        {
                            // 未使用のエリアコードをセットする
                            area.cdTArea = PopNewAreaCd(blankAreaCds);
                        }

                        // パラメータを利用して挿入用 dto の作成
                        SC9L09813DTO_TVWL301M dto = CreateDTO_TVWL301M(cdKaisya, cdTenpo, area);

                        // エリア登録
                        DbContext.SC9L09813.InsertArea(dto, transaction);
                    }
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw e;
                }
            }

            return result;
        }

        /// <summary>
        /// DTO_TVWL301M を作成する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="area"></param>
        /// <returns></returns>
        private SC9L09813DTO_TVWL301M CreateDTO_TVWL301M(string cdKaisya, string cdTenpo, SC9L09813ModelArea area)
        {
            SC9L09813DTO_TVWL301M dto = new SC9L09813DTO_TVWL301M();
            dto.cdKaisya = cdKaisya;
            dto.cdTenpo = cdTenpo;
            dto.cdTArea = area.cdTArea;
            dto.mjTaname = area.mjTaname;
            dto.mjTanamea = area.mjTanamea;
            dto.knTaname = area.knTaname == null ? string.Empty : area.knTaname;
            dto.kbTArea = area.kbTArea;
            dto.cdTFloor = area.cdTFloor;

            dto.noRecpdest = (area.noRecpdest == null) ? String.Empty : area.noRecpdest;
            if (dto.noRecpdest == String.Empty)
            {
                dto.flRecpdest = L3Constant.DB.FL_RECPDEST.NONE;
            }
            else
            {
                dto.flRecpdest = L3Constant.DB.FL_RECPDEST.SHOW;
            }

            dto.noRandon = (area.noRandon == null) ? String.Empty : area.noRandon;
            if (dto.noRandon == String.Empty)
            {
                dto.flRandon = L3Constant.DB.FL_RANDON.NONE;
            }
            else
            {
                dto.flRandon = L3Constant.DB.FL_RANDON.SHOW;
            }

            dto.kbDispcapa = area.kbDispcapa;

            dto.kbManseki = L3Constant.DB.KB_MANSEKI.AVAILABLE;

            
            dto.nuDispordr = area.nuDispordr;
            // 表示順を利用して AppleWatch 表示順をセット
            dto.nuDspordra = area.nuDispordr;
            
            dto.kbTeicyaalert = area.kbTeicyaalert;
            dto.kbTeicyaarea = area.kbTeicyaarea;

            return dto;
        }

        /// <summary>
        /// 未使用のエリアコード郡の取得
        /// </summary>
        /// <param name="areas"></param>
        /// <returns></returns>
        private List<string> GetBlankAreaCds(List<SC9L09813ModelArea> areas)
        {
            List<string> result = new List<string>();

            const int MAX_AREA = 100;
            for (int i = 0; i < MAX_AREA; i++)
            {
                string crntAreaId = i.ToString("00");
                SC9L09813ModelArea area = areas.Where(x => x.cdTArea == crntAreaId).FirstOrDefault();
                if (area == null)
                {
                    // 未使用
                    result.Add(crntAreaId);
                }
            }

            return result;
        }

        /// <summary>
        /// 未使用のエリアコードの取得
        /// </summary>
        /// <param name="blankAreaCds"></param>
        /// <returns></returns>
        private string PopNewAreaCd(List<string> blankAreaCds)
        {
            string result = "";

            if (blankAreaCds.Count <= 0)
            {
                throw new Exception("空きエリアコード(TVWL301M . CD_AREA)の取得失敗");
            }
            result = blankAreaCds[0];
            blankAreaCds.RemoveAt(0);

            return result;
        }
    }
}
