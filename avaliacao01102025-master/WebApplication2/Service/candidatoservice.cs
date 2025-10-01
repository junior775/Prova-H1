using ApiVotacao.Models;
using ApiVotacao.Repositories;
using System.Text.RegularExpressions;

namespace ApiVotacao.Services
{
    public class CandidatoService
    {
        private readonly aCandidatoRepository _repo;

        public CandidatoService(aCandidatoRepository repo)
        {
            _repo = repo;
        }

        public string Validar(Candidato c)
        {
            if (string.IsNullOrWhiteSpace(c.Nome) || c.Nome.Length < 3 || c.Nome.Length > 50)
                return "Nome deve ter entre 3 e 50 caracteres.";

            if (string.IsNullOrWhiteSpace(c.Email) || !Regex.IsMatch(c.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return "E-mail inválido.";

            if (c.Turma < 1 || c.Turma > 8)
                return "Turma deve ser entre 1 e 8.";

            if (string.IsNullOrWhiteSpace(c.DescricaoProposta) || c.DescricaoProposta.Length > 500)
                return "Descrição deve ter até 500 caracteres.";

            if (c.Numero < 10 || c.Numero > 99)
                return "Número do candidato deve ser entre 10 e 99.";

            if (_repo.GetByNumero(c.Numero) != null)
                return "Já existe um candidato com esse número.";

            return null;
        }

        public void Add(Candidato c) => _repo.Add(c);

        public IEnumerable<Candidato> GetAll() => _repo.GetAll();
    }
}
