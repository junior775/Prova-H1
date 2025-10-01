using ApiVotacao.Models;
using ApiVotacao.Repositories;

namespace ApiVotacao.Services
{
    public class VotoService
    {
        private readonly aVotoRepository _votoRepo;
        private readonly aCandidatoRepository _candidatoRepo;

        public VotoService(aVotoRepository votoRepo, aCandidatoRepository candidatoRepo)
        {
            _votoRepo = votoRepo;
            _candidatoRepo = candidatoRepo;
        }

        public string Validar(Voto voto)
        {
            if (string.IsNullOrWhiteSpace(voto.RAAluno))
                return "RA do aluno é obrigatório.";

            if (_candidatoRepo.GetByNumero(voto.NumeroCandidato) == null)
                return "Candidato não encontrado.";

            return null;
        }

        public void Add(Voto voto)
        {
            voto.DataVoto = DateTime.Now;
            _votoRepo.Add(voto);
        }

        public IEnumerable<Voto> GetByNumeroCandidato(int numero) =>
            _votoRepo.GetByNumeroCandidato(numero);
    }
}
