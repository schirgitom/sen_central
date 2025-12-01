using DAL.UnitOfWork;
using DBContext.Repository;
using DBContext.UnitOfWork;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Model;
using Services.Models.Response.Basis;
using Services.Utils;
using Utilities.Logging;

namespace Services
{
    public abstract class Service<TEntity> : IService<TEntity> where TEntity : Entity
    {

        protected Serilog.ILogger log = CentralLogger.Logger;


        protected IUnitOfWork UnitOfWork = null;
        protected IEntityRepository<TEntity> Repository = null;
        protected ModelStateDictionary Validation = null;

        protected IModelStateWrapper validationDictionary;
        public abstract Task<bool> Validate(TEntity entry);
        public abstract Task<ItemResponseModel<TEntity>> CreateHandler(TEntity entry);

        public abstract Task<ItemResponseModel<TEntity>> UpdateHandler(int id, TEntity entry);
        public virtual async Task<ActionResultResponseModel> Delete(int id)
        {
            await Repository.Delete(id);

            ActionResultResponseModel model = new ActionResultResponseModel();
            model.Success = true;

            return model;
        }

    
        public async Task SetModelState(ModelStateDictionary validation)
        {
            validationDictionary = new ModelStateWrapper(validation);
            this.Validation = validation;
        }

        public Service(IUnitOfWork uow, IEntityRepository<TEntity> repo)
        {
            log = log.ForContext<Service<TEntity>>();
            UnitOfWork = uow;
            Repository = repo;
        }


        public void ClearValidation()
        {
            if (Validation != null)
            {
                validationDictionary = new ModelStateWrapper(Validation);
            }
        }


        public virtual async Task<ItemResponseModel<TEntity>> Create(TEntity entry)
        {
            ClearValidation();
            ItemResponseModel<TEntity> returnval = new ItemResponseModel<TEntity>();

            try
            {

                if (await Validate(entry))
                {

                    ItemResponseModel<TEntity> ent = await CreateHandler(entry);

                    if (ent != null)
                    {
                        if (ent.HasError == false)
                        {
                            returnval.Data = ent.Data;
                            returnval.HasError = false;
                        }
                        else
                        {
                            return ent;
                        }
                    }
                    else
                    {
                        returnval.Data = default;
                        returnval.HasError = true;
                        returnval.ErrorMessages.Add("Empty", "Object was empty");
                    }
                }
                else
                {
                    returnval.Data = default;
                    returnval.HasError = true;
                    returnval.ErrorMessages = validationDictionary.Errors;
                }
            }
            catch (Exception ex)
            {
                returnval.Data = default;
                returnval.HasError = true;
                returnval.ErrorMessages.Add("Error", "Error during create of element");

                log.Warning("Error during creation");
                log.Debug(ex, "Error during creation");

            }


            return returnval;
        }



        public virtual async Task<ItemResponseModel<TEntity>> Update(int id, TEntity entry)
        {
            ClearValidation();
            ItemResponseModel<TEntity> returnval = new ItemResponseModel<TEntity>();
            try
            {
                if (entry != null)
                {
                    if (await Validate(entry))
                    {
                        try
                        {

                            ItemResponseModel<TEntity> ent = await UpdateHandler(id, entry);

                            if (ent != null)
                            {
                                if (ent.HasError == false)
                                {

                                    returnval.Data = ent.Data;
                                    returnval.HasError = false;
                                }
                                else
                                {
                                    return ent;
                                }
                            }
                            else
                            {
                                returnval.Data = default;
                                returnval.HasError = true;
                                returnval.ErrorMessages.Add("Empty", "Object was empty");
                            }
                        }

                        catch (Exception ex)
                        {
                            returnval.Data = default;
                            returnval.HasError = true;
                            returnval.ErrorMessages.Add("Error", "Error during create of element");

                            log.Warning("Error during creation");
                            log.Debug(ex, "Error during creation");

                        }
                    }
                    else
                    {
                        returnval.Data = default;
                        returnval.HasError = true;
                        returnval.ErrorMessages = validationDictionary.Errors;
                    }
                }
                else
                {
                    returnval.Data = default;
                    returnval.HasError = true;
                    returnval.ErrorMessages.Add("Empty", "Data is empty");
                }
            }
            catch (Exception ex)
            {
                returnval.Data = default;
                returnval.HasError = true;
                returnval.ErrorMessages.Add("Error", "Error during update of element");

                log.Warning(ex, "Error during creation");
                log.Debug(ex, "Error during creation");

            }


            return returnval;
        }


        public async virtual Task<TEntity> Find(int id)
        {
            TEntity ent = await Repository.Find(x => x.ID == id);

            return ent;
        }


        public async virtual Task<List<TEntity>> Get()
        {
            List<TEntity> ent = await Repository.Get(x => true);

            return ent;
        }
    }
}