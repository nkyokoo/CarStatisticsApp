using CarStatisticsApp.DTO;
using CarStatisticsApp.Models;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Windows;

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

        private byte[] _ResultImage = [];
        public byte[] ResultImage
        {
            get { return _ResultImage; }
            set
            {
                if (_ResultImage != value)
                {
                    _ResultImage = value;
                    OnPropertyChanged(nameof(ResultImage));
                }
            }
        }

        public ObservableCollection<RequestVariable> SelectedRequestVariables { get; set; } = [];


        private string names = "";

        public string Names
        {
            get { return names; }
            set
            {
                if (names != value)
                {
                    names = value;
                    OnPropertyChanged(nameof(Names));
                }
            }
        }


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

        private CarType selectedCarType = new();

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


        public MainViewModel()
        {
            using (HttpClient client = new())
            {
                var response = client
                    .GetStringAsync(
                        "https://api.statbank.dk/v1/subjects/20220?recursive=true&includeTables=true&format=JSON")
                    .Result;
                var subjectData = SubjectData.FromJson(response);
                if (subjectData != null)
                {
                    var tables = subjectData[0].Tables;
                    foreach (var table in tables)
                    {
                        var tableInfoResponse =
                            client.GetStringAsync($"https://api.statbank.dk/v1/tableinfo/{table.Id}?format=JSON");
                        var tableInfo = JsonSerializer.Deserialize<TableInfo>(tableInfoResponse.Result);
                        ObservableCollection<RequestVariable> tableVariables = [];
                        foreach (var variable in tableInfo.Variables)
                        {
                            var requestVariableVariables = new ObservableCollection<RequestVariableValue>();
                            foreach (var value in variable.Values)
                            {
                                requestVariableVariables.Add(new RequestVariableValue()
                                {
                                    Id = value.Id,
                                    Text = value.Text,
                                });
                            }
                            tableVariables.Add(new RequestVariable()
                            {
                                Id = variable.Id,
                                Text = variable.Text,
                                Elimination = variable.Elimination,
                                Map = variable.Map,
                                Time = variable.Time,
                                Values = requestVariableVariables
                            });
                        }
                            
                        if (tableInfo == null) continue;
                        CarTypes.Add(new CarType
                        {
                            Id = table.Id, Name = $"{table.Text} | {table.FirstPeriod}-{table.LatestPeriod}",
                            Variables = tableVariables
                        });
                    }
                }
            }
        }


        [RelayCommand]
        public async Task FetchStatistics()
        {
            if (SelectedCarType == null || string.IsNullOrWhiteSpace(SelectedCarType.Id))
            {
                MessageBox.Show("Select a table first.", "Validation", MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            try
            {
                using HttpClient client = new();


                
                if (SelectedRequestVariables.Count == 0)
                {
                    MessageBox.Show("Select at least one variable value.", "Validation", MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    return;
                }
                var dataRequestVariables = new List<DataRequestVariable>();
                foreach (var variable in SelectedRequestVariables)
                {
                    var selectedValues = variable.SelectedValues;
                    if (selectedValues.Count == 0) continue; // Should not happen
                    //select only variable values that are checked
                    
                    dataRequestVariables.Add(new DataRequestVariable()
                    {
                        Code = variable.Id,
                        Values = selectedValues.Select(v => v.Id).ToList()
                    });
                }
                var dataRequest = new DataRequest
                {
                    Table = SelectedCarType.Id,
                    Format = "PNG",
                    Variables = dataRequestVariables
                };

                using StringContent content = new(dataRequest.ToString(), System.Text.Encoding.UTF8,
                    "application/json");
                var response = await client.PostAsync("https://api.statbank.dk/v1/data/", content);

                if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    var errorJson = await response.Content.ReadAsStringAsync();
                    var errorResponse = JsonSerializer.Deserialize<ErrorResponse>(errorJson);
                    if (errorResponse != null)
                        MessageBox.Show(errorResponse.message, errorResponse.errorTypeCode, MessageBoxButton.OK,
                            MessageBoxImage.Error);
                    return;
                }

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show($"Request failed: {(int)response.StatusCode} {response.ReasonPhrase}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var imageBytes = await response.Content.ReadAsByteArrayAsync();
                if (imageBytes.Length == 0)
                {
                    MessageBox.Show("Received empty image data.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                ResultImage = imageBytes;


            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error:\n{ex.Message}", "Exception", MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }


        public void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}