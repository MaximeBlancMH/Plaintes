using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Plaintes.Models;

namespace Plaintes.Services.IServices
{
    public interface IPlainteSrv
    {
        Task<PagedResult<Plainte>> getPlaintesWithFilters(PlainteFiltres filtres, string tri, string sens, int pageNumber, int pageSize);
        Task<DossiersExport> GetPlaintesPourExport(PlainteFiltres filtres, string tri, string sens);
        Task<byte[]> createPlainteFile(Dictionary<string, string> valeurs, bool signe = false);
        Task<Dictionary<string, string>> getValuesForPlainteFile(Plainte plainte);
        Task<bool> createPlainte(CreatePlainteViewModel model, string userEmail);
        Task<bool> updatePlainte(CreatePlainteViewModel model);
        Task<string?> validerPlainte(CreatePlainteViewModel model);
        Task AddPiecesAsync(int numPlainte, IEnumerable<PieceJointeViewModel> pieces, CancellationToken ct = default);
    }
}
