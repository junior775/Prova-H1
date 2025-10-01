using ApiVotacao.Models;

namespace ApiVotacao.Repositories
{
    public interface aCandidatoRepository
    {
        void Add(Candidato candidato);
        IEnumerable<Candidato> GetAll();
        Candidato GetByNumero(int numero);
    }
}
