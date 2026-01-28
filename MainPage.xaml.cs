namespace HotReloadBug;

public partial class MainPage : ContentPage
{
    int count = 0;
    
    private Grid _layoutGrid = new Grid();
    private Grid _additionalGrid = new Grid();

    public MainPage()
    {
        ChildAdded += OnChildAdded;
        InitializeComponent();
    }

    private void OnCounterClicked(object? sender, EventArgs e)
    {
        count++;

        if (count == 1)
            CounterBtn.Text = $"Clicked {count} time";
        else
            CounterBtn.Text = $"Clicked {count} times";

        SemanticScreenReader.Announce(CounterBtn.Text);
    }
    private void OnChildAdded(object? sender, ElementEventArgs e)
    {
        if (e.Element is not View view) 
            return;

        if (view.Id == _layoutGrid.Id)
            return;

        _layoutGrid.Add(Content);
        _layoutGrid.Add(_additionalGrid);
        
        Content = _layoutGrid;
    }
}