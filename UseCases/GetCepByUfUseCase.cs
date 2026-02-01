public class GetCepByUfUseCase
{
    private readonly ICepRepository _repository;

    public GetCepByUfUseCase(ICepRepository repository)
    {
        _repository = repository;
    }

    public async Task<IList<CepModel>> Execute(string uf)
    {
        var cepsPorUf = await _repository.GetAllCepByUfAsync(uf.ToUpper());
        if (cepsPorUf == null)
            throw new Exception("Não há ceps cadastrados com essa UF");

        return cepsPorUf;
    }
}
