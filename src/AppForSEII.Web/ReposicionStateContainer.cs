using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    public class ReposicionStateContainer
    {
        public ReposicionForCreateDTO Reposicion { get; private set; } = new ReposicionForCreateDTO()
        {
            ReposicionItems = new List<ReposicionItemDTO>()
        };

        // Diccionario auxiliar para recordar el precio unitario de cada libro añadido y calcular el total
        private Dictionary<int, decimal> _preciosLibros = new Dictionary<int, decimal>();

        public decimal PrecioTotal
        {
            get
            {
                return Reposicion.ReposicionItems.Sum(ri =>
                    (_preciosLibros.ContainsKey(ri.LibroId) ? _preciosLibros[ri.LibroId] : 0m) * ri.Cantidad);
            }
        }

        public event Action? OnChange;
        private void NotifyStateChanged() => OnChange?.Invoke();

        public void AddLibroToReposicion(LibroParaReponerDTO libro)
        {
            var existingItem = Reposicion.ReposicionItems.FirstOrDefault(ri => ri.LibroId == libro.Id);
            if (existingItem == null)
            {
                _preciosLibros[libro.Id] = Convert.ToDecimal(libro.PrecioReposicion);
                Reposicion.ReposicionItems.Add(new ReposicionItemDTO()
                {
                    LibroId = libro.Id,
                    TituloLibro = libro.Titulo,
                    Autor = libro.Autor,
                    Cantidad = 2 // Por defecto 2, ya que el caso de uso exige cantidad > 1
                });
            }
            else
            {
                existingItem.Cantidad++;
            }
            NotifyStateChanged();
        }

        public void RemoveReposicionItem(ReposicionItemDTO item)
        {
            Reposicion.ReposicionItems.Remove(item);
            _preciosLibros.Remove(item.LibroId);
            NotifyStateChanged();
        }

        public void ClearReposicionCart()
        {
            Reposicion.ReposicionItems.Clear();
            _preciosLibros.Clear();
            NotifyStateChanged();
        }

        public void ReposicionProcessed()
        {
            Reposicion = new ReposicionForCreateDTO()
            {
                ReposicionItems = new List<ReposicionItemDTO>()
            };
            _preciosLibros.Clear();
            NotifyStateChanged();
        }
    }
}