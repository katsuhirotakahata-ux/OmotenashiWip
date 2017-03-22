using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30333;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Web.Controllers
{
    public class SC9L30333Controller : BaseController<SC9L30333Model>
    {

        private const string FUNC_ID = "SC9L30333";

        private CommonKey _ck = null;
        /// <summary>
        /// 共通キー情報取得
        /// </summary>
        private CommonKey CommonKey
        {
            get
            {
                if (_ck == null)
                {
                    _ck = new CommonKey();
                    _ck.KaisyaCd = UserInfo.CdKaisya;
                    _ck.TenpoCd = UserInfo.CdSyozoTen.PadRight(3, ' ');
                }
                return _ck;
            }
        }

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30333Controller()
            : base(new SC9L30333Model())
        {
        }
        #endregion

        //
        // GET: /SC9L30333/

        public ActionResult Index()
        {
            var model = new SC9L30333Model();

            //model.Tab = Context.SC9L30333.GetTabMaster(CommonKey);
            model.Tab.Tabs.AddNew("01", "統合管理", "/SC9L30332");
            model.Tab.Tabs.AddNew("02", "1F", "/SC9L30333?Tab=02");
            model.Tab.Tabs.AddNew("03", "2F", "/SC9L30333?Tab=03");
            model.Tab.Tabs.AddNew("04", "退店", "/SC9L30334");

            var chip = new SC9L30337Model();
            chip.Id = 1;
            chip.ChipNo = 1;
            chip.Sei = "姓";
            chip.Mei = "名";
            chip.Purpose = "サービス";
            chip.InTime = DateTime.Now;
            chip.OutTime = chip.InTime.AddHours(1);
            chip.Vehicle = "LX";
            chip.Number = "0000";

            var chips = new List<SC9L30337Model>();
            chips.Add(chip);
            var table = new Table();
            table.Id = "01";
            table.Chips = chips;
            var tables = new List<Table>();
            tables.Add(table);
            var area = new Area();
            area.Name = "ラウンジ";
            area.Tables = tables;
            area.Category = L3Constant.DB.KB_TAREA.TENPO_AREA;
            var areas = new List<Area>();
            areas.Add(area);

            model.Areas = areas;

            // 選択中タブ判定
            var id = Request.Params["Tab"];
            if (id == null)
            {
                id = "01";
            }
            foreach (var t in model.Tab.Tabs)
            {
                if (id == t.Id)
                {
                    t.IsActive = true;
                    break;
                }
            }

            return View(model);
        }

    }
}
