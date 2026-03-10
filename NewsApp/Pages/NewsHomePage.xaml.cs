using NewsApp.Models;

namespace NewsApp.Pages;

public partial class NewsHomePage : ContentPage
{
	public List<Article> ArticleList;
    public List<Category> CategoryList = new List<Category>()
    {
        new Category(){Name="World", ImageUrl = "world.png"},
        new Category(){Name = "Nation" , ImageUrl="nation.png"},
        new Category(){Name = "Business" , ImageUrl="business.png"},
        new Category(){Name = "Technology" , ImageUrl="technology.png"},
        new Category(){Name = "Entertainment", ImageUrl = "entertainment.png"},
        new Category(){Name = "Sports" , ImageUrl="sports.png"},
        new Category(){Name = "Science", ImageUrl= "science.png"},
        new Category(){Name = "Health", ImageUrl="health.png"},
    };
    
    public NewsHomePage()
	{
        InitializeComponent();
        CvCategories.ItemsSource = CategoryList;
        CvCategories.SelectionChanged += CvCategories_SelectionChanged;
    }
    async void CvCategories_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var category = e.CurrentSelection.FirstOrDefault() as Category;

        if (category == null)
        {
            return;
        }
        await Navigation.PushAsync(new NewsListPage(category.Name));
        CvCategories.SelectedItem = null;
    }

}