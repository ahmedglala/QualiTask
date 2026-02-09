using FluentValidation;
using QualiTask.Dto.Request;
using QualiTask.Dto.Response;
using QualiTask.Entities;
using QualiTask.Repositery.interfaces;
using QualiTask.Services.Interfaces;

namespace QualiTask.Services.Implementation
{
    public class SupplierService : ISupplierService
    {
        private readonly IGenericRepository<Supplier> _supplierRepo;
        private readonly IValidator<SupplierRequestDto> _validator;

        public SupplierService(IGenericRepository<Supplier> supplierRepo, IValidator<SupplierRequestDto> validator)
        {
            _supplierRepo = supplierRepo;
            _validator = validator;
        }
        public async Task<IEnumerable<SupplierResponseDto>> GetAllSuppliersAsync()
        {
            var suppliers = await _supplierRepo.GetAllAsync();

            // Mapping from Entity List to DTO List
            return suppliers.Select(s => new SupplierResponseDto
            {
                Id = s.Id,
                Name = s.Name,
                ContactInfo = s.ContactInfo,
                
            });
        }

        public async Task<SupplierResponseDto?> GetSupplierByIdAsync(int id)
        {
            var supplier = await _supplierRepo.GetByIdAsync(id);

            if (supplier == null) return null;

            return new SupplierResponseDto
            {
                Id = supplier.Id,
                Name = supplier.Name,
                ContactInfo = supplier.ContactInfo,
               
            };
        }

        public async Task UpdateSupplierAsync(int id, SupplierRequestDto dto)
        {
            // 1. Validation (بما إن الـ Update بيستخدم نفس الـ RequestDto)
            var valResult = await _validator.ValidateAsync(dto);
            if (!valResult.IsValid) throw new Exception(string.Join(", ", valResult.Errors));

            // 2. Check Existence
            var existingSupplier = await _supplierRepo.GetByIdAsync(id);
            if (existingSupplier == null) throw new Exception("المورد غير موجود");

            // 3. Mapping (تحديث القيم)
            existingSupplier.Name = dto.Name;
            existingSupplier.ContactInfo = dto.ContactInfo;
            

            // 4. Update & Save
            _supplierRepo.Update(existingSupplier);
            await _supplierRepo.Saving();
        }

        public async Task DeleteSupplierAsync(int id)
        {
            var supplier = await _supplierRepo.GetByIdAsync(id);
            if (supplier == null) throw new Exception("المورد غير موجود بالفعل");

            _supplierRepo.Remove(supplier);
            await _supplierRepo.Saving();
        }

        public async Task<SupplierResponseDto> CreateSupplierAsync(SupplierRequestDto dto)
        {
            // 1. Validation
            var valResult = await _validator.ValidateAsync(dto);
            if (!valResult.IsValid) throw new Exception(string.Join(", ", valResult.Errors));

            // 2. Mapping
            var supplier = new Supplier
            {
                Name = dto.Name,
                ContactInfo = dto.ContactInfo,
                
            };

            // 3. Save
            await _supplierRepo.AddAsync(supplier);
            await _supplierRepo.Saving();

            return new SupplierResponseDto
            {
                Id = supplier.Id,
                Name = supplier.Name,
                ContactInfo = supplier.ContactInfo
            };
        }

        

    }
}
