using AutoMapper;
using eTeller.Application.Contracts;
using MediatR;

namespace eTeller.Application.Features.Accounts.Queries.GetAccounts
{
    public class GetAccountsQueryHandle : IRequestHandler<GetAccountsQuery, List<AccountVm>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAccountsQueryHandle(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<AccountVm>> Handle(GetAccountsQuery request, CancellationToken cancellationToken)
        {
            //throw new NotImplementedException();
            return new List<AccountVm>();
        }
    }
}
