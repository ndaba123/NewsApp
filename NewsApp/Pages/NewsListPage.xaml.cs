using NewsApp.Models;
using NewsApp.Services;

namespace NewsApp.Pages;

public partial class NewsListPage : ContentPage
{
    ApiService apiService = new ApiService();
    string category;

    public NewsListPage(string categoryName)
    {
        InitializeComponent();
        category = categoryName;
        Title = categoryName;
        LoadData();
    }

    async void LoadData()
    {
        var result = await apiService.GetNews(category);
        CvNews.ItemsSource = result.Articles;
    }

    async void CvNews_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var article = e.CurrentSelection.FirstOrDefault() as Article;

        if (article == null)
            return;

        await Navigation.PushAsync(new NewsDetailPage(article));

        CvNews.SelectedItem = null;
    }
}