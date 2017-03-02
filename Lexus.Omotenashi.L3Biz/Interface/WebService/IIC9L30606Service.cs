using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Interface.WebService
{
    public interface IIC9L30606Service
    {
        IC9L30606ResponseXmlData CreateResponseXml(IC9L30606ResponseXmlData.Common creCommon, List<TVWL020TDTO> dtoList, DateTime rcvDate);
    }
}
