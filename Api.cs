using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Memoz
{
    [Authorize]
    [Produces("application/json")]
    [Route("api")]
    public class Api : ControllerBase
    {
        [HttpGet("{id}")]
        public Memo get_memo(int id)
        {
            return global.exec.load_memo(id, 0);
        }
    }
}
