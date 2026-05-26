using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace genpersonajes_v2;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
public MainWindow()
{
InitializeComponent();
}
private void BtnGenerar_Click(object sender, RoutedEventArgs e)
{
string nombre = txtNombre.Text;
ComboBoxItem item =
(ComboBoxItem)cmbClase.SelectedItem;
string clase = item.Content.ToString();
StringBuilder habilidades =
new StringBuilder();
if (chkEspada.IsChecked == true)
habilidades.AppendLine("- Espada");
if (chkMagia.IsChecked == true)
habilidades.AppendLine("- Magia");
if (chkArco.IsChecked == true)
habilidades.AppendLine("- Arco");
if (chkSarten.IsChecked == true)
habilidades.AppendLine("- Sartén");
if (chkSalto.IsChecked == true)
habilidades.AppendLine("- Salto");
if (chkEmote.IsChecked == true)
habilidades.AppendLine("- Se enoja o algo, digo, mírenlo que enojadito");
switch (clase)
{
case "Guerrero":
imgPersonaje.Source =
new BitmapImage(
new Uri("Images/guerrera_karyme.jpeg",
UriKind.Relative));
break;

case "Mago":
imgPersonaje.Source =
new BitmapImage(
new Uri("Images/mago_milo.jpeg",
UriKind.Relative));
break;

case "Arquero":
imgPersonaje.Source =
new BitmapImage(
new Uri("Images/arquera_chel.jpeg",
UriKind.Relative));
break;

case "Chef":
imgPersonaje.Source =
new BitmapImage(
new Uri("Images/chef_fonsi.jpeg",
UriKind.Relative));
break;


case "Ratita":
imgPersonaje.Source =
new BitmapImage(
new Uri("https://t3.ftcdn.net/jpg/05/61/86/00/360_F_561860070_PcNC98UbL7FVHyqLfl0tM2eMz0vlOrSQ.jpg",
UriKind.Absolute));
break;

case "Garabato":
imgPersonaje.Source =
new BitmapImage(
new Uri("Images/Garabato.png",
UriKind.Relative));
break;

default:
imgPersonaje.Source = new BitmapImage(
new Uri("https://i.scdn.co/image/ab67616d00001e02e27ec71c111b88de91a51600", 
UriKind.Absolute));
MessageBox.Show("Clase no reconocida. Mostrando imagen por defecto.");
break;
}
txtResultado.Text =
$"Nombre: {nombre}\n" +
$"Clase: {clase}\n" +
$"Habilidades:\n{habilidades}";
}
}