using CoverterApp.MVVM.Views;

namespace CoverterApp;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();

		MainPage = new NavigationPage(new MenuView());
	}
}
