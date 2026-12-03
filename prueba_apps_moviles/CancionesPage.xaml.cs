using prueba_apps_moviles.Data;
using prueba_apps_moviles.Models;

namespace prueba_apps_moviles
{
    public partial class CancionesPage : ContentPage
    {
        private Canciones canciones;
        private Album albumActual;

        public CancionesPage(Album album)
        {
            InitializeComponent();
            canciones = new Canciones("musica.db");
            albumActual = album;

            AlbumTituloLabel.Text = $"Álbum: {albumActual.Titulo} ({albumActual.Artista})";
            CargarCancionesDelAlbum();
        }

        private void CargarCancionesDelAlbum()
        {
            ListaCancionesView.ItemsSource = canciones.LeerPorAlbumId(albumActual.Id);
        }

        private void ListaCancionesView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var cancion = e.CurrentSelection.FirstOrDefault() as Cancion;
            if (cancion != null)
            {
                IdEntry.Text = cancion.Id.ToString();
                NumeroPistaEntry.Text = cancion.NumeroPista.ToString();
                NombreEntry.Text = cancion.Nombre;
                ColaboradoresEntry.Text = cancion.Colaboradores;
                DuracionEntry.Text = cancion.Duracion;
                ReproduccionesEntry.Text = cancion.Reproducciones;
                EsExplicitaSwitch.IsToggled = cancion.EsExplicita;
                EsFavoritaSwitch.IsToggled = cancion.EsFavorita;
            }
        }

        private void cmdCrear_Clicked(object sender, EventArgs e)
        {
            try
            {
                var nuevaCancion = canciones.Insertar(
                    new Cancion
                    {
                        AlbumId = albumActual.Id, // Se vincula automáticamente al Álbum maestro
                        NumeroPista = Convert.ToInt32(NumeroPistaEntry.Text),
                        Nombre = NombreEntry.Text,
                        Colaboradores = ColaboradoresEntry.Text,
                        Duracion = DuracionEntry.Text,
                        Reproducciones = ReproduccionesEntry.Text,
                        EsExplicita = EsExplicitaSwitch.IsToggled,
                        EsFavorita = EsFavoritaSwitch.IsToggled
                    }
                );
                IdEntry.Text = nuevaCancion.Id.ToString();
                CargarCancionesDelAlbum();
                DisplayAlertAsync("Éxito", "Canción creada con éxito", "OK");
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", "Error al crear la canción. " + ex.Message, "OK");
            }
        }

        private void cmdLeer_Clicked(object sender, EventArgs e)
        {
            try
            {
                Cancion cancion = canciones.LeerPorId(Convert.ToInt32(IdEntry.Text));
                if (cancion != null && cancion.AlbumId == albumActual.Id)
                {
                    NumeroPistaEntry.Text = cancion.NumeroPista.ToString();
                    NombreEntry.Text = cancion.Nombre;
                    ColaboradoresEntry.Text = cancion.Colaboradores;
                    DuracionEntry.Text = cancion.Duracion;
                    ReproduccionesEntry.Text = cancion.Reproducciones;
                    EsExplicitaSwitch.IsToggled = cancion.EsExplicita;
                    EsFavoritaSwitch.IsToggled = cancion.EsFavorita;
                }
                else
                {
                    DisplayAlertAsync("Información", "Canción no encontrada en este álbum", "OK");
                }
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", "Error al leer la canción. " + ex.Message, "OK");
            }
        }

        private void cmdActualizar_Clicked(object sender, EventArgs e)
        {
            try
            {
                bool actualizado = canciones.Actualizar(new Cancion
                {
                    Id = Convert.ToInt32(IdEntry.Text),
                    AlbumId = albumActual.Id,
                    NumeroPista = Convert.ToInt32(NumeroPistaEntry.Text),
                    Nombre = NombreEntry.Text,
                    Colaboradores = ColaboradoresEntry.Text,
                    Duracion = DuracionEntry.Text,
                    Reproducciones = ReproduccionesEntry.Text,
                    EsExplicita = EsExplicitaSwitch.IsToggled,
                    EsFavorita = EsFavoritaSwitch.IsToggled
                });

                if (actualizado)
                {
                    CargarCancionesDelAlbum();
                    DisplayAlertAsync("Éxito", "Canción actualizada con éxito", "OK");
                }
                else
                    DisplayAlertAsync("Información", "No se pudo actualizar la canción", "OK");
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", "Error al actualizar la canción. " + ex.Message, "OK");
            }
        }

        private void cmdBorrar_Clicked(object sender, EventArgs e)
        {
            try
            {
                bool eliminado = canciones.Eliminar(Convert.ToInt32(IdEntry.Text));
                if (eliminado)
                {
                    IdEntry.Text = string.Empty;
                    NumeroPistaEntry.Text = string.Empty;
                    NombreEntry.Text = string.Empty;
                    ColaboradoresEntry.Text = string.Empty;
                    DuracionEntry.Text = string.Empty;
                    ReproduccionesEntry.Text = string.Empty;
                    EsExplicitaSwitch.IsToggled = false;
                    EsFavoritaSwitch.IsToggled = false;
                    CargarCancionesDelAlbum();
                    DisplayAlertAsync("Éxito", "Canción eliminada con éxito", "OK");
                }
                else
                    DisplayAlertAsync("Información", "No se pudo eliminar la canción", "OK");
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", "Error al borrar la canción. " + ex.Message, "OK");
            }
        }

        private void cmdVolver_Clicked(object sender, EventArgs e)
        {
            // Regresar a la página maestro (MainPage)
            Navigation.PopAsync();
        }
    }
}
