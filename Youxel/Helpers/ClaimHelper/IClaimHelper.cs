using Youxel.Dtos;
using Youxel.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Text;

namespace Youxel.Helpers
{
    public interface IClaimHelper : IService
    {
        UserInfoClaimsDto User { get; set; }
    }
}
