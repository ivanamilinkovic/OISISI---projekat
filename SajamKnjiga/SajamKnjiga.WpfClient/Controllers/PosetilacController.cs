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

        // Briše posetioca i sve veze sa njim, da ne ostanu Id-jevi koji ne postoje.
        public void Obrisi(Posetilac posetilac)
        {
            // 1. Brišu se kupovine ovog posetioca.
            List<Kupovina> njegoveKupovine = _kupovine.GetAll()
                .Where(k => k.PosetilacId == posetilac.Id)
                .ToList();
            foreach (Kupovina kupovina in njegoveKupovine)
                _kupovine.Delete(kupovina.Id);

            // 2. Posetilac se skida sa svih knjiga: kao kupac i sa liste želja.
            foreach (Knjiga knjiga in _knjige.GetAll())
            {
                knjiga.KupciIds.RemoveAll(id => id == posetilac.Id);
                knjiga.ListaZeljaIds.RemoveAll(id => id == posetilac.Id);
            }
            _knjige.Save();

            // 3. Na kraju se briše sam posetilac.
            _posetioci.Delete(posetilac.Id);
        }

        public bool BrojKarteZauzet(string broj, int izuzetiId)
        {
            return _posetioci.GetAll().Any(p => p.Id != izuzetiId
                && p.BrojClanskeKarte.Equals(broj.Trim(), StringComparison.OrdinalIgnoreCase));
        }
    }
}