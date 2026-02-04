using System;
using System.Collections.Generic;
using System.Text;
using static eTeller.Application.Contracts.Commons.IBaseSimpleRepository;

namespace eTeller.Application.Contracts
{
    public interface IUnitOfWork
    {
        IBaseSimpleRepository<TEntity> Repository<TEntity>() where TEntity : class;
        Task<int> Complete();

    }
}
