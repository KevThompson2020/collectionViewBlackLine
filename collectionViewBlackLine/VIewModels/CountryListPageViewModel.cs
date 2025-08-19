using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace collectionViewBlackLine.ViewModels;

public class CountryListPageViewModel : INotifyPropertyChanged
{
    private ObservableCollection<CountryListItem> _countryList;
    private bool _isLoading;


    public event PropertyChangedEventHandler PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public ObservableCollection<CountryListItem> CountryList
    {
        get => _countryList;
        set
        {
            _countryList = value;
            OnPropertyChanged();
        }
    }

    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            _isLoading = value;
            OnPropertyChanged();
        }
    }

    public CountryListPageViewModel()
    {
        CountryList = new ObservableCollection<CountryListItem>();
        _ = InitializeAsync();
    }

    private async Task InitializeAsync()
    {
        await GetApiData();
    }

    public async Task GetApiData(bool isRefreshing = false)
    {
        if (!isRefreshing)
            IsLoading = true;

        // Simulate a delay to mimic an API call
        await Task.Delay(2000);

        ObservableCollection<CountryListItem> countries = new ObservableCollection<CountryListItem>
        {
            new CountryListItem { Name = "Afghanistan" },
            new CountryListItem { Name = "Albania" },
            new CountryListItem { Name = "Algeria" },
            new CountryListItem { Name = "Andorra" },
            new CountryListItem { Name = "Angola" },
            new CountryListItem { Name = "Antigua and Barbuda" },
            new CountryListItem { Name = "Argentina" },
            new CountryListItem { Name = "Armenia" },
            new CountryListItem { Name = "Australia" },
            new CountryListItem { Name = "Austria" },
            new CountryListItem { Name = "Azerbaijan" },
            new CountryListItem { Name = "Bahamas" },
            new CountryListItem { Name = "Bahrain" },
            new CountryListItem { Name = "Bangladesh" },
            new CountryListItem { Name = "Barbados" },
            new CountryListItem { Name = "Belarus" },
            new CountryListItem { Name = "Belgium" },
            new CountryListItem { Name = "Belize" },
            new CountryListItem { Name = "Benin" },
            new CountryListItem { Name = "Bhutan" },
            new CountryListItem { Name = "Bolivia" },
            new CountryListItem { Name = "Bosnia and Herzegovina" },
            new CountryListItem { Name = "Botswana" },
            new CountryListItem { Name = "Brazil" },
            new CountryListItem { Name = "Brunei" },
            new CountryListItem { Name = "Bulgaria" },
            new CountryListItem { Name = "Burkina Faso" },
            new CountryListItem { Name = "Burundi" },
            new CountryListItem { Name = "Cambodia" },
            new CountryListItem { Name = "Cameroon" },
            new CountryListItem { Name = "Canada" },
            new CountryListItem { Name = "Cape Verde" },
            new CountryListItem { Name = "Central African Republic" },
            new CountryListItem { Name = "Chad" },
            new CountryListItem { Name = "Chile" },
            new CountryListItem { Name = "China" },
            new CountryListItem { Name = "Colombia" },
            new CountryListItem { Name = "Comoros" },
            new CountryListItem { Name = "Congo" },
            new CountryListItem { Name = "Costa Rica" },
            new CountryListItem { Name = "Croatia" },
            new CountryListItem { Name = "Cuba" },
            new CountryListItem { Name = "Cyprus" },
            new CountryListItem { Name = "Czech Republic" },
            new CountryListItem { Name = "Denmark" },
            new CountryListItem { Name = "Djibouti" },
            new CountryListItem { Name = "Dominica" },
            new CountryListItem { Name = "Dominican Republic" },
            new CountryListItem { Name = "East Timor" },
            new CountryListItem { Name = "Ecuador" },
            new CountryListItem { Name = "Egypt" },
            new CountryListItem { Name = "El Salvador" },
            new CountryListItem { Name = "Equatorial Guinea" },
            new CountryListItem { Name = "Eritrea" },
            new CountryListItem { Name = "Estonia" },
            new CountryListItem { Name = "Ethiopia" },
            new CountryListItem { Name = "Fiji" },
            new CountryListItem { Name = "Finland" },
            new CountryListItem { Name = "France" },
            new CountryListItem { Name = "Gabon" },
            new CountryListItem { Name = "Gambia" },
            new CountryListItem { Name = "Georgia" },
            new CountryListItem { Name = "Germany" },
            new CountryListItem { Name = "Ghana" },
            new CountryListItem { Name = "Greece" },
            new CountryListItem { Name = "Grenada" },
            new CountryListItem { Name = "Guatemala" },
            new CountryListItem { Name = "Guinea" },
            new CountryListItem { Name = "Guinea-Bissau" },
            new CountryListItem { Name = "Guyana" },
            new CountryListItem { Name = "Haiti" },
            new CountryListItem { Name = "Honduras" },
            new CountryListItem { Name = "Hungary" },
            new CountryListItem { Name = "Iceland" },
            new CountryListItem { Name = "India" },
            new CountryListItem { Name = "Indonesia" },
            new CountryListItem { Name = "Iran" },
            new CountryListItem { Name = "Iraq" },
            new CountryListItem { Name = "Ireland" },
            new CountryListItem { Name = "Israel" },
            new CountryListItem { Name = "Italy" },
            new CountryListItem { Name = "Jamaica" },
            new CountryListItem { Name = "Japan" },
            new CountryListItem { Name = "Jordan" },
            new CountryListItem { Name = "Kazakhstan" },
            new CountryListItem { Name = "Kenya" },
            new CountryListItem { Name = "Kiribati" },
            new CountryListItem { Name = "North Korea" },
            new CountryListItem { Name = "South Korea" },
            new CountryListItem { Name = "Kuwait" },
            new CountryListItem { Name = "Kyrgyzstan" },
            new CountryListItem { Name = "Laos" },
            new CountryListItem { Name = "Latvia" },
            new CountryListItem { Name = "Lebanon" },
            new CountryListItem { Name = "Lesotho" },
            new CountryListItem { Name = "Liberia" },
            new CountryListItem { Name = "Libya" },
            new CountryListItem { Name = "Liechtenstein" },
            new CountryListItem { Name = "Lithuania" },
            new CountryListItem { Name = "Luxembourg" },
            new CountryListItem { Name = "Macedonia" },
            new CountryListItem { Name = "Madagascar" },
            new CountryListItem { Name = "Malawi" },
            new CountryListItem { Name = "Malaysia" },
            new CountryListItem { Name = "Maldives" },
            new CountryListItem { Name = "Mali" },
            new CountryListItem { Name = "Malta" },
            new CountryListItem { Name = "Marshall Islands" },
            new CountryListItem { Name = "Mauritania" },
            new CountryListItem { Name = "Mauritius" },
            new CountryListItem { Name = "Mexico" },
            new CountryListItem { Name = "Micronesia" },
            new CountryListItem { Name = "Moldova" },
            new CountryListItem { Name = "Monaco" },
            new CountryListItem { Name = "Mongolia" },
            new CountryListItem { Name = "Montenegro" },
            new CountryListItem { Name = "Morocco" },
            new CountryListItem { Name = "Mozambique" },
            new CountryListItem { Name = "Myanmar" },
            new CountryListItem { Name = "Namibia" },
            new CountryListItem { Name = "Nauru" },
            new CountryListItem { Name = "Nepal" },
            new CountryListItem { Name = "Netherlands" },
            new CountryListItem { Name = "New Zealand" },
            new CountryListItem { Name = "Nicaragua" },
            new CountryListItem { Name = "Niger" },
            new CountryListItem { Name = "Nigeria" },
            new CountryListItem { Name = "Norway" },
            new CountryListItem { Name = "Oman" },
            new CountryListItem { Name = "Pakistan" },
            new CountryListItem { Name = "Palau" },
            new CountryListItem { Name = "Panama" },
            new CountryListItem { Name = "Papua New Guinea" },
            new CountryListItem { Name = "Paraguay" },
            new CountryListItem { Name = "Peru" },
            new CountryListItem { Name = "Philippines" },
            new CountryListItem { Name = "Poland" },
            new CountryListItem { Name = "Portugal" },
            new CountryListItem { Name = "Qatar" },
            new CountryListItem { Name = "Romania" },
            new CountryListItem { Name = "Russia" },
            new CountryListItem { Name = "Rwanda" },
            new CountryListItem { Name = "Saint Kitts and Nevis" },
            new CountryListItem { Name = "Saint Lucia" },
            new CountryListItem { Name = "Saint Vincent and the Grenadines" },
            new CountryListItem { Name = "Samoa" },
            new CountryListItem { Name = "San Marino" },
            new CountryListItem { Name = "Sao Tome and Principe" },
            new CountryListItem { Name = "Saudi Arabia" },
            new CountryListItem { Name = "Senegal" },
            new CountryListItem { Name = "Serbia" },
            new CountryListItem { Name = "Seychelles" },
            new CountryListItem { Name = "Sierra Leone" },
            new CountryListItem { Name = "Singapore" },
            new CountryListItem { Name = "Slovakia" },
            new CountryListItem { Name = "Slovenia" },
            new CountryListItem { Name = "Solomon Islands" },
            new CountryListItem { Name = "Somalia" },
            new CountryListItem { Name = "South Africa" },
            new CountryListItem { Name = "South Sudan" },
            new CountryListItem { Name = "Spain" },
            new CountryListItem { Name = "Sri Lanka" },
            new CountryListItem { Name = "Sudan" },
            new CountryListItem { Name = "Suriname" },
            new CountryListItem { Name = "Swaziland" },
            new CountryListItem { Name = "Sweden" },
            new CountryListItem { Name = "Switzerland" },
            new CountryListItem { Name = "Syria" },
            new CountryListItem { Name = "Taiwan" },
            new CountryListItem { Name = "Tajikistan" },
            new CountryListItem { Name = "Tanzania" },
            new CountryListItem { Name = "Thailand" },
            new CountryListItem { Name = "Togo" },
            new CountryListItem { Name = "Tonga" },
            new CountryListItem { Name = "Trinidad and Tobago" },
            new CountryListItem { Name = "Tunisia" },
            new CountryListItem { Name = "Turkey" },
            new CountryListItem { Name = "Turkmenistan" },
            new CountryListItem { Name = "Tuvalu" },
            new CountryListItem { Name = "Uganda" },
            new CountryListItem { Name = "Ukraine" },
            new CountryListItem { Name = "United Arab Emirates" },
            new CountryListItem { Name = "United Kingdom" },
            new CountryListItem { Name = "United States" },
            new CountryListItem { Name = "Uruguay" },
            new CountryListItem { Name = "Uzbekistan" },
            new CountryListItem { Name = "Vanuatu" },
            new CountryListItem { Name = "Vatican City" },
            new CountryListItem { Name = "Venezuela" },
            new CountryListItem { Name = "Vietnam" },
            new CountryListItem { Name = "Yemen" },
            new CountryListItem { Name = "Zambia" },
            new CountryListItem { Name = "Zimbabwe" }
        };
        
        CountryList = countries;
        IsLoading = false;
    }

    public class CountryListItem
    {
        public string Name { get; set; } = "Countries";
        public string Iso3 { get; set; } = "";
        
    }
}
