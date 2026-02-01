document.getElementById("cepForm").addEventListener("submit", function (e) {
    e.preventDefault();

    const cep = document.getElementById("cepInput").value;


    if (!/^\d{8}$/.test(cep)) {
        alert("CEP deve conter exatamente 8 números");
        return;
    }

    fetch("/Home/BuscarCep", {
        method: "POST",
        headers: {
            "Content-Type": "application/x-www-form-urlencoded"
        },
        body: `cep=${encodeURIComponent(cep)}`
    })
        .then(res => res.json())
        .then(data => {
            document.getElementById("mCep").innerText = data.cep;
            document.getElementById("mLogradouro").innerText = data.logradouro;
            document.getElementById("mBairro").innerText = data.bairro;
            document.getElementById("mLocalidade").innerText = data.localidade;
            document.getElementById("mUf").innerText = data.uf;

            const modal = new bootstrap.Modal(document.getElementById("cepModal"));
            modal.show();
        })
        .catch(() => alert("Cep Inexistente ou Incorreto"));
});


document.getElementById("ufForm").addEventListener("submit", function (e) {
    e.preventDefault();

    const uf = document.getElementById("ufInput").value.toUpperCase();

    fetch(`/Home/BuscarCepPeloUf?uf=${uf}`)
        .then(res => res.json())
        .then(data => {
            const tbody = document.getElementById("ufTableBody");
            tbody.innerHTML = "";

            if (data.length === 0) {
                tbody.innerHTML = `<tr><td colspan="2" class="text-center">Nenhum CEP encontrado</td></tr>`;
            } else {
                data.forEach(item => {
                    tbody.innerHTML += `
                        <tr>
                            <td>${item.cep}</td>
                            <td>${item.logradouro}</td>
                        </tr>`;
                });
            }

            new bootstrap.Modal(document.getElementById("ufModal")).show();
        })
        .catch(() => alert("Erro ao buscar CEPs com essa UF"))
})
