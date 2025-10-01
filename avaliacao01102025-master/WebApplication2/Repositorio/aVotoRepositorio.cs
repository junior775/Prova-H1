using ApiVotacao.Models;

namespace ApiVotacao.Repositories
{
    public interface aVotoRepository
    {
        void Add(Voto voto);
        IEnumerable<Voto> GetByNumeroCandidato(int numero);
    }
}
