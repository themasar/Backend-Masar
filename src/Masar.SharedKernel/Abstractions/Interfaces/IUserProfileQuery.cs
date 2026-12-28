namespace Masar.SharedKernel.Abstractions.Interfaces
{
    public interface IUserProfileQuery
    {
        Task<Guid?> GetUserProfileIdAsync(
            Guid supabaseUserId,
            CancellationToken cancellationToken);
    }
}
