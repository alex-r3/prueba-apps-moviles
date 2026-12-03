using prueba_apps_moviles.Data;
using prueba_apps_moviles.Models;

namespace prueba_apps_moviles
{
    public partial class MainPage : ContentPage
    {
        private Albumes albumes;
        private Canciones canciones;

        public MainPage()
        {
            InitializeComponent();
            albumes = new Albumes("musica.db");
            canciones = new Canciones("musica.db");
            CargarLista();
        }

        private void CargarLista()
        {
            ListaAlbumesView.ItemsSource = albumes.Leer();
        }

        private void ListaAlbumesView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var album = e.CurrentSelection.FirstOrDefault() as Album;
            if (album != null)
            {
                IdEntry.Text = album.Id.ToString();
                TituloEntry.Text = album.Titulo;
                ArtistaEntry.Text = album.Artista;
                GeneroEntry.Text = album.Genero;
                DisqueraEntry.Text = album.Disquera;
                AnioEntry.Text = album.Anio.ToString();
                ColorPortadaEntry.Text = album.ColorPortada;
            }
        }

        private void cmdCrear_Clicked(object sender, EventArgs e)
        {
            try
            {
                var nuevoAlbum = albumes.Insertar(
                    new Album
                    {
                        Titulo = TituloEntry.Text,
                        Artista = ArtistaEntry.Text,
                        Genero = GeneroEntry.Text,
                        Disquera = DisqueraEntry.Text,
                        Anio = Convert.ToInt32(AnioEntry.Text),
                        ColorPortada = ColorPortadaEntry.Text
                    }
                );
                IdEntry.Text = nuevoAlbum.Id.ToString();
                CargarLista();
                DisplayAlertAsync("Éxito", "Álbum creado con éxito", "OK");
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", "Error al crear el álbum. " + ex.Message, "OK");
            }
        }

        private void cmdLeer_Clicked(object sender, EventArgs e)
        {
            try
            {
                Album album = albumes.LeerPorId(Convert.ToInt32(IdEntry.Text));
                if (album != null)
                {
                    TituloEntry.Text = album.Titulo;
                    ArtistaEntry.Text = album.Artista;
                    GeneroEntry.Text = album.Genero;
                    DisqueraEntry.Text = album.Disquera;
                    AnioEntry.Text = album.Anio.ToString();
                    ColorPortadaEntry.Text = album.ColorPortada;
                }
                else
                {
                    DisplayAlertAsync("Información", "Álbum no encontrado", "OK");
                }
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", "Error al leer el álbum. " + ex.Message, "OK");
            }
        }

        private void cmdActualizar_Clicked(object sender, EventArgs e)
        {
            try
            {
                bool actualizado = albumes.Actualizar(new Album
                {
                    Id = Convert.ToInt32(IdEntry.Text),
                    Titulo = TituloEntry.Text,
                    Artista = ArtistaEntry.Text,
                    Genero = GeneroEntry.Text,
                    Disquera = DisqueraEntry.Text,
                    Anio = Convert.ToInt32(AnioEntry.Text),
                    ColorPortada = ColorPortadaEntry.Text
                });

                if (actualizado)
                {
                    CargarLista();
                    DisplayAlertAsync("Éxito", "Álbum actualizado con éxito", "OK");
                }
                else
                    DisplayAlertAsync("Información", "No se pudo actualizar el álbum", "OK");
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", "Error al actualizar el álbum. " + ex.Message, "OK");
            }
        }

        private void cmdBorrar_Clicked(object sender, EventArgs e)
        {
            try
            {
                bool eliminado = albumes.Eliminar(Convert.ToInt32(IdEntry.Text));
                if (eliminado)
                {
                    IdEntry.Text = string.Empty;
                    TituloEntry.Text = string.Empty;
                    ArtistaEntry.Text = string.Empty;
                    GeneroEntry.Text = string.Empty;
                    DisqueraEntry.Text = string.Empty;
                    AnioEntry.Text = string.Empty;
                    ColorPortadaEntry.Text = "#2B3A67";
                    CargarLista();
                    DisplayAlertAsync("Éxito", "Álbum eliminado con éxito", "OK");
                }
                else
                    DisplayAlertAsync("Información", "No se pudo eliminar el álbum", "OK");
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", "Error al borrar el álbum. " + ex.Message, "OK");
            }
        }

        private void cmdIrCanciones_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(IdEntry.Text))
                {
                    DisplayAlertAsync("Aviso", "Primero seleccione o lea un Álbum válido", "OK");
                    return;
                }

                Album albumActual = albumes.LeerPorId(Convert.ToInt32(IdEntry.Text));
                if (albumActual != null)
                {
                    // Navegación clásica igual que tu profe
                    Navigation.PushAsync(new CancionesPage(albumActual));
                }
                else
                {
                    DisplayAlertAsync("Aviso", "El Álbum indicado no existe", "OK");
                }
            }
            catch (Exception ex)
            {
                DisplayAlertAsync("Error", "Seleccione un Álbum primero. " + ex.Message, "OK");
            }
        }
    }
}
