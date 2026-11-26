using Microsoft.EntityFrameworkCore;
using ShopApi.Models;

namespace ShopApi.Repositories;

public interface IReservationRepository : IRepository<ProductReservation>
{
    /// <summary>Активная (ещё не снятая) бронь с загруженными Product и User; с отслеживанием.</summary>
    Task<ProductReservation?> GetActiveByIdAsync(int id, CancellationToken ct);
}

public class ReservationRepository : Repository<ProductReservation>, IReservationRepository
{
    public ReservationRepository(AppDbContext context) : base(context) { }

    protected override IQueryable<ProductReservation> WithIncludes(IQueryable<ProductReservation> query) =>
        query.Include(r => r.Product).Include(r => r.User);

    public async Task<ProductReservation?> GetActiveByIdAsync(int id, CancellationToken ct) =>
        await WithIncludes(Set).FirstOrDefaultAsync(r => r.ReservationId == id && r.ReleasedAt == null, ct);
}
