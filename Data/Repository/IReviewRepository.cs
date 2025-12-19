using Microsoft.AspNetCore.Mvc;

using Restaurant.Models;

namespace Restaurant.Data.Repository
{
    public interface IReviewRepository : IGenericRepository<Review>
    {
        Task<Review?> GetByTokenAsync(string token);

        Task<Review?> GetByReservatieIdAsync(int reservatieId);

        Task<bool> BestaatVoorReservatieAsync(int reservatieId);
    }
}