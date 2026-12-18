using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.WpfClient.Controllers
{
    public class AutorController
    {
        private readonly AutorRepository _autori;

        public AutorController(AutorRepository autori)
        {
            _autori = autori;
        }

        public List<Autor> GetAll()
        {
            return _autori.GetAll();
        }

        public void Dodaj(Autor autor)
        {
            _autori.Add(autor);
        }

        public void Izmeni(Autor autor)
        {
            _autori.Update(autor);
        }

        public bool BrojLicneKarteZauzet(string brojLk, int izuzetiId)
        {
            return _autori.GetAll().Any(a => a.Id != izuzetiId
                && a.BrojLicneKarte.Equals(brojLk.Trim(), StringComparison.OrdinalIgnoreCase));
        }
    }
}