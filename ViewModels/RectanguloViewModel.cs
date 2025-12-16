namespace AreaRectangulo.ViewModels;


using AreaRectangulo.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

public partial class RectanguloViewModel : ObservableObject
{
    
[ObservableProperty]
private decimal baseRectangulo;

[ObservableProperty]
private decimal altura;

[ObservableProperty]
private decimal area; 

[RelayCommand]
private void Calcular()
    {
      var rect = new Rectangulo
      {
          
       Base = BaseRectangulo,
      Altura = Altura
      };

      Area = rect.Base * rect.Altura;  



    } 

    [RelayCommand]
    private void Limpiar()
    {
      BaseRectangulo = 0;  
      Altura = 0;
     Area = 0;
    }

}