using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IInformationMarkRepostory
    {
        /// <summary>
        /// インフォメーションマーク情報(Key01～Key10)を取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        List<InformationMarkDTO> getInformationMarkData(String cdKaisya, String cdTenpo);
    }
}
