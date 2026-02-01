using System.Text.Json;

public class GetCepUseCase
{
    private const string CepUrl = "https://viacep.com.br/ws/";
    private readonly ICepRepository _repository;

    public GetCepUseCase(ICepRepository repository)
    {
        _repository = repository;
    }

    public async Task<CepModel> Execute(string cep)
    {
        cep = AdicionarHifen(cep);
        var cepSalvo = await _repository.GetAsync(cep);

        if (cepSalvo is null)
        {
            HttpClient httpClient = new();
            var response = await httpClient.GetStringAsync($"{CepUrl}{cep}/json");

            var viaCepResposta = JsonSerializer.Deserialize<ViaCepModel>(response);

            if (viaCepResposta is null || viaCepResposta.Erro == "true")
            {
                throw new Exception("Cep Inexistente!");
            }

            var cepDados = new CepModel()
            {
                Cep = viaCepResposta.Cep,
                Logradouro = viaCepResposta.Logradouro,
                Complemento = viaCepResposta.Complemento,
                Bairro = viaCepResposta.Bairro,
                Localidade = viaCepResposta.Localidade,
                Uf = viaCepResposta.Uf,
                unidade = long.TryParse(viaCepResposta.Unidade, out var unidadeParsed) ? unidadeParsed : 0,
                Ibge = int.TryParse(viaCepResposta.Ibge, out var ibgeParsed) ? ibgeParsed : 0,
                Gia = viaCepResposta.Gia
            };

            await _repository.AddAsync(cepDados);

            return cepDados;
        }

        return cepSalvo;
    }

    private static string AdicionarHifen(string cep)
    {
        if (string.IsNullOrWhiteSpace(cep) || cep.Length < 8)
            return cep;

        return cep.Insert(5, "-");
    }
}
