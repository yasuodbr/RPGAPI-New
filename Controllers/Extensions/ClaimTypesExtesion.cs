using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using RpgApi.Models;

namespace RpgApi.Controllers.Extensions
{
    public static class ClaimTypesExtesion
    {
        public static int UsuarioId(this ClaimsPrincipal user)
        {
            try
            {
                var usuarioid = user.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
                return int.Parse(usuarioid);
            }
            catch
            {
            return 0;
            }


    



        }

        
        



    }


    
}