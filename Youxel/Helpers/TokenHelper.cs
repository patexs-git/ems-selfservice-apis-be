using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Youxel.Dtos;

namespace Youxel.Helpers
{
    public static class TokenHelper
    {
        public static bool CheckToken(string Token, Guid Id)
        {
            var Issuer = new JwtSecurityTokenHandler().ReadToken(Token).Issuer;
            var ValidTime = new JwtSecurityTokenHandler().ReadToken(Token).ValidTo;
            if (ValidTime > DateTime.UtcNow && Issuer.Contains(Id.ToString()))
                return true;
            else
                return false;
        }
        /// <summary>
        /// Method to generate token to microservice
        /// </summary>
        /// <param name="expireDate"></param>
        /// <param name="securityKey"></param>
        /// <param name="Ids">to make specific</param>
        /// <returns></returns>
        public static List<TokenDto> GenerateJSONWebToken(double expireDate, string securityKey, List<Guid> Ids)
        {
            List<TokenDto> list = new List<TokenDto>();
            foreach (var Id in Ids)
            {
                var symmetrickey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(securityKey + Id.ToString()));
                var credentials = new SigningCredentials(symmetrickey, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(issuer: Id.ToString(),
                 expires: DateTime.UtcNow.AddMinutes(expireDate),
                 signingCredentials: credentials);
                TokenDto tokenDto = new TokenDto
                {
                    Id = Id,
                    Token = new JwtSecurityTokenHandler().WriteToken(token)
                };
                list.Add(tokenDto);
            }
            return list;
        }
    }
}
