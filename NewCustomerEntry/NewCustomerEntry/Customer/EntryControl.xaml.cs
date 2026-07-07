namespace NewCustomerEntry.Customer;

public partial class EntryControl : Grid
{
	public EntryControl()
	{
		InitializeComponent();
	}

    public static readonly BindableProperty TextProperty = BindableProperty.Create(
         propertyName: nameof(Text),
         returnType: typeof(string),
         declaringType: typeof(EntryControl),
         defaultValue: null,
         defaultBindingMode: BindingMode.TwoWay);

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set { SetValue(TextProperty, value); }
    }

    public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create(
      propertyName: nameof(Placeholder),
      returnType: typeof(string),
      declaringType: typeof(EntryControl),
      defaultValue: null,
      defaultBindingMode: BindingMode.OneWay);

    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set { SetValue(PlaceholderProperty, value); }
    }

    private void txtEntry_Focused(object sender, FocusEventArgs e)
    {

        lblPlaceholder.FontSize = 11;
        lblPlaceholder.TextColor = Colors.Blue;
        entryframe.BorderColor = Colors.Blue;
        
        lblPlaceholder.TranslateTo(3, -24, 80, easing: Easing.Linear);
       
    }

    private void txtEntry_Unfocused(object sender, FocusEventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(Text))
        {
            lblPlaceholder.FontSize = 11;
            lblPlaceholder.TextColor = Colors.Gray;
            entryframe.BorderColor = Colors.Gray;
            lblPlaceholder.TranslateTo(3, -24, 80, easing: Easing.Linear);

        }
        else
        {
            lblPlaceholder.FontSize = 15;
            lblPlaceholder.TextColor = Colors.Gray;
            entryframe.BorderColor = Colors.Gray;
            lblPlaceholder.Margin = new Thickness(10, 0, 10, 0);
            lblPlaceholder.TranslateTo(0, 0, 80, easing: Easing.Linear);
        }
    }

   

}