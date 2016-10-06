using Lexus.Omotenashi.L1Biz.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L1BatchSample
{
    class GetReservationBatch
    {
        static void Main(string[] args)
        {
            StringBuilder sb = new StringBuilder();

            //来店予定取得API（他システムDB抽出）呼び出し
            L1ServiceContext cont = new L1ServiceContext("");
            cont.GetReservationBatch.GetReservationBatch();            
            
        }
    }
}
