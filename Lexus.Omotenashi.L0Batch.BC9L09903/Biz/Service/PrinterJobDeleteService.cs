using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.BC9L09903Biz.Models;
using Lexus.Omotenashi.BC9L09903Biz.Interface;
using Lexus.Omotenashi.BC9L09903Biz.Service;
using Lexus.Omotenashi.BC9L09903DbAccess;
using Lexus.Omotenashi.BC9L09903.Repository.DTO;

namespace Lexus.Omotenashi.BC9L09903Biz.Service
{
    #region サービスコンテキスト
    public partial class BC9L09903ServiceContext : BaseServiceContext
    {
        private IPrinterJobDeleteService _PrinterJobDelete = null;
        public IPrinterJobDeleteService PrinterJobDelete
        {
            get { return _PrinterJobDelete ?? (_PrinterJobDelete = new PrinterJobDeleteService(this)); }
        }
    }
    #endregion
}

namespace Lexus.Omotenashi.BC9L09903Biz.Service
{
    public class PrinterJobDeleteService : BaseService<BC9L09903ServiceContext, BC9L09903DbAccessContext>, IPrinterJobDeleteService
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public PrinterJobDeleteService(BC9L09903ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region 変数

        /// <summary>
        /// 機能ID
        /// </summary>
        //private readonly string FUNC_ID = "BC9L09903";

        #endregion

        /// <summary>
        /// プリンターリスト取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>終了コード</returns>
        public BC9L09903Model GetPrinter(string kaisyaCd, string tenpoCd)
        {

            // モデル初期化
            BC9L09903Model model = new BC9L09903Model();

            // 対象のプリンターリストを取得する
            List<BC9L09903DTO> target = DbContext.PrinterJobDelete.GetPrinter(kaisyaCd, tenpoCd);

            for (int i = 0; i < target.Count; i++) 
            {
                BC9L09903Printer printer = new BC9L09903Printer();
                printer.cdGeto = target[i].cdGeto;
                printer.mjPrinter = target[i].mjPrinter;
                model.printerList.Add(printer);
            }

            return model;
        }
    }
}
