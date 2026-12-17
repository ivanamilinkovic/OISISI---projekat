using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.WpfClient.Controllers
{
    public class KnjigaController
    {
        private readonly KnjigaRepository _knjige;

        public KnjigaController(KnjigaRepository knjige)
        {
            _knjige = knjige;
        }

        public List<Knjiga> GetAll()
        {
            return _knjige.GetAll();
        }

        public void Dodaj(Knjiga knjiga)
        {
            _knjige.Add(knjiga);
        }

        public void Izmeni(Knjiga knjiga)
        {
            _knjige.Update(knjiga);
        }

        public bool IsbnZauzet(string isbn, int izuzetiId)
        {
            return _knjige.GetAll().Any(k => k.Id != izuzetiId
                && k.Isbn.Equals(isbn.Trim(), StringComparison.OrdinalIgnoreCase));
        }
    }
}