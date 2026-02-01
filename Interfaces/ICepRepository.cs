public interface ICepRepository
{
    Task<CepModel> GetAsync(string cep);
    Task AddAsync(CepModel model);
    Task<List<CepModel>> GetAllCepByUfAsync(string uf);
    Task<List<CepModel>> GetAllAsync();
}