using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.WpfClient.Controllers
{
    public class PosetilacController
    {
        private readonly PosetilacRepository _posetioci;

        public PosetilacController(PosetilacRepository posetioci)
        {
            _posetioci = posetioci;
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