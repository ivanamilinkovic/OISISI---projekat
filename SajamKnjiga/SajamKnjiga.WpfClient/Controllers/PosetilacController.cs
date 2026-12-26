using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.WpfClient.Controllers
{
    public class PosetilacController
    {
        private readonly PosetilacRepository _posetioci;
        private readonly KupovinaRepository _kupovine;
        private readonly KnjigaRepository _knjige;

        public PosetilacController(PosetilacRepository posetioci, KupovinaRepository kupovine, KnjigaRepository knjige)
        {
            _posetioci = posetioci;
            _kupovine = kupovine;
            _knjige = knjige;
        }

        public List<Posetilac> GetAll()
        {
            return _posetioci.GetAll();
        }

        public void Dodaj(Posetilac posetilac)
        {
            _posetioci.Add(posetilac);
        }

        public void Izmeni(Posetilac posetilac)
        {
            _posetioci.Update(posetilac);
        }

        public bool BrojKarteZauzet(string broj, int izuzetiId)
        {
            return _posetioci.GetAll().Any(p => p.Id != izuzetiId
                && p.BrojClanskeKarte.Equals(broj.Trim(), StringComparison.OrdinalIgnoreCase));
        }
    }
}