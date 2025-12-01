using Microsoft.AspNetCore.Mvc.ModelBinding;
using Model;
using Services.Models.Response.Basis;

namespace Services
{
    public interface IService<TEntity> where TEntity : Entity
    {
        protected abstract Task<ItemResponseModel<TEntity>> CreateHandler(TEntity entry);
        protected abstract Task<ItemResponseModel<TEntity>> UpdateHandler(int id, TEntity entry);

        public Task<ItemResponseModel<TEntity>> Create(TEntity entry);
        public Task<ItemResponseModel<TEntity>> Update(int id, TEntity entry);
        public Task<ActionResultResponseModel> Delete(int id);
        public Task SetModelState(ModelStateDictionary validation);
        public Task<TEntity> Find(int id);
        public Task<List<TEntity>> Get();
    }
}
