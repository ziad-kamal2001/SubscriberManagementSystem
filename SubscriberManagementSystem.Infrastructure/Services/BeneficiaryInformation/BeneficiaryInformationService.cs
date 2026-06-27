//using SubscriberManagementSystem.Data.DbContext;
//using SubscriberManagementSystem.Data.Enums;
//using SubscriberManagementSystem.Data.Models;
//using SubscriberManagementSystem.Data.Resources;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using System.Linq.Dynamic.Core;

//namespace SubscriberManagementSystem.Infrastructure.Services.BeneficiaryInformation
//{
//	public class BeneficiaryInformationService : BaseService, IBeneficiaryInformationService
//	{
//		public BeneficiaryInformationService(ApplicationDbContext context, UserManager<User> userManager, IHttpContextAccessor httpContextAccessor)
//			: base(context, userManager, httpContextAccessor)
//		{
//		}

//		public async Task<PagedResultDto<List<BeneficiaryInformation>>> GetAllAsync(PagedResultRequestDto<BeneficiaryInformation> input)
//		{
//			IQueryable<BeneficiaryInformation> beneficiaryAddresses = _context.BeneficiaryInformations
//				.Include(a => a.).Include(a => a.Province).Include(a => a.AddressType)
//				.Where(a => a.BeneficiaryId == input.SearchValue.BeneficiaryId);

//			if (!(string.IsNullOrEmpty(input.SortColumn) && string.IsNullOrEmpty(input.SortColumnDirection)))
//				beneficiaryAddresses = beneficiaryAddresses.OrderBy(string.Concat(input.SortColumn, " ", input.SortColumnDirection));

//			return new PagedResultDto<List<BeneficiaryInformation>>()
//			{
//				Data = await beneficiaryAddresses.Skip(input.Skip).Take(input.PageSize).ToListAsync(),
//				TotalCount = await beneficiaryAddresses.CountAsync()
//			};
//		}

//		public async Task<List<Constant>> GetAddressTypeAsync()
//		{
//			return await _context.Constants.Where(c => c.ParentId == (int)GeneralEnums.AddressType)
//				.Select(c => new Constant { Id = c.Id, Name = c.Name }).ToListAsync();
//		}

//		public async Task<BeneficiaryAddress> GetByIdOrDefaultAsync(int id)
//		{
//			var beneficiaryAddress = await _context.BeneficiaryAddresses.SingleOrDefaultAsync(x => x.Id == id);
//			if (beneficiaryAddress != null)
//				return beneficiaryAddress;

//			return new BeneficiaryAddress();
//		}

//		public async Task<OperationResult> CreateEditAsync(BeneficiaryAddress input)
//		{
//			var result = new OperationResult();
//			try
//			{
//				if (input.IsDefaultAddress && await HasDefaultAddress(input.BeneficiaryId, input.Id))
//				{
//					result.Message = Messages.HasDefaultAddress;
//				}
//				else
//				{
//					var currentUserId = await GetCurrentUserIdAsync();

//					if (input.Id == 0)
//					{
//						SetCreatedFields(input, currentUserId);
//						await _context.BeneficiaryAddresses.AddAsync(input);
//					}
//					else
//					{
//						SetUpdatedFields(input, currentUserId);

//						_context.BeneficiaryAddresses.Update(input);
//						SetEntityModifiedFields(input);
//					}

//					await _context.SaveChangesAsync();

//					result.Success = true;
//					result.Message = Messages.Success;
//				}

//			}
//			catch (Exception ex)
//			{
//				result.Message = Messages.Failed;
//			}

//			return result;
//		}

//		public async Task<OperationResult> DeleteAsync(int id)
//		{
//			var result = new OperationResult();

//			var beneficiaryAddress = await _context.BeneficiaryAddresses.SingleOrDefaultAsync(x => x.Id == id);
//			if (beneficiaryAddress != null)
//			{
//				beneficiaryAddress.IsDeleted = true;
//				beneficiaryAddress.DeletedBy = await GetCurrentUserIdAsync();

//				_context.BeneficiaryAddresses.Update(beneficiaryAddress);
//				await _context.SaveChangesAsync();

//				result.Success = true;
//				result.Message = Messages.Success;
//			}
//			return result;
//		}

//		private async Task<bool> HasDefaultAddress(int beneficiaryId, int addressId)
//		{
//			var defaultAddress = await _context.BeneficiaryAddresses
//				.SingleOrDefaultAsync(ba => ba.BeneficiaryId == beneficiaryId
//				&& ba.IsDefaultAddress
//				&& ba.Id != addressId);

//			if (defaultAddress != null)
//				return true;

//			return false;
//		}
//	}
//}
