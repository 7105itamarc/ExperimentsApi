using ExperimentsApi.Dtos;

namespace ExperimentsApi.Services;

public interface IExperimentService
{
    public Task<List<ExperimentSummaryDto>> GetAllAsync();
    public Task<ExperimentSummaryDto?> GetByIdAsync(int id);
    public Task<ExperimentSummaryDto> CreateAsync(ExperimentOutputDto dto);
    public Task<ExperimentSummaryDto?> UpdateAsync(int id, ExperimentOutputDto dto);
    public Task<bool> DeleteAsync(int id);
}