using CarStatisticsApp.DTO;
using CarStatisticsApp.Models;
using CommunityToolkit.Mvvm.Input;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;

namespace CarStatisticsApp.ViewModels
{
    partial class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<CarType> CarTypes { get; set; } = [];

        public ObservableCollection<String> Years { get; set; } =
            new ObservableCollection<String>(
                Enumerable.Range(DateTime.Now.Year - 10, 11).Select(y => y.ToString())
            );

        public ObservableCollection<String> Months { get; set; } =
            new ObservableCollection<String>(
                Enumerable.Range(1, 12).Select(m => m.ToString("D2"))
            );
        public ObservableCollection<PersonalCarStats> CarStatistics { get; set; } = [];
        private string selectedYear = DateTime.Now.Year.ToString();
        public string SelectedYear
        {
            get { return selectedYear; }
            set
            {
                if (selectedYear != value)
                {
                    selectedYear = value;
                    OnPropertyChanged(nameof(SelectedYear));
                }
            }
        }
        private CarType selectedCarType;
        public CarType SelectedCarType
        {
            get { return selectedCarType; }
            set
            {
                if (selectedCarType != value)
                {
                    selectedCarType = value;
                    OnPropertyChanged(nameof(SelectedCarType));
                }
            }
        }
        private string imageResultUrl = "";

        public string ImageResultUrl
        {
            get { return imageResultUrl; }
            set
            {
                if (imageResultUrl != value)
                {
                    imageResultUrl = value;
                    OnPropertyChanged(nameof(ImageResultUrl));
                }
            }
        }
       
        public MainViewModel()
        {
           using (HttpClient client = new())
            {
                var response = client.GetStringAsync("https://api.statbank.dk/v1/subjects/750").Result;
                var subjectData = SubjectData.FromJson(response);
                if (carSubject != null)
                {
                    carSubject.Tables.ForEach(t => CarTypes.Add(new CarType { Name = t.Text, Id = t.Id }));
                    SelectedCarType = CarTypes.FirstOrDefault();
                }
            }
        }
        [RelayCommand]
        public async Task FetchStatistics()
        {
            try
            {
                using (HttpClient client = new())
                {
                    if (CarStatistics.Count > 0)
                        CarStatistics.Clear();
                    var stream = await client.GetStreamAsync($"https://api.statbank.dk/v1/data/{SelectedCarType.Id}/CSV?Tid={selectedYear}");
                    using (var reader = new StreamReader(stream))
                    {

                        using (var csv = new CsvReader(reader, CultureInfo.CurrentCulture))
                        {

                            csv.GetRecords<PersonalCarStats>().ToList().ForEach(cs => CarStatistics.Add(cs));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error fetching data: {ex.Message}");


            }
        }
        public void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
