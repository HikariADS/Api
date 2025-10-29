namespace Application.Services
{
    using System.Collections.Generic;
    using Api.Models;

    public interface IProductService
    {
        IEnumerable<Product> GetAll();
        Product? GetById(int id);
        void Add(Product product);
        void Update(Product product);
        void Delete(int id);
    }
}
