using product0419.Application.DTOs;
using product0419.Application.Interfaces;
using product0419.Domain.Entities;

namespace product0419.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        private readonly IWebHostEnvironment _environment;

        public ProductService(IProductRepository repo, IWebHostEnvironment environment)
        {
            _repo = repo;
            _environment = environment;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<Product> GetByIdAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<Product> CreateAsync(ProductDto dto)
        {
            string webRoot = _environment.WebRootPath ??
                             Path.Combine(_environment.ContentRootPath, "wwwroot");

            Directory.CreateDirectory(Path.Combine(webRoot, "Images"));
            Directory.CreateDirectory(Path.Combine(webRoot, "Pdfs"));

            string? imagePathDb = null;
            string? pdfPathDb = null;

            // Upload Image
            if (dto.Image != null && dto.Image.Length > 0)
            {
                string imageName = Guid.NewGuid() + Path.GetExtension(dto.Image.FileName);
                string imagePath = Path.Combine(webRoot, "Images", imageName);

                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    await dto.Image.CopyToAsync(stream);
                }

                imagePathDb = "/Images/" + imageName;
            }

            // Upload PDF
            if (dto.Pdf != null && dto.Pdf.Length > 0)
            {
                string pdfName = Guid.NewGuid() + Path.GetExtension(dto.Pdf.FileName);
                string pdfPath = Path.Combine(webRoot, "Pdfs", pdfName);

                using (var stream = new FileStream(pdfPath, FileMode.Create))
                {
                    await dto.Pdf.CopyToAsync(stream);
                }

                pdfPathDb = "/Pdfs/" + pdfName;
            }

            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                Stock = dto.Stock,
                CreatedDate = DateTime.UtcNow,
                ImagePath = imagePathDb,
                PdfPath = pdfPathDb
            };

            await _repo.AddAsync(product);
            await _repo.SaveAsync();

            return product;
        }

        //public async Task<Product> CreateAsync(Product dto)
        //{
        //    var product = new Product
        //    {
        //        Name = dto.Name,
        //        Price = dto.Price,
        //        Stock = dto.Stock
        //    };

        //    await _repo.AddAsync(product);
        //    await _repo.SaveAsync();

        //    return product;
        //}

        public async Task<bool> UpdateAsync(int id, ProductDto dto)
        {
            var product = await _repo.GetByIdAsync(id);

            if (product == null)
                return false;

            string webRoot = _environment.WebRootPath ??
                             Path.Combine(_environment.ContentRootPath, "wwwroot");

            Directory.CreateDirectory(Path.Combine(webRoot, "Images"));
            Directory.CreateDirectory(Path.Combine(webRoot, "Pdfs"));

            product.Name = dto.Name;
            product.Price = dto.Price;
            product.Stock = dto.Stock;
            product.UpdatedDate = DateTime.UtcNow;

            // Update Image
            if (dto.Image != null && dto.Image.Length > 0)
            {
                string imageName = Guid.NewGuid() + Path.GetExtension(dto.Image.FileName);
                string imagePath = Path.Combine(webRoot, "Images", imageName);

                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    await dto.Image.CopyToAsync(stream);
                }

                product.ImagePath = "/Images/" + imageName;
            }

            // Update PDF
            if (dto.Pdf != null && dto.Pdf.Length > 0)
            {
                string pdfName = Guid.NewGuid() + Path.GetExtension(dto.Pdf.FileName);
                string pdfPath = Path.Combine(webRoot, "Pdfs", pdfName);

                using (var stream = new FileStream(pdfPath, FileMode.Create))
                {
                    await dto.Pdf.CopyToAsync(stream);
                }

                product.PdfPath = "/Pdfs/" + pdfName;
            }

            _repo.Update(product);
            await _repo.SaveAsync();

            return true;
        }


        //public async Task<bool> UpdateAsync(int id, ProductDto dto)
        //{
        //    var product = await _repo.GetByIdAsync(id);
        //    if (product == null) return false;

        //    product.Name = dto.Name;
        //    product.Price = dto.Price;
        //    product.Stock = dto.Stock;

        //    _repo.Update(product);
        //    await _repo.SaveAsync();

        //    return true;
        //}

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _repo.GetByIdAsync(id);
            if (product == null) return false;

            _repo.Delete(product);
            await _repo.SaveAsync();

            return true;
        }
    }
}