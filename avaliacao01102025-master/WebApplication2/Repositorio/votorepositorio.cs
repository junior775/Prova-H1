using ApiVotacao.Models;

namespace ApiVotacao.Repositories
{
    public class VotoRepository : aVotoRepository
    {
        private readonly List<Voto> _votos = new();

        public void Add(Voto voto)
        {
            _votos.Add(voto);
        }

        public IEnumerable<Voto> GetByNumeroCandidato(int numero) =>
            _votos.Where(v => v.NumeroCandidato == numero);
    }
}

