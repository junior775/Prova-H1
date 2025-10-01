using ApiVotacao.Models;

namespace ApiVotacao.Repositories
{
    public class CandidatoRepository : aCandidatoRepository
    {
        private readonly List<Candidato> _candidatos = new();

        public void Add(Candidato candidato)
        {
            _candidatos.Add(candidato);
        }

        public IEnumerable<Candidato> GetAll() => _candidatos;

        public Candidato GetByNumero(int numero) =>
            _candidatos.FirstOrDefault(c => c.Numero == numero);
    }
}
