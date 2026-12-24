using Avalonia.Controls;
using Avalonia.Media;
using CsharpBooru.Setting;
using CsharpBooru.ViewModels.Pages;

namespace CsharpBooru.Views.Pages;

public partial class SettingView : UserControl{

	private int postPerPage = 20, collectionsPerPage = 20;
	private int paginationLimit = 5;
	private bool fillThumbnailPost = false; 


	public SettingView () {

		InitializeComponent();
		DataContext = new SettingViewModel();


		PostPerPage();
		CollectionsPerPage();
		PaginationLimit();
		FillThumbnailPost();
		OrderTag();
	}

	private void PostPerPage () {
		postPerPage = SettingValue.PostPerPage;
		PostPerPageText.Text = "Post : " + postPerPage;

		PostPerPageScroll.Background = SolidColorBrush.Parse("#C8BFE7");
		PostPerPageScroll.Value = (double)postPerPage;
		PostPerPageScroll.ValueChanged += (source, args) => {
			postPerPage = (int)args.NewValue;
			PostPerPageText.Text = "Post : " + postPerPage;
			SettingValue.PostPerPage = postPerPage;
			SettingFile.Save();
		};
	}

	private void CollectionsPerPage () {
		collectionsPerPage = SettingValue.CollectionsPerPage;
		CollectionsPerPageText.Text = "Collections : " + collectionsPerPage;

		CollectionsPerPageScroll.Background = SolidColorBrush.Parse("#C8BFE7");
		CollectionsPerPageScroll.Value = (double)collectionsPerPage;
		CollectionsPerPageScroll.ValueChanged += (source, args) => {
			collectionsPerPage = (int)args.NewValue;
			CollectionsPerPageText.Text = "Collections : " + collectionsPerPage;
			SettingValue.CollectionsPerPage = collectionsPerPage;
			SettingFile.Save();
		};
	}

	private void PaginationLimit () {
		paginationLimit = SettingValue.PaginationLimit;
		PaginationLimitText.Text = "Page : " + paginationLimit;

		PaginationLimitScroll.Background = SolidColorBrush.Parse("#C8BFE7");
		PaginationLimitScroll.Value = (double)paginationLimit;
		PaginationLimitScroll.ValueChanged += (source, args) => {
			paginationLimit = (int)args.NewValue;
			PaginationLimitText.Text = "Page : " + paginationLimit;
			SettingValue.PaginationLimit = paginationLimit;
			SettingFile.Save();
		};
	}

	private void FillThumbnailPost () {
		fillThumbnailPost = SettingValue.FillThumbnailPost;

		FillThumbnailPostToggle.IsChecked = fillThumbnailPost;
		FillThumbnailPostToggle.Click += (source, args) => {
			fillThumbnailPost = FillThumbnailPostToggle.IsChecked ?? false;
			SettingValue.FillThumbnailPost = fillThumbnailPost;
			SettingFile.Save();
		};
	}

	private void OrderTag () {
		OrderTagBox.SelectedIndex = SettingValue.OrderTag switch {
			"Alphabetical Order (ignore upper and lower case letters)" => 0,
			"Alphabetical Order" => 1,
			"Seizure Order" => 2,
			_ => 0,
		};

		OrderTagBox.SelectionChanged += (_, _) => {
			var valeur = (OrderTagBox.SelectedItem as ComboBoxItem)?.Content;
			SettingValue.OrderTag = valeur?.ToString() ?? "Alphabetical Order";
			SettingFile.Save();
		};
	}
}