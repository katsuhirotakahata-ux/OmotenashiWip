using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Interface.WebService
{
    public interface IIC9L30804Service
    {
        IC9L30804ResponseXmlData CreateResponseXml(IC9L30804ResponseXmlData.Common creCommon, List<TVWL020TDTO> dtoList, DateTime rcvDate);
    }
}
