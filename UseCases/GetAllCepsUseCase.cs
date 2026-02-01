public class GetAllCepsUseCase
{
    private readonly ICepRepository _repository;

    public GetAllCepsUseCase(ICepRepository repository)
    {
        _repository = repository;
    }

    public async Task<IList<CepModel>> Execute()
    {
        return await _repository.GetAllAsync();
    }
}