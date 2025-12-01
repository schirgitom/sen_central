using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Model;
using Services;
using Services.Models.Response.Basis;
using Utilities.Logging;

namespace CentralAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BaseController<T> : ControllerBase where T : Entity
    {
        protected IService<T> _Service = null;
        protected Serilog.ILogger log = CentralLogger.Logger;
        protected String UserEmail = null;
        protected ClaimsPrincipal ClaimsPrincipal = null;
        public BaseController(IService<T> service, IHttpContextAccessor accessor)
        {
            log = log.ForContext<BaseController<T>>();
            this._Service = service;
            //this._Service.Load(this.User);
            Task model = this._Service.SetModelState(this.ModelState);
            model.Wait();
        }

        [HttpGet("All")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<List<T>> GetAll()
        {
            return await _Service.Get();
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<T> Get(int id)
        {
            return await _Service.Find(id);
        }
        
        [HttpPatch("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ItemResponseModel<T>> Update(int id, [FromBody]T entity)
        {
            return await _Service.Update(id, entity);
        }
        
        [HttpPost()]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ItemResponseModel<T>> Creat([FromBody]T entity)
        {
            return await _Service.Create(entity);
        }
    }
}
